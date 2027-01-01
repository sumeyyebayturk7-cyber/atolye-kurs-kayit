using System;
using System.Collections.Generic;
using System.Linq;
using AtolyeKursKayit.DAL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.BLL
{
    public class KursServisi
    {
        private readonly IKursDeposu _kursDeposu;
        private readonly IKayitDeposu _kayitDeposu;
        private readonly ISalonDeposu _salonDeposu;

        public KursServisi(IKursDeposu kursDeposu, IKayitDeposu kayitDeposu, ISalonDeposu salonDeposu)
        {
            _kursDeposu = kursDeposu;
            _kayitDeposu = kayitDeposu;
            _salonDeposu = salonDeposu;
        }

        public IslemSonucu Ekle(Kurs kurs)
        {
            kurs.Aktif = true;

            // Başlangıç zamanı geçmiş bir kurs eklenemez.
            if (kurs.Tarih.Date.Add(kurs.Baslangic) <= DateTime.Now)
                return IslemSonucu.Hata("Geçmiş bir tarihe ya da saati geçmiş bir kurs eklenemez.");

            IslemSonucu? hata = KurallariKontrolEt(kurs);
            if (hata != null)
                return hata;

            kurs.Ad = kurs.Ad.Trim();
            _kursDeposu.Ekle(kurs);
            return IslemSonucu.Basari("Kurs eklendi.");
        }

        public IslemSonucu Guncelle(Kurs kurs)
        {
            // Tarih ya da başlangıç saati değiştiriliyorsa yeni zaman geçmişte olamaz.
            // (Tarihi geçmiş bir kursun sadece diğer bilgileri düzeltilebilir.)
            Kurs? eski = _kursDeposu.Listele().FirstOrDefault(k => k.Id == kurs.Id);
            DateTime yeniBaslangic = kurs.Tarih.Date.Add(kurs.Baslangic);
            bool zamanDegisti = eski == null || eski.Tarih.Date.Add(eski.Baslangic) != yeniBaslangic;
            if (zamanDegisti && yeniBaslangic <= DateTime.Now)
                return IslemSonucu.Hata("Kursun tarihi geçmiş bir zamana alınamaz.");

            IslemSonucu? hata = KurallariKontrolEt(kurs);
            if (hata != null)
                return hata;

            kurs.Ad = kurs.Ad.Trim();
            _kursDeposu.Guncelle(kurs);
            return IslemSonucu.Basari("Kurs güncellendi.");
        }

        public IslemSonucu PasifeAl(int kursId)
        {
            Kurs? kurs = _kursDeposu.Listele().FirstOrDefault(k => k.Id == kursId);
            if (kurs == null)
                return IslemSonucu.Hata("Kurs bulunamadı.");

            if (!kurs.Aktif)
                return IslemSonucu.Hata("Bu kurs zaten pasif.");

            kurs.Aktif = false;
            _kursDeposu.Guncelle(kurs);
            return IslemSonucu.Basari("Kurs pasife alındı.");
        }

        public IslemSonucu Sil(int kursId)
        {
            Kurs? kurs = _kursDeposu.Listele().FirstOrDefault(k => k.Id == kursId);
            if (kurs == null)
                return IslemSonucu.Hata("Kurs bulunamadı.");

            bool kayitVar = _kayitDeposu.Listele().Any(k => k.KursId == kursId);
            if (kayitVar)
                return IslemSonucu.Hata("Bu kursa ait kayıt olduğu için kurs silinemez. Bunun yerine pasife alabilirsiniz.");

            _kursDeposu.Sil(kursId);
            return IslemSonucu.Basari("Kurs silindi.");
        }

        public List<Kurs> Listele()
        {
            return _kursDeposu.Listele();
        }

        public List<Kurs> AdaGoreAra(string arananMetin)
        {
            if (string.IsNullOrWhiteSpace(arananMetin))
                return _kursDeposu.Listele();

            return _kursDeposu.Listele()
                .Where(k => k.Ad.Contains(arananMetin.Trim(), StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }

        private IslemSonucu? KurallariKontrolEt(Kurs kurs)
        {
            if (string.IsNullOrWhiteSpace(kurs.Ad))
                return IslemSonucu.Hata("Kurs adı boş bırakılamaz.");

            if (kurs.SalonId <= 0)
                return IslemSonucu.Hata("Salon seçilmelidir.");

            // Her kurs türünün kendi 2 salonu vardır; kurs başka türün salonuna konamaz.
            Salon? salon = _salonDeposu.Listele().FirstOrDefault(s => s.Id == kurs.SalonId);
            if (salon != null && !string.IsNullOrEmpty(salon.KursTuru) && salon.KursTuru != kurs.Ad.Trim())
                return IslemSonucu.Hata($"\"{salon.Ad}\" sadece {salon.KursTuru} kursları içindir.");

            if (kurs.EgitmenId <= 0)
                return IslemSonucu.Hata("Eğitmen seçilmelidir.");

            if (kurs.Bitis <= kurs.Baslangic)
                return IslemSonucu.Hata("Bitiş saati başlangıç saatinden sonra olmalıdır.");

            if (kurs.Kontenjan <= 0)
                return IslemSonucu.Hata("Kontenjan 0'dan büyük olmalıdır.");

            if (kurs.SaatlikUcret <= 0)
                return IslemSonucu.Hata("Saatlik ücret 0'dan büyük olmalıdır.");

            if (kurs.Aktif)
            {
                Kurs? cakisan = _kursDeposu.Listele().FirstOrDefault(diger =>
                    diger.Id != kurs.Id &&
                    diger.Aktif &&
                    diger.SalonId == kurs.SalonId &&
                    kurs.CakisiyorMu(diger));

                if (cakisan != null)
                    return IslemSonucu.Hata($"Bu salonda aynı saatte \"{cakisan.Ad}\" kursu var.");

                Kurs? egitmeninDigerKursu = _kursDeposu.Listele().FirstOrDefault(diger =>
                diger.Id != kurs.Id &&
                diger.Aktif &&
                diger.EgitmenId == kurs.EgitmenId &&
                kurs.CakisiyorMu(diger));

                if (egitmeninDigerKursu != null)
                    return IslemSonucu.Hata($"Bu eğitmenin aynı saatte \"{egitmeninDigerKursu.Ad}\" kursu var. Bir eğitmen aynı anda iki kursta olamaz.");
            }

            return null;
        }
    }
}