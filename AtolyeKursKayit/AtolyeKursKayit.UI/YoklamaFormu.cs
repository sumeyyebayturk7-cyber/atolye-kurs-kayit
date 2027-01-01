using System.Linq;
using AtolyeKursKayit.BLL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.UI
{
    public partial class YoklamaFormu : Form
    {
        private readonly Servisler _servisler;
        private List<Kurs> _kurslar = new List<Kurs>();
        private List<YoklamaSatiri> _satirlar = new List<YoklamaSatiri>();

        public YoklamaFormu(Servisler servisler)
        {
            InitializeComponent();
            _servisler = servisler;
            KurslariDoldur();
            ListeyiYenile();
        }

        private void KurslariDoldur()
        {
            _kurslar = _servisler.Kurs.Listele()
                .Where(k => k.Aktif)
                .OrderBy(k => k.Tarih)
                .ThenBy(k => k.Baslangic)
                .ToList();

            cmbKurs.Items.Clear();
            foreach (Kurs k in _kurslar)
            {
                cmbKurs.Items.Add($"{k.Ad} · {k.Tarih:dd.MM.yyyy} · {k.Baslangic:hh\\:mm}-{k.Bitis:hh\\:mm}");
            }

            if (cmbKurs.Items.Count > 0)
                cmbKurs.SelectedIndex = 0;
        }

        private void ListeyiYenile()
        {
            lstKatilimcilar.Items.Clear();

            if (cmbKurs.SelectedIndex < 0)
                return;

            Kurs secilenKurs = _kurslar[cmbKurs.SelectedIndex];
            _satirlar = _servisler.Atolye.YoklamaListesi(secilenKurs.Id);

            foreach (YoklamaSatiri s in _satirlar)
            {
                string durum = s.Katildi ? "Geldi" : "Gelmedi";
                lstKatilimcilar.Items.Add($"{s.AdSoyad} — {durum}");
            }
        }

        private void YoklamaYap(bool katildi)
        {
            if (lstKatilimcilar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen listeden bir katılımcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int secilenSira = lstKatilimcilar.SelectedIndex;
            YoklamaSatiri satir = _satirlar[secilenSira];

            IslemSonucu sonuc = _servisler.Atolye.YoklamaKaydet(satir.KayitId, katildi);
            if (!sonuc.Basarili)
                MessageBox.Show(sonuc.Mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            ListeyiYenile();

            if (secilenSira < lstKatilimcilar.Items.Count)
                lstKatilimcilar.SelectedIndex = secilenSira;
        }

        private void CmbKurs_SelectedIndexChanged(object? sender, EventArgs e)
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

        private void BtnGeldi_Click(object? sender, EventArgs e)
        {
            try
            {
                YoklamaYap(true);
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnGelmedi_Click(object? sender, EventArgs e)
        {
            try
            {
                YoklamaYap(false);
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