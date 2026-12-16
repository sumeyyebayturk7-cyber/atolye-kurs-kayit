using System.Collections.Generic;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public interface IKayitDeposu
    {
        void Ekle(Kayit kayit);
        List<Kayit> Listele();
        void Guncelle(Kayit kayit);
    }
}