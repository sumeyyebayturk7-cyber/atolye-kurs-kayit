-- Atölye ve Kısa Kurs Kayıt Sistemi - örnek veri
-- Kişisel bilgi içermez: sadece örnek kurslar eklenir. Tarihler bugüne göre hesaplanır.
-- Önce kurulum.sql çalıştırılmış olmalı (ya da program bir kez veritabanına bağlanmış olmalı).
-- Salon ve eğitmen numaraları adlarından bulunur; böylece id'ler farklı olsa da doğru eşleşir.
-- Katılımcı ve hesap eklenmez: şifreler program içinde özetlendiği için hesaplar programdan açılır.

INSERT INTO kurslar (ad, tarih, baslangic, bitis, salon_id, egitmen_id, kontenjan, aktif, saatlik_ucret)
SELECT 'Seramik Atölyesi', CURDATE() + INTERVAL 1 DAY, '10:00:00', '12:00:00',
       (SELECT id FROM salonlar WHERE ad = 'Seramik Salonu 1'),
       (SELECT id FROM calisanlar WHERE ad = 'Elif' AND soyad = 'Demir'), 8, 1, 150;

INSERT INTO kurslar (ad, tarih, baslangic, bitis, salon_id, egitmen_id, kontenjan, aktif, saatlik_ucret)
SELECT 'Suluboya Resim', CURDATE() + INTERVAL 2 DAY, '14:00:00', '16:30:00',
       (SELECT id FROM salonlar WHERE ad = 'Suluboya Salonu 1'),
       (SELECT id FROM calisanlar WHERE ad = 'Murat' AND soyad = 'Kaya'), 10, 1, 120;

INSERT INTO kurslar (ad, tarih, baslangic, bitis, salon_id, egitmen_id, kontenjan, aktif, saatlik_ucret)
SELECT 'Takı Tasarımı', CURDATE() + INTERVAL 3 DAY, '11:00:00', '13:00:00',
       (SELECT id FROM salonlar WHERE ad = 'Takı Salonu 1'),
       (SELECT id FROM calisanlar WHERE ad = 'Ayşe' AND soyad = 'Yılmaz'), 6, 1, 180;

INSERT INTO kurslar (ad, tarih, baslangic, bitis, salon_id, egitmen_id, kontenjan, aktif, saatlik_ucret)
SELECT 'Ahşap İşleri', CURDATE() + INTERVAL 4 DAY, '09:30:00', '12:30:00',
       (SELECT id FROM salonlar WHERE ad = 'Ahşap Salonu 1'),
       (SELECT id FROM calisanlar WHERE ad = 'Can' AND soyad = 'Öztürk'), 5, 1, 200;

-- Kontenjanı 1 olan kurs: bekleme listesi senaryosunu (docs/senaryolar.md, Senaryo 5) denemek için.
INSERT INTO kurslar (ad, tarih, baslangic, bitis, salon_id, egitmen_id, kontenjan, aktif, saatlik_ucret)
SELECT 'Seramik Atölyesi', CURDATE() + INTERVAL 5 DAY, '15:00:00', '17:00:00',
       (SELECT id FROM salonlar WHERE ad = 'Seramik Salonu 2'),
       (SELECT id FROM calisanlar WHERE ad = 'Elif' AND soyad = 'Demir'), 1, 1, 150;
