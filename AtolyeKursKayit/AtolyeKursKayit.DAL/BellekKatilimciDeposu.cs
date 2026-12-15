using System.Collections.Generic;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public class BellekKatilimciDeposu : IKatilimciDeposu
    {
        private static readonly List<Katilimci> _katilimcilar = new List<Katilimci>();
        private static int _sonId = 0;

        public void Ekle(Katilimci katilimci)
        {
            _sonId++;
            katilimci.Id = _sonId;
            _katilimcilar.Add(katilimci);
        }

        public List<Katilimci> Listele()
        {
            return new List<Katilimci>(_katilimcilar);
        }
    }
}