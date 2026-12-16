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

            int doluYer = _kayitDeposu.Listele().Count(k =>
                k.KursId == kursId &&
                (k.Durum == KayitDurumu.Kayitli || k.Durum == KayitDurumu.OnayBekliyor));

            if (doluYer >= kurs.Kontenjan)
            {
                _kayitDeposu.Ekle(new Kayit(katilimciId, kursId, KayitDurumu.Beklemede));
                return IslemSonucu.Basari("Kontenjan dolu. Bekleme listesine alındınız.");
            }

            _kayitDeposu.Ekle(new Kayit(katilimciId, kursId, KayitDurumu.Kayitli));
            return IslemSonucu.Basari("Kursa kaydınız yapıldı.");
        }

        public IslemSonucu IptalEt(int kayitId)
        {
            Kayit? kayit = _kayitDeposu.Listele().FirstOrDefault(k => k.Id == kayitId);
            if (kayit == null)
                return IslemSonucu.Hata("Kayıt bulunamadı.");

            KayitDurumu oncekiDurum = kayit.Durum;

            if (!kayit.IptalEt())
                return IslemSonucu.Hata("Bu kayıt zaten iptal edilmiş.");

            _kayitDeposu.Guncelle(kayit);

            if (oncekiDurum == KayitDurumu.Kayitli || oncekiDurum == KayitDurumu.OnayBekliyor)
                SiradakineYerTeklifEt(kayit.KursId);

            return IslemSonucu.Basari("Kaydınız iptal edildi.");
        }

        public IslemSonucu YerTeklifiniKabulEt(int kayitId)
        {
            Kayit? kayit = _kayitDeposu.Listele().FirstOrDefault(k => k.Id == kayitId);
            if (kayit == null)
                return IslemSonucu.Hata("Kayıt bulunamadı.");

            if (!kayit.OnayVer())
                return IslemSonucu.Hata("Bu kayıt için bekleyen bir yer teklifi yok.");

            _kayitDeposu.Guncelle(kayit);
            return IslemSonucu.Basari("Katılımınız onaylandı. Kursa kaydınız yapıldı.");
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

        public List<Kayit> KatilimcininKayitlari(int katilimciId)
        {
            return _kayitDeposu.Listele()
                .Where(k => k.KatilimciId == katilimciId)
                .ToList();
        }

        private void SiradakineYerTeklifEt(int kursId)
        {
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
    }
}