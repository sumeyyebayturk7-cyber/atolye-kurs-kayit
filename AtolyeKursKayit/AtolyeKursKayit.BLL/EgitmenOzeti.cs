namespace AtolyeKursKayit.BLL
{
    // Ana sayfadaki "Eğitmenlerimiz" listesinin bir satırı.
    public class EgitmenOzeti
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = "";
        public string Brans { get; set; } = "";
        public int BugunkuDersSayisi { get; set; }
        public string BasHarfler { get; set; } = "";
    }
}
