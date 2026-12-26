using AtolyeKursKayit.BLL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.UI
{
    public partial class AcilisFormu : Form
    {
        private readonly Servisler _servisler = new Servisler();

        public AcilisFormu()
        {
            InitializeComponent();
        }

        // Program ilk açıldığında hiç yönetici yoksa önce yönetici hesabı oluşturulur.
        private void AcilisFormu_Shown(object? sender, EventArgs e)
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

        private void BtnGirisYap_Click(object? sender, EventArgs e)
        {
            GirisEkraniniAc();
        }

        private void BtnKayitOl_Click(object? sender, EventArgs e)
        {
            KayitEkraniniAc();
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
                RoleGorePencereAc(pencere.GirisYapan);
        }

        private void KayitEkraniniAc()
        {
            using var pencere = new KayitOlFormu(_servisler);
            DialogResult sonuc = pencere.ShowDialog(this);

            // Kayıt başarılıysa ya da "Giriş yapın"a basıldıysa giriş ekranı açılır.
            if (sonuc == DialogResult.OK || sonuc == DialogResult.Retry)
                GirisEkraniniAc();
        }

        // Geçici düzen: ana sayfa gelene kadar katılımcı Kurs Listesi'ni,
        // eğitmen ve yönetici Çalışan Menüsü'nü görür. Pencere kapanınca çıkış yapılmış olur.
        private void RoleGorePencereAc(Kullanici kullanici)
        {
            if (kullanici.Rol == Rol.Katilimci)
            {
                Katilimci? katilimci = _servisler.Katilimci.Listele().FirstOrDefault(k => k.Id == kullanici.KisiId);
                if (katilimci == null)
                {
                    MessageBox.Show("Katılımcı bilgileri bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var kursListesi = new KursListesiFormu(_servisler, katilimci);
                kursListesi.ShowDialog(this);
            }
            else
            {
                using var menu = new CalisanMenuFormu(_servisler);
                menu.ShowDialog(this);
            }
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
