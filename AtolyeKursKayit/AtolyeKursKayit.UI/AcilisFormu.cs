using AtolyeKursKayit.BLL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.UI
{
    public partial class AcilisFormu : Form
    {
        private readonly Servisler _servisler;

        // Servisler, bağlantı ekranında veritabanına bağlanınca oluşturulup buraya verilir.
        public AcilisFormu(Servisler servisler)
        {
            InitializeComponent();
            _servisler = servisler;
        }

        // Program ilk açıldığında hiç yönetici yoksa önce yönetici hesabı oluşturulur.
        private void AcilisFormu_Shown(object? sender, EventArgs e)
        {
            try
            {
                if (_servisler.Hesap.YoneticiVarMi())
                    return;

                using var pencere = new YoneticiOlusturFormu(_servisler);
                if (pencere.ShowDialog(this) != DialogResult.OK)
                {
                    MessageBox.Show("Yönetici hesabı oluşturulmadan program kullanılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                }
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnGirisYap_Click(object? sender, EventArgs e)
        {
            try
            {
                GirisEkraniniAc();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnKayitOl_Click(object? sender, EventArgs e)
        {
            try
            {
                KayitEkraniniAc();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void GirisEkraniniAc()
        {
            using var pencere = new GirisFormu(_servisler);
            DialogResult sonuc = pencere.ShowDialog(this);

            if (sonuc == DialogResult.Retry)
            {
                KayitEkraniniAc();
                return;
            }

            if (sonuc == DialogResult.OK && pencere.GirisYapan != null)
                AnaSayfayiAc(pencere.GirisYapan, pencere.OncekiGiris);
        }

        private void KayitEkraniniAc()
        {
            using var pencere = new KayitOlFormu(_servisler);
            DialogResult sonuc = pencere.ShowDialog(this);

            // Kayıt başarılıysa ya da "Giriş yapın"a basıldıysa giriş ekranı açılır.
            if (sonuc == DialogResult.OK || sonuc == DialogResult.Retry)
                GirisEkraniniAc();
        }

        // Giriş yapan herkes ana sayfaya gelir; ana sayfa menüsü role göre değişir.
        // Ana sayfa kapanınca (Çıkış yap) açılış ekranına dönülür.
        private void AnaSayfayiAc(Kullanici kullanici, DateTime? oncekiGiris)
        {
            Hide();
            using (var anaSayfa = new AnaSayfaFormu(_servisler, kullanici, oncekiGiris))
                anaSayfa.ShowDialog();
            Show();
        }

        private void Dugme_MouseEnter(object? sender, EventArgs e)
        {
            Button dugme = (Button)sender!;
            dugme.BackgroundImage = Properties.Resources.menu_dugme_mavi;
        }

        private void Dugme_MouseLeave(object? sender, EventArgs e)
        {
            Button dugme = (Button)sender!;
            dugme.BackgroundImage = Properties.Resources.menu_dugme_koyu;
        }
    }
}
