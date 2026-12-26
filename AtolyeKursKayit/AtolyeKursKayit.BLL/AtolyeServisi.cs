using System;
using System.Collections.Generic;
using System.Linq;
using AtolyeKursKayit.DAL;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.BLL
{
    public class AtolyeServisi
    {
        private readonly IKursDeposu _kursDeposu;
        private readonly IKayitDeposu _kayitDeposu;
        private readonly ISalonDeposu _salonDeposu;
        private readonly ICalisanDeposu _calisanDeposu;
        private readonly IKatilimciDeposu _katilimciDeposu;

        public AtolyeServisi(
            IKursDeposu kursDeposu,
            IKayitDeposu kayitDeposu,
            ISalonDeposu salonDeposu,
            ICalisanDeposu calisanDeposu,
            IKatilimciDeposu katilimciDeposu)
        {
            _kursDeposu = kursDeposu;
            _kayitDeposu = kayitDeposu;
            _salonDeposu = salonDeposu;
            _calisanDeposu = calisanDeposu;
            _katilimciDeposu = katilimciDeposu;
        }

        public List<GrupOzeti> GunlukGruplar(DateTime tarih)
        {
            return Ozetle(_kursDeposu.Listele()
                .Where(k => k.Aktif && k.Tarih.Date == tarih.Date)
                .OrderBy(k => k.Baslangic));
        }

        // Bugünden itibaren en yakın aktif kurslar (bugün bitmiş olanlar hariç).
        public List<GrupOzeti> YaklasanKurslar(int adet)
        {
            DateTime simdi = DateTime.Now;
            return Ozetle(_kursDeposu.Listele()
                .Where(k => k.Aktif && k.Tarih.Date.Add(k.Bitis) > simdi)
                .OrderBy(k => k.Tarih)
                .ThenBy(k => k.Baslangic)
                .Take(adet));
        }

        public int BugunkuKursSayisi()
        {
            return _kursDeposu.Listele().Count(k => k.Aktif && k.Tarih.Date == DateTime.Today);
        }

        // Henüz bitmemiş aktif kursların toplam boş yeri.
        public int ToplamBosYer()
        {
            return YaklasanKurslar(int.MaxValue).Sum(g => g.BosYer);
        }

        public List<EgitmenOzeti> EgitmenOzetleri()
        {
            List<Kurs> bugunkuKurslar = _kursDeposu.Listele()
                .Where(k => k.Aktif && k.Tarih.Date == DateTime.Today)
                .ToList();

            return Egitmenler()
                .Select(e => new EgitmenOzeti
                {
                    Id = e.Id,
                    AdSoyad = AdSoyadBul(e),
                    Brans = e.Brans,
                    BugunkuDersSayisi = bugunkuKurslar.Count(k => k.EgitmenId == e.Id),
                    BasHarfler = BasHarfler(e.Ad, e.Soyad)
                })
                .ToList();
        }

        // Bir eğitmenin henüz bitmemiş kursları (eğitmenin ana sayfası için).
        public List<GrupOzeti> EgitmeninYaklasanKurslari(int egitmenId, int adet)
        {
            DateTime simdi = DateTime.Now;
            return Ozetle(_kursDeposu.Listele()
                .Where(k => k.Aktif && k.EgitmenId == egitmenId && k.Tarih.Date.Add(k.Bitis) > simdi)
                .OrderBy(k => k.Tarih)
                .ThenBy(k => k.Baslangic)
                .Take(adet));
        }

        public static string BasHarfler(string ad, string soyad)
        {
            string a = ad.Trim().Length > 0 ? ad.Trim().Substring(0, 1) : "";
            string s = soyad.Trim().Length > 0 ? soyad.Trim().Substring(0, 1) : "";
            return (a + s).ToUpper(new System.Globalization.CultureInfo("tr-TR"));
        }

        private List<GrupOzeti> Ozetle(IEnumerable<Kurs> kurslar)
        {
            List<Kayit> kayitlar = _kayitDeposu.Listele();
            List<Salon> salonlar = _salonDeposu.Listele();
            List<Calisan> calisanlar = _calisanDeposu.Listele();

            return kurslar
                .Select(k => new GrupOzeti
                {
                    KursId = k.Id,
                    Tarih = k.Tarih,
                    KursAdi = k.Ad,
                    Baslangic = k.Baslangic,
                    Bitis = k.Bitis,
                    SalonAdi = salonlar.FirstOrDefault(s => s.Id == k.SalonId)?.Ad ?? "-",
                    EgitmenAdi = AdSoyadBul(calisanlar.FirstOrDefault(c => c.Id == k.EgitmenId)),
                    Kontenjan = k.Kontenjan,
                    KayitliSayisi = kayitlar.Count(r => r.KursId == k.Id && r.Durum == KayitDurumu.Kayitli),
                    BekleyenSayisi = kayitlar.Count(r => r.KursId == k.Id && r.Durum == KayitDurumu.Beklemede),
                    OnayBekleyenSayisi = kayitlar.Count(r => r.KursId == k.Id && r.Durum == KayitDurumu.OnayBekliyor)
                })
                .ToList();
        }

        public List<Calisan> Egitmenler()
        {
            return _calisanDeposu.Listele()
                .Where(c => c.Gorev == "Eğitmen")
                .ToList();
        }

        public List<YoklamaSatiri> YoklamaListesi(int kursId)
        {
            List<Katilimci> katilimcilar = _katilimciDeposu.Listele();

            return _kayitDeposu.Listele()
                .Where(k => k.KursId == kursId && k.Durum == KayitDurumu.Kayitli)
                .Select(k => new YoklamaSatiri
                {
                    KayitId = k.Id,
                    AdSoyad = AdSoyadBul(katilimcilar.FirstOrDefault(p => p.Id == k.KatilimciId)),
                    Katildi = k.Katildi
                })
                .OrderBy(s => s.AdSoyad)
                .ToList();
        }

        public IslemSonucu YoklamaKaydet(int kayitId, bool katildi)
        {
            Kayit? kayit = _kayitDeposu.Listele().FirstOrDefault(k => k.Id == kayitId);
            if (kayit == null)
                return IslemSonucu.Hata("Kayıt bulunamadı.");

            if (kayit.Durum != KayitDurumu.Kayitli)
                return IslemSonucu.Hata("Yoklama sadece kayıtlı katılımcılar için alınabilir.");

            kayit.Katildi = katildi;
            _kayitDeposu.Guncelle(kayit);
            return IslemSonucu.Basari("Yoklama kaydedildi.");
        }

        private static string AdSoyadBul(Kisi? kisi)
        {
            return kisi == null ? "-" : $"{kisi.Ad} {kisi.Soyad}";
        }
    }
}