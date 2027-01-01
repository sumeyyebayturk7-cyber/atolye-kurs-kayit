namespace AtolyeKursKayit.DAL
{
    // Okulun sunucusuna VPN üzerinden her sorgu zaman alır. Bir ekran açılırken aynı tablo birçok kez okunur;
    // bu sınıf tablonun listesini birkaç saniye hatırlar, böylece ekranlar donmadan açılır.
    // Ekleme, güncelleme ve silmede liste hemen unutulur; bir sonraki okuma yine veritabanından yapılır.
    // Hatırlanan nesneler dışarı verilmez, her seferinde kopyaları verilir; böylece bir ekranın nesne üzerinde
    // yaptığı (kaydedilmemiş) değişiklik hatırlanan listeyi bozmaz.
    public sealed class KisaOnbellek<T>
    {
        private readonly Func<T, T> _kopyala;

        public KisaOnbellek(Func<T, T> kopyala)
        {
            _kopyala = kopyala;
        }

        private static readonly TimeSpan Sure = TimeSpan.FromSeconds(5);

        private List<T>? _liste;
        private DateTime _alinmaZamani;

        public List<T> Al(Func<List<T>> veritabanindanOku)
        {
            if (_liste == null || DateTime.UtcNow - _alinmaZamani > Sure)
            {
                _liste = veritabanindanOku();
                _alinmaZamani = DateTime.UtcNow;
            }

            return _liste.Select(_kopyala).ToList();
        }

        public void Temizle()
        {
            _liste = null;
        }
    }
}
