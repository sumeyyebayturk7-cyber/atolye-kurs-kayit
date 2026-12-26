using System;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.BLL
{
    // Ana sayfadaki "Son girişler" listesinin bir satırı (sadece yönetici görür).
    public class GirisSatiri
    {
        public string AdSoyad { get; set; } = "";
        public string BasHarfler { get; set; } = "";
        public Rol Rol { get; set; }
        public DateTime Zaman { get; set; }
    }
}
