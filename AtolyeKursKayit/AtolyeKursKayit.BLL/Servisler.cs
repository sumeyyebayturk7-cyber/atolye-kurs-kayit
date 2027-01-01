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

        // Bellekte çalışan sürüm (veritabanı olmadan denemek için; program kapanınca veriler silinir).
        public Servisler()
            : this(new BellekKatilimciDeposu(), new BellekSalonDeposu(), new BellekKursDeposu(), new BellekKayitDeposu(),
                   new BellekCalisanDeposu(), new BellekKullaniciDeposu(), new BellekGirisKaydiDeposu())
        {
        }

        // Okulun MySQL veritabanıyla çalışan sürüm. Servisler aynı arayüzleri kullandığı için hiçbir kural değişmez.
        private Servisler(string baglantiCumlesi)
            : this(new MySqlKatilimciDeposu(baglantiCumlesi), new MySqlSalonDeposu(baglantiCumlesi), new MySqlKursDeposu(baglantiCumlesi),
                   new MySqlKayitDeposu(baglantiCumlesi), new MySqlCalisanDeposu(baglantiCumlesi), new MySqlKullaniciDeposu(baglantiCumlesi),
                   new MySqlGirisKaydiDeposu(baglantiCumlesi))
        {
        }

        private Servisler(IKatilimciDeposu katilimciDeposu, ISalonDeposu salonDeposu, IKursDeposu kursDeposu, IKayitDeposu kayitDeposu,
            ICalisanDeposu calisanDeposu, IKullaniciDeposu kullaniciDeposu, IGirisKaydiDeposu girisKaydiDeposu)
        {
            Salon = new SalonServisi(salonDeposu, kursDeposu);
            Kurs = new KursServisi(kursDeposu, kayitDeposu, salonDeposu);
            Katilimci = new KatilimciServisi(katilimciDeposu);
            Kayit = new KayitServisi(kayitDeposu, kursDeposu, katilimciDeposu);
            Atolye = new AtolyeServisi(kursDeposu, kayitDeposu, salonDeposu, calisanDeposu, katilimciDeposu);
            Hesap = new HesapServisi(kullaniciDeposu, girisKaydiDeposu, calisanDeposu, Katilimci);
            Istatistik = new IstatistikServisi(kursDeposu, kayitDeposu, girisKaydiDeposu, Atolye);
        }

        // Bağlantı ekranından gelen bilgilerle veritabanına bağlanır, tablolar yoksa kurar.
        // Bilgiler hiçbir yere kaydedilmez; sadece program açıkken bellekte durur.
        public static IslemSonucu MySqlIleBaglan(string sunucu, string port, string veritabani, string kullanici, string sifre,
            out Servisler? servisler)
        {
            servisler = null;

            if (string.IsNullOrWhiteSpace(sunucu) || string.IsNullOrWhiteSpace(veritabani) ||
                string.IsNullOrWhiteSpace(kullanici) || string.IsNullOrEmpty(sifre))
                return IslemSonucu.Hata("Bütün alanları doldurun.");

            if (!uint.TryParse(port.Trim(), out uint portNo) || portNo == 0 || portNo > 65535)
                return IslemSonucu.Hata("Port bir sayı olmalı.");

            string baglantiCumlesi = MySqlVeritabani.BaglantiCumlesi(sunucu.Trim(), portNo, veritabani.Trim(), kullanici.Trim(), sifre);

            try
            {
                MySqlVeritabani.Hazirla(baglantiCumlesi);
            }
            catch (InvalidOperationException ex)
            {
                return IslemSonucu.Hata(ex.Message);
            }

            servisler = new Servisler(baglantiCumlesi);
            return IslemSonucu.Basari("Veritabanına bağlanıldı.");
        }

        // Beklenmeyen bir hata olduğunda ekranda gösterilecek Türkçe mesaj.
        // Arayüz veritabanı katmanını bilmez; hatanın bağlantıdan mı geldiğine burada bakılır.
        public static string HataMesaji(Exception ex)
        {
            if (MySqlVeritabani.BaglantiHatasiMi(ex))
                return "Veritabanına ulaşılamadı. İnternet ve VPN bağlantınızı kontrol edip işlemi tekrar deneyin.\n\nSon işlem kaydedilmemiş olabilir; listeyi yenileyip kontrol edin.";

            return "Beklenmeyen bir hata oluştu: " + ex.Message;
        }
    }
}