
using System;
using System.Collections.Generic;
using System.Linq;
using AtolyeKursKayit.DAL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.BLL
{
    public class KatilimciServisi
    {
        private const int AsgariYas = 18;
        private readonly IKatilimciDeposu _depo;

        public KatilimciServisi(IKatilimciDeposu depo)
        {
            _depo = depo;
        }

        public IslemSonucu Kaydet(Katilimci katilimci)
        {
            if (string.IsNullOrWhiteSpace(katilimci.Ad))
                return IslemSonucu.Hata("Ad boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(katilimci.Soyad))
                return IslemSonucu.Hata("Soyad boş bırakılamaz.");

            if (katilimci.DogumTarihi == default)
                return IslemSonucu.Hata("Doğum tarihi girilmelidir.");

            if (katilimci.DogumTarihi.Date > DateTime.Today)
                return IslemSonucu.Hata("Doğum tarihi bugünden sonra olamaz.");

            if (katilimci.YasHesapla() < AsgariYas)
                return IslemSonucu.Hata("18 yaşından küçükler atölyeye kaydedilemez.");

            katilimci.Ad = katilimci.Ad.Trim();
            katilimci.Soyad = katilimci.Soyad.Trim();

            _depo.Ekle(katilimci);
            return IslemSonucu.Basari("Katılımcı kaydedildi.");
        }

        public List<Katilimci> Listele()
        {
            return _depo.Listele();
        }

        public List<Katilimci> AdaGoreAra(string arananMetin)
        {
            if (string.IsNullOrWhiteSpace(arananMetin))
                return _depo.Listele();

            return _depo.Listele()
                .Where(k => (k.Ad + " " + k.Soyad)
                    .Contains(arananMetin.Trim(), StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }
    }
}