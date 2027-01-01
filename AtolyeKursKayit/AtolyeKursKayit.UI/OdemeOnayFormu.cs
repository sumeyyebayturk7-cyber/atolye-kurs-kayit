using AtolyeKursKayit.BLL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.UI
{
    // Kayıt olmadan ya da yer teklifini kabul etmeden önce ödenecek tutarı gösterir.
    public partial class OdemeOnayFormu : Form
    {
        public OdemeOnayFormu(Kurs kurs)
        {
            InitializeComponent();

            string saat = kurs.SureSaat().ToString("0.#");
            lblKurs.Text = $"{kurs.Ad} · {saat} saat";
            lblHesap.Text = $"{saat} saat × {kurs.SaatlikUcret} TL";
            lblToplam.Text = "Toplam: " + KayitServisi.TutarYazisi(kurs.ToplamUcret());
        }

        private void BtnOnayla_Click(object? sender, EventArgs e)
        {
            try
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnVazgec_Click(object? sender, EventArgs e)
        {
            try
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void OrtaDugme_MouseEnter(object? sender, EventArgs e)
        {
            Button dugme = (Button)sender!;
            dugme.BackgroundImage = Properties.Resources.dugme_orta_mavi;
        }

        private void OrtaDugme_MouseLeave(object? sender, EventArgs e)
        {
            Button dugme = (Button)sender!;
            dugme.BackgroundImage = Properties.Resources.dugme_orta_koyu;
        }
    }
}
