using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AtolyeKursKayit.DAL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.BLL
{
    // İstatistik ekranının bütün hesapları burada yapılır. Ekran sadece sonuçları gösterir.
    public class IstatistikServisi
    {
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        private readonly IKursDeposu _kursDeposu;
        private readonly IKayitDeposu _kayitDeposu;
        private readonly IGirisKaydiDeposu _girisKaydiDeposu;
        private readonly AtolyeServisi _atolyeServisi;

        public IstatistikServisi(IKursDeposu kursDeposu, IKayitDeposu kayitDeposu, IGirisKaydiDeposu girisKaydiDeposu, AtolyeServisi atolyeServisi)
        {
            _kursDeposu = kursDeposu;
            _kayitDeposu = kayitDeposu;
            _girisKaydiDeposu = girisKaydiDeposu;
            _atolyeServisi = atolyeServisi;
        }

        // ---------------- Kâr (yönetici) ----------------

        // İade edilmemiş bütün ödemelerin toplamı.
        public decimal ToplamKazanc()
        {
            return GecerliOdemeler().Sum(k => k.OdenenTutar);
        }

        // Pazartesiden başlayan haftalar. 0 = bu hafta, -1 = geçen hafta.
        public decimal HaftalikKazanc(int haftaFarki)
        {
            DateTime haftaBasi = HaftaBasi(DateTime.Today).AddDays(7 * haftaFarki);
            DateTime haftaSonu = haftaBasi.AddDays(7);
            return GecerliOdemeler()
                .Where(k => k.OdemeZamani >= haftaBasi && k.OdemeZamani < haftaSonu)
                .Sum(k => k.OdenenTutar);
        }

        // Bu haftanın geçen haftaya göre değişim yüzdesi. Geçen hafta hiç kazanç yoksa null.
        public int? HaftalikDegisimYuzdesi()
        {
            decimal gecen = HaftalikKazanc(-1);
            if (gecen == 0)
                return null;
            return (int)Math.Round((HaftalikKazanc(0) - gecen) / gecen * 100);
        }

        public int IptalEdilenKayitSayisi()
        {
            return _kayitDeposu.Listele().Count(k => k.Durum == KayitDurumu.Iptal);
        }

        // ---------------- Son günler grafiği ----------------

        // Son 'gun' günün tarihleri (en eski başta).
        public List<DateTime> SonGunler(int gun)
        {
            return Enumerable.Range(0, gun).Select(i => DateTime.Today.AddDays(i - gun + 1)).ToList();
        }

        // Her gün uygulamaya giriş yapan farklı kişi sayısı.
        public List<int> GunlukGirisYapan(int gun)
        {
            List<GirisKaydi> girisler = _girisKaydiDeposu.Listele();
            return SonGunler(gun)
                .Select(t => girisler.Where(g => g.Zaman.Date == t).Select(g => g.KullaniciId).Distinct().Count())
                .ToList();
        }

        // Her gün yoklamada "Geldi" işaretlenen kişi sayısı.
        public List<int> GunlukEgitimeKatilan(int gun)
        {
            List<Kurs> kurslar = _kursDeposu.Listele();
            List<Kayit> gelenler = _kayitDeposu.Listele().Where(k => k.Katildi && k.Durum == KayitDurumu.Kayitli).ToList();
            return SonGunler(gun)
                .Select(t => gelenler.Count(k => kurslar.Any(c => c.Id == k.KursId && c.Tarih.Date == t)))
                .ToList();
        }

        // ---------------- Doluluk ----------------

        // Henüz bitmemiş aktif kursların toplam dolu yeri ve toplam kontenjanı.
        public (int dolu, int kontenjan) GenelDoluluk()
        {
            List<GrupOzeti> kurslar = _atolyeServisi.YaklasanKurslar(int.MaxValue);
            return (kurslar.Sum(g => g.KayitliSayisi + g.OnayBekleyenSayisi), kurslar.Sum(g => g.Kontenjan));
        }

        public List<GrupOzeti> KursDoluluklari(int adet)
        {
            return _atolyeServisi.YaklasanKurslar(adet);
        }

        // ---------------- Eğitmen ----------------

        public List<YoklamaOzeti> EgitmeninBugunkuYoklamalari(int egitmenId)
        {
            List<Kayit> kayitlar = _kayitDeposu.Listele();
            return _kursDeposu.Listele()
                .Where(k => k.Aktif && k.EgitmenId == egitmenId && k.Tarih.Date == DateTime.Today)
                .OrderBy(k => k.Baslangic)
                .Select(k =>
                {
                    List<Kayit> kayitli = kayitlar.Where(r => r.KursId == k.Id && r.Durum == KayitDurumu.Kayitli).ToList();
                    return new YoklamaOzeti
                    {
                        KursAdi = k.Ad,
                        Saat = $"{k.Baslangic:hh\\:mm} - {k.Bitis:hh\\:mm}",
                        KayitliSayisi = kayitli.Count,
                        GelenSayisi = kayitli.Count(r => r.Katildi),
                        YoklamaAlindi = kayitli.Any(r => r.Katildi)
                    };
                })
                .ToList();
        }

        // Eğitmenin bugünkü derslerinin toplam doluluğu.
        public (int dolu, int kontenjan) EgitmeninBugunkuDolulugu(int egitmenId)
        {
            List<GrupOzeti> bugun = _atolyeServisi.GunlukGruplar(DateTime.Today)
                .Where(g => _kursDeposu.Listele().Any(k => k.Id == g.KursId && k.EgitmenId == egitmenId))
                .ToList();
            return (bugun.Sum(g => g.KayitliSayisi + g.OnayBekleyenSayisi), bugun.Sum(g => g.Kontenjan));
        }

        // ---------------- Çalışan (hazırlık planı) ----------------

        // Bugünden itibaren 'gun' gün için: her gün kaç kişi gelecek (kayıtlı kişiler) ve hangi kurslara.
        public List<GunPlani> KatilimPlani(int gun)
        {
            return Enumerable.Range(0, gun)
                .Select(i => DateTime.Today.AddDays(i))
                .Select(t =>
                {
                    List<GrupOzeti> kurslar = _atolyeServisi.GunlukGruplar(t);
                    return new GunPlani
                    {
                        Tarih = t,
                        KisiSayisi = kurslar.Sum(g => g.KayitliSayisi),
                        KursSayisi = kurslar.Count,
                        Detay = string.Join(" · ", kurslar.Select(g => $"{g.KursAdi} {g.KayitliSayisi} kişi"))
                    };
                })
                .ToList();
        }

        // Bugünkü bütün kursların doluluğu (kayıtlı kişi / toplam kontenjan).
        public (int dolu, int kontenjan) BugunkuDoluluk()
        {
            List<GrupOzeti> bugun = _atolyeServisi.GunlukGruplar(DateTime.Today);
            return (bugun.Sum(g => g.KayitliSayisi), bugun.Sum(g => g.Kontenjan));
        }

        // ---------------- Katılımcı ----------------

        // Katılımcıya hatırlatıcılar: yer teklifi, bekleme listesi, yaklaşan kurslar.
        public List<string> Hatirlaticilar(int katilimciId)
        {
            List<Kurs> kurslar = _kursDeposu.Listele();
            List<Kayit> kayitlar = _kayitDeposu.Listele()
                .Where(k => k.KatilimciId == katilimciId && k.Durum != KayitDurumu.Iptal)
                .ToList();
            List<string> liste = new List<string>();

            foreach (Kayit k in kayitlar.Where(k => k.Durum == KayitDurumu.OnayBekliyor))
                liste.Add($"Yer açıldı: {KursAdi(kurslar, k.KursId)}. Kayıtlarım'dan cevap verin.");

            foreach (Kayit k in kayitlar.Where(k => k.Durum == KayitDurumu.Beklemede))
            {
                int sira = BeklemeSirasi(k);
                liste.Add($"{KursAdi(kurslar, k.KursId)}: bekleme listesinde {sira}. sıradasınız.");
            }

            DateTime simdi = DateTime.Now;
            var yaklasanlar = kayitlar
                .Where(k => k.Durum == KayitDurumu.Kayitli)
                .Select(k => kurslar.FirstOrDefault(c => c.Id == k.KursId))
                .Where(c => c != null && c.Tarih.Date.Add(c.Bitis) > simdi)
                .OrderBy(c => c!.Tarih).ThenBy(c => c!.Baslangic);

            foreach (Kurs? c in yaklasanlar)
            {
                int gun = (c!.Tarih.Date - DateTime.Today).Days;
                string ne = gun == 0 ? "Bugün" : gun == 1 ? "Yarın" : $"{gun} gün sonra";
                liste.Add($"{ne} {c.Baslangic:hh\\:mm}'da {c.Ad} kursunuz var.");
            }

            return liste;
        }

        // ---------------- Yardımcılar ----------------

        private IEnumerable<Kayit> GecerliOdemeler()
        {
            return _kayitDeposu.Listele().Where(k => k.Odendi && !k.IadeEdildi);
        }

        private static DateTime HaftaBasi(DateTime gun)
        {
            int fark = ((int)gun.DayOfWeek + 6) % 7;   // Pazartesi = 0
            return gun.Date.AddDays(-fark);
        }

        private int BeklemeSirasi(Kayit kayit)
        {
            return _kayitDeposu.Listele()
                .Where(k => k.KursId == kayit.KursId && k.Durum == KayitDurumu.Beklemede)
                .OrderBy(k => k.KayitZamani).ThenBy(k => k.Id)
                .ToList()
                .FindIndex(k => k.Id == kayit.Id) + 1;
        }

        private static string KursAdi(List<Kurs> kurslar, int kursId)
        {
            return kurslar.FirstOrDefault(c => c.Id == kursId)?.Ad ?? "-";
        }
    }
}
