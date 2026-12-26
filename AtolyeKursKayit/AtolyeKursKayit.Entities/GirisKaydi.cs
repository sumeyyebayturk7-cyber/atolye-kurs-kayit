using System;

namespace AtolyeKursKayit.Entities
{
    // Her başarılı girişte bir kayıt tutulur. İstatistik ekranındaki günlük giriş grafiği bunlardan hesaplanır.
    public class GirisKaydi
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public DateTime Zaman { get; set; } = DateTime.Now;
    }
}
