using System;

namespace AtolyeKursKayit.BLL
{
    public class GrupOzeti
    {
        public int KursId { get; set; }
        public DateTime Tarih { get; set; }
        public string KursAdi { get; set; } = "";
        public TimeSpan Baslangic { get; set; }
        public TimeSpan Bitis { get; set; }
        public string SalonAdi { get; set; } = "";
        public string EgitmenAdi { get; set; } = "";
        public int Kontenjan { get; set; }
        public int KayitliSayisi { get; set; }
        public int BekleyenSayisi { get; set; }
        public int OnayBekleyenSayisi { get; set; }

        public string Saat => $"{Baslangic:hh\\:mm} - {Bitis:hh\\:mm}";

        public int BosYer => Math.Max(0, Kontenjan - KayitliSayisi - OnayBekleyenSayisi);
    }
}