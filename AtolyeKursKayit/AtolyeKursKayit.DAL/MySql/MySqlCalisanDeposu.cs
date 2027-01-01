using AtolyeKursKayit.Entities;
using MySqlConnector;

namespace AtolyeKursKayit.DAL
{
    public class MySqlCalisanDeposu : MySqlDepoTemeli, ICalisanDeposu
    {
        private readonly KisaOnbellek<Calisan> _onbellek = new KisaOnbellek<Calisan>(
            c => new Calisan { Id = c.Id, Ad = c.Ad, Soyad = c.Soyad, Gorev = c.Gorev, Brans = c.Brans });

        public MySqlCalisanDeposu(string baglantiCumlesi) : base(baglantiCumlesi) { }

        public void Ekle(Calisan calisan)
        {
            _onbellek.Temizle();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand("INSERT INTO calisanlar (ad, soyad, gorev, brans) VALUES (@ad, @soyad, @gorev, @brans);", baglanti);
            komut.Parameters.AddWithValue("@ad", calisan.Ad);
            komut.Parameters.AddWithValue("@soyad", calisan.Soyad);
            komut.Parameters.AddWithValue("@gorev", calisan.Gorev);
            komut.Parameters.AddWithValue("@brans", calisan.Brans);
            komut.ExecuteNonQuery();
            calisan.Id = (int)komut.LastInsertedId;
        }

        public List<Calisan> Listele() => _onbellek.Al(Oku);

        private List<Calisan> Oku()
        {
            var liste = new List<Calisan>();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand("SELECT id, ad, soyad, gorev, brans FROM calisanlar ORDER BY id;", baglanti);
            using var r = komut.ExecuteReader();
            while (r.Read())
            {
                liste.Add(new Calisan
                {
                    Id = Sayi(r, "id"),
                    Ad = Metin(r, "ad"),
                    Soyad = Metin(r, "soyad"),
                    Gorev = Metin(r, "gorev"),
                    Brans = Metin(r, "brans")
                });
            }
            return liste;
        }
    }
}
