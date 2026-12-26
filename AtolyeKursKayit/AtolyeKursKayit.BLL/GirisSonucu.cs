using System;
using AtolyeKursKayit.Entities;

namespace AtolyeKursKayit.BLL
{
    // Giriş denemesinin sonucu. Başarılıysa giren kullanıcıyı ve bir önceki giriş zamanını da taşır.
    public class GirisSonucu
    {
        public bool Basarili { get; }
        public string Mesaj { get; }
        public Kullanici? Kullanici { get; }
        public DateTime? OncekiGiris { get; }

        private GirisSonucu(bool basarili, string mesaj, Kullanici? kullanici, DateTime? oncekiGiris)
        {
            Basarili = basarili;
            Mesaj = mesaj;
            Kullanici = kullanici;
            OncekiGiris = oncekiGiris;
        }

        public static GirisSonucu Basari(Kullanici kullanici, DateTime? oncekiGiris)
        {
            return new GirisSonucu(true, $"Hoş geldiniz, {kullanici.Ad}!", kullanici, oncekiGiris);
        }

        public static GirisSonucu Hata(string mesaj)
        {
            return new GirisSonucu(false, mesaj, null, null);
        }
    }
}
