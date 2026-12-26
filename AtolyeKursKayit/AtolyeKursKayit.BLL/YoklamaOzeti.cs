namespace AtolyeKursKayit.BLL
{
    // Eğitmenin istatistik ekranı için: bir dersin yoklama durumu.
    public class YoklamaOzeti
    {
        public string KursAdi { get; set; } = "";
        public string Saat { get; set; } = "";
        public int KayitliSayisi { get; set; }
        public int GelenSayisi { get; set; }
        public bool YoklamaAlindi { get; set; }
    }
}
