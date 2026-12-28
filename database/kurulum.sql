-- Atölye ve Kısa Kurs Kayıt Sistemi - veritabanı tabloları
-- Program ilk bağlantıda bu tabloları kendisi kurar; bu dosya inceleme ve elle kurulum içindir.
-- phpMyAdmin'de kendi veritabanınızı (db_ÖğrenciNumarası) seçip SQL sekmesinde çalıştırabilirsiniz.

CREATE TABLE IF NOT EXISTS salonlar (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad VARCHAR(100) NOT NULL,
    kurs_turu VARCHAR(100) NOT NULL DEFAULT ''
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS calisanlar (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad VARCHAR(100) NOT NULL,
    soyad VARCHAR(100) NOT NULL,
    gorev VARCHAR(50) NOT NULL,
    brans VARCHAR(100) NOT NULL DEFAULT ''
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS katilimcilar (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad VARCHAR(100) NOT NULL,
    soyad VARCHAR(100) NOT NULL,
    dogum_tarihi DATE NOT NULL
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS kurslar (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad VARCHAR(100) NOT NULL,
    tarih DATE NOT NULL,
    baslangic TIME NOT NULL,
    bitis TIME NOT NULL,
    salon_id INT NOT NULL,
    egitmen_id INT NOT NULL,
    kontenjan INT NOT NULL,
    aktif TINYINT(1) NOT NULL DEFAULT 1,
    saatlik_ucret INT NOT NULL DEFAULT 0,
    FOREIGN KEY (salon_id) REFERENCES salonlar(id),
    FOREIGN KEY (egitmen_id) REFERENCES calisanlar(id)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS kayitlar (
    id INT AUTO_INCREMENT PRIMARY KEY,
    katilimci_id INT NOT NULL,
    kurs_id INT NOT NULL,
    durum INT NOT NULL,
    kayit_zamani DATETIME NOT NULL,
    katildi TINYINT(1) NOT NULL DEFAULT 0,
    odendi TINYINT(1) NOT NULL DEFAULT 0,
    odenen_tutar DECIMAL(10,2) NOT NULL DEFAULT 0,
    iade_edildi TINYINT(1) NOT NULL DEFAULT 0,
    odeme_zamani DATETIME NULL,
    FOREIGN KEY (katilimci_id) REFERENCES katilimcilar(id),
    FOREIGN KEY (kurs_id) REFERENCES kurslar(id)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS kullanicilar (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad VARCHAR(100) NOT NULL,
    soyad VARCHAR(100) NOT NULL,
    sifre_ozeti VARCHAR(100) NOT NULL,
    tuz VARCHAR(100) NOT NULL,
    rol INT NOT NULL,
    kisi_id INT NOT NULL,
    kayit_zamani DATETIME NOT NULL,
    son_giris DATETIME NULL
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS giris_kayitlari (
    id INT AUTO_INCREMENT PRIMARY KEY,
    kullanici_id INT NOT NULL,
    zaman DATETIME NOT NULL,
    FOREIGN KEY (kullanici_id) REFERENCES kullanicilar(id)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Kalıcı veriler: her kurs türü için 2 salon
INSERT INTO salonlar (ad, kurs_turu) VALUES
('Seramik Salonu 1', 'Seramik Atölyesi'),
('Seramik Salonu 2', 'Seramik Atölyesi'),
('Suluboya Salonu 1', 'Suluboya Resim'),
('Suluboya Salonu 2', 'Suluboya Resim'),
('Takı Salonu 1', 'Takı Tasarımı'),
('Takı Salonu 2', 'Takı Tasarımı'),
('Fotoğraf Salonu 1', 'Fotoğrafçılık'),
('Fotoğraf Salonu 2', 'Fotoğrafçılık'),
('Ahşap Salonu 1', 'Ahşap İşleri'),
('Ahşap Salonu 2', 'Ahşap İşleri'),
('Mutfak Salonu 1', 'Ekmek ve Hamur İşleri'),
('Mutfak Salonu 2', 'Ekmek ve Hamur İşleri');

-- Kalıcı personel: 4 eğitmen ve 2 çalışan (isimler uydurmadır)
INSERT INTO calisanlar (ad, soyad, gorev, brans) VALUES
('Elif', 'Demir', 'Eğitmen', 'Seramik Atölyesi'),
('Murat', 'Kaya', 'Eğitmen', 'Suluboya Resim'),
('Zeynep', 'Arslan', 'Çalışan', ''),
('Ayşe', 'Yılmaz', 'Eğitmen', 'Takı Tasarımı'),
('Can', 'Öztürk', 'Eğitmen', 'Ahşap İşleri'),
('Mert', 'Aydın', 'Çalışan', '');
