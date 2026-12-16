using System.Collections.Generic;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public class BellekKayitDeposu : IKayitDeposu
    {
        private static readonly List<Kayit> _kayitlar = new List<Kayit>();
        private static int _sonId = 0;

        public void Ekle(Kayit kayit)
        {
            _sonId++;
            kayit.Id = _sonId;
            _kayitlar.Add(kayit);
        }

        public List<Kayit> Listele()
        {
            return new List<Kayit>(_kayitlar);
        }

        public void Guncelle(Kayit kayit)
        {
            int sira = _kayitlar.FindIndex(k => k.Id == kayit.Id);
            if (sira >= 0)
            {
                _kayitlar[sira] = kayit;
            }
        }
    }
}