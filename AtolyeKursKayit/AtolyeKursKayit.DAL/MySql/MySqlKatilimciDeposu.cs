using AtolyeKursKayit.Entities;
using MySqlConnector;

namespace AtolyeKursKayit.DAL
{
    public class MySqlKatilimciDeposu : MySqlDepoTemeli, IKatilimciDeposu
    {
        private readonly KisaOnbellek<Katilimci> _onbellek = new KisaOnbellek<Katilimci>(
            k => new Katilimci { Id = k.Id, Ad = k.Ad, Soyad = k.Soyad, DogumTarihi = k.DogumTarihi });

        public MySqlKatilimciDeposu(string baglantiCumlesi) : base(baglantiCumlesi) { }

        public void Ekle(Katilimci katilimci)
        {
            _onbellek.Temizle();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand("INSERT INTO katilimcilar (ad, soyad, dogum_tarihi) VALUES (@ad, @soyad, @dogum);", baglanti);
            komut.Parameters.AddWithValue("@ad", katilimci.Ad);
            komut.Parameters.AddWithValue("@soyad", katilimci.Soyad);
            komut.Parameters.AddWithValue("@dogum", katilimci.DogumTarihi.Date);
            komut.ExecuteNonQuery();
            katilimci.Id = (int)komut.LastInsertedId;
        }

        public List<Katilimci> Listele() => _onbellek.Al(Oku);

        private List<Katilimci> Oku()
        {
            var liste = new List<Katilimci>();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand("SELECT id, ad, soyad, dogum_tarihi FROM katilimcilar ORDER BY id;", baglanti);
            using var r = komut.ExecuteReader();
            while (r.Read())
            {
                liste.Add(new Katilimci
                {
                    Id = Sayi(r, "id"),
                    Ad = Metin(r, "ad"),
                    Soyad = Metin(r, "soyad"),
                    DogumTarihi = Tarih(r, "dogum_tarihi")
                });
            }
            return liste;
        }
    }
}
