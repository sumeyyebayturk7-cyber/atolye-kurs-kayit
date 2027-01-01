using AtolyeKursKayit.BLL;

namespace AtolyeKursKayit.UI
{
    public partial class YoneticiOlusturFormu : Form
    {
        private readonly Servisler _servisler;

        public YoneticiOlusturFormu(Servisler servisler)
        {
            InitializeComponent();
            _servisler = servisler;
        }

        private void BtnOlustur_Click(object? sender, EventArgs e)
        {
            try
            {
                IslemSonucu sonuc = _servisler.Hesap.YoneticiOlustur(txtAd.Text, txtSoyad.Text, txtSifre.Text);

                if (!sonuc.Basarili)
                {
                    lblHata.Text = sonuc.Mesaj;
                    return;
                }

                MessageBox.Show(sonuc.Mesaj + " Şimdi bu hesapla giriş yapabilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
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
