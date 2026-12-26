using System.Collections.Generic;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public class BellekGirisKaydiDeposu : IGirisKaydiDeposu
    {
        private static readonly List<GirisKaydi> _kayitlar = new List<GirisKaydi>();
        private static int _sonId = 0;

        public void Ekle(GirisKaydi kayit)
        {
            _sonId++;
            kayit.Id = _sonId;
            _kayitlar.Add(kayit);
        }

        public List<GirisKaydi> Listele()
        {
            return new List<GirisKaydi>(_kayitlar);
        }
    }
}
