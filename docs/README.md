# Dokümanlar

| Dosya | İçerik |
|---|---|
| [`Proje_Raporu.pdf`](Proje_Raporu.pdf) | Proje raporu: amaç, işlevler, sınıf tasarımı, mimari, veri modeli, iş kuralları, senaryolar, eksikler, kaynaklar |
| [`Proje_Tanitim.mp4`](Proje_Tanitim.mp4) | 90 saniyelik tanıtım videosu |
| [`senaryolar.md`](senaryolar.md) | 9 kullanım senaryosu: başlangıç verisi, adımlar, beklenen ve gerçekleşen sonuç |
| [`veri-modeli.md`](veri-modeli.md) | Tablolar, anahtarlar, ilişkiler (şema) ve tutarlılık kuralları |
| [`uml/sinif-diyagrami.drawio`](uml/sinif-diyagrami.drawio) | UML sınıf diyagramı (Sayfa-1: kurs ve kayıt sınıfları, Sayfa-2: hesaplar). draw.io (diagrams.net) ile açılır. |
| [`../database/kurulum.sql`](../database/kurulum.sql) | Tabloları kuran betik ve sabit veriler (12 salon, 6 personel) |
| [`../database/ornek-veri.sql`](../database/ornek-veri.sql) | Kişisel bilgi içermeyen örnek kurslar |

Onaylı kapsam, kapsam dışı bırakılanlar, katkı özeti ve kaynaklar ana [`README.md`](../README.md) dosyasındadır.

## Bilinen eksikler

- Ödeme gerçek değildir; sadece tutar, ödeme ve iade bilgisi kaydedilir.
- Yönetici hesabı tektir ve şifresini değiştirme ekranı yoktur.
- Veritabanı bağlantı bilgileri her açılışta yeniden girilir (bilerek hiçbir yere kaydedilmez).
- Okul dışından bağlanmak için üniversitenin VPN'i gerekir.
- Bir işlem sırasında bağlantı koparsa uygulama kapanmaz, ama o işlem kaydedilmemiş olabilir; liste yenilenip kontrol edilmelidir.
