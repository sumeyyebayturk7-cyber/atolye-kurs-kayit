using System.Globalization;
using AtolyeKursKayit.BLL;

namespace AtolyeKursKayit.UI
{
    public partial class KayitOlFormu : Form
    {
        private readonly Servisler _servisler;

        public KayitOlFormu(Servisler servisler)
        {
            InitializeComponent();
            _servisler = servisler;
        }

        private void BtnKayitOl_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!DateTime.TryParseExact(mtbDogumTarihi.Text, "ddMMyyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dogumTarihi))
                {
                    lblHata.Text = "Doğum tarihi gg.aa.yyyy biçiminde olmalıdır.";
                    return;
                }

                IslemSonucu sonuc = _servisler.Hesap.KatilimciKaydol(txtAd.Text, txtSoyad.Text, dogumTarihi, txtSifre.Text);

                if (!sonuc.Basarili)
                {
                    lblHata.Text = sonuc.Mesaj;
                    return;
                }

                MessageBox.Show(sonuc.Mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void LblGiriseDon_Click(object? sender, EventArgs e)
        {
            try
            {
                // Retry = "giriş ekranına geç" anlamında kullanılıyor.
                DialogResult = DialogResult.Retry;
                Close();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void ChkSifreGoster_CheckedChanged(object? sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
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
