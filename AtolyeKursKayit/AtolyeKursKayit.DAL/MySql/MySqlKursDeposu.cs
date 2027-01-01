using AtolyeKursKayit.Entities;
using MySqlConnector;

namespace AtolyeKursKayit.DAL
{
    public class MySqlKursDeposu : MySqlDepoTemeli, IKursDeposu
    {
        private readonly KisaOnbellek<Kurs> _onbellek = new KisaOnbellek<Kurs>(
            k => new Kurs { Id = k.Id, Ad = k.Ad, Tarih = k.Tarih, Baslangic = k.Baslangic, Bitis = k.Bitis, SalonId = k.SalonId, EgitmenId = k.EgitmenId, Kontenjan = k.Kontenjan, Aktif = k.Aktif, SaatlikUcret = k.SaatlikUcret });

        public MySqlKursDeposu(string baglantiCumlesi) : base(baglantiCumlesi) { }

        public void Ekle(Kurs kurs)
        {
            _onbellek.Temizle();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand(
                @"INSERT INTO kurslar (ad, tarih, baslangic, bitis, salon_id, egitmen_id, kontenjan, aktif, saatlik_ucret)
                  VALUES (@ad, @tarih, @baslangic, @bitis, @salon, @egitmen, @kontenjan, @aktif, @ucret);", baglanti);
            Parametreler(komut, kurs);
            komut.ExecuteNonQuery();
            kurs.Id = (int)komut.LastInsertedId;
        }

        public List<Kurs> Listele() => _onbellek.Al(Oku);

        private List<Kurs> Oku()
        {
            var liste = new List<Kurs>();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand(
                "SELECT id, ad, tarih, baslangic, bitis, salon_id, egitmen_id, kontenjan, aktif, saatlik_ucret FROM kurslar ORDER BY id;", baglanti);
            using var r = komut.ExecuteReader();
            while (r.Read())
            {
                liste.Add(new Kurs
                {
                    Id = Sayi(r, "id"),
                    Ad = Metin(r, "ad"),
                    Tarih = Tarih(r, "tarih"),
                    Baslangic = Saat(r, "baslangic"),
                    Bitis = Saat(r, "bitis"),
                    SalonId = Sayi(r, "salon_id"),
                    EgitmenId = Sayi(r, "egitmen_id"),
                    Kontenjan = Sayi(r, "kontenjan"),
                    Aktif = Mantiksal(r, "aktif"),
                    SaatlikUcret = Sayi(r, "saatlik_ucret")
                });
            }
            return liste;
        }

        public void Guncelle(Kurs kurs)
        {
            _onbellek.Temizle();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand(
                @"UPDATE kurslar SET ad = @ad, tarih = @tarih, baslangic = @baslangic, bitis = @bitis, salon_id = @salon,
                  egitmen_id = @egitmen, kontenjan = @kontenjan, aktif = @aktif, saatlik_ucret = @ucret WHERE id = @id;", baglanti);
            Parametreler(komut, kurs);
            komut.Parameters.AddWithValue("@id", kurs.Id);
            komut.ExecuteNonQuery();
        }

        public void Sil(int id)
        {
            _onbellek.Temizle();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand("DELETE FROM kurslar WHERE id = @id;", baglanti);
            komut.Parameters.AddWithValue("@id", id);
            komut.ExecuteNonQuery();
        }

        private static void Parametreler(MySqlCommand komut, Kurs kurs)
        {
            komut.Parameters.AddWithValue("@ad", kurs.Ad);
            komut.Parameters.AddWithValue("@tarih", kurs.Tarih.Date);
            komut.Parameters.AddWithValue("@baslangic", kurs.Baslangic);
            komut.Parameters.AddWithValue("@bitis", kurs.Bitis);
            komut.Parameters.AddWithValue("@salon", kurs.SalonId);
            komut.Parameters.AddWithValue("@egitmen", kurs.EgitmenId);
            komut.Parameters.AddWithValue("@kontenjan", kurs.Kontenjan);
            komut.Parameters.AddWithValue("@aktif", kurs.Aktif);
            komut.Parameters.AddWithValue("@ucret", kurs.SaatlikUcret);
        }
    }
}
