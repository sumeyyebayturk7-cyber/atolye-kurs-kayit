using System;

namespace AtolyeKursKayit.BLL
{
    // Çalışanın hazırlık planı için bir gün: o gün kaç kişi gelecek ve hangi kurslara.
    public class GunPlani
    {
        public DateTime Tarih { get; set; }
        public int KisiSayisi { get; set; }
        public int KursSayisi { get; set; }
        public string Detay { get; set; } = "";
    }
}
