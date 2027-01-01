using System.Globalization;
using AtolyeKursKayit.BLL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.UI
{
    public partial class AnaSayfaFormu : Form
    {
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        private readonly Servisler _servisler;
        private readonly Kullanici _kullanici;
        private readonly DateTime? _oncekiGiris;
        private readonly Katilimci? _katilimci;

        // Windows ölçeklendirmesi (%125, %150...) ekranı büyütebilir. Bu yüzden konumlar sabit sayılarla
        // değil, ekran gösterildikten sonraki gerçek konumlarından okunur.
        private bool _konumlarOkundu;
        private int _ustBolumTop, _altBolumFarki, _satirMetinSol, _satirAvatarSol;

        public AnaSayfaFormu(Servisler servisler, Kullanici kullanici, DateTime? oncekiGiris)
        {
            InitializeComponent();
            _servisler = servisler;
            _kullanici = kullanici;
            _oncekiGiris = oncekiGiris;

            if (kullanici.Rol == Rol.Katilimci)
                _katilimci = _servisler.Katilimci.Listele().FirstOrDefault(k => k.Id == kullanici.KisiId);

            MenuyuHazirla();
            UstBilgileriYaz();
        }

        private void AnaSayfaFormu_Shown(object? sender, EventArgs e)
        {
            try
            {
                if (!_konumlarOkundu)
                {
                    _ustBolumTop = pnlProgram.Top;
                    _altBolumFarki = pnlAlt.Top - pnlProgram.Top;
                    _satirMetinSol = lblSatir1.Left;
                    _satirAvatarSol = lblSatirAvatar1.Left;
                    _konumlarOkundu = true;
                }

                VerileriYenile();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        // ---------------- Sol menü ----------------

        // Menü role göre değişir: kullanıcı sadece kendi bölümlerini görür.
        // Görünen maddeler boşluk kalmadan alt alta dizilir.
        private void MenuyuHazirla()
        {
            bool katilimci = _kullanici.Rol == Rol.Katilimci;
            bool egitmenVeyaYonetici = _kullanici.Rol == Rol.Egitmen || _kullanici.Rol == Rol.Yonetici;
            bool yonetici = _kullanici.Rol == Rol.Yonetici;

            bool istatistikHazir = true;

            var gruplar = new List<(Label baslik, Button[] dugmeler, bool gorunur)>
            {
                (lblGrupHerkes, istatistikHazir ? new Button[] { btnAnaSayfa, btnIstatistik } : new Button[] { btnAnaSayfa }, true),
                (lblGrupKatilimci, new Button[] { btnKurslar, btnKayitlarim }, katilimci),
                (lblGrupEgitmen, new Button[] { btnSalonlar, btnKursYonetimi, btnGruplar, btnYoklama }, egitmenVeyaYonetici),
                (lblGrupYonetici, new Button[] { btnKullanicilar }, yonetici)
            };
            btnIstatistik.Visible = istatistikHazir;

            // Aralıklar sabit sayı değil, düğmenin gerçek yüksekliğinden hesaplanır;
            // böylece Windows ölçeklendirmesi (%125, %150) açıkken de maddeler üst üste binmez.
            int bosluk = Math.Max(4, btnAnaSayfa.Height / 9);
            int y = lblUygulama.Bottom + bosluk * 3;
            foreach (var grup in gruplar)
            {
                grup.baslik.Visible = grup.gorunur;
                foreach (Button dugme in grup.dugmeler)
                    dugme.Visible = grup.gorunur;

                if (!grup.gorunur)
                    continue;

                grup.baslik.Top = y;
                y += grup.baslik.Height + bosluk;
                foreach (Button dugme in grup.dugmeler)
                {
                    dugme.Top = y;
                    y += dugme.Height + bosluk;
                }
                y += bosluk * 2;
            }

            // Menü düğmelerinin arka plan resmi tekrarlanmasın, düğme boyuna uzatılsın (ölçeklendirmede önemli).
            foreach (Button dugme in pnlMenu.Controls.OfType<Button>())
                dugme.BackgroundImageLayout = ImageLayout.Stretch;

            btnAnaSayfa.BackgroundImage = Properties.Resources.menu_secili;
            btnAnaSayfa.ForeColor = Color.White;

            lblAvatar.Text = AtolyeServisi.BasHarfler(_kullanici.Ad, _kullanici.Soyad);
            lblAvatar.Image = RolAvatari(_kullanici.Rol, buyuk: true);
            lblKullaniciAd.Text = _kullanici.AdSoyad();
            lblRol.Text = HesapServisi.RolYazisi(_kullanici.Rol);
            lblRol.Image = RolRozeti(_kullanici.Rol);
        }

        private void MenuDugme_Click(object? sender, EventArgs e)
        {
            try
            {
                if (sender == btnAnaSayfa)
                    return;

                Form? pencere = null;
                if (sender == btnKurslar && _katilimci != null) pencere = new KursListesiFormu(_servisler, _katilimci);
                else if (sender == btnKayitlarim && _katilimci != null) pencere = new KayitlarimFormu(_servisler, _katilimci);
                else if (sender == btnSalonlar) pencere = new SalonFormu(_servisler);
                else if (sender == btnKursYonetimi) pencere = new KursFormu(_servisler);
                else if (sender == btnGruplar) pencere = new AtolyeGruplariFormu(_servisler);
                else if (sender == btnYoklama) pencere = new YoklamaFormu(_servisler);
                else if (sender == btnKullanicilar) pencere = new KullanicilarFormu(_servisler);
                else if (sender == btnIstatistik) pencere = new IstatistikFormu(_servisler, _kullanici);

                if (pencere == null)
                    return;

                using (pencere)
                    pencere.ShowDialog(this);

                // Açılan pencerede yapılan değişiklikler ana sayfaya yansısın.
                VerileriYenile();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void BtnCikis_Click(object? sender, EventArgs e)
        {
            try
            {
                Close();
            }
            catch (Exception ex)
            {
                HataGosterici.Goster(ex);
            }
        }

        private void MenuDugme_MouseEnter(object? sender, EventArgs e)
        {
            Button dugme = (Button)sender!;
            if (dugme != btnAnaSayfa)
                dugme.BackgroundImage = Properties.Resources.menu_hover;
        }

        private void MenuDugme_MouseLeave(object? sender, EventArgs e)
        {
            Button dugme = (Button)sender!;
            if (dugme != btnAnaSayfa)
                dugme.BackgroundImage = null;
        }

        // ---------------- Üst kısım ----------------

        private void UstBilgileriYaz()
        {
            int saat = DateTime.Now.Hour;
            string selam = saat >= 5 && saat < 12 ? "Günaydın"
                : saat >= 12 && saat < 18 ? "İyi günler"
                : saat >= 18 && saat < 22 ? "İyi akşamlar"
                : "İyi geceler";

            lblSelam.Text = $"{selam}, {_kullanici.Ad}";
            lblSonGiris.Text = _oncekiGiris == null
                ? "Bu ilk girişiniz. Hoş geldiniz!"
                : $"Son girişiniz: {_oncekiGiris.Value.ToString("dd.MM.yyyy, HH:mm", Turkce)}";
            lblTarih.Text = DateTime.Today.ToString("d MMMM yyyy, dddd", Turkce);
        }

        // ---------------- Veriler ----------------

        private void VerileriYenile()
        {
            KartlariDoldur();
            UyariyiGoster();
            ProgramiDoldur();
            EgitmenleriDoldur();
            AltBolumuDoldur();
        }

        private void KartlariDoldur()
        {
            int bugunkuKurs = _servisler.Atolye.BugunkuKursSayisi();
            int bosYer = _servisler.Atolye.ToplamBosYer();

            KartYaz(1, "Bugünkü kurslar", bugunkuKurs.ToString());
            KartYaz(2, "Toplam boş yer", bosYer.ToString());

            if (_kullanici.Rol == Rol.Yonetici)
            {
                KartYaz(3, "Eğitmen sayısı", _servisler.Atolye.Egitmenler().Count.ToString());
                KartYaz(4, "Toplam aktif kullanıcı", _servisler.Hesap.ToplamAktifKullanici().ToString());
            }
            else if (_kullanici.Rol == Rol.Calisan)
            {
                List<GunPlani> plan = _servisler.Istatistik.KatilimPlani(7);
                KartYaz(3, "Bugün gelecek kişi", plan[0].KisiSayisi.ToString());
                KartYaz(4, "7 günde gelecek kişi", plan.Sum(p => p.KisiSayisi).ToString());
            }
            else if (_kullanici.Rol == Rol.Egitmen)
            {
                int dersim = _servisler.Atolye.GunlukGruplar(DateTime.Today)
                    .Count(g => _servisler.Kurs.Listele().Any(k => k.Id == g.KursId && k.EgitmenId == _kullanici.KisiId));
                KartYaz(3, "Bugünkü dersleriniz", dersim.ToString());
                KartYaz(4, "Eğitmen sayısı", _servisler.Atolye.Egitmenler().Count.ToString());
            }
            else
            {
                List<Kayit> kayitlarim = KayitlarimiGetir();
                KartYaz(3, "Aktif kaydınız", kayitlarim.Count(k => k.Durum == KayitDurumu.Kayitli).ToString());
                KartYaz(4, "Bekleme listeniz", kayitlarim.Count(k => k.Durum == KayitDurumu.Beklemede).ToString());
            }
        }

        private void KartYaz(int no, string baslik, string deger)
        {
            Label baslikEtiketi = (Label)pnlKart1.Parent!.Controls.Find($"lblKartBaslik{no}", true)[0];
            Label degerEtiketi = (Label)pnlKart1.Parent!.Controls.Find($"lblKartDeger{no}", true)[0];
            baslikEtiketi.Text = baslik;
            degerEtiketi.Text = deger;
        }

        // "Yer açıldı" uyarısı sadece katılımcıda, yer teklifi varsa görünür.
        // Uyarı yoksa alttaki bölümler yukarı kayar.
        private void UyariyiGoster()
        {
            string? kursAdi = null;
            if (_katilimci != null)
            {
                Kayit? teklif = KayitlarimiGetir().FirstOrDefault(k => k.Durum == KayitDurumu.OnayBekliyor);
                if (teklif != null)
                    kursAdi = _servisler.Kurs.Listele().FirstOrDefault(k => k.Id == teklif.KursId)?.Ad;
            }

            bool goster = kursAdi != null;
            pnlUyari.Visible = goster;
            if (goster)
                lblUyari.Text = $"(!)  {kursAdi} kursunda yer açıldı. Kayıtlarım'dan cevap verin.";

            // Uyarı varsa bölümler tasarımdaki yerinde durur; yoksa uyarının yerine çıkar.
            int ust = goster ? _ustBolumTop : pnlUyari.Top;
            pnlProgram.Top = ust;
            pnlEgitmenler.Top = ust;
            pnlAlt.Top = ust + _altBolumFarki;
            pnlNasil.Top = ust + _altBolumFarki;
        }

        // Bugün kurs varsa bugünün programı, yoksa en yakın 3 kurs gösterilir.
        private void ProgramiDoldur()
        {
            List<GrupOzeti> kurslar = _servisler.Atolye.GunlukGruplar(DateTime.Today).Take(3).ToList();
            bool bugun = kurslar.Count > 0;
            if (!bugun)
                kurslar = _servisler.Atolye.YaklasanKurslar(3);

            lblProgramBaslik.Text = bugun ? "Bugünün programı" : "Yaklaşan kurslar";
            lblProgramAlt.Text = bugun ? "Hangi kurs, ne zaman, nerede" : "Bugün kurs yok; en yakın kurslar";
            lblProgramBos.Visible = kurslar.Count == 0;

            for (int i = 0; i < 3; i++)
            {
                bool goster = i < kurslar.Count;
                int no = i + 1;
                Label saat = Bul<Label>(pnlProgram, $"lblSaat{no}");
                Label kurs = Bul<Label>(pnlProgram, $"lblKurs{no}");
                Label detay = Bul<Label>(pnlProgram, $"lblDetay{no}");
                Label doluluk = Bul<Label>(pnlProgram, $"lblDoluluk{no}");
                Label nokta = Bul<Label>(pnlProgram, $"lblNokta{no}");
                Panel iz = Bul<Panel>(pnlProgram, $"pnlIz{no}");
                Panel dolu = Bul<Panel>(iz, $"pnlDolu{no}");

                foreach (Control c in new Control[] { saat, kurs, detay, doluluk, nokta, iz })
                    c.Visible = goster;
                if (!goster)
                    continue;

                GrupOzeti g = kurslar[i];
                int doluKisi = g.KayitliSayisi + g.OnayBekleyenSayisi;
                saat.Text = bugun ? g.Saat : $"{g.Tarih.ToString("d MMMM", Turkce)} · {g.Saat}";
                kurs.Text = g.KursAdi;
                detay.Text = $"{g.SalonAdi} · {g.EgitmenAdi}";
                doluluk.Text = g.BosYer == 0 ? "DOLU" : $"{doluKisi}/{g.Kontenjan} kişi";
                doluluk.ForeColor = g.BosYer == 0 ? Color.FromArgb(0, 229, 255) : Color.FromArgb(245, 247, 255);
                double oran = g.Kontenjan == 0 ? 0 : Math.Min(1.0, (double)doluKisi / g.Kontenjan);
                dolu.Width = Math.Max(8, (int)(iz.Width * oran));
            }
        }

        private void EgitmenleriDoldur()
        {
            List<EgitmenOzeti> egitmenler = _servisler.Atolye.EgitmenOzetleri();

            for (int i = 0; i < 4; i++)
            {
                bool goster = i < egitmenler.Count;
                int no = i + 1;
                Label avatar = Bul<Label>(pnlEgitmenler, $"lblEgAvatar{no}");
                Label ad = Bul<Label>(pnlEgitmenler, $"lblEgAd{no}");
                Label brans = Bul<Label>(pnlEgitmenler, $"lblEgBrans{no}");
                Label durum = Bul<Label>(pnlEgitmenler, $"lblEgDurum{no}");

                foreach (Control c in new Control[] { avatar, ad, brans, durum })
                    c.Visible = goster;
                if (!goster)
                    continue;

                EgitmenOzeti e = egitmenler[i];
                avatar.Text = e.BasHarfler;
                ad.Text = e.AdSoyad;
                brans.Text = e.Brans;
                durum.Text = e.BugunkuDersSayisi > 0 ? $"Bugün {e.BugunkuDersSayisi} ders" : "Bugün ders yok";
                durum.ForeColor = e.BugunkuDersSayisi > 0 ? Color.FromArgb(0, 229, 255) : Color.FromArgb(154, 160, 174);
            }
        }

        // Alt sol bölüm role göre değişir:
        // yönetici -> son girişler, katılımcı -> kayıtlarım, eğitmen -> derslerim.
        private void AltBolumuDoldur()
        {
            var satirlar = new List<(string avatarMetni, Image? avatar, string metin, string? rozet, Image? rozetResmi, string sag)>();

            if (_kullanici.Rol == Rol.Yonetici)
            {
                lblAltBaslik.Text = "Son girişler";
                lblAltAciklama.Text = "Uygulamaya en son kim girdi";
                foreach (GirisSatiri g in _servisler.Hesap.SonGirisler(4))
                {
                    string zaman = g.Zaman.Date == DateTime.Today
                        ? "Bugün " + g.Zaman.ToString("HH:mm")
                        : g.Zaman.ToString("dd.MM.yyyy HH:mm");
                    satirlar.Add((g.BasHarfler, RolAvatari(g.Rol, false), g.AdSoyad, HesapServisi.RolYazisi(g.Rol), RolRozeti(g.Rol), zaman));
                }
            }
            else if (_kullanici.Rol == Rol.Katilimci)
            {
                lblAltBaslik.Text = "Kayıtlarım";
                lblAltAciklama.Text = "Kayıt olduğunuz kurslar";
                List<Kurs> kurslar = _servisler.Kurs.Listele();
                foreach (Kayit k in KayitlarimiGetir().Where(k => k.Durum != KayitDurumu.Iptal).OrderBy(k => k.KayitZamani).Take(4))
                {
                    Kurs? kurs = kurslar.FirstOrDefault(c => c.Id == k.KursId);
                    if (kurs == null)
                        continue;
                    satirlar.Add(("", null, kurs.Ad, null, null, $"{kurs.Tarih.ToString("d MMMM", Turkce)} · {DurumYazisi(k.Durum)}"));
                }
            }
            else if (_kullanici.Rol == Rol.Calisan)
            {
                // Çalışan isim görmez; sadece gün gün kaç kişi geleceğini görür (hazırlık için).
                lblAltBaslik.Text = "Bu haftaki katılım";
                lblAltAciklama.Text = "Gün gün kaç kişi gelecek";
                foreach (GunPlani p in _servisler.Istatistik.KatilimPlani(7).Where(p => p.KursSayisi > 0).Take(4))
                    satirlar.Add(("", null, p.Tarih.ToString("d MMMM dddd", Turkce), null, null, $"{p.KisiSayisi} kişi · {p.KursSayisi} kurs"));
            }
            else
            {
                lblAltBaslik.Text = "Derslerim";
                lblAltAciklama.Text = "Vereceğiniz en yakın kurslar";
                foreach (GrupOzeti g in _servisler.Atolye.EgitmeninYaklasanKurslari(_kullanici.KisiId, 4))
                    satirlar.Add(("", null, g.KursAdi, null, null, $"{g.Tarih.ToString("d MMMM", Turkce)} · {g.Saat}"));
            }

            lblAltBos.Text = _kullanici.Rol == Rol.Katilimci ? "Henüz bir kursa kayıt olmadınız." : "Gösterilecek bilgi yok.";
            lblAltBos.Visible = satirlar.Count == 0;

            for (int i = 0; i < 4; i++)
            {
                int no = i + 1;
                Label avatar = Bul<Label>(pnlAlt, $"lblSatirAvatar{no}");
                Label metin = Bul<Label>(pnlAlt, $"lblSatir{no}");
                Label rozet = Bul<Label>(pnlAlt, $"lblSatirRozet{no}");
                Label sag = Bul<Label>(pnlAlt, $"lblSatirSag{no}");
                bool goster = i < satirlar.Count;

                metin.Visible = goster;
                sag.Visible = goster;
                avatar.Visible = goster && satirlar[i].avatar != null;
                rozet.Visible = goster && satirlar[i].rozet != null;
                if (!goster)
                    continue;

                var s = satirlar[i];
                metin.Left = s.avatar != null ? _satirMetinSol : _satirAvatarSol;
                metin.Text = s.metin;
                sag.Text = s.sag;
                if (s.avatar != null)
                {
                    avatar.Image = s.avatar;
                    avatar.Text = s.avatarMetni;
                }
                if (s.rozet != null)
                {
                    rozet.Text = s.rozet;
                    rozet.Image = s.rozetResmi;
                    rozet.Left = metin.Right + metin.Height / 2;
                }
            }
        }

        // ---------------- Yardımcılar ----------------

        private List<Kayit> KayitlarimiGetir()
        {
            return _katilimci == null ? new List<Kayit>() : _servisler.Kayit.KatilimcininKayitlari(_katilimci.Id);
        }

        private static string DurumYazisi(KayitDurumu durum)
        {
            if (durum == KayitDurumu.Kayitli) return "Kayıtlı";
            if (durum == KayitDurumu.Beklemede) return "Bekleme listesinde";
            if (durum == KayitDurumu.OnayBekliyor) return "Yer açıldı";
            return "İptal";
        }

        private static Image RolAvatari(Rol rol, bool buyuk)
        {
            if (rol == Rol.Yonetici) return buyuk ? Properties.Resources.avatar_yonetici : Properties.Resources.avatar_yonetici_kucuk;
            if (rol == Rol.Egitmen) return buyuk ? Properties.Resources.avatar_egitmen : Properties.Resources.avatar_egitmen_kucuk;
            if (rol == Rol.Calisan) return buyuk ? Properties.Resources.avatar_calisan : Properties.Resources.avatar_calisan_kucuk;
            return buyuk ? Properties.Resources.avatar_katilimci : Properties.Resources.avatar_katilimci_kucuk;
        }

        private static Image RolRozeti(Rol rol)
        {
            if (rol == Rol.Yonetici) return Properties.Resources.rozet_yonetici;
            if (rol == Rol.Egitmen) return Properties.Resources.rozet_egitmen;
            if (rol == Rol.Calisan) return Properties.Resources.rozet_calisan;
            return Properties.Resources.rozet_katilimci;
        }

        // Tasarımda hazır duran satırları adlarıyla bulur (örneğin "lblKurs2").
        private static T Bul<T>(Control ebeveyn, string ad) where T : Control
        {
            return (T)ebeveyn.Controls.Find(ad, false)[0];
        }
    }
}
