namespace AtolyeKursKayit.BLL
{
    public class IslemSonucu
    {
        public bool Basarili { get; }
        public string Mesaj { get; }

        private IslemSonucu(bool basarili, string mesaj)
        {
            Basarili = basarili;
            Mesaj = mesaj;
        }

        public static IslemSonucu Basari(string mesaj)
        {
            return new IslemSonucu(true, mesaj);
        }

        public static IslemSonucu Hata(string mesaj)
        {
            return new IslemSonucu(false, mesaj);
        }
    }
}