using System.Globalization;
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
            mtbTarih.Text = DateTime.Today.ToString("ddMMyyyy");
            ListeyiYenile();
        }

        private static DateTime? TarihOku(MaskedTextBox kutu)
        {
            if (DateTime.TryParseExact(kutu.Text, "ddMMyyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tarih))
                return tarih;
            return null;
        }

        private void ListeyiYenile()
        {
            lstGruplar.Items.Clear();

            DateTime? tarih = TarihOku(mtbTarih);
            if (tarih == null)
            {
                lblOzet.Text = "Tarihi gg.aa.yyyy biçiminde yazın.";
                return;
            }

            List<GrupOzeti> gruplar = _servisler.Atolye.GunlukGruplar(tarih.Value);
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

        private void MtbTarih_TextChanged(object? sender, EventArgs e)
        {
            try
            {
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }
    }
}