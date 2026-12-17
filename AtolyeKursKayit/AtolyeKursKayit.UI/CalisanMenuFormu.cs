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
    }
}