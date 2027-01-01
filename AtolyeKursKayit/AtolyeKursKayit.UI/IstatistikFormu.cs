using System.Globalization;
using AtolyeKursKayit.BLL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.UI
{
    // İstatistik ekranı role göre kişiselleşir:
    // yönetici kâr ve kullanım, katılımcı doluluk ve hatırlatıcılar, eğitmen bugünkü doluluk ve yoklama görür.
    public partial class IstatistikFormu : Form
    {
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");
        private static readonly Color Yesil = Color.FromArgb(80, 220, 140);
        private static readonly Color Kirmizi = Color.FromArgb(255, 110, 110);

        private readonly Servisler _servisler;
        private readonly Kullanici _kullanici;

        public IstatistikFormu(Servisler servisler, Kullanici kullanici)
        {
            InitializeComponent();
            _servisler = servisler;
            _kullanici = kullanici;
        }

        private void IstatistikFormu_Shown(object? sender, EventArgs e)
        {
            try
            {
                if (_kullanici.Rol == Rol.Yonetici)
                    YoneticiGorunumu();
                else if (_kullanici.Rol == Rol.Egitmen)
                    EgitmenGorunumu();
                else if (_kullanici.Rol == Rol.Calisan)
                    CalisanGorunumu();
                else
                    KatilimciGorunumu();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        // ---------------- Yönetici ----------------

        private void YoneticiGorunumu()
        {
            IstatistikServisi ist = _servisler.Istatistik;
            lblAlt.Text = "Yönetici görünümü: kâr, doluluk ve kullanım.";

            KartYaz(1, "Toplam kâr", KayitServisi.TutarYazisi(ist.ToplamKazanc()), "", Color.Empty);
            int? degisim = ist.HaftalikDegisimYuzdesi();
            string ek = degisim == null ? "" : (degisim >= 0 ? $"▲ %{degisim}" : $"▼ %{-degisim}");
            KartYaz(2, "Bu hafta", KayitServisi.TutarYazisi(ist.HaftalikKazanc(0)), ek, degisim >= 0 ? Yesil : Kirmizi);
            KartYaz(3, "Toplam aktif kullanıcı", _servisler.Hesap.ToplamAktifKullanici().ToString(), "", Color.Empty);
            KartYaz(4, "İptal edilen kayıt", ist.IptalEdilenKayitSayisi().ToString(), "", Color.Empty);

            lblSolBaslik.Text = "Son 7 gün";
            lblSolAlt.Text = "Uygulamaya giriş yapan ve eğitime katılan kişi";
            lblLejant1.Visible = true;
            lblLejant2.Visible = true;
            alanGrafik.Visible = true;
            alanGrafik.Seri1 = ist.GunlukGirisYapan(7);
            alanGrafik.Seri2 = ist.GunlukEgitimeKatilan(7);
            alanGrafik.Etiketler = ist.SonGunler(7).Select(t => t.ToString("d MMM", Turkce)).ToList();
            alanGrafik.Invalidate();

            var (dolu, kontenjan) = ist.GenelDoluluk();
            GenelHalka("Genel doluluk", dolu, kontenjan, "Henüz bitmemiş kursların toplam kontenjanı");
            PastalariDoldur("Kurslara göre doluluk", ist.KursDoluluklari(5), "Yaklaşan kurs yok.");
        }

        // ---------------- Katılımcı ----------------

        private void KatilimciGorunumu()
        {
            IstatistikServisi ist = _servisler.Istatistik;
            lblAlt.Text = "Kursların doluluğu ve size özel hatırlatıcılar.";

            List<Kayit> kayitlar = _servisler.Kayit.KatilimcininKayitlari(_kullanici.KisiId);
            decimal odenen = kayitlar.Where(k => k.Odendi && !k.IadeEdildi).Sum(k => k.OdenenTutar);
            KartYaz(1, "Aktif kaydınız", kayitlar.Count(k => k.Durum == KayitDurumu.Kayitli).ToString(), "", Color.Empty);
            KartYaz(2, "Bekleme listeniz", kayitlar.Count(k => k.Durum == KayitDurumu.Beklemede).ToString(), "", Color.Empty);
            KartYaz(3, "Toplam ödemeniz", KayitServisi.TutarYazisi(odenen), "", Color.Empty);
            KartYaz(4, "Yer teklifi", kayitlar.Count(k => k.Durum == KayitDurumu.OnayBekliyor).ToString(), "", Color.Empty);

            lblSolBaslik.Text = "Hatırlatıcılar";
            lblSolAlt.Text = "Bekleme listesi, yer teklifi ve yaklaşan kurslarınız";
            SatirlariYaz(ist.Hatirlaticilar(_kullanici.KisiId), "Şu an bir hatırlatıcınız yok.");

            var (dolu, kontenjan) = ist.GenelDoluluk();
            GenelHalka("Genel doluluk", dolu, kontenjan, "Bütün yaklaşan kursların doluluğu");
            PastalariDoldur("Kurslara göre doluluk", ist.KursDoluluklari(5), "Yaklaşan kurs yok.");
        }

        // ---------------- Eğitmen ----------------

        private void EgitmenGorunumu()
        {
            IstatistikServisi ist = _servisler.Istatistik;
            lblAlt.Text = "Bugünkü dersleriniz, doluluk ve yoklama.";

            List<YoklamaOzeti> yoklamalar = ist.EgitmeninBugunkuYoklamalari(_kullanici.KisiId);
            KartYaz(1, "Bugünkü dersleriniz", yoklamalar.Count.ToString(), "", Color.Empty);
            KartYaz(2, "Bugün kayıtlı kişi", yoklamalar.Sum(y => y.KayitliSayisi).ToString(), "", Color.Empty);
            KartYaz(3, "Yoklamada gelen", yoklamalar.Sum(y => y.GelenSayisi).ToString(), "", Color.Empty);
            KartYaz(4, "Yoklaması alınmamış", yoklamalar.Count(y => !y.YoklamaAlindi).ToString(), "", Color.Empty);

            lblSolBaslik.Text = "Bugünkü yoklamalar";
            lblSolAlt.Text = "Her dersinize kaç kişi geldi";
            SatirlariYaz(yoklamalar
                .Select(y => $"{y.KursAdi} · {y.Saat} — " + (y.YoklamaAlindi ? $"{y.GelenSayisi}/{y.KayitliSayisi} kişi geldi" : "yoklama alınmadı"))
                .ToList(), "Bugün dersiniz yok.");

            var (dolu, kontenjan) = ist.EgitmeninBugunkuDolulugu(_kullanici.KisiId);
            GenelHalka("Bugünkü doluluk", dolu, kontenjan, kontenjan == 0 ? "Bugün dersiniz yok" : "Bugünkü derslerinizin kontenjanı");
            PastalariDoldur("Derslerinizin doluluğu", _servisler.Atolye.EgitmeninYaklasanKurslari(_kullanici.KisiId, 5), "Yaklaşan dersiniz yok.");
        }

        // ---------------- Çalışan ----------------

        // Çalışan isim görmez; hazırlık için sadece sayıları ve yüzdeleri görür.
        private void CalisanGorunumu()
        {
            IstatistikServisi ist = _servisler.Istatistik;
            lblAlt.Text = "Hazırlık planı: kaç kişi gelecek?";

            List<GunPlani> plan = ist.KatilimPlani(7);
            var (dolu, kontenjan) = ist.BugunkuDoluluk();
            KartYaz(1, "Bugün gelecek kişi", plan[0].KisiSayisi.ToString(), "", Color.Empty);
            KartYaz(2, "Bugünkü kurs", plan[0].KursSayisi.ToString(), "", Color.Empty);
            KartYaz(3, "7 günde gelecek kişi", plan.Sum(p => p.KisiSayisi).ToString(), "", Color.Empty);
            KartYaz(4, "Bugünkü doluluk", kontenjan == 0 ? "-" : $"%{Math.Round(100.0 * dolu / kontenjan)}", "", Color.Empty);

            lblSolBaslik.Text = "Önümüzdeki 7 gün";
            lblSolAlt.Text = "Gün gün kaç kişi gelecek (kursu olan günler)";
            SatirlariYaz(plan
                .Where(p => p.KursSayisi > 0)
                .Select(p => $"{p.Tarih.ToString("d MMMM dddd", Turkce)}: {p.KisiSayisi} kişi  ({p.Detay})")
                .ToList(), "Önümüzdeki 7 günde kurs yok.");

            GenelHalka("Bugünkü doluluk", dolu, kontenjan, kontenjan == 0 ? "Bugün kurs yok" : "Bugünkü kursların kontenjanı");

            List<GrupOzeti> bugun = _servisler.Atolye.GunlukGruplar(DateTime.Today).Take(5).ToList();
            if (bugun.Count > 0)
                PastalariDoldur("Bugünkü kurslar", bugun, "");
            else
                PastalariDoldur("Yaklaşan kurslar", ist.KursDoluluklari(5), "Yaklaşan kurs yok.");
        }

        // ---------------- Ortak parçalar ----------------

        private void KartYaz(int no, string baslik, string deger, string ek, Color ekRengi)
        {
            Bul<Label>($"lblKartBaslik{no}").Text = baslik;
            Bul<Label>($"lblKartDeger{no}").Text = deger;
            Label ekEtiketi = Bul<Label>($"lblKartEk{no}");
            ekEtiketi.Text = ek;
            if (ekRengi != Color.Empty)
                ekEtiketi.ForeColor = ekRengi;
        }

        private void SatirlariYaz(List<string> satirlar, string bosMetin)
        {
            for (int i = 0; i < 5; i++)
            {
                Label satir = Bul<Label>($"lblSatir{i + 1}");
                satir.Visible = i < satirlar.Count;
                if (i < satirlar.Count)
                    satir.Text = "•  " + satirlar[i];
            }
            lblSolBos.Text = bosMetin;
            lblSolBos.Visible = satirlar.Count == 0;
        }

        private void GenelHalka(string baslik, int dolu, int kontenjan, string not)
        {
            lblSagBaslik.Text = baslik;
            halkaGenel.Oran = kontenjan == 0 ? 0 : (double)dolu / kontenjan;
            halkaGenel.OrtaYazi = kontenjan == 0 ? "-" : $"%{Math.Round(halkaGenel.Oran * 100)}";
            halkaGenel.AltYazi = kontenjan == 0 ? "" : $"{dolu} / {kontenjan} kişi";
            halkaGenel.Invalidate();
            lblSagNot.Text = not;
        }

        private void PastalariDoldur(string baslik, List<GrupOzeti> kurslar, string bosMetin)
        {
            lblAltBaslik.Text = baslik;
            lblAltBos.Text = bosMetin;
            lblAltBos.Visible = kurslar.Count == 0;

            for (int i = 0; i < 5; i++)
            {
                HalkaGrafik pasta = Bul<HalkaGrafik>($"pasta{i + 1}");
                Label ad = Bul<Label>($"lblPastaAd{i + 1}");
                Label alt = Bul<Label>($"lblPastaAlt{i + 1}");
                bool goster = i < kurslar.Count;
                pasta.Visible = goster;
                ad.Visible = goster;
                alt.Visible = goster;
                if (!goster)
                    continue;

                GrupOzeti g = kurslar[i];
                int dolu = g.KayitliSayisi + g.OnayBekleyenSayisi;
                pasta.Oran = g.Kontenjan == 0 ? 0 : (double)dolu / g.Kontenjan;
                pasta.OrtaYazi = g.BosYer == 0 ? "DOLU" : $"%{Math.Round(pasta.Oran * 100)}";
                pasta.Invalidate();
                ad.Text = g.KursAdi;
                alt.Text = $"{dolu} / {g.Kontenjan} kişi · {g.Tarih.ToString("d MMM", Turkce)}";
            }
        }

        // Tasarımda hazır duran parçaları adlarıyla bulur (örneğin "pasta3").
        private T Bul<T>(string ad) where T : Control
        {
            return (T)Controls.Find(ad, true)[0];
        }
    }
}
