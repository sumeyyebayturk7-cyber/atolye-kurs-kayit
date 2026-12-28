# Veri Modeli

Uygulamanın verileri okulun MySQL 8.0 sunucusunda, `db_ÖğrenciNumarası` veritabanında tutulur.
Tablolar program ilk bağlandığında kurulur; aynı komutlar `database/kurulum.sql` dosyasındadır.

## Tablolar ve ilişkiler

```mermaid
erDiagram
    salonlar ||--o{ kurslar : "kurs bir salonda yapılır"
    calisanlar ||--o{ kurslar : "eğitmen kursu verir"
    kurslar ||--o{ kayitlar : "kursa kayıtlar"
    katilimcilar ||--o{ kayitlar : "katılımcının kayıtları"
    kullanicilar ||--o{ giris_kayitlari : "hesabın girişleri"
    katilimcilar |o--o| kullanicilar : "kisi_id (rol = Katılımcı)"
    calisanlar |o--o| kullanicilar : "kisi_id (rol = Eğitmen / Çalışan)"

    salonlar {
        INT id PK
        VARCHAR ad
        VARCHAR kurs_turu
    }
    calisanlar {
        INT id PK
        VARCHAR ad
        VARCHAR soyad
        VARCHAR gorev "Eğitmen / Çalışan"
        VARCHAR brans
    }
    katilimcilar {
        INT id PK
        VARCHAR ad
        VARCHAR soyad
        DATE dogum_tarihi
    }
    kurslar {
        INT id PK
        VARCHAR ad "kurs türü"
        DATE tarih
        TIME baslangic
        TIME bitis
        INT salon_id FK
        INT egitmen_id FK
        INT kontenjan
        TINYINT aktif
        INT saatlik_ucret
    }
    kayitlar {
        INT id PK
        INT katilimci_id FK
        INT kurs_id FK
        INT durum "0 Kayıtlı, 1 Beklemede, 2 Onay bekliyor, 3 İptal"
        DATETIME kayit_zamani
        TINYINT katildi
        TINYINT odendi
        DECIMAL odenen_tutar
        TINYINT iade_edildi
        DATETIME odeme_zamani
    }
    kullanicilar {
        INT id PK
        VARCHAR ad
        VARCHAR soyad
        VARCHAR sifre_ozeti
        VARCHAR tuz
        INT rol "0 Katılımcı, 1 Eğitmen, 2 Yönetici, 3 Çalışan"
        INT kisi_id
        DATETIME kayit_zamani
        DATETIME son_giris
    }
    giris_kayitlari {
        INT id PK
        INT kullanici_id FK
        DATETIME zaman
    }
```

GitHub bu şemayı sayfada çizer. Visual Studio'da ya da düz metin olarak açıldığında aşağıdaki tablo aynı bilgiyi verir.

| Tablo | Anahtar | İlişki (yabancı anahtar) | Ne tutar |
|---|---|---|---|
| `salonlar` | `id` | – | 12 sabit salon; her kurs türü için 2 tane (`kurs_turu`) |
| `calisanlar` | `id` | – | Eğitmen ve çalışanlar (`gorev`, `brans`) |
| `katilimcilar` | `id` | – | Kursa kayıt olan kişiler ve doğum tarihi (18 yaş kuralı) |
| `kurslar` | `id` | `salon_id` → `salonlar.id`, `egitmen_id` → `calisanlar.id` | Kursun tarihi, saatleri, kontenjanı, saatlik ücreti, aktif/pasif durumu |
| `kayitlar` | `id` | `katilimci_id` → `katilimcilar.id`, `kurs_id` → `kurslar.id` | Kayıt durumu, yoklama, ödeme ve iade bilgisi |
| `kullanicilar` | `id` | `kisi_id` → katılımcı ya da çalışan (role göre; yönetici için 0) | Giriş hesapları; şifrenin kendisi değil, PBKDF2 özeti ve tuzu |
| `giris_kayitlari` | `id` | `kullanici_id` → `kullanicilar.id` | Her başarılı girişin zamanı (istatistik için) |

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
