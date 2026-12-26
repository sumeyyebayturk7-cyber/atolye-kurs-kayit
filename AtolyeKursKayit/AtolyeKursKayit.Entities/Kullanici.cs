using System;

namespace AtolyeKursKayit.Entities
{
    // Uygulamaya giriş yapan hesap. Şifrenin kendisi değil, şifrelenmiş hali (özeti) saklanır.
    public class Kullanici
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string SifreOzeti { get; set; } = "";
        public string Tuz { get; set; } = "";
        public Rol Rol { get; set; }

        // Katılımcı hesabı için Katilimci.Id, eğitmen hesabı için Calisan.Id. Yönetici için 0.
        public int KisiId { get; set; }

        public DateTime KayitZamani { get; set; } = DateTime.Now;
        public DateTime? SonGiris { get; set; }

        public string AdSoyad()
        {
            return $"{Ad} {Soyad}";
        }
    }
}
