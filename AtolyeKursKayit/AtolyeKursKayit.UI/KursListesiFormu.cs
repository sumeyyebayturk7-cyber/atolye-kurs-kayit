using System.Linq;
using AtolyeKursKayit.BLL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.UI
{
    public partial class KursListesiFormu : Form
    {
        private readonly Servisler _servisler;
        private readonly Katilimci _katilimci;
        private List<Kurs> _gosterilenKurslar = new List<Kurs>();

        public KursListesiFormu(Servisler servisler, Katilimci katilimci)
        {
            InitializeComponent();
            _servisler = servisler;
            _katilimci = katilimci;

            lblBaslik.Text = $"Merhaba, {_katilimci.Ad}!";
            cmbTur.SelectedIndex = 0;
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            List<Kurs> kurslar = _servisler.Kurs.Listele();
            List<Salon> salonlar = _servisler.Salon.Listele();
            List<Calisan> egitmenler = _servisler.Atolye.Egitmenler();

            if (cmbTur.SelectedIndex > 0)
            {
                string secilenTur = cmbTur.SelectedItem?.ToString() ?? "";
                kurslar = kurslar.Where(k => k.Ad == secilenTur).ToList();
            }

            _gosterilenKurslar = kurslar
                .OrderByDescending(k => k.Aktif)
                .ThenBy(k => k.Tarih)
                .ThenBy(k => k.Baslangic)
                .ToList();

            lstKurslar.Items.Clear();

            foreach (Kurs k in _gosterilenKurslar)
            {
                string salonAdi = salonlar.FirstOrDefault(s => s.Id == k.SalonId)?.Ad ?? "-";

                Calisan? egitmen = egitmenler.FirstOrDefault(c => c.Id == k.EgitmenId);
                string egitmenAdi = egitmen == null ? "-" : $"{egitmen.Ad} {egitmen.Soyad}";

                string durum = DurumYazisi(k);

                string ucret = $"saatlik {k.SaatlikUcret} TL · toplam {KayitServisi.TutarYazisi(k.ToplamUcret())}";
                lstKurslar.Items.Add($"{k.Ad} · {k.Tarih:dd.MM.yyyy} · {k.Baslangic:hh\\:mm}-{k.Bitis:hh\\:mm} · {salonAdi} · {egitmenAdi} · {ucret} · {durum}");
            }
        }

        private string DurumYazisi(Kurs kurs)
        {
            if (!kurs.Aktif)
                return "KAYIT KAPALI";

            GrupOzeti? ozet = _servisler.Atolye.GunlukGruplar(kurs.Tarih).FirstOrDefault(g => g.KursId == kurs.Id);
            int bosYer = ozet?.BosYer ?? kurs.Kontenjan;

            if (bosYer > 0)
                return $"{bosYer} boş yer";

            return "DOLU (bekleme listesine alınırsınız)";
        }

        private void CmbTur_SelectedIndexChanged(object? sender, EventArgs e)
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

        private void BtnKayitOl_Click(object? sender, EventArgs e)
        {
            try
            {
                if (lstKurslar.SelectedIndex < 0)
                {
                    MessageBox.Show("Lütfen listeden bir kurs seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Kurs secili = _gosterilenKurslar[lstKurslar.SelectedIndex];

                // Yer varsa önce ödeme onayı istenir; kontenjan doluysa bekleme listesine alınacağı söylenir (ödeme alınmaz).
                if (secili.Aktif && _servisler.Kayit.BosYerVarMi(secili.Id))
                {
                    using var onay = new OdemeOnayFormu(secili);
                    if (onay.ShowDialog(this) != DialogResult.OK)
                        return;
                }
                else if (secili.Aktif)
                {
                    DialogResult cevap = MessageBox.Show("Bu kursun kontenjanı dolu. Bekleme listesine alınacaksınız; yer açılınca ödeme yapacaksınız. Devam edilsin mi?",
                        "Bekleme listesi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (cevap != DialogResult.Yes)
                        return;
                }

                IslemSonucu sonuc = _servisler.Kayit.KayitOl(_katilimci.Id, secili.Id);

                if (sonuc.Basarili)
                    MessageBox.Show(sonuc.Mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(sonuc.Mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                ListeyiYenile();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnKayitlarim_Click(object? sender, EventArgs e)
        {
            try
            {
                using var pencere = new KayitlarimFormu(_servisler, _katilimci);
                pencere.ShowDialog(this);
                ListeyiYenile();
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