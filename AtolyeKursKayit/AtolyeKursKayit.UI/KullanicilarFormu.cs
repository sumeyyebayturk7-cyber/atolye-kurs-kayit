using System.Globalization;
using AtolyeKursKayit.BLL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.UI
{
    public partial class KullanicilarFormu : Form
    {
        private readonly Servisler _servisler;
        private List<Calisan> _hesapsizPersonel = new List<Calisan>();

        public KullanicilarFormu(Servisler servisler)
        {
            InitializeComponent();
            _servisler = servisler;

            cmbBrans.Items.AddRange(KursTurleri.Hepsi.ToArray());
            ListeleriYenile();
        }

        private void ListeleriYenile()
        {
            lstKullanicilar.Items.Clear();
            foreach (Kullanici k in _servisler.Hesap.Kullanicilar())
            {
                string sonGiris = k.SonGiris == null ? "hiç giriş yapmadı" : "son giriş " + k.SonGiris.Value.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
                lstKullanicilar.Items.Add($"{k.AdSoyad()} · {HesapServisi.RolYazisi(k.Rol)} · {sonGiris}");
            }

            _hesapsizPersonel = _servisler.Hesap.HesabiOlmayanPersonel();
            foreach (Calisan c in _hesapsizPersonel)
                lstKullanicilar.Items.Add($"{c.Ad} {c.Soyad} · {c.Gorev} · hesap yok");

            cmbHesapsiz.Items.Clear();
            foreach (Calisan c in _hesapsizPersonel)
                cmbHesapsiz.Items.Add(c.Gorev == "Eğitmen" ? $"{c.Ad} {c.Soyad} (Eğitmen, {c.Brans})" : $"{c.Ad} {c.Soyad} ({c.Gorev})");
            if (cmbHesapsiz.Items.Count > 0)
                cmbHesapsiz.SelectedIndex = 0;
        }

        private void SonucuGoster(IslemSonucu sonuc)
        {
            if (sonuc.Basarili)
                MessageBox.Show(sonuc.Mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(sonuc.Mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnHesapAc_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbHesapsiz.SelectedIndex < 0)
                {
                    MessageBox.Show("Hesabı olmayan eğitmen ya da çalışan kalmadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Calisan secilen = _hesapsizPersonel[cmbHesapsiz.SelectedIndex];
                IslemSonucu sonuc = _servisler.Hesap.PersonelHesabiAc(secilen.Id, txtEgitmenSifre.Text);
                SonucuGoster(sonuc);

                if (sonuc.Basarili)
                {
                    txtEgitmenSifre.Clear();
                    ListeleriYenile();
                }
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnEgitmenEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                string brans = cmbBrans.SelectedItem?.ToString() ?? "";
                IslemSonucu sonuc = _servisler.Hesap.EgitmenEkle(txtYeniAd.Text, txtYeniSoyad.Text, brans, txtYeniSifre.Text);
                SonucuGoster(sonuc);

                if (sonuc.Basarili)
                {
                    txtYeniAd.Clear();
                    txtYeniSoyad.Clear();
                    txtYeniSifre.Clear();
                    cmbBrans.SelectedIndex = -1;
                    ListeleriYenile();
                }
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
