using System;

namespace AtolyeKursKayit.Entities
{
    public class Katilimci : Kisi
    {
        public DateTime DogumTarihi { get; set; }

        public int YasHesapla()
        {
            DateTime bugun = DateTime.Today;
            int yas = bugun.Year - DogumTarihi.Year;

            if (DogumTarihi.Date > bugun.AddYears(-yas))
            {
                yas--;
            }

            return yas;
        }
    }
}