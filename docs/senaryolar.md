# Kullanım Senaryoları ve Sonuçları

Yönergeye göre başarılı ve başarısız işlemleri kapsayan senaryolar. Her senaryoda başlangıç verisi, adımlar, beklenen sonuç ve gerçekleşen sonuç yazılıdır. Reddedilen işlemlerden sonra veritabanının değişmediği ayrıca kontrol edildi.

**Nasıl denendi**

1. **Otomatik deneme (yerel MySQL):** Aynı tablolarla kurulmuş boş bir MySQL (MariaDB 10.11) veritabanında, servis katmanı üzerinden çalıştırıldı. Her reddedilen işlemden sonra ilgili tablonun satır sayısına bakıldı.
2. **Programdan deneme:** Senaryo 2–7, her ekran eklenirken ekip tarafından programın ekranlarından denendi (veritabanı bağlantısından önce, bellek depolarıyla). İş kuralları BLL'de olduğu için depo değişince davranış değişmez. Okulun MySQL 8.0 sunucusunda (VPN ile) programdan da denendi: Senaryo 1 (28.12.2026); Senaryo 2, 3, 4 (28.12.2026); Senaryo 5, 8, 9 (01.01.2027).

**Başlangıç:** `database/kurulum.sql` (12 salon, 6 personel) ve `database/ornek-veri.sql` (5 örnek kurs). Program ilk bağlantıda tabloları kendisi de kurar.

## Özet

| No | Senaryo | Tür | Otomatik deneme | Programdan deneme |
|---|---|---|---|---|
| 1 | Veritabanı bağlantısı ve kalıcılık | Başarılı + başarısız | ✅ | ✅ |
| 2 | 18 yaş kuralıyla katılımcı kaydı | Başarısız + başarılı | ✅ | ✅ |
| 3 | Aynı salonda çakışan kurs | Başarılı + başarısız | ✅ | ✅ |
| 4 | Kursa kayıt, ödeme ve çakışan kayıt | Başarılı + başarısız | ✅ | ✅ |
| 5 | Kontenjan, bekleme listesi, iptal ve iade | Başarılı | ✅ | ✅ |
| 6 | Kaydı olan kursu silme, pasife alma | Başarısız + başarılı | ✅ | ✅ |
| 7 | Yanlış şifreyle giriş | Başarısız + başarılı | ✅ | ✅ |
| 8 | Program açıkken bağlantının kopması | Başarısız | ✅ | ✅ |
| 9 | Geçmiş tarihli kurs ve kayıt | Başarısız + başarılı | ✅ | ✅ |

---

## Senaryo 1: Veritabanı bağlantısı ve kalıcılık

- **Başlangıç verisi:** Boş `db_...` veritabanı.
- **Adımlar:**
  1. Programı açın. Bağlantı ekranında MySQL şifresini yanlış yazıp **Bağlan**'a basın.
  2. Doğru şifreyle **Bağlan**'a basın.
  3. Yönetici hesabını oluşturun, giriş yapın, bir kurs ekleyin.
  4. Programı kapatıp açın ve yeniden bağlanın.
- **Beklenen sonuç:**
  1. "Kullanıcı adı (öğrenci numarası) ya da şifre yanlış." uyarısı; program açılmaz.
  2. Bağlanılır; tablolar kurulur, 12 salon ve 6 personel eklenir.
  4. Yönetici ekranı tekrar çıkmaz; eklenen kurs listede durur.
- **Gerçekleşen sonuç:**
  - Otomatik: 1. adımda beklenen uyarı geldi. 2. adımda "Veritabanına bağlanıldı." mesajı geldi; `salonlar` = 12, `calisanlar` = 6. Program kapatılıp açıldıktan sonra yönetici, kurs ve kayıtlar okundu.
  - Programdan (28.12.2026, okul sunucusu): Bağlanıldı. Yönetici oluşturulup kurs eklendi. Program kapatılıp açılınca yönetici ekranı çıkmadı, kurs listede duruyordu.

## Senaryo 2: 18 yaş kuralıyla katılımcı kaydı

- **Başlangıç verisi:** Senaryo 1'den sonraki veritabanı.
- **Adımlar:**
  1. Açılış ekranında **Kayıt ol**. Doğum tarihi bugünden 17 yıl önce olan bir kişiyle kayıt olmayı deneyin.
  2. 18 yaşından büyük bir kişiyle kayıt olun.
- **Beklenen sonuç:**
  1. "18 yaşından küçükler atölyeye kaydedilemez." uyarısı. `katilimcilar` ve `kullanicilar` tablolarına satır eklenmez.
  2. "Hesabınız oluşturuldu. Şimdi giriş yapabilirsiniz."
- **Gerçekleşen sonuç:**
  - Otomatik: 1. adımda beklenen uyarı geldi; `katilimcilar` = 0, `kullanicilar` = 1 (sadece yönetici), yani tabloya bir şey eklenmedi. 2. adımda hesap açıldı.
  - Programdan (28.12.2026, okul sunucusu): Ekranda beklenen mesaj görüldü.

## Senaryo 3: Aynı salonda çakışan kurs

- **Başlangıç verisi:** Bir yönetici ya da eğitmen hesabı.
- **Adımlar:**
  1. **Kurs yönetimi**'nde Seramik Atölyesi, 3 gün sonrası, 10:00–12:00, Seramik Salonu 1, Elif Demir, kontenjan 1, saatlik ücret 150 ile **Ekle**.
  2. Aynı gün, 11:00–13:00, yine Seramik Salonu 1 ile ikinci bir kurs eklemeyi deneyin.
- **Beklenen sonuç:**
  1. "Kurs eklendi."
  2. "Bu salonda aynı saatte "Seramik Atölyesi" kursu var." `kurslar` tablosu değişmez.
- **Gerçekleşen sonuç:**
  - Otomatik: 1. adım eklendi. 2. adımda beklenen uyarı geldi; `kurslar` = 1 olarak kaldı. Ayrıca Takı Tasarımı kursunu Seramik Salonu 1'e koyma denemesi de "sadece Seramik Atölyesi kursları içindir" uyarısıyla reddedildi (ekranda salon listesi zaten türe göre süzülür).
  - Programdan (28.12.2026, okul sunucusu): Ekranda beklenen mesaj görüldü.

## Senaryo 4: Kursa kayıt, ödeme ve çakışan kayıt

- **Başlangıç verisi:** Senaryo 3'teki Seramik kursu (10:00–12:00) ve aynı gün 11:00–13:00 saatlerinde Takı Salonu 1'de bir Takı Tasarımı kursu (Ayşe Yılmaz; **Kurs yönetimi**'nden eklenir). Senaryo 2'deki katılımcı.
- **Adımlar:**
  1. Katılımcıyla giriş yapın. **Kurslar**'dan Seramik kursunu seçip **Kayıt ol**; ödeme onayında tutarı görüp onaylayın.
  2. Aynı katılımcıyla saati çakışan Takı Tasarımı kursuna kayıt olmayı deneyin.
- **Beklenen sonuç:**
  1. "Kursa kaydınız yapıldı. Ödenen tutar: 300 TL." (2 saat × 150 TL)
  2. "Bu saatte "Seramik Atölyesi" kursunuz var. Saatleri çakışan iki kursa kayıt olamazsınız." `kayitlar` tablosuna satır eklenmez.
- **Gerçekleşen sonuç:**
  - Otomatik: 1. adımda 300 TL ödenerek kayıt yapıldı. 2. adımda beklenen uyarı geldi; katılımcının kayıt sayısı 1 olarak kaldı.
  - Programdan (28.12.2026, okul sunucusu): Ekranda beklenen mesaj görüldü.

## Senaryo 5: Kontenjan, bekleme listesi, iptal ve iade

- **Başlangıç verisi:** Senaryo 4'teki Seramik kursu (kontenjan 1, dolu). İkinci bir katılımcı hesabı.
- **Adımlar:**
  1. İkinci katılımcıyla aynı kursa kayıt olun.
  2. Birinci katılımcıyla **Kayıtlarım**'dan kaydı **Kaydı iptal et**.
  3. İkinci katılımcıyla **Kayıtlarım**'a girip yer teklifini **Katılıyorum** ile kabul edin.
- **Beklenen sonuç:**
  1. "Kontenjan dolu. Bekleme listesine alındınız. Yer açılınca ödeme yapacaksınız."
  2. "Kaydınız iptal edildi. Ödediğiniz 300 TL iade edildi." Yer, bekleme listesindeki ilk kişiye teklif edilir.
  3. "Katılımınız onaylandı. Kursa kaydınız yapıldı. Ödenen tutar: 300 TL."
- **Gerçekleşen sonuç:**
  - Otomatik: 1. adımda bekleme listesine alındı. 2. adımda 300 TL iade edildi ve ikinci katılımcının durumu "Onay bekliyor" oldu. 3. adımda ödeme alındı; ödenmiş ve iade edilmemiş kayıt sayısı 1.
  - Programdan (01.01.2027, okul sunucusu): 5 Ocak tarihli, kontenjanı 1 olan kursla denendi; bekleme, 200 TL iade ve yer teklifinin kabulü beklendiği gibi çalıştı.

## Senaryo 6: Kaydı olan kursu silme, pasife alma

- **Başlangıç verisi:** Senaryo 5'teki, kaydı olan Seramik kursu.
- **Adımlar:**
  1. **Kurs yönetimi**'nde kursu seçip **Sil**.
  2. Aynı kursu **Pasife al**.
  3. Bir katılımcıyla bu kursa kayıt olmayı deneyin.
- **Beklenen sonuç:**
  1. "Bu kursa ait kayıt olduğu için kurs silinemez. Bunun yerine pasife alabilirsiniz." Kurs ve kayıtları silinmez.
  2. "Kurs pasife alındı."
  3. Pasif kursa kayıt yapılamaz ("Bu kurs aktif değil, kayıt yapılamaz.").
- **Gerçekleşen sonuç:**
  - Otomatik: 1. adımda beklenen uyarı geldi; `kurslar` tablosundaki satır sayısı değişmedi. 2. adımda `aktif` = 0 oldu. 3. adımda kayıt reddedildi.
  - Programdan: Ekranda beklenen mesaj görüldü (geliştirme sırasında denendi).

## Senaryo 7: Yanlış şifreyle giriş

- **Başlangıç verisi:** Senaryo 2'deki katılımcı hesabı.
- **Adımlar:**
  1. **Giriş yap**'ta doğru ad ve soyadla yanlış şifre yazın.
  2. Doğru şifreyle giriş yapın (ad ve soyad küçük harfle yazılabilir).
- **Beklenen sonuç:**
  1. "Ad, soyad ya da şifre hatalı." `giris_kayitlari` tablosuna satır eklenmez.
  2. Ana sayfa açılır; `giris_kayitlari` tablosuna bir satır eklenir.
- **Gerçekleşen sonuç:**
  - Otomatik: 1. adımda beklenen uyarı geldi; `giris_kayitlari` = 0. 2. adımda giriş yapıldı; `giris_kayitlari` = 1.
  - Programdan: Ekranda beklenen mesaj görüldü (geliştirme sırasında denendi).

## Senaryo 8: Program açıkken bağlantının kopması

- **Başlangıç verisi:** Herhangi bir veritabanı; program bağlanmış ve açık.
- **Adımlar:**
  1. Program açıkken VPN bağlantısını kesin.
  2. 5 saniye bekleyip bir ekran açın ya da bir işlem yapın (örneğin **Kurslar**).
  3. VPN'i tekrar bağlayıp işlemi yeniden yapın.
- **Beklenen sonuç:**
  2. Program kapanmaz; "Veritabanına ulaşılamadı. İnternet ve VPN bağlantınızı kontrol edip işlemi tekrar deneyin." uyarısı çıkar.
  3. İşlem normal şekilde yapılır.
- **Gerçekleşen sonuç:**
  - Otomatik: Bağlandıktan sonra yerel MySQL sunucusu durduruldu; bir sonraki okumada beklenen uyarı metni üretildi.
  - Programdan (01.01.2027, okul sunucusu): Program açıkken VPN kesildi; Kurslar'a tıklanınca birkaç saniye içinde uyarı çıktı, program kapanmadı. VPN bağlanınca liste normal açıldı.

## Senaryo 9: Geçmiş tarihli kurs ve kayıt

- **Başlangıç verisi:** Yönetici hesabı ve bir katılımcı hesabı.
- **Adımlar:**
  1. **Kurs yönetimi**'nde dünün tarihiyle bir kurs eklemeyi deneyin.
  2. Aynı kursu yarının tarihiyle ekleyin.
  3. Tarihi geçmiş bir kursa katılımcıyla kayıt olmayı deneyin.
- **Beklenen sonuç:**
  1. "Geçmiş bir tarihe ya da saati geçmiş bir kurs eklenemez." `kurslar` tablosu değişmez.
  2. "Kurs eklendi."
  3. "Bu kurs başladı ya da tarihi geçti, kayıt yapılamaz." `kayitlar` tablosu değişmez.
- **Gerçekleşen sonuç:**
  - Otomatik: 1. ve 3. adımlar beklenen mesajlarla reddedildi, 2. adım eklendi. Kursun tarihini geçmişe alan güncelleme de reddedildi; sadece kontenjanı değiştiren güncelleme kabul edildi.
  - Programdan (01.01.2027, okul sunucusu): 31.12.2026 tarihli kurs eklenmek istendi; beklenen uyarı çıktı ve kurs eklenmedi.

---

**Veritabanında kontrol:** phpMyAdmin'de soldan `db_...` → ilgili tablo → **Gözat** ile satırlar görülebilir.
