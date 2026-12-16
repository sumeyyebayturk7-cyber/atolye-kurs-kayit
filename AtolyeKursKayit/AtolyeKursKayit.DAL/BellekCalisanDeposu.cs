using System.Collections.Generic;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public class BellekCalisanDeposu : ICalisanDeposu
    {
        private static readonly List<Calisan> _calisanlar = new List<Calisan>
        {
            new Calisan { Id = 1, Ad = "Elif", Soyad = "Demir", Gorev = "Eğitmen" },
            new Calisan { Id = 2, Ad = "Murat", Soyad = "Kaya", Gorev = "Eğitmen" },
            new Calisan { Id = 3, Ad = "Zeynep", Soyad = "Arslan", Gorev = "Çalışan" }
        };

        public List<Calisan> Listele()
        {
            return new List<Calisan>(_calisanlar);
        }
    }
}