using System.Globalization;
using AtolyeKursKayit.BLL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.UI
{
    public partial class KursFormu : Form
    {
        private readonly Servisler _servisler;
        private List<Kurs> _kurslar = new List<Kurs>();
        private List<Salon> _salonlar = new List<Salon>();
        private List<Calisan> _egitmenler = new List<Calisan>();

        public KursFormu(Servisler servisler)
        {
            InitializeComponent();
            _servisler = servisler;
            mtbTarih.Text = DateTime.Today.ToString("ddMMyyyy");
            AcilirListeleriDoldur();
            ListeyiYenile();
        }

        private static DateTime? TarihOku(MaskedTextBox kutu)
        {
            if (DateTime.TryParseExact(kutu.Text, "ddMMyyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tarih))
                return tarih;
            return null;
        }

        private void AcilirListeleriDoldur()
        {
            SalonlariDoldur();

            _egitmenler = _servisler.Atolye.Egitmenler();
            cmbEgitmen.Items.Clear();
            foreach (Calisan c in _egitmenler)
            {
                cmbEgitmen.Items.Add($"{c.Ad} {c.Soyad}");
            }
        }

        // Salon listesinde sadece seçilen kurs türünün 2 salonu görünür.
        private void SalonlariDoldur()
        {
            string tur = cmbKursAdi.SelectedItem?.ToString() ?? "";
            _salonlar = tur == "" ? new List<Salon>() : _servisler.Salon.TureGoreListele(tur);

            cmbSalon.Items.Clear();
            foreach (Salon s in _salonlar)
            {
                cmbSalon.Items.Add(s.Ad);
            }
        }

        private void CmbKursAdi_SelectedIndexChanged(object? sender, EventArgs e)
        {
            try
            {
                SalonlariDoldur();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void ListeyiYenile()
        {
            _kurslar = _servisler.Kurs.Listele();
            lstKurslar.Items.Clear();

            foreach (Kurs k in _kurslar)
            {
                string satir = $"{k.Ad} · {k.Tarih:dd.MM.yyyy} · {k.Baslangic:hh\\:mm}-{k.Bitis:hh\\:mm} · saatlik {k.SaatlikUcret} TL";
                if (!k.Aktif)
                    satir += " (pasif)";
                lstKurslar.Items.Add(satir);
            }
        }

        private Kurs? SeciliKurs()
        {
            if (lstKurslar.SelectedIndex < 0)
                return null;

            return _kurslar[lstKurslar.SelectedIndex];
        }

        private Kurs? FormdanKursOlustur()
        {
            if (!int.TryParse(txtKontenjan.Text, out int kontenjan))
            {
                MessageBox.Show("Kontenjan bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            if (!int.TryParse(txtUcret.Text, out int ucret))
            {
                MessageBox.Show("Saatlik ücret bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            DateTime? tarih = TarihOku(mtbTarih);
            if (tarih == null)
            {
                MessageBox.Show("Tarih gg.aa.yyyy biçiminde olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            if (cmbBaslangic.SelectedIndex < 0 || cmbBitis.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen başlangıç ve bitiş saatini seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            Kurs kurs = new Kurs();
            kurs.Ad = cmbKursAdi.SelectedItem?.ToString() ?? "";
            kurs.Tarih = tarih.Value;
            kurs.Baslangic = TimeSpan.ParseExact(cmbBaslangic.SelectedItem!.ToString()!, "hh\\:mm", CultureInfo.InvariantCulture);
            kurs.Bitis = TimeSpan.ParseExact(cmbBitis.SelectedItem!.ToString()!, "hh\\:mm", CultureInfo.InvariantCulture);
            kurs.SalonId = cmbSalon.SelectedIndex >= 0 ? _salonlar[cmbSalon.SelectedIndex].Id : 0;
            kurs.EgitmenId = cmbEgitmen.SelectedIndex >= 0 ? _egitmenler[cmbEgitmen.SelectedIndex].Id : 0;
            kurs.Kontenjan = kontenjan;
            kurs.SaatlikUcret = ucret;
            return kurs;
        }

        private void SonucuGoster(IslemSonucu sonuc)
        {
            if (sonuc.Basarili)
                MessageBox.Show(sonuc.Mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(sonuc.Mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private bool KursSecildiMi(Kurs? kurs)
        {
            if (kurs == null)
            {
                MessageBox.Show("Lütfen listeden bir kurs seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void LstKurslar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            try
            {
                Kurs? k = SeciliKurs();
                if (k == null)
                    return;

                cmbKursAdi.SelectedItem = k.Ad;   // salon listesi de bu türe göre yenilenir
                mtbTarih.Text = k.Tarih.ToString("ddMMyyyy");
                cmbBaslangic.SelectedItem = k.Baslangic.ToString("hh\\:mm");
                cmbBitis.SelectedItem = k.Bitis.ToString("hh\\:mm");
                cmbSalon.SelectedIndex = _salonlar.FindIndex(s => s.Id == k.SalonId);
                cmbEgitmen.SelectedIndex = _egitmenler.FindIndex(c => c.Id == k.EgitmenId);
                txtKontenjan.Text = k.Kontenjan.ToString();
                txtUcret.Text = k.SaatlikUcret.ToString();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                Kurs? yeni = FormdanKursOlustur();
                if (yeni == null)
                    return;

                IslemSonucu sonuc = _servisler.Kurs.Ekle(yeni);
                SonucuGoster(sonuc);

                if (sonuc.Basarili)
                    ListeyiYenile();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            try
            {
                Kurs? secili = SeciliKurs();
                if (!KursSecildiMi(secili))
                    return;

                Kurs? guncel = FormdanKursOlustur();
                if (guncel == null)
                    return;

                guncel.Id = secili!.Id;
                guncel.Aktif = secili.Aktif;

                IslemSonucu sonuc = _servisler.Kurs.Guncelle(guncel);
                SonucuGoster(sonuc);

                if (sonuc.Basarili)
                    ListeyiYenile();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnPasifeAl_Click(object? sender, EventArgs e)
        {
            try
            {
                Kurs? secili = SeciliKurs();
                if (!KursSecildiMi(secili))
                    return;

                DialogResult cevap = MessageBox.Show($"\"{secili!.Ad}\" kursu pasife alınsın mı?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap != DialogResult.Yes)
                    return;

                IslemSonucu sonuc = _servisler.Kurs.PasifeAl(secili.Id);
                SonucuGoster(sonuc);

                if (sonuc.Basarili)
                    ListeyiYenile();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            try
            {
                Kurs? secili = SeciliKurs();
                if (!KursSecildiMi(secili))
                    return;

                DialogResult cevap = MessageBox.Show($"\"{secili!.Ad}\" kursu silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap != DialogResult.Yes)
                    return;

                IslemSonucu sonuc = _servisler.Kurs.Sil(secili.Id);
                SonucuGoster(sonuc);

                if (sonuc.Basarili)
                    ListeyiYenile();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void OrtaDugme_MouseEnter(object? sender, EventArgs e)
        {
            Button dugme = (Button)sender!;
            dugme.BackgroundImage = Properties.Resources.dugme_orta_mavi;
        }

        private void OrtaDugme_MouseLeave(object? sender, EventArgs e)
        {
            Button dugme = (Button)sender!;
            dugme.BackgroundImage = Properties.Resources.dugme_orta_koyu;
        }
    }
}