using System.Collections.Generic;
using System.Linq;
using AtolyeKursKayit.DAL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.BLL
{
    public class KayitServisi
    {
        private readonly IKayitDeposu _kayitDeposu;
        private readonly IKursDeposu _kursDeposu;
        private readonly IKatilimciDeposu _katilimciDeposu;

        public KayitServisi(IKayitDeposu kayitDeposu, IKursDeposu kursDeposu, IKatilimciDeposu katilimciDeposu)
        {
            _kayitDeposu = kayitDeposu;
            _kursDeposu = kursDeposu;
            _katilimciDeposu = katilimciDeposu;
        }

        public IslemSonucu KayitOl(int katilimciId, int kursId)
        {
            Katilimci? katilimci = _katilimciDeposu.Listele().FirstOrDefault(k => k.Id == katilimciId);
            if (katilimci == null)
                return IslemSonucu.Hata("Katılımcı bulunamadı.");

            Kurs? kurs = _kursDeposu.Listele().FirstOrDefault(k => k.Id == kursId);
            if (kurs == null)
                return IslemSonucu.Hata("Kurs bulunamadı.");

            if (!kurs.Aktif)
                return IslemSonucu.Hata("Bu kurs aktif değil, kayıt yapılamaz.");

            if (KursBasladiMi(kurs))
                return IslemSonucu.Hata("Bu kurs başladı ya da tarihi geçti, kayıt yapılamaz.");

            List<Kayit> kisininKayitlari = _kayitDeposu.Listele()
                .Where(k => k.KatilimciId == katilimciId && k.Durum != KayitDurumu.Iptal)
                .ToList();

            if (kisininKayitlari.Any(k => k.KursId == kursId))
                return IslemSonucu.Hata("Bu kursa zaten kaydınız var.");

            List<int> kisininKursIdleri = kisininKayitlari.Select(k => k.KursId).ToList();
            Kurs? cakisanKurs = _kursDeposu.Listele()
                .FirstOrDefault(diger => kisininKursIdleri.Contains(diger.Id) && kurs.CakisiyorMu(diger));

            if (cakisanKurs != null)
                return IslemSonucu.Hata($"Bu saatte \"{cakisanKurs.Ad}\" kursunuz var. Saatleri çakışan iki kursa kayıt olamazsınız.");

            if (!BosYerVarMi(kursId))
            {
                _kayitDeposu.Ekle(new Kayit(katilimciId, kursId, KayitDurumu.Beklemede));
                return IslemSonucu.Basari("Kontenjan dolu. Bekleme listesine alındınız. Yer açılınca ödeme yapacaksınız.");
            }

            // Yer kesinleştiği için ödeme kayıtla birlikte alınır (gerçek para yok, sadece kayıt tutulur).
            Kayit yeniKayit = new Kayit(katilimciId, kursId, KayitDurumu.Kayitli);
            yeniKayit.OdemeAl(kurs.ToplamUcret());
            _kayitDeposu.Ekle(yeniKayit);
            return IslemSonucu.Basari($"Kursa kaydınız yapıldı. Ödenen tutar: {TutarYazisi(kurs.ToplamUcret())}.");
        }

        public IslemSonucu IptalEt(int kayitId)
        {
            Kayit? kayit = _kayitDeposu.Listele().FirstOrDefault(k => k.Id == kayitId);
            if (kayit == null)
                return IslemSonucu.Hata("Kayıt bulunamadı.");

            KayitDurumu oncekiDurum = kayit.Durum;

            if (!kayit.IptalEt())
                return IslemSonucu.Hata("Bu kayıt zaten iptal edilmiş.");

            // Kurs başlamadan iptal edilirse ödenen ücret iade edilir.
            string iadeMesaji = "";
            Kurs? kurs = _kursDeposu.Listele().FirstOrDefault(k => k.Id == kayit.KursId);
            if (kayit.Odendi)
            {
                bool kursBaslamadi = kurs != null && kurs.Tarih.Date.Add(kurs.Baslangic) > DateTime.Now;
                if (kursBaslamadi && kayit.IadeEt())
                    iadeMesaji = $" Ödediğiniz {TutarYazisi(kayit.OdenenTutar)} iade edildi.";
                else
                    iadeMesaji = " Kurs başladığı için ücret iade edilmedi.";
            }

            _kayitDeposu.Guncelle(kayit);

            if (oncekiDurum == KayitDurumu.Kayitli || oncekiDurum == KayitDurumu.OnayBekliyor)
                SiradakineYerTeklifEt(kayit.KursId);

            return IslemSonucu.Basari("Kaydınız iptal edildi." + iadeMesaji);
        }

        public IslemSonucu YerTeklifiniKabulEt(int kayitId)
        {
            Kayit? kayit = _kayitDeposu.Listele().FirstOrDefault(k => k.Id == kayitId);
            if (kayit == null)
                return IslemSonucu.Hata("Kayıt bulunamadı.");

            // Kontrol, kayıt değiştirilmeden önce yapılır.
            Kurs? kurs = _kursDeposu.Listele().FirstOrDefault(k => k.Id == kayit.KursId);
            if (kurs != null && KursBasladiMi(kurs))
                return IslemSonucu.Hata("Bu kurs başladı ya da tarihi geçti, yer teklifi artık kabul edilemez.");

            if (!kayit.OnayVer())
                return IslemSonucu.Hata("Bu kayıt için bekleyen bir yer teklifi yok.");

            // Yer kesinleşti: ödeme şimdi alınır.
            string odemeMesaji = "";
            if (kurs != null && kayit.OdemeAl(kurs.ToplamUcret()))
                odemeMesaji = $" Ödenen tutar: {TutarYazisi(kurs.ToplamUcret())}.";

            _kayitDeposu.Guncelle(kayit);
            return IslemSonucu.Basari("Katılımınız onaylandı. Kursa kaydınız yapıldı." + odemeMesaji);
        }

        public IslemSonucu YerTeklifiniReddet(int kayitId)
        {
            Kayit? kayit = _kayitDeposu.Listele().FirstOrDefault(k => k.Id == kayitId);
            if (kayit == null)
                return IslemSonucu.Hata("Kayıt bulunamadı.");

            if (kayit.Durum != KayitDurumu.OnayBekliyor)
                return IslemSonucu.Hata("Bu kayıt için bekleyen bir yer teklifi yok.");

            kayit.IptalEt();
            _kayitDeposu.Guncelle(kayit);
            SiradakineYerTeklifEt(kayit.KursId);

            return IslemSonucu.Basari("Yer teklifini reddettiniz. Yer, bekleme listesindeki sıradaki kişiye teklif edildi.");
        }

        // Kursta boş yer var mı? (Kayıtlı + yer teklifi bekleyenler kontenjanı dolduruyor.)
        public bool BosYerVarMi(int kursId)
        {
            Kurs? kurs = _kursDeposu.Listele().FirstOrDefault(k => k.Id == kursId);
            if (kurs == null)
                return false;

            int doluYer = _kayitDeposu.Listele().Count(k =>
                k.KursId == kursId &&
                (k.Durum == KayitDurumu.Kayitli || k.Durum == KayitDurumu.OnayBekliyor));

            return doluYer < kurs.Kontenjan;
        }

        public static string TutarYazisi(decimal tutar)
        {
            return tutar.ToString("#,##0.##", new System.Globalization.CultureInfo("tr-TR")) + " TL";
        }

        public List<Kayit> KatilimcininKayitlari(int katilimciId)
        {
            return _kayitDeposu.Listele()
                .Where(k => k.KatilimciId == katilimciId)
                .ToList();
        }

        private void SiradakineYerTeklifEt(int kursId)
        {
            // Başlamış bir kurs için yer teklif edilmez.
            Kurs? kurs = _kursDeposu.Listele().FirstOrDefault(k => k.Id == kursId);
            if (kurs == null || KursBasladiMi(kurs))
                return;

            Kayit? siradaki = _kayitDeposu.Listele()
                .Where(k => k.KursId == kursId && k.Durum == KayitDurumu.Beklemede)
                .OrderBy(k => k.KayitZamani)
                .ThenBy(k => k.Id)
                .FirstOrDefault();

            if (siradaki == null)
                return;

            siradaki.YerTeklifEt();
            _kayitDeposu.Guncelle(siradaki);
        }

        private static bool KursBasladiMi(Kurs kurs)
        {
            return kurs.Tarih.Date.Add(kurs.Baslangic) <= DateTime.Now;
        }
    }
}