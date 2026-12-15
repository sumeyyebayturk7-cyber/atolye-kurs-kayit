using System.Collections.Generic;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.DAL
{
    public interface IKatilimciDeposu
    {
        void Ekle(Katilimci katilimci);
        List<Katilimci> Listele();
    }
}