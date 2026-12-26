using AtolyeKursKayit.DAL;

namespace AtolyeKursKayit.BLL
{
    public class Servisler
    {
        public SalonServisi Salon { get; }
        public KursServisi Kurs { get; }
        public KatilimciServisi Katilimci { get; }
        public KayitServisi Kayit { get; }
        public AtolyeServisi Atolye { get; }
        public HesapServisi Hesap { get; }
        public IstatistikServisi Istatistik { get; }

        public Servisler()
        {
            IKatilimciDeposu katilimciDeposu = new BellekKatilimciDeposu();
            ISalonDeposu salonDeposu = new BellekSalonDeposu();
            IKursDeposu kursDeposu = new BellekKursDeposu();
            IKayitDeposu kayitDeposu = new BellekKayitDeposu();
            ICalisanDeposu calisanDeposu = new BellekCalisanDeposu();
            IKullaniciDeposu kullaniciDeposu = new BellekKullaniciDeposu();
            IGirisKaydiDeposu girisKaydiDeposu = new BellekGirisKaydiDeposu();

            Salon = new SalonServisi(salonDeposu, kursDeposu);
            Kurs = new KursServisi(kursDeposu, kayitDeposu, salonDeposu);
            Katilimci = new KatilimciServisi(katilimciDeposu);
            Kayit = new KayitServisi(kayitDeposu, kursDeposu, katilimciDeposu);
            Atolye = new AtolyeServisi(kursDeposu, kayitDeposu, salonDeposu, calisanDeposu, katilimciDeposu);
            Hesap = new HesapServisi(kullaniciDeposu, girisKaydiDeposu, calisanDeposu, Katilimci);
            Istatistik = new IstatistikServisi(kursDeposu, kayitDeposu, girisKaydiDeposu, Atolye);
        }
    }
}