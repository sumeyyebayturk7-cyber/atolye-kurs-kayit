using System;

namespace AtolyeKursKayit.Entities
{
    public class Kurs
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
        public DateTime Tarih { get; set; }
        public TimeSpan Baslangic { get; set; }
        public TimeSpan Bitis { get; set; }
        public int SalonId { get; set; }
        public int EgitmenId { get; set; }
        public int Kontenjan { get; set; }
        public bool Aktif { get; set; } = true;

        public bool CakisiyorMu(Kurs diger)
        {
            if (Tarih.Date != diger.Tarih.Date)
                return false;

            return Baslangic < diger.Bitis && diger.Baslangic < Bitis;
        }
    }
}