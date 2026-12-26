using System.Collections.Generic;
using System.Linq;
using AtolyeKursKayit.DAL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.BLL
{
    public class SalonServisi
    {
        private readonly ISalonDeposu _salonDeposu;
        private readonly IKursDeposu _kursDeposu;

        public SalonServisi(ISalonDeposu salonDeposu, IKursDeposu kursDeposu)
        {
            _salonDeposu = salonDeposu;
            _kursDeposu = kursDeposu;
        }

        public IslemSonucu Ekle(Salon salon)
        {
            if (string.IsNullOrWhiteSpace(salon.Ad))
                return IslemSonucu.Hata("Salon adı boş bırakılamaz.");

            salon.Ad = salon.Ad.Trim();
            _salonDeposu.Ekle(salon);
            return IslemSonucu.Basari("Salon eklendi.");
        }

        public List<Salon> Listele()
        {
            return _salonDeposu.Listele();
        }

        public List<Salon> TureGoreListele(string kursTuru)
        {
            return _salonDeposu.Listele()
                .Where(s => s.KursTuru == kursTuru)
                .ToList();
        }

        public IslemSonucu Guncelle(Salon salon)
        {
            if (string.IsNullOrWhiteSpace(salon.Ad))
                return IslemSonucu.Hata("Salon adı boş bırakılamaz.");

            salon.Ad = salon.Ad.Trim();
            _salonDeposu.Guncelle(salon);
            return IslemSonucu.Basari("Salon güncellendi.");
        }

        public IslemSonucu Sil(int salonId)
        {
            bool kursuVar = _kursDeposu.Listele().Any(k => k.SalonId == salonId);
            if (kursuVar)
                return IslemSonucu.Hata("Bu salonda tanımlı kurs olduğu için salon silinemez.");

            _salonDeposu.Sil(salonId);
            return IslemSonucu.Basari("Salon silindi.");
        }
    }
}