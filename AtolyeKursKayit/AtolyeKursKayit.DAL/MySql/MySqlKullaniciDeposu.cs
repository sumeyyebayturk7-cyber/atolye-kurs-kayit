using AtolyeKursKayit.Entities;
using MySqlConnector;

namespace AtolyeKursKayit.DAL
{
    // Hesaplar silinmez: depoda Sil metodu bilerek yoktur.
    public class MySqlKullaniciDeposu : MySqlDepoTemeli, IKullaniciDeposu
    {
        private readonly KisaOnbellek<Kullanici> _onbellek = new KisaOnbellek<Kullanici>(
            u => new Kullanici { Id = u.Id, Ad = u.Ad, Soyad = u.Soyad, SifreOzeti = u.SifreOzeti, Tuz = u.Tuz, Rol = u.Rol, KisiId = u.KisiId, KayitZamani = u.KayitZamani, SonGiris = u.SonGiris });

        public MySqlKullaniciDeposu(string baglantiCumlesi) : base(baglantiCumlesi) { }

        public void Ekle(Kullanici kullanici)
        {
            _onbellek.Temizle();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand(
                @"INSERT INTO kullanicilar (ad, soyad, sifre_ozeti, tuz, rol, kisi_id, kayit_zamani, son_giris)
                  VALUES (@ad, @soyad, @ozet, @tuz, @rol, @kisi, @kayit, @sonGiris);", baglanti);
            Parametreler(komut, kullanici);
            komut.ExecuteNonQuery();
            kullanici.Id = (int)komut.LastInsertedId;
        }

        public List<Kullanici> Listele() => _onbellek.Al(Oku);

        private List<Kullanici> Oku()
        {
            var liste = new List<Kullanici>();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand(
                "SELECT id, ad, soyad, sifre_ozeti, tuz, rol, kisi_id, kayit_zamani, son_giris FROM kullanicilar ORDER BY id;", baglanti);
            using var r = komut.ExecuteReader();
            while (r.Read())
            {
                liste.Add(new Kullanici
                {
                    Id = Sayi(r, "id"),
                    Ad = Metin(r, "ad"),
                    Soyad = Metin(r, "soyad"),
                    SifreOzeti = Metin(r, "sifre_ozeti"),
                    Tuz = Metin(r, "tuz"),
                    Rol = (Rol)Sayi(r, "rol"),
                    KisiId = Sayi(r, "kisi_id"),
                    KayitZamani = Tarih(r, "kayit_zamani"),
                    SonGiris = BosOlabilirTarih(r, "son_giris")
                });
            }
            return liste;
        }

        public void Guncelle(Kullanici kullanici)
        {
            _onbellek.Temizle();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand(
                @"UPDATE kullanicilar SET ad = @ad, soyad = @soyad, sifre_ozeti = @ozet, tuz = @tuz, rol = @rol,
                  kisi_id = @kisi, kayit_zamani = @kayit, son_giris = @sonGiris WHERE id = @id;", baglanti);
            Parametreler(komut, kullanici);
            komut.Parameters.AddWithValue("@id", kullanici.Id);
            komut.ExecuteNonQuery();
        }

        private static void Parametreler(MySqlCommand komut, Kullanici k)
        {
            komut.Parameters.AddWithValue("@ad", k.Ad);
            komut.Parameters.AddWithValue("@soyad", k.Soyad);
            komut.Parameters.AddWithValue("@ozet", k.SifreOzeti);
            komut.Parameters.AddWithValue("@tuz", k.Tuz);
            komut.Parameters.AddWithValue("@rol", (int)k.Rol);
            komut.Parameters.AddWithValue("@kisi", k.KisiId);
            komut.Parameters.AddWithValue("@kayit", k.KayitZamani);
            komut.Parameters.AddWithValue("@sonGiris", k.SonGiris.HasValue ? k.SonGiris.Value : DBNull.Value);
        }
    }
}
