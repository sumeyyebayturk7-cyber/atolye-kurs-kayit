using System.Linq;
using AtolyeKursKayit.BLL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.UI
{
    public partial class KayitlarimFormu : Form
    {
        private readonly Servisler _servisler;
        private readonly Katilimci _katilimci;
        private List<Kayit> _gosterilenKayitlar = new List<Kayit>();

        public KayitlarimFormu(Servisler servisler, Katilimci katilimci)
        {
            InitializeComponent();
            _servisler = servisler;
            _katilimci = katilimci;

            lblAlt.Text = $"{_katilimci.Ad} {_katilimci.Soyad}: tüm kayıtlarınız.";
            ListeyiYenile();
        }

        private static int SiraNo(KayitDurumu durum)
        {
            if (durum == KayitDurumu.OnayBekliyor) return 0;
            if (durum == KayitDurumu.Kayitli) return 1;
            if (durum == KayitDurumu.Beklemede) return 2;
            return 3;
        }

        private static string DurumYazisi(KayitDurumu durum)
        {
            if (durum == KayitDurumu.OnayBekliyor) return "★ YER AÇILDI, cevabınız bekleniyor";
            if (durum == KayitDurumu.Kayitli) return "Kayıtlı";
            if (durum == KayitDurumu.Beklemede) return "Bekleme listesinde";
            return "İptal edildi";
        }

        private void ListeyiYenile()
        {
            List<Kayit> kayitlar = _servisler.Kayit.KatilimcininKayitlari(_katilimci.Id);
            List<Kurs> kurslar = _servisler.Kurs.Listele();

            _gosterilenKayitlar = kayitlar
                .OrderBy(k => SiraNo(k.Durum))
                .ThenBy(k => k.KayitZamani)
                .ToList();

            lstKayitlar.Items.Clear();

            foreach (Kayit k in _gosterilenKayitlar)
            {
                Kurs? kurs = kurslar.FirstOrDefault(c => c.Id == k.KursId);
                string kursYazisi = kurs == null
                    ? "(kurs bulunamadı)"
                    : $"{kurs.Ad} · {kurs.Tarih:dd.MM.yyyy} · {kurs.Baslangic:hh\\:mm}-{kurs.Bitis:hh\\:mm}";

                string odeme = k.IadeEdildi ? $" · {KayitServisi.TutarYazisi(k.OdenenTutar)} iade edildi"
                    : k.Odendi ? $" · {KayitServisi.TutarYazisi(k.OdenenTutar)} ödendi" : "";
                lstKayitlar.Items.Add($"{DurumYazisi(k.Durum)} · {kursYazisi}{odeme}");
            }
        }

        private Kayit? SeciliKayit()
        {
            if (lstKayitlar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen listeden bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return _gosterilenKayitlar[lstKayitlar.SelectedIndex];
        }

        private void SonucuGoster(IslemSonucu sonuc)
        {
            if (sonuc.Basarili)
                MessageBox.Show(sonuc.Mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(sonuc.Mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnIptal_Click(object? sender, EventArgs e)
        {
            try
            {
                Kayit? kayit = SeciliKayit();
                if (kayit == null)
                    return;

                DialogResult cevap = MessageBox.Show("Bu kaydınız iptal edilsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap != DialogResult.Yes)
                    return;

                SonucuGoster(_servisler.Kayit.IptalEt(kayit.Id));
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnKatiliyorum_Click(object? sender, EventArgs e)
        {
            try
            {
                Kayit? kayit = SeciliKayit();
                if (kayit == null)
                    return;

                // Yer kesinleşince ödeme alınır: önce tutar gösterilip onay istenir.
                Kurs? kurs = _servisler.Kurs.Listele().FirstOrDefault(c => c.Id == kayit.KursId);
                if (kayit.Durum == KayitDurumu.OnayBekliyor && kurs != null)
                {
                    using var onay = new OdemeOnayFormu(kurs);
                    if (onay.ShowDialog(this) != DialogResult.OK)
                        return;
                }

                SonucuGoster(_servisler.Kayit.YerTeklifiniKabulEt(kayit.Id));
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnVazgectim_Click(object? sender, EventArgs e)
        {
            try
            {
                Kayit? kayit = SeciliKayit();
                if (kayit == null)
                    return;

                SonucuGoster(_servisler.Kayit.YerTeklifiniReddet(kayit.Id));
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