using AtolyeKursKayit.Entities;
using MySqlConnector;

namespace AtolyeKursKayit.DAL
{
    public class MySqlKayitDeposu : MySqlDepoTemeli, IKayitDeposu
    {
        private readonly KisaOnbellek<Kayit> _onbellek = new KisaOnbellek<Kayit>(
            k => Kayit.Yukle(k.Id, k.KatilimciId, k.KursId, k.Durum, k.KayitZamani, k.Katildi, k.Odendi, k.OdenenTutar, k.IadeEdildi, k.OdemeZamani));

        public MySqlKayitDeposu(string baglantiCumlesi) : base(baglantiCumlesi) { }

        public void Ekle(Kayit kayit)
        {
            _onbellek.Temizle();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand(
                @"INSERT INTO kayitlar (katilimci_id, kurs_id, durum, kayit_zamani, katildi, odendi, odenen_tutar, iade_edildi, odeme_zamani)
                  VALUES (@katilimci, @kurs, @durum, @zaman, @katildi, @odendi, @tutar, @iade, @odemeZamani);", baglanti);
            Parametreler(komut, kayit);
            komut.ExecuteNonQuery();
            kayit.Id = (int)komut.LastInsertedId;
        }

        public List<Kayit> Listele() => _onbellek.Al(Oku);

        private List<Kayit> Oku()
        {
            var liste = new List<Kayit>();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand(
                @"SELECT id, katilimci_id, kurs_id, durum, kayit_zamani, katildi, odendi, odenen_tutar, iade_edildi, odeme_zamani
                  FROM kayitlar ORDER BY id;", baglanti);
            using var r = komut.ExecuteReader();
            while (r.Read())
            {
                liste.Add(Kayit.Yukle(
                    Sayi(r, "id"),
                    Sayi(r, "katilimci_id"),
                    Sayi(r, "kurs_id"),
                    (KayitDurumu)Sayi(r, "durum"),
                    Tarih(r, "kayit_zamani"),
                    Mantiksal(r, "katildi"),
                    Mantiksal(r, "odendi"),
                    Ondalik(r, "odenen_tutar"),
                    Mantiksal(r, "iade_edildi"),
                    BosOlabilirTarih(r, "odeme_zamani")));
            }
            return liste;
        }

        public void Guncelle(Kayit kayit)
        {
            _onbellek.Temizle();
            using var baglanti = BaglantiAc();
            using var komut = new MySqlCommand(
                @"UPDATE kayitlar SET katilimci_id = @katilimci, kurs_id = @kurs, durum = @durum, kayit_zamani = @zaman,
                  katildi = @katildi, odendi = @odendi, odenen_tutar = @tutar, iade_edildi = @iade, odeme_zamani = @odemeZamani
                  WHERE id = @id;", baglanti);
            Parametreler(komut, kayit);
            komut.Parameters.AddWithValue("@id", kayit.Id);
            komut.ExecuteNonQuery();
        }

        private static void Parametreler(MySqlCommand komut, Kayit kayit)
        {
            komut.Parameters.AddWithValue("@katilimci", kayit.KatilimciId);
            komut.Parameters.AddWithValue("@kurs", kayit.KursId);
            komut.Parameters.AddWithValue("@durum", (int)kayit.Durum);
            komut.Parameters.AddWithValue("@zaman", kayit.KayitZamani);
            komut.Parameters.AddWithValue("@katildi", kayit.Katildi);
            komut.Parameters.AddWithValue("@odendi", kayit.Odendi);
            komut.Parameters.AddWithValue("@tutar", kayit.OdenenTutar);
            komut.Parameters.AddWithValue("@iade", kayit.IadeEdildi);
            komut.Parameters.AddWithValue("@odemeZamani", kayit.OdemeZamani.HasValue ? kayit.OdemeZamani.Value : DBNull.Value);
        }
    }
}
