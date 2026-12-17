-- =====================================================================
-- Ornis: SAHTE TEST VERİSİ (isteğe bağlı) — GERÇEK BİLGİ DEĞİLDİR
-- Sadece kısıtları ve görünümleri denemek için. Teslim veritabanına YÜKLEME.
-- Test kullanıcılarının hash'i sahte, bu hesaplarla giriş yapılamaz.
-- Sabit ID kullanır: sadece ornis_sema.sql sonrası, tür listesinden ÖNCE ve boş şemaya yüklenir.
--   psql -U postgres -d ornis -f ornis_test_verisi.sql
BEGIN;
SET search_path TO ornis;

INSERT INTO kullanicilar (kullanici_adi, eposta, ad_soyad, sifre_hash, rol) VALUES
    ('test_admin',   'admin@ornek.test',   'Test Yönetici',  '$2a$11$TESTHASHGERCEKDEGIL' || repeat('x', 41), 'admin'),
    ('test_gozlemci','gozlemci@ornek.test','Test Gözlemci',  '$2a$11$TESTHASHGERCEKDEGIL' || repeat('y', 41), 'gozlemci');

INSERT INTO familyalar (bilimsel_ad, turkce_ad, takim) VALUES
    ('Testidae', 'Test familyası', 'Testiformes');

INSERT INTO turler (turkce_ad, bilimsel_ad, familya_id, koruma_kodu, gocmenlik_kodu) VALUES
    ('TEST Kuşu A', 'Testus alfa', 1, 'LC', 'YAZ'),
    ('TEST Kuşu B', 'Testus beta', 1, 'NE', 'YERLI');

INSERT INTO tur_donemleri (tur_id, donem_kodu, baslangic_ay, bitis_ay, kaynak) VALUES
    (1, 'ILKBAHAR', 3, 5,  'TEST verisi'),
    (1, 'UREME',    5, 7,  'TEST verisi'),
    (1, 'SONBAHAR', 8, 10, 'TEST verisi');

INSERT INTO gozlem_noktalari (ad, il, habitat_id, enlem, boylam, rakim_m, onayli) VALUES
    ('TEST Noktası 1', 'Van', 1, 38.500000, 43.300000, 1650, true);

INSERT INTO gozlemler (kullanici_id, tur_id, nokta_id, gozlem_zamani, adet, davranis, notlar) VALUES
    (2, 1, 1, '2026-04-12 07:30+03', 14, 'beslenme', 'TEST kaydı'),
    (2, 1, 1, '2026-12-01 09:00+03', 1,  'dinlenme', 'TEST: dönem dışı olmalı'),
    (2, 2, 1, '2026-06-20 18:15+03', 3,  'ucus',     'TEST kaydı');

COMMIT;
