using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AtolyeKursKayit.DAL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.BLL
{
    public class HesapServisi
    {
        private const int AsgariSifreUzunlugu = 6;
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        private readonly IKullaniciDeposu _kullaniciDeposu;
        private readonly IGirisKaydiDeposu _girisKaydiDeposu;
        private readonly ICalisanDeposu _calisanDeposu;
        private readonly KatilimciServisi _katilimciServisi;

        public HesapServisi(
            IKullaniciDeposu kullaniciDeposu,
            IGirisKaydiDeposu girisKaydiDeposu,
            ICalisanDeposu calisanDeposu,
            KatilimciServisi katilimciServisi)
        {
            _kullaniciDeposu = kullaniciDeposu;
            _girisKaydiDeposu = girisKaydiDeposu;
            _calisanDeposu = calisanDeposu;
            _katilimciServisi = katilimciServisi;
        }

        public bool YoneticiVarMi()
        {
            return _kullaniciDeposu.Listele().Any(k => k.Rol == Rol.Yonetici);
        }

        // Tek yönetici kuralı: yönetici yalnızca hiç yönetici yokken (ilk açılışta) oluşturulabilir.
        public IslemSonucu YoneticiOlustur(string ad, string soyad, string sifre)
        {
            if (YoneticiVarMi())
                return IslemSonucu.Hata("Sistemde zaten bir yönetici var. İkinci bir yönetici oluşturulamaz.");

            IslemSonucu kontrol = OrtakKontrol(ad, soyad, sifre);
            if (!kontrol.Basarili)
                return kontrol;

            HesapOlustur(ad, soyad, sifre, Rol.Yonetici, 0);
            return IslemSonucu.Basari("Yönetici hesabı oluşturuldu.");
        }

        // Katılımcılar kendileri kayıt olur. 18 yaş kuralı KatilimciServisi'nde kontrol edilir.
        public IslemSonucu KatilimciKaydol(string ad, string soyad, DateTime dogumTarihi, string sifre)
        {
            IslemSonucu kontrol = OrtakKontrol(ad, soyad, sifre);
            if (!kontrol.Basarili)
                return kontrol;

            Katilimci katilimci = new Katilimci { Ad = BasHarfleriBuyut(ad), Soyad = BasHarfleriBuyut(soyad), DogumTarihi = dogumTarihi };
            IslemSonucu kayitSonucu = _katilimciServisi.Kaydet(katilimci);
            if (!kayitSonucu.Basarili)
                return kayitSonucu;

            HesapOlustur(ad, soyad, sifre, Rol.Katilimci, katilimci.Id);
            return IslemSonucu.Basari("Hesabınız oluşturuldu. Şimdi giriş yapabilirsiniz.");
        }

        // Eğitmen hesaplarını yalnızca yönetici açar (ekranı sonraki bölümde).
        public IslemSonucu EgitmenEkle(string ad, string soyad, string brans, string sifre)
        {
            IslemSonucu kontrol = OrtakKontrol(ad, soyad, sifre);
            if (!kontrol.Basarili)
                return kontrol;

            if (!KursTurleri.Hepsi.Contains(brans))
                return IslemSonucu.Hata("Lütfen eğitmenin branşını seçin.");

            Calisan egitmen = new Calisan { Ad = BasHarfleriBuyut(ad), Soyad = BasHarfleriBuyut(soyad), Gorev = "Eğitmen", Brans = brans };
            _calisanDeposu.Ekle(egitmen);

            HesapOlustur(ad, soyad, sifre, Rol.Egitmen, egitmen.Id);
            return IslemSonucu.Basari("Eğitmen hesabı oluşturuldu.");
        }

        public GirisSonucu GirisYap(string ad, string soyad, string sifre)
        {
            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad) || string.IsNullOrEmpty(sifre))
                return GirisSonucu.Hata("Lütfen ad, soyad ve şifrenizi girin.");

            Kullanici? kullanici = AdSoyadIleBul(ad, soyad);
            if (kullanici == null || !SifreYardimcisi.Dogrula(sifre, kullanici.Tuz, kullanici.SifreOzeti))
                return GirisSonucu.Hata("Ad, soyad ya da şifre hatalı.");

            DateTime? oncekiGiris = kullanici.SonGiris;
            kullanici.SonGiris = DateTime.Now;
            _kullaniciDeposu.Guncelle(kullanici);
            _girisKaydiDeposu.Ekle(new GirisKaydi { KullaniciId = kullanici.Id, Zaman = DateTime.Now });

            return GirisSonucu.Basari(kullanici, oncekiGiris);
        }

        public List<Kullanici> Kullanicilar()
        {
            return _kullaniciDeposu.Listele()
                .OrderBy(k => k.Rol)
                .ThenBy(k => k.Ad, StringComparer.Create(Turkce, true))
                .ToList();
        }

        // Hesaplar silinmediği için kayıtlı her hesap aktif sayılır.
        public int ToplamAktifKullanici()
        {
            return _kullaniciDeposu.Listele().Count;
        }

        // Hesabı olmayan personel: eğitmenler ve çalışanlar (yönetici şifre belirleyene kadar).
        public List<Calisan> HesabiOlmayanPersonel()
        {
            List<int> hesabiOlanlar = _kullaniciDeposu.Listele()
                .Where(k => k.Rol == Rol.Egitmen || k.Rol == Rol.Calisan)
                .Select(k => k.KisiId)
                .ToList();

            return _calisanDeposu.Listele()
                .Where(c => !hesabiOlanlar.Contains(c.Id))
                .ToList();
        }

        // Yönetici, hesabı olmayan bir eğitmene ya da çalışana şifre belirleyerek hesap açar.
        // Rol, kişinin görevine göre verilir: "Eğitmen" -> Eğitmen, diğerleri -> Çalışan.
        public IslemSonucu PersonelHesabiAc(int calisanId, string sifre)
        {
            Calisan? kisi = HesabiOlmayanPersonel().FirstOrDefault(c => c.Id == calisanId);
            if (kisi == null)
                return IslemSonucu.Hata("Lütfen hesabı olmayan bir kişi seçin.");

            IslemSonucu kontrol = OrtakKontrol(kisi.Ad, kisi.Soyad, sifre);
            if (!kontrol.Basarili)
                return kontrol;

            Rol rol = kisi.Gorev == "Eğitmen" ? Rol.Egitmen : Rol.Calisan;
            HesapOlustur(kisi.Ad, kisi.Soyad, sifre, rol, kisi.Id);
            return IslemSonucu.Basari($"{kisi.Ad} {kisi.Soyad} için {RolYazisi(rol).ToLower(Turkce)} hesabı açıldı.");
        }

        public List<GirisSatiri> SonGirisler(int adet)
        {
            List<Kullanici> kullanicilar = _kullaniciDeposu.Listele();

            return _girisKaydiDeposu.Listele()
                .OrderByDescending(g => g.Zaman)
                .Take(adet)
                .Select(g =>
                {
                    Kullanici? k = kullanicilar.FirstOrDefault(x => x.Id == g.KullaniciId);
                    return new GirisSatiri
                    {
                        AdSoyad = k?.AdSoyad() ?? "-",
                        BasHarfler = k == null ? "?" : AtolyeServisi.BasHarfler(k.Ad, k.Soyad),
                        Rol = k?.Rol ?? Rol.Katilimci,
                        Zaman = g.Zaman
                    };
                })
                .ToList();
        }

        public static string RolYazisi(Rol rol)
        {
            if (rol == Rol.Yonetici) return "Yönetici";
            if (rol == Rol.Egitmen) return "Eğitmen";
            if (rol == Rol.Calisan) return "Çalışan";
            return "Katılımcı";
        }

        public List<GirisKaydi> GirisKayitlari()
        {
            return _girisKaydiDeposu.Listele();
        }

        private IslemSonucu OrtakKontrol(string ad, string soyad, string sifre)
        {
            if (string.IsNullOrWhiteSpace(ad))
                return IslemSonucu.Hata("Ad boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(soyad))
                return IslemSonucu.Hata("Soyad boş bırakılamaz.");

            if (string.IsNullOrEmpty(sifre) || sifre.Length < AsgariSifreUzunlugu)
                return IslemSonucu.Hata($"Şifre en az {AsgariSifreUzunlugu} karakter olmalıdır.");

            if (AdSoyadIleBul(ad, soyad) != null)
                return IslemSonucu.Hata("Bu ad ve soyadla bir hesap zaten var.");

            return IslemSonucu.Basari("");
        }

        private Kullanici? AdSoyadIleBul(string ad, string soyad)
        {
            return _kullaniciDeposu.Listele().FirstOrDefault(k =>
                AyniMetin(k.Ad, ad) && AyniMetin(k.Soyad, soyad));
        }

        private static bool AyniMetin(string a, string b)
        {
            return string.Compare(a.Trim(), b.Trim(), Turkce, CompareOptions.IgnoreCase) == 0;
        }

        // "şeyma ural" -> "Şeyma Ural": her kelimenin ilk harfi büyük, diğerleri küçük (Türkçe kurallarıyla).
        public static string BasHarfleriBuyut(string metin)
        {
            string[] kelimeler = metin.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < kelimeler.Length; i++)
            {
                string k = kelimeler[i];
                kelimeler[i] = k.Substring(0, 1).ToUpper(Turkce) + k.Substring(1).ToLower(Turkce);
            }
            return string.Join(" ", kelimeler);
        }

        private void HesapOlustur(string ad, string soyad, string sifre, Rol rol, int kisiId)
        {
            string tuz = SifreYardimcisi.TuzUret();
            _kullaniciDeposu.Ekle(new Kullanici
            {
                Ad = BasHarfleriBuyut(ad),
                Soyad = BasHarfleriBuyut(soyad),
                Tuz = tuz,
                SifreOzeti = SifreYardimcisi.OzetCikar(sifre, tuz),
                Rol = rol,
                KisiId = kisiId,
                KayitZamani = DateTime.Now
            });
        }
    }
}
