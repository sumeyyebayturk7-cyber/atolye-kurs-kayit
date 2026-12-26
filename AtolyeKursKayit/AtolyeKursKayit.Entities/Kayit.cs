using System;

namespace AtolyeKursKayit.Entities
{
    public class Kayit
    {
        public int Id { get; set; }
        public int KatilimciId { get; set; }
        public int KursId { get; set; }
        public KayitDurumu Durum { get; private set; }
        public DateTime KayitZamani { get; private set; }
        public bool Katildi { get; set; }
        public bool Odendi { get; private set; }
        public decimal OdenenTutar { get; private set; }
        public bool IadeEdildi { get; private set; }
        public DateTime? OdemeZamani { get; private set; }

        public Kayit(int katilimciId, int kursId, KayitDurumu baslangicDurumu)
        {
            KatilimciId = katilimciId;
            KursId = kursId;
            Durum = baslangicDurumu;
            KayitZamani = DateTime.Now;
        }

        public bool YerTeklifEt()
        {
            if (Durum != KayitDurumu.Beklemede)
                return false;

            Durum = KayitDurumu.OnayBekliyor;
            return true;
        }

        public bool OnayVer()
        {
            if (Durum != KayitDurumu.OnayBekliyor)
                return false;

            Durum = KayitDurumu.Kayitli;
            return true;
        }

        public bool OdemeAl(decimal tutar)
        {
            if (Durum != KayitDurumu.Kayitli || Odendi || tutar <= 0)
                return false;

            Odendi = true;
            OdenenTutar = tutar;
            OdemeZamani = DateTime.Now;
            return true;
        }

        public bool IadeEt()
        {
            if (!Odendi || IadeEdildi)
                return false;

            IadeEdildi = true;
            return true;
        }

        public bool IptalEt()
        {
            if (Durum == KayitDurumu.Iptal)
                return false;

            Durum = KayitDurumu.Iptal;
            return true;
        }
    }
}