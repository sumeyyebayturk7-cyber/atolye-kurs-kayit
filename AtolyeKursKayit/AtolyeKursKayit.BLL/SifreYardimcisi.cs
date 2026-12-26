using System;
using System.Security.Cryptography;

namespace AtolyeKursKayit.BLL
{
    // Şifreler hiçbir zaman olduğu gibi saklanmaz.
    // 1) Her hesap için rastgele bir "tuz" üretilir.
    // 2) Şifre + tuz, PBKDF2 yöntemiyle 100.000 kez karıştırılarak bir "özet" çıkarılır.
    // 3) Depoda sadece tuz ve özet durur. Girişte aynı işlem tekrarlanır ve özetler karşılaştırılır.
    internal static class SifreYardimcisi
    {
        private const int TuzUzunlugu = 16;
        private const int OzetUzunlugu = 32;
        private const int TekrarSayisi = 100_000;

        public static string TuzUret()
        {
            byte[] tuz = RandomNumberGenerator.GetBytes(TuzUzunlugu);
            return Convert.ToBase64String(tuz);
        }

        public static string OzetCikar(string sifre, string tuz)
        {
            byte[] ozet = Rfc2898DeriveBytes.Pbkdf2(
                sifre,
                Convert.FromBase64String(tuz),
                TekrarSayisi,
                HashAlgorithmName.SHA256,
                OzetUzunlugu);
            return Convert.ToBase64String(ozet);
        }

        public static bool Dogrula(string sifre, string tuz, string kayitliOzet)
        {
            byte[] yeni = Convert.FromBase64String(OzetCikar(sifre, tuz));
            byte[] eski = Convert.FromBase64String(kayitliOzet);
            return CryptographicOperations.FixedTimeEquals(yeni, eski);
        }
    }
}
