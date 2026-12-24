using AtolyeKursKayit.BLL;

namespace AtolyeKursKayit.UI
{
    public partial class CalisanMenuFormu : Form
    {
        private readonly Servisler _servisler;

        public CalisanMenuFormu(Servisler servisler)
        {
            InitializeComponent();
            _servisler = servisler;
        }

        private void BtnSalonlar_Click(object? sender, EventArgs e)
        {
            using var pencere = new SalonFormu(_servisler);
            pencere.ShowDialog(this);
        }

        private void BtnKurslar_Click(object? sender, EventArgs e)
        {
            using var pencere = new KursFormu(_servisler);
            pencere.ShowDialog(this);
        }

        private void BtnGruplar_Click(object? sender, EventArgs e)
        {
            using var pencere = new AtolyeGruplariFormu(_servisler);
            pencere.ShowDialog(this);
        }

        private void BtnYoklama_Click(object? sender, EventArgs e)
        {
            using var pencere = new YoklamaFormu(_servisler);
            pencere.ShowDialog(this);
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