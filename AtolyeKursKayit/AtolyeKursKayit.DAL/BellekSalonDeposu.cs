using System.Collections.Generic;
using System.Linq;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public class BellekSalonDeposu : ISalonDeposu
    {
        private static readonly List<Salon> _salonlar = new List<Salon>();
        private static int _sonId = 0;

        public void Ekle(Salon salon)
        {
            _sonId++;
            salon.Id = _sonId;
            _salonlar.Add(salon);
        }

        public List<Salon> Listele()
        {
            return new List<Salon>(_salonlar);
        }

        public void Guncelle(Salon salon)
        {
            Salon? mevcut = _salonlar.FirstOrDefault(s => s.Id == salon.Id);
            if (mevcut != null)
            {
                mevcut.Ad = salon.Ad;
            }
        }

        public void Sil(int salonId)
        {
            _salonlar.RemoveAll(s => s.Id == salonId);
        }
    }
}
