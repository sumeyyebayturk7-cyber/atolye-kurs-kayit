using System.Collections.Generic;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public interface ISalonDeposu
    {
        void Ekle(Salon salon);
        List<Salon> Listele();
        void Guncelle(Salon salon);
        void Sil(int salonId);
    }
}