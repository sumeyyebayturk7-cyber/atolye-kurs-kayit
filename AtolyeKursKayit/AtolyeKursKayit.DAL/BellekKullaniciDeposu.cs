using System.Collections.Generic;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    // Hesaplar silinmez: depoda Sil metodu bilerek yoktur.
    public class BellekKullaniciDeposu : IKullaniciDeposu
    {
        private static readonly List<Kullanici> _kullanicilar = new List<Kullanici>();
        private static int _sonId = 0;

        public void Ekle(Kullanici kullanici)
        {
            _sonId++;
            kullanici.Id = _sonId;
            _kullanicilar.Add(kullanici);
        }

        public List<Kullanici> Listele()
        {
            return new List<Kullanici>(_kullanicilar);
        }

        public void Guncelle(Kullanici kullanici)
        {
            int sira = _kullanicilar.FindIndex(k => k.Id == kullanici.Id);
            if (sira >= 0)
            {
                _kullanicilar[sira] = kullanici;
            }
        }
    }
}
