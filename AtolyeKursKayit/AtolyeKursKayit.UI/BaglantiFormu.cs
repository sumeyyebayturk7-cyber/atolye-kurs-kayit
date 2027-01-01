using AtolyeKursKayit.BLL;

namespace AtolyeKursKayit.UI
{
    // Program açılınca okulun MySQL sunucusuna bağlanmak için bilgiler buradan girilir.
    // Öğrenci numarası ve şifre koda ya da bir dosyaya yazılmaz; sadece program açıkken bellekte durur.
    public partial class BaglantiFormu : Form
    {
        private bool _veritabaniElleDegisti;

        public Servisler? Servisler { get; private set; }

        public BaglantiFormu()
        {
            InitializeComponent();
            // Rehberdeki okul sunucusu (herkes için aynıdır, kişisel bilgi değildir).
            txtSunucu.Text = "172.21.54.250";
            txtPort.Text = "30306";
        }

        // Veritabanı adı elle değiştirilmediyse "db_" + öğrenci numarası olarak kendiliğinden dolar.
        private void TxtKullanici_TextChanged(object? sender, EventArgs e)
        {
            try
            {
                if (!_veritabaniElleDegisti)
                    txtVeritabani.Text = txtKullanici.Text.Trim().Length == 0 ? "" : "db_" + txtKullanici.Text.Trim();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void TxtVeritabani_KeyPress(object? sender, KeyPressEventArgs e)
        {
            try
            {
                _veritabaniElleDegisti = true;
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnBaglan_Click(object? sender, EventArgs e)
        {
            try
            {
                lblHata.Text = "";
                btnBaglan.Enabled = false;
                btnBaglan.Text = "Bağlanılıyor...";
                Cursor = Cursors.WaitCursor;
                Refresh();

                IslemSonucu sonuc = Servisler.MySqlIleBaglan(txtSunucu.Text, txtPort.Text, txtVeritabani.Text,
                    txtKullanici.Text, txtSifre.Text, out Servisler? servisler);

                Cursor = Cursors.Default;
                btnBaglan.Enabled = true;
                btnBaglan.Text = "Bağlan";

                if (!sonuc.Basarili)
                {
                    lblHata.Text = sonuc.Mesaj;
                    return;
                }

                Servisler = servisler;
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
