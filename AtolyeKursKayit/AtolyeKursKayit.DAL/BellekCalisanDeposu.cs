using System.Collections.Generic;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public class BellekCalisanDeposu : ICalisanDeposu
    {
        private static readonly List<Calisan> _calisanlar = new List<Calisan>
        {
            // Kalıcı personel: 4 eğitmen (Elif, Murat, Ayşe, Can) ve 2 çalışan (Zeynep, Mert). İsimler uydurmadır.
            new Calisan { Id = 1, Ad = "Elif", Soyad = "Demir", Gorev = "Eğitmen", Brans = "Seramik Atölyesi" },
            new Calisan { Id = 2, Ad = "Murat", Soyad = "Kaya", Gorev = "Eğitmen", Brans = "Suluboya Resim" },
            new Calisan { Id = 3, Ad = "Zeynep", Soyad = "Arslan", Gorev = "Çalışan" },
            new Calisan { Id = 4, Ad = "Ayşe", Soyad = "Yılmaz", Gorev = "Eğitmen", Brans = "Takı Tasarımı" },
            new Calisan { Id = 5, Ad = "Can", Soyad = "Öztürk", Gorev = "Eğitmen", Brans = "Ahşap İşleri" },
            new Calisan { Id = 6, Ad = "Mert", Soyad = "Aydın", Gorev = "Çalışan" }
        };
        private static int _sonId = 6;

        public void Ekle(Calisan calisan)
        {
            _sonId++;
            calisan.Id = _sonId;
            _calisanlar.Add(calisan);
        }

        public List<Calisan> Listele()
        {
            return new List<Calisan>(_calisanlar);
        }
    }
}