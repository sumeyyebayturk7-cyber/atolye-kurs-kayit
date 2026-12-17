using AtolyeKursKayit.BLL;

namespace AtolyeKursKayit.UI
{
    public partial class AcilisFormu : Form
    {
        private readonly Servisler _servisler = new Servisler();

        public AcilisFormu()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnKatilimci_Click(object sender, EventArgs e)
        {

        }

        private void BtnCalisan_Click(object? sender, EventArgs e)
        {
            using var pencere = new CalisanMenuFormu(_servisler);
            pencere.ShowDialog(this);
        }
    }
}