using System.Collections.Generic;
using System.Linq;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public class BellekSalonDeposu : ISalonDeposu
    {
        // Her kurs türü için 2 sabit salon (toplam 12). Sıra KursTurleri.Hepsi ile aynıdır.
        private static readonly List<Salon> _salonlar = new List<Salon>
        {
            new Salon { Id = 1, Ad = "Seramik Salonu 1", KursTuru = "Seramik Atölyesi" },
            new Salon { Id = 2, Ad = "Seramik Salonu 2", KursTuru = "Seramik Atölyesi" },
            new Salon { Id = 3, Ad = "Suluboya Salonu 1", KursTuru = "Suluboya Resim" },
            new Salon { Id = 4, Ad = "Suluboya Salonu 2", KursTuru = "Suluboya Resim" },
            new Salon { Id = 5, Ad = "Takı Salonu 1", KursTuru = "Takı Tasarımı" },
            new Salon { Id = 6, Ad = "Takı Salonu 2", KursTuru = "Takı Tasarımı" },
            new Salon { Id = 7, Ad = "Fotoğraf Salonu 1", KursTuru = "Fotoğrafçılık" },
            new Salon { Id = 8, Ad = "Fotoğraf Salonu 2", KursTuru = "Fotoğrafçılık" },
            new Salon { Id = 9, Ad = "Ahşap Salonu 1", KursTuru = "Ahşap İşleri" },
            new Salon { Id = 10, Ad = "Ahşap Salonu 2", KursTuru = "Ahşap İşleri" },
            new Salon { Id = 11, Ad = "Mutfak Salonu 1", KursTuru = "Ekmek ve Hamur İşleri" },
            new Salon { Id = 12, Ad = "Mutfak Salonu 2", KursTuru = "Ekmek ve Hamur İşleri" }
        };
        private static int _sonId = 12;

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
                mevcut.KursTuru = salon.KursTuru;
            }
        }

        public void Sil(int salonId)
        {
            _salonlar.RemoveAll(s => s.Id == salonId);
        }
    }
}
