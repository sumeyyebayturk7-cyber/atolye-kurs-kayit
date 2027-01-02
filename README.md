# Atölye ve Kısa Kurs Kayıt Sistemi

> **Teslim dosyaları**
> - 📄 Proje raporu: [docs/Proje_Raporu.pdf](docs/Proje_Raporu.pdf)
> - 🎬 Tanıtım videosu (90 sn): [docs/Proje_Tanitim.mp4](docs/Proje_Tanitim.mp4)
> - 🧪 Senaryolar ve sonuçları: [docs/senaryolar.md](docs/senaryolar.md) · Veri modeli: [docs/veri-modeli.md](docs/veri-modeli.md)
> - 🗄️ Veritabanı betikleri: [database/](database/)

Nesne Yönelimli Programlama (IYZ2209) dersi dönem projesi — G23

## Amaç

Gündelik hayatın koşuşturmasında olan yetişkinlerin, atölyedeki kurslara
belirli bir gün için ekran üzerinden kolayca kayıt olmasını sağlayan bir
masaüstü uygulaması. Atölye çalışanları, gelecek kişi sayısına göre
hazırlık yapabilecek.

## Grup Üyeleri

| Ad Soyad | GitHub |
|---|---|
| Şeyma Ural | @seymaurallybs |
| Sümeyye Baytürk | @sumeyyebayturk7-cyber |

## Proje Panosu

https://github.com/users/sumeyyebayturk7-cyber/projects/1

## Kullanılan Teknolojiler

- C# / .NET 10.0, Windows Forms
- MySQL 8.0 (okulun sunucusu)
- Bağımlılık: `MySqlConnector` 2.6.1 (NuGet; DAL projesinde, derlemede kendiliğinden indirilir)

## Katmanlı Yapı

| Katman | Proje | Görevi |
|---|---|---|
| Varlıklar | `AtolyeKursKayit.Entities` | Kisi, Katilimci, Calisan, Kurs, Salon, Kayit, Kullanici, GirisKaydi, Rol, KayitDurumu, KursTurleri |
| Veri erişimi | `AtolyeKursKayit.DAL` | `I...Deposu` arayüzleri, MySQL depoları (`MySql...Deposu`) ve veritabanı olmadan deneme için bellek depoları (`Bellek...Deposu`) |
| İş kuralları | `AtolyeKursKayit.BLL` | Servisler (Kurs, Kayit, Katilimci, Salon, Atolye, Hesap, Istatistik); her işlem `IslemSonucu` döndürür |
| Arayüz | `AtolyeKursKayit.UI` | Windows Forms ekranları; servislere `Servisler` nesnesi üzerinden ulaşır, DAL'a doğrudan erişmez |

Servisler sadece `I...Deposu` arayüzlerini bilir. Hangi depoyla çalışılacağını `Servisler` sınıfı seçer: programda MySQL depoları kullanılır, iş kuralları depodan bağımsızdır.

Proje raporu: [docs/Proje_Raporu.pdf](docs/Proje_Raporu.pdf). Tanıtım videosu: [docs/Proje_Tanitim.mp4](docs/Proje_Tanitim.mp4).

UML sınıf diyagramı: `docs/uml/sinif-diyagrami.drawio` (Sayfa-1: kurs ve kayıt sınıfları, Sayfa-2: hesaplar). Veri modeli (tablolar ve ilişkiler): `docs/veri-modeli.md`.

## Temel Özellikler

- Katılımcı kaydı; 18 yaşından küçükler kaydedilemez.
- Kurs ekleme, güncelleme, pasife alma ve silme (kaydı olan kurs silinemez, pasife alınır).
- Aynı salonda ya da aynı eğitmende saatleri çakışan iki kurs olamaz.
- Katılımcı saatleri çakışan iki kursa kayıt olamaz.
- Geçmiş bir tarihe kurs eklenemez; başlamış ya da tarihi geçmiş kursa kayıt olunamaz.
- Kontenjan doluysa bekleme listesine alınma; yer açılınca sıradakine yer teklif edilmesi, kabul ya da red.
- Günlük atölye grupları: kurs, salon, eğitmen, kayıtlı, bekleyen ve boş yer sayıları.
- Yoklama: kayıtlı katılımcılar için "Geldi / Gelmedi".

## Ek Özellikler

Proje tanımındaki özelliklerin üzerine, ekip kararıyla sonradan eklendi:

- **Hesaplar ve roller:** Katılımcı, Eğitmen, Çalışan, Yönetici. Giriş ad, soyad ve şifreyle yapılır; ekranlar role göre açılır.
- **Tek yönetici:** Yönetici yalnızca hiç yönetici yokken (ilk açılışta) oluşturulabilir.
- **Şifre güvenliği:** Şifreler düz yazı olarak saklanmaz; her hesap için rastgele bir tuz üretilir, şifre PBKDF2 (SHA-256, 100.000 tekrar) ile özetlenir ve sadece özet saklanır.
- **Hesaplar silinmez.** Eğitmen ve çalışan hesaplarını yönetici açar.
- **Ana sayfa:** role göre değişen sol menü, giriş yapan kişi ve rol rozeti, bilgi kartları, bugünün programı ya da yaklaşan kurslar, eğitmenler, son girişler (sadece yönetici).
- **Sabit salonlar:** her kurs türü için 2 salon (toplam 12); kurs sadece kendi türünün salonuna konabilir.
- **Kurs ücreti ve ödeme:** saatlik ücret; ödenecek tutar = süre × saatlik ücret. Yer kesinleşince ödeme alınır, kurs başlamadan iptal edilirse iade edilir. Gerçek para alınmaz, sadece kayıt tutulur.
- **İstatistik (role göre):**
  - Yönetici: toplam kâr, haftalık kâr, aktif kullanıcı, iptaller, son 7 gün giriş yapan / eğitime katılan grafiği, doluluk halkası ve pastaları.
  - Katılımcı: doluluk ve hatırlatıcılar (yer teklifi, bekleme sırası, yaklaşan kurslar).
  - Eğitmen: bugünkü doluluk ve yoklama durumu.
  - Çalışan: bugün ve önümüzdeki 7 gün kaç kişi geleceği (isim görmeden, hazırlık için).
- **Görünüm:** koyu tema; grafikler `Graphics` ile çizildi (`Grafikler.cs`), renklerde 60-30-10 kuralı.

## Kullanım Senaryoları

Adımları, beklenen ve gerçekleşen sonuçlarıyla başarılı ve başarısız senaryolar: `docs/senaryolar.md`. Kısaca:

1. **İlk açılış:** Program ilk kez açıldığında yönetici hesabı oluşturulur. Sonra açılış ekranından giriş yapılır ya da kayıt olunur.
2. **Kayıt ve kurs seçimi:** Katılımcı ad, soyad, doğum tarihi ve şifreyle hesap açar, giriş yapar, **Kurslar**'dan bir kurs seçer, ödeme onayını görür ve onaylar.
3. **Bekleme listesi:** Kontenjan doluysa katılımcı bekleme listesine alınır. Bir kayıt iptal edilince sıradakine yer teklif edilir; katılımcı **Kayıtlarım**'dan kabul ederse ödeme o an alınır.
4. **İptal ve iade:** Katılımcı kurs başlamadan kaydını iptal ederse ücreti iade edilir ve yer bekleme listesindeki kişiye teklif edilir.
5. **Kurs yönetimi ve yoklama:** Eğitmen kurs ekler (tür, tarih, saat, salon, eğitmen, kontenjan, saatlik ücret), atölye gruplarını görür ve yoklama alır.
6. **Yönetim ve hazırlık:** Yönetici **Kullanıcılar**'dan eğitmen ve çalışan hesabı açar, **İstatistik**'te kârı ve doluluğu izler. Çalışan, gelecek kişi sayısına göre hazırlık yapar.

## Kapsam Dışı

- Gerçek ödeme (kart, banka) yoktur; ödeme sadece kayıt olarak tutulur.
- E-posta, SMS ya da anlık bildirim gönderilmez; hatırlatıcılar uygulama içinde görünür.
- Şifre sıfırlama ve hesap silme yoktur.
- Tek atölye için tasarlanmıştır; birden çok şube yoktur.

## Çalıştırma

1. Okul dışındaysanız üniversitenin VPN bağlantısını açın (sunucu üniversite iç ağındadır).
2. `AtolyeKursKayit/AtolyeKursKayit.slnx` dosyasını Visual Studio ile açın. `MySqlConnector` paketi derlemede kendiliğinden indirilir.
3. Başlangıç projesi `AtolyeKursKayit.UI` olmalı.
4. **Derle → Çözümü Yeniden Derle**, sonra çalıştırın.
5. Açılan **Veritabanı bağlantısı** ekranında öğrenci numarasını ve MySQL şifresini girip **Bağlan**'a basın. Sunucu ve port hazır gelir; veritabanı adı `db_` + öğrenci numarası olarak kendiliğinden dolar.
6. İlk açılışta yönetici hesabını oluşturun.

Notlar:
- Bağlantı bilgileri koda ya da bir dosyaya yazılmaz; sadece program açıkken bellekte tutulur. Sorgularda parametre kullanılır.
- Tablolar ilk bağlantıda program tarafından kurulur ve 12 salon ile 6 personel (4 eğitmen, 2 çalışan; isimler uydurmadır) eklenir. Aynı komutlar `database/kurulum.sql` dosyasında da vardır.
- Boş bir veritabanına elle kurmak için phpMyAdmin'de `db_...` veritabanını seçip **SQL** sekmesinde önce `database/kurulum.sql`, sonra isterseniz `database/ornek-veri.sql` (kişisel bilgi içermeyen 5 örnek kurs) çalıştırılır.
- Veriler kalıcıdır; yönetici ekranı sadece ilk açılışta çıkar.
- Program çalışırken bağlantı koparsa (örneğin VPN kapanırsa) uygulama kapanmaz, uyarı gösterir. Ekranların VPN üzerinden hızlı açılması için okunan listeler 5 saniye hatırlanır; ekleme, güncelleme ve silmede hemen yenilenir.

## Katkı Özeti

İş, iki üye arasında yaklaşık eşit bölüşülmüştür.

| Kişi | Katkılar |
|---|---|
| Şeyma Ural | Katılımcı tarafı ekranları (katılımcı girişi, kurs listesi, kayıtlarım): yapay zekâ desteğiyle kodlama, projeye ekleme, deneme ve temalarının uygulanması. Ek özellikler için issue'ların açılması; PR'ların incelenmesi, onaylanması ve birleştirilmesi. |
| Sümeyye Baytürk | Çalışan tarafı ekranları (salonlar, kurslar, atölye grupları, yoklama): yapay zekâ desteğiyle kodlama, projeye ekleme, deneme ve temalarının uygulanması. Depo ve proje panosunun kurulumu, tema görsellerinin eklenmesi, ek özellik PR'larının açılması. |
| Birlikte | Proje kapsamı ve ek özelliklerin (giriş sistemi, roller, ödeme, istatistik, çalışan rolü) kararları, ekran tasarımlarının seçilmesi, programın denenmesi, UML ve belgelerin kontrolü. Her biri işin yaklaşık yarısını üstlenmiştir. |

## Kaynaklar ve Yapay Zekâ Kullanımı

- Ders slaytları ve dersin MySQL bağlantı rehberi.
- Microsoft .NET ve Windows Forms belgeleri.
- **Yapay zekâ:** Bu projede Anthropic'in **Claude** yapay zekâ asistanından yardım alınmıştır. Claude; kodun önemli bir bölümünü yazmış, ekran tasarımlarını ve tema görsellerini hazırlamış, GitHub iş akışını adım adım anlatmıştır. Ek özelliklerin kodu Claude tarafından doğrudan depoya gönderilmiştir; bu commit'ler GitHub geçmişinde **"Claude (yapay zekâ)"** adıyla, PR'lar "with Claude" ibaresiyle görünür. Özelliklerle ilgili kararlar, programın denenmesi ve PR'ların onaylanması ekip üyeleri tarafından yapılmıştır.
