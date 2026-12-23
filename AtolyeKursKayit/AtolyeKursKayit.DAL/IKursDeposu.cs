using System.Collections.Generic;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public interface IKursDeposu
    {
        void Ekle(Kurs kurs);
        List<Kurs> Listele();
        void Guncelle(Kurs kurs);
        void Sil(int id);




    }
}