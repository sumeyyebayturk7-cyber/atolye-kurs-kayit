using System;
using System.Collections.Generic;
using System.Linq;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public class BellekKursDeposu : IKursDeposu
    {
        // Örnek veri: denemeyi kolaylaştırmak için 3 kurs. Tarihler her açılışta bugüne göre hesaplanır.
        // MySQL'e geçince kaldırılacak.
        private static readonly List<Kurs> _kurslar = new List<Kurs>
        {
            new Kurs { Id = 1, Ad = "Seramik Atölyesi", Tarih = DateTime.Today.AddDays(1), Baslangic = new TimeSpan(10, 0, 0), Bitis = new TimeSpan(12, 0, 0), SalonId = 1, EgitmenId = 1, Kontenjan = 10, SaatlikUcret = 250 },
            new Kurs { Id = 2, Ad = "Suluboya Resim", Tarih = DateTime.Today.AddDays(2), Baslangic = new TimeSpan(14, 0, 0), Bitis = new TimeSpan(17, 0, 0), SalonId = 4, EgitmenId = 2, Kontenjan = 12, SaatlikUcret = 200 },
            new Kurs { Id = 3, Ad = "Takı Tasarımı", Tarih = DateTime.Today.AddDays(3), Baslangic = new TimeSpan(18, 0, 0), Bitis = new TimeSpan(19, 30, 0), SalonId = 5, EgitmenId = 4, Kontenjan = 8, SaatlikUcret = 300 }
        };
        private static int _sonId = 3;

        public void Ekle(Kurs kurs)
        {
            _sonId++;
            kurs.Id = _sonId;
            _kurslar.Add(kurs);
        }

        public List<Kurs> Listele()
        {
            return new List<Kurs>(_kurslar);
        }

        public void Guncelle(Kurs kurs)
        {
            Kurs? mevcut = _kurslar.FirstOrDefault(k => k.Id == kurs.Id);
            if (mevcut != null)
            {
                mevcut.Ad = kurs.Ad;
                mevcut.Tarih = kurs.Tarih;
                mevcut.Baslangic = kurs.Baslangic;
                mevcut.Bitis = kurs.Bitis;
                mevcut.SalonId = kurs.SalonId;
                mevcut.EgitmenId = kurs.EgitmenId;
                mevcut.Kontenjan = kurs.Kontenjan;
                mevcut.Aktif = kurs.Aktif;
                mevcut.SaatlikUcret = kurs.SaatlikUcret;
            }
        }

        public void Sil(int id)
        {
            Kurs? silinecek = _kurslar.FirstOrDefault(k => k.Id == id);
            if (silinecek != null)
            {
                _kurslar.Remove(silinecek);
            }
        }
    }
}