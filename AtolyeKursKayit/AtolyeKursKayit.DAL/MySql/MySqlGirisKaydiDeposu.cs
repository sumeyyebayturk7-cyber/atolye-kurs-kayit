using AtolyeKursKayit.Entities;
using MySqlConnector;

namespace AtolyeKursKayit.DAL
{
    public class MySqlGirisKaydiDeposu : MySqlDepoTemeli, IGirisKaydiDeposu
    {
        private readonly KisaOnbellek<GirisKaydi> _onbellek = new KisaOnbellek<GirisKaydi>(
            g => new GirisKaydi { Id = g.Id, KullaniciId = g.KullaniciId, Zaman = g.Zaman });

        public MySqlGirisKaydiDeposu(string baglantiCumlesi) : base(baglantiCumlesi) { }

        public void Ekle(GirisKaydi kayit)
        {
            _onbellek.Temizle();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand("INSERT INTO giris_kayitlari (kullanici_id, zaman) VALUES (@kullanici, @zaman);", baglanti);
            komut.Parameters.AddWithValue("@kullanici", kayit.KullaniciId);
            komut.Parameters.AddWithValue("@zaman", kayit.Zaman);
            komut.ExecuteNonQuery();
            kayit.Id = (int)komut.LastInsertedId;
        }

        public List<GirisKaydi> Listele() => _onbellek.Al(Oku);

        private List<GirisKaydi> Oku()
        {
            var liste = new List<GirisKaydi>();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand("SELECT id, kullanici_id, zaman FROM giris_kayitlari ORDER BY id;", baglanti);
            using var r = komut.ExecuteReader();
            while (r.Read())
                liste.Add(new GirisKaydi { Id = Sayi(r, "id"), KullaniciId = Sayi(r, "kullanici_id"), Zaman = Tarih(r, "zaman") });
            return liste;
        }
    }
}
