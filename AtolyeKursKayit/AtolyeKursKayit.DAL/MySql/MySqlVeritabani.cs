using MySqlConnector;

namespace AtolyeKursKayit.DAL
{
    // Okulun MySQL sunucusuyla ilgili ortak işler: bağlantı cümlesi, tabloların kurulması, kalıcı verilerin eklenmesi.
    // Bağlantı bilgileri (öğrenci numarası, şifre) koda yazılmaz; programın açılışındaki bağlantı ekranından gelir.
    public static class MySqlVeritabani
    {
        public static string BaglantiCumlesi(string sunucu, uint port, string veritabani, string kullanici, string sifre)
        {
            var b = new MySqlConnectionStringBuilder
            {
                Server = sunucu,
                Port = port,
                Database = veritabani,
                UserID = kullanici,
                Password = sifre,
                CharacterSet = "utf8mb4",
                SslMode = MySqlSslMode.Preferred,
                // Bağlantı koptuğunda program 15 saniye beklemesin; 5 saniyede uyarı gösterilsin.
                ConnectionTimeout = 5
            };
            return b.ConnectionString;
        }

        // Bağlanmayı dener; tablolar yoksa oluşturur ve boşsa kalıcı verileri (12 salon, 6 personel) ekler.
        // Sorun olursa, ekranda gösterilecek Türkçe bir mesajla InvalidOperationException fırlatır.
        public static void Hazirla(string baglantiCumlesi)
        {
            try
            {
                Kur(baglantiCumlesi);
            }
            catch (MySqlException ex)
            {
                throw new InvalidOperationException(HataMesaji(ex), ex);
            }
        }

        // Program çalışırken bağlantı koparsa (VPN kapandı, ağ gitti) fırlayan hatayı tanır.
        public static bool BaglantiHatasiMi(Exception ex)
        {
            for (Exception? e = ex; e != null; e = e.InnerException)
            {
                if (e is MySqlException || e is System.Net.Sockets.SocketException || e is TimeoutException || e is IOException)
                    return true;
            }
            return false;
        }

        private static string HataMesaji(MySqlException ex)
        {
            switch (ex.ErrorCode)
            {
                case MySqlErrorCode.AccessDenied:
                    return "Kullanıcı adı (öğrenci numarası) ya da şifre yanlış.";
                case MySqlErrorCode.DatabaseAccessDenied:
                case MySqlErrorCode.UnknownDatabase:
                    return "Bu veritabanı bulunamadı ya da erişim izniniz yok. Adı db_ÖğrenciNumarası şeklinde olmalı.";
                case MySqlErrorCode.UnableToConnectToHost:
                    return "Sunucuya ulaşılamadı. Okul ağına bağlı olduğunuzdan, sunucu ve port bilgisinden emin olun.";
                default:
                    return "Veritabanına bağlanılamadı: " + ex.Message;
            }
        }

        private static void Kur(string baglantiCumlesi)
        {
            using var baglanti = new MySqlConnection(baglantiCumlesi);
            baglanti.Open();

            foreach (string sql in TabloKomutlari)
            {
                using var komut = new MySqlCommand(sql, baglanti);
                komut.ExecuteNonQuery();
            }

            if (SatirSayisi(baglanti, "salonlar") == 0)
            {
                foreach (var (ad, tur) in KaliciSalonlar)
                {
                    using var komut = new MySqlCommand("INSERT INTO salonlar (ad, kurs_turu) VALUES (@ad, @tur);", baglanti);
                    komut.Parameters.AddWithValue("@ad", ad);
                    komut.Parameters.AddWithValue("@tur", tur);
                    komut.ExecuteNonQuery();
                }
            }

            if (SatirSayisi(baglanti, "calisanlar") == 0)
            {
                foreach (var (ad, soyad, gorev, brans) in KaliciPersonel)
                {
                    using var komut = new MySqlCommand("INSERT INTO calisanlar (ad, soyad, gorev, brans) VALUES (@ad, @soyad, @gorev, @brans);", baglanti);
                    komut.Parameters.AddWithValue("@ad", ad);
                    komut.Parameters.AddWithValue("@soyad", soyad);
                    komut.Parameters.AddWithValue("@gorev", gorev);
                    komut.Parameters.AddWithValue("@brans", brans);
                    komut.ExecuteNonQuery();
                }
            }
        }

        private static long SatirSayisi(MySqlConnection baglanti, string tablo)
        {
            using var komut = new MySqlCommand($"SELECT COUNT(*) FROM {tablo};", baglanti);
            return Convert.ToInt64(komut.ExecuteScalar());
        }

        // Her kurs türü için 2 sabit salon (sıra KursTurleri.Hepsi ile aynı).
        private static readonly (string ad, string tur)[] KaliciSalonlar =
        {
            ("Seramik Salonu 1", "Seramik Atölyesi"), ("Seramik Salonu 2", "Seramik Atölyesi"),
            ("Suluboya Salonu 1", "Suluboya Resim"), ("Suluboya Salonu 2", "Suluboya Resim"),
            ("Takı Salonu 1", "Takı Tasarımı"), ("Takı Salonu 2", "Takı Tasarımı"),
            ("Fotoğraf Salonu 1", "Fotoğrafçılık"), ("Fotoğraf Salonu 2", "Fotoğrafçılık"),
            ("Ahşap Salonu 1", "Ahşap İşleri"), ("Ahşap Salonu 2", "Ahşap İşleri"),
            ("Mutfak Salonu 1", "Ekmek ve Hamur İşleri"), ("Mutfak Salonu 2", "Ekmek ve Hamur İşleri")
        };

        // Kalıcı personel: 4 eğitmen ve 2 çalışan (isimler uydurmadır). Hesaplarını yönetici açar.
        private static readonly (string ad, string soyad, string gorev, string brans)[] KaliciPersonel =
        {
            ("Elif", "Demir", "Eğitmen", "Seramik Atölyesi"),
            ("Murat", "Kaya", "Eğitmen", "Suluboya Resim"),
            ("Zeynep", "Arslan", "Çalışan", ""),
            ("Ayşe", "Yılmaz", "Eğitmen", "Takı Tasarımı"),
            ("Can", "Öztürk", "Eğitmen", "Ahşap İşleri"),
            ("Mert", "Aydın", "Çalışan", "")
        };

        // Tablolar (aynı komutlar database/kurulum.sql dosyasında da var).
        private static readonly string[] TabloKomutlari =
        {
            @"CREATE TABLE IF NOT EXISTS salonlar (
                id INT AUTO_INCREMENT PRIMARY KEY,
                ad VARCHAR(100) NOT NULL,
                kurs_turu VARCHAR(100) NOT NULL DEFAULT ''
            ) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",

            @"CREATE TABLE IF NOT EXISTS calisanlar (
                id INT AUTO_INCREMENT PRIMARY KEY,
                ad VARCHAR(100) NOT NULL,
                soyad VARCHAR(100) NOT NULL,
                gorev VARCHAR(50) NOT NULL,
                brans VARCHAR(100) NOT NULL DEFAULT ''
            ) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",

            @"CREATE TABLE IF NOT EXISTS katilimcilar (
                id INT AUTO_INCREMENT PRIMARY KEY,
                ad VARCHAR(100) NOT NULL,
                soyad VARCHAR(100) NOT NULL,
                dogum_tarihi DATE NOT NULL
            ) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",

            @"CREATE TABLE IF NOT EXISTS kurslar (
                id INT AUTO_INCREMENT PRIMARY KEY,
                ad VARCHAR(100) NOT NULL,
                tarih DATE NOT NULL,
                baslangic TIME NOT NULL,
                bitis TIME NOT NULL,
                salon_id INT NOT NULL,
                egitmen_id INT NOT NULL,
                kontenjan INT NOT NULL,
                aktif TINYINT(1) NOT NULL DEFAULT 1,
                saatlik_ucret INT NOT NULL DEFAULT 0,
                FOREIGN KEY (salon_id) REFERENCES salonlar(id),
                FOREIGN KEY (egitmen_id) REFERENCES calisanlar(id)
            ) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",

            @"CREATE TABLE IF NOT EXISTS kayitlar (
                id INT AUTO_INCREMENT PRIMARY KEY,
                katilimci_id INT NOT NULL,
                kurs_id INT NOT NULL,
                durum INT NOT NULL,
                kayit_zamani DATETIME NOT NULL,
                katildi TINYINT(1) NOT NULL DEFAULT 0,
                odendi TINYINT(1) NOT NULL DEFAULT 0,
                odenen_tutar DECIMAL(10,2) NOT NULL DEFAULT 0,
                iade_edildi TINYINT(1) NOT NULL DEFAULT 0,
                odeme_zamani DATETIME NULL,
                FOREIGN KEY (katilimci_id) REFERENCES katilimcilar(id),
                FOREIGN KEY (kurs_id) REFERENCES kurslar(id)
            ) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",

            @"CREATE TABLE IF NOT EXISTS kullanicilar (
                id INT AUTO_INCREMENT PRIMARY KEY,
                ad VARCHAR(100) NOT NULL,
                soyad VARCHAR(100) NOT NULL,
                sifre_ozeti VARCHAR(100) NOT NULL,
                tuz VARCHAR(100) NOT NULL,
                rol INT NOT NULL,
                kisi_id INT NOT NULL,
                kayit_zamani DATETIME NOT NULL,
                son_giris DATETIME NULL
            ) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",

            @"CREATE TABLE IF NOT EXISTS giris_kayitlari (
                id INT AUTO_INCREMENT PRIMARY KEY,
                kullanici_id INT NOT NULL,
                zaman DATETIME NOT NULL,
                FOREIGN KEY (kullanici_id) REFERENCES kullanicilar(id)
            ) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;"
        };
    }

    // Depoların ortak yardımcıları: bağlantı açma ve okunan değeri doğru türe çevirme.
    public abstract class MySqlDepoTemeli
    {
        private readonly string _baglantiCumlesi;

        protected MySqlDepoTemeli(string baglantiCumlesi)
        {
            _baglantiCumlesi = baglantiCumlesi;
        }

        protected MySqlConnection BaglantiAc()
        {
            var baglanti = new MySqlConnection(_baglantiCumlesi);
            baglanti.Open();
            return baglanti;
        }

        protected static int Sayi(MySqlDataReader r, string kolon) => Convert.ToInt32(r[kolon]);
        protected static string Metin(MySqlDataReader r, string kolon) => Convert.ToString(r[kolon]) ?? "";
        protected static bool Mantiksal(MySqlDataReader r, string kolon) => Convert.ToBoolean(r[kolon]);
        protected static decimal Ondalik(MySqlDataReader r, string kolon) => Convert.ToDecimal(r[kolon]);
        protected static DateTime Tarih(MySqlDataReader r, string kolon) => Convert.ToDateTime(r[kolon]);
        protected static DateTime? BosOlabilirTarih(MySqlDataReader r, string kolon) =>
            r[kolon] == DBNull.Value ? null : Convert.ToDateTime(r[kolon]);
        protected static TimeSpan Saat(MySqlDataReader r, string kolon) => (TimeSpan)r[kolon];
    }
}
