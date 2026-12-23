using System.Collections.Generic;
using System.Linq;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public class BellekKursDeposu : IKursDeposu
    {
        private static readonly List<Kurs> _kurslar = new List<Kurs>();
        private static int _sonId = 0;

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