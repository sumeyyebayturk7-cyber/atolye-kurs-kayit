using System.Collections.Generic;

namespace AtolyeKursKayit.Entities
{
    // Atölyedeki kurs türleri tek bir yerde tutulur. Her tür için 2 sabit salon vardır.
    public static class KursTurleri
    {
        public static readonly List<string> Hepsi = new List<string>
        {
            "Seramik Atölyesi",
            "Suluboya Resim",
            "Takı Tasarımı",
            "Fotoğrafçılık",
            "Ahşap İşleri",
            "Ekmek ve Hamur İşleri"
        };
    }
}
