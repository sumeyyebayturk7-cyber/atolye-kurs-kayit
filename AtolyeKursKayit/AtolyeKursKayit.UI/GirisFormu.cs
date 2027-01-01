using AtolyeKursKayit.BLL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.UI
{
    public partial class GirisFormu : Form
    {
        private readonly Servisler _servisler;

        // Giriş başarılı olunca dolar; açılış ekranı buna bakarak hangi pencereyi açacağına karar verir.
        public Kullanici? GirisYapan { get; private set; }
        public DateTime? OncekiGiris { get; private set; }

        public GirisFormu(Servisler servisler)
        {
            InitializeComponent();
            _servisler = servisler;
        }

        private void BtnGiris_Click(object? sender, EventArgs e)
        {
            try
            {
                GirisSonucu sonuc = _servisler.Hesap.GirisYap(txtAd.Text, txtSoyad.Text, txtSifre.Text);

                if (!sonuc.Basarili)
                {
                    lblHata.Text = sonuc.Mesaj;
                    txtSifre.Clear();
                    txtSifre.Focus();
                    return;
                }

                GirisYapan = sonuc.Kullanici;
                OncekiGiris = sonuc.OncekiGiris;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void LblKayitOl_Click(object? sender, EventArgs e)
        {
            try
            {
                // Retry = "kayıt ekranına geç" anlamında kullanılıyor.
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
