using AtolyeKursKayit.BLL;

namespace AtolyeKursKayit.UI
{
    public partial class AtolyeGruplariFormu : Form
    {
        private readonly Servisler _servisler;

        public AtolyeGruplariFormu(Servisler servisler)
        {
            InitializeComponent();
            _servisler = servisler;
            dtpTarih.Value = DateTime.Today;
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            List<GrupOzeti> gruplar = _servisler.Atolye.GunlukGruplar(dtpTarih.Value.Date);
            lstGruplar.Items.Clear();

            int toplamKayitli = 0;

            foreach (GrupOzeti g in gruplar)
            {
                lstGruplar.Items.Add(
                    $"{g.KursAdi} · {g.Saat} · {g.SalonAdi} · {g.EgitmenAdi} · " +
                    $"Kontenjan: {g.Kontenjan} · Kayıtlı: {g.KayitliSayisi} · Boş yer: {g.BosYer} · " +
                    $"Bekleme: {g.BekleyenSayisi} · Onay bekleyen: {g.OnayBekleyenSayisi}");

                toplamKayitli += g.KayitliSayisi;
            }

            if (gruplar.Count == 0)
                lblOzet.Text = "Bu gün için aktif kurs yok.";
            else
                lblOzet.Text = $"Bu gün {gruplar.Count} kurs var, toplam {toplamKayitli} kişi kayıtlı.";
        }

        private void DtpTarih_ValueChanged(object? sender, EventArgs e)
        {
            ListeyiYenile();
        }
    }
}