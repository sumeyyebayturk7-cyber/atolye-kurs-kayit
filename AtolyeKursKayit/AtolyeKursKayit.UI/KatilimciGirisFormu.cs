using AtolyeKursKayit.BLL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.UI
{
    public partial class KatilimciGirisFormu : Form
    {
        private readonly Servisler _servisler;
        private List<Katilimci> _katilimcilar = new List<Katilimci>();

        public KatilimciGirisFormu(Servisler servisler)
        {
            InitializeComponent();
            _servisler = servisler;
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            _katilimcilar = _servisler.Katilimci.Listele();
            lstKatilimcilar.Items.Clear();

            foreach (Katilimci k in _katilimcilar)
            {
                lstKatilimcilar.Items.Add($"{k.Ad} {k.Soyad} ({k.DogumTarihi:dd.MM.yyyy})");
            }
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            Katilimci yeni = new Katilimci
            {
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text,
                DogumTarihi = dtpDogumTarihi.Value.Date
            };

            IslemSonucu sonuc = _servisler.Katilimci.Kaydet(yeni);

            if (sonuc.Basarili)
            {
                MessageBox.Show(sonuc.Mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAd.Clear();
                txtSoyad.Clear();
                ListeyiYenile();
                lstKatilimcilar.SelectedIndex = lstKatilimcilar.Items.Count - 1;
            }
            else
            {
                MessageBox.Show(sonuc.Mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDevam_Click(object? sender, EventArgs e)
        {
            if (lstKatilimcilar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen listeden bir katılımcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Katilimci secilen = _katilimcilar[lstKatilimcilar.SelectedIndex];
            MessageBox.Show($"Hoş geldiniz, {secilen.Ad} {secilen.Soyad}!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}