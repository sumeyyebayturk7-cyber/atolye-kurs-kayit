# Veri Modeli

Uygulamanın verileri okulun MySQL 8.0 sunucusunda, `db_ÖğrenciNumarası` veritabanında tutulur.
Tablolar program ilk bağlandığında kurulur; aynı komutlar `database/kurulum.sql` dosyasındadır.

## Tablolar ve ilişkiler

![Veri modeli](veri-modeli.png)

Çizgi uçlarındaki **1** ve **0..\*** çokluğu gösterir: örneğin bir salonda 0..\* kurs olabilir, her kurs tek (1) salondadır.

Aşağıdaki tablo aynı bilgiyi yazıyla verir.

| Tablo | Anahtar | İlişki (yabancı anahtar) | Ne tutar |
|---|---|---|---|
| `salonlar` | `id` | – | 12 sabit salon; her kurs türü için 2 tane (`kurs_turu`) |
| `calisanlar` | `id` | – | Eğitmen ve çalışanlar (`gorev`, `brans`) |
| `katilimcilar` | `id` | – | Kursa kayıt olan kişiler ve doğum tarihi (18 yaş kuralı) |
| `kurslar` | `id` | `salon_id` → `salonlar.id` (salon 1 – 0..\* kurs), `egitmen_id` → `calisanlar.id` (eğitmen 1 – 0..\* kurs) | Kursun tarihi, saatleri, kontenjanı, saatlik ücreti, aktif/pasif durumu |
| `kayitlar` | `id` | `katilimci_id` → `katilimcilar.id` (katılımcı 1 – 0..\* kayıt), `kurs_id` → `kurslar.id` (kurs 1 – 0..\* kayıt) | Kayıt durumu, yoklama, ödeme ve iade bilgisi |
| `kullanicilar` | `id` | `kisi_id` → katılımcı ya da çalışan (role göre; yönetici için 0) | Giriş hesapları; şifrenin kendisi değil, PBKDF2 özeti ve tuzu |
| `giris_kayitlari` | `id` | `kullanici_id` → `kullanicilar.id` (hesap 1 – 0..\* giriş) | Her başarılı girişin zamanı (istatistik için) |

## Tutarlılık nasıl korunuyor

- **Yabancı anahtarlar:** Kayıt olmayan bir kursa, salona ya da katılımcıya bağlı satır eklenemez.
- **Silme kuralları (iş katmanında):** Kaydı olan kurs silinmez, pasife alınır. İçinde kurs olan salon silinmez. Hesaplar hiç silinmez. Bu yüzden yabancı anahtarlar silme sırasında hata vermez.
- **Kayıt durumu:** `durum` alanı dışarıdan rastgele değiştirilemez. `Kayit` sınıfındaki `OnayVer`, `IptalEt`, `OdemeAl` ve `IadeEt` metotları sadece kurala uygun geçişlere izin verir. Depo sadece sonucu kaydeder.
- **Parametreli sorgular:** Bütün `INSERT`, `UPDATE`, `DELETE` ve `SELECT` komutları `@parametre` kullanır. Kullanıcının yazdığı değer SQL'in içine metin olarak eklenmez.
- **Karakter seti:** Tablolar `utf8mb4` ile kurulur; Türkçe harfler doğru saklanır.

## Hangi sınıf hangi tabloyu kullanıyor

| Tablo | Varlık sınıfı (Entities) | Depo (DAL) |
|---|---|---|
| `salonlar` | `Salon` | `MySqlSalonDeposu` |
| `calisanlar` | `Calisan` (`Kisi`'den türer) | `MySqlCalisanDeposu` |
| `katilimcilar` | `Katilimci` (`Kisi`'den türer) | `MySqlKatilimciDeposu` |
| `kurslar` | `Kurs` | `MySqlKursDeposu` |
| `kayitlar` | `Kayit` | `MySqlKayitDeposu` |
| `kullanicilar` | `Kullanici` | `MySqlKullaniciDeposu` |
| `giris_kayitlari` | `GirisKaydi` | `MySqlGirisKaydiDeposu` |

Her depo `I...Deposu` arayüzünü uygular. Servisler (BLL) sadece arayüzü bilir; bu yüzden aynı servisler hem MySQL depolarıyla hem de veritabanı olmadan deneme için yazılmış bellek depolarıyla çalışır.
