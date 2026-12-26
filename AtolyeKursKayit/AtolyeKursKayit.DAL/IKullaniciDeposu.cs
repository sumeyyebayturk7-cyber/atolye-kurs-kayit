using System.Collections.Generic;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public interface IKullaniciDeposu
    {
        void Ekle(Kullanici kullanici);
        List<Kullanici> Listele();
        void Guncelle(Kullanici kullanici);
    }
}
