using System.Collections.Generic;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public interface IGirisKaydiDeposu
    {
        void Ekle(GirisKaydi kayit);
        List<GirisKaydi> Listele();
    }
}
