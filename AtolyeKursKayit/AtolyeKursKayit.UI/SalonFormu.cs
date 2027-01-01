using AtolyeKursKayit.BLL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.UI
{
    public partial class SalonFormu : Form
    {
        private readonly Servisler _servisler;
        private List<Salon> _salonlar = new List<Salon>();

        public SalonFormu(Servisler servisler)
        {
            InitializeComponent();
            _servisler = servisler;
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            _salonlar = _servisler.Salon.Listele();
            lstSalonlar.Items.Clear();

            foreach (Salon s in _salonlar)
            {
                lstSalonlar.Items.Add(s.Ad);
            }

            txtSalonAdi.Clear();
        }

        private Salon? SeciliSalon()
        {
            if (lstSalonlar.SelectedIndex < 0)
                return null;

            return _salonlar[lstSalonlar.SelectedIndex];
        }

        private void SonucuGoster(IslemSonucu sonuc)
        {
            if (sonuc.Basarili)
                MessageBox.Show(sonuc.Mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(sonuc.Mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void LstSalonlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            try
            {
                Salon? secili = SeciliSalon();
                if (secili != null)
                    txtSalonAdi.Text = secili.Ad;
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
                Salon yeni = new Salon { Ad = txtSalonAdi.Text };
                IslemSonucu sonuc = _servisler.Salon.Ekle(yeni);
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
                Salon? secili = SeciliSalon();
                if (secili == null)
                {
                    MessageBox.Show("Lütfen listeden bir salon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Salon guncel = new Salon { Id = secili.Id, Ad = txtSalonAdi.Text };
                IslemSonucu sonuc = _servisler.Salon.Guncelle(guncel);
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
                Salon? secili = SeciliSalon();
                if (secili == null)
                {
                    MessageBox.Show("Lütfen listeden bir salon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult cevap = MessageBox.Show($"\"{secili.Ad}\" salonu silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap != DialogResult.Yes)
                    return;

                IslemSonucu sonuc = _servisler.Salon.Sil(secili.Id);
                SonucuGoster(sonuc);

                if (sonuc.Basarili)
                    ListeyiYenile();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void GenisDugme_MouseEnter(object? sender, EventArgs e)
        {
            Button dugme = (Button)sender!;
            dugme.BackgroundImage = Properties.Resources.dugme_genis_mavi;
        }

        private void GenisDugme_MouseLeave(object? sender, EventArgs e)
        {
            Button dugme = (Button)sender!;
            dugme.BackgroundImage = Properties.Resources.dugme_genis_koyu;
        }
    }
}