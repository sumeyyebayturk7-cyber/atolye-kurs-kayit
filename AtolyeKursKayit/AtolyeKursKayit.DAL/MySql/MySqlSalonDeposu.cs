using AtolyeKursKayit.Entities;
using MySqlConnector;

namespace AtolyeKursKayit.DAL
{
    public class MySqlSalonDeposu : MySqlDepoTemeli, ISalonDeposu
    {
        private readonly KisaOnbellek<Salon> _onbellek = new KisaOnbellek<Salon>(
            s => new Salon { Id = s.Id, Ad = s.Ad, KursTuru = s.KursTuru });

        public MySqlSalonDeposu(string baglantiCumlesi) : base(baglantiCumlesi) { }

        public void Ekle(Salon salon)
        {
            _onbellek.Temizle();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand("INSERT INTO salonlar (ad, kurs_turu) VALUES (@ad, @tur);", baglanti);
            komut.Parameters.AddWithValue("@ad", salon.Ad);
            komut.Parameters.AddWithValue("@tur", salon.KursTuru);
            komut.ExecuteNonQuery();
            salon.Id = (int)komut.LastInsertedId;
        }

        public List<Salon> Listele() => _onbellek.Al(Oku);

        private List<Salon> Oku()
        {
            var liste = new List<Salon>();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand("SELECT id, ad, kurs_turu FROM salonlar ORDER BY id;", baglanti);
            using var r = komut.ExecuteReader();
            while (r.Read())
                liste.Add(new Salon { Id = Sayi(r, "id"), Ad = Metin(r, "ad"), KursTuru = Metin(r, "kurs_turu") });
            return liste;
        }

        public void Guncelle(Salon salon)
        {
            _onbellek.Temizle();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand("UPDATE salonlar SET ad = @ad, kurs_turu = @tur WHERE id = @id;", baglanti);
            komut.Parameters.AddWithValue("@ad", salon.Ad);
            komut.Parameters.AddWithValue("@tur", salon.KursTuru);
            komut.Parameters.AddWithValue("@id", salon.Id);
            komut.ExecuteNonQuery();
        }

        public void Sil(int salonId)
        {
            _onbellek.Temizle();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand("DELETE FROM salonlar WHERE id = @id;", baglanti);
            komut.Parameters.AddWithValue("@id", salonId);
            komut.ExecuteNonQuery();
        }
    }
}
