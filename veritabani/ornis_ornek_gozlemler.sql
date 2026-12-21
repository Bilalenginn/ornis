-- =====================================================================
-- Ornis: ÖRNEK GÖZLEMLER (tanıtım ve deneme için)
-- Şema, tür ve nokta tohumlarından SONRA, ilk kullanıcı kayıt olduktan
-- sonra BİR KEZ çalıştırın. Kayıtlar ilk yönetici hesabına yazılır.
-- Tür ve nokta kimlikleri sabit değil, ada göre bulunur.
-- Son üç kayıt bilerek göç dönemi dışındadır ("Olağandışı" sekmesi için).
--   psql -U postgres -d ornis -f ornis_ornek_gozlemler.sql
-- =====================================================================
BEGIN;
SET search_path TO ornis;

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM kullanicilar WHERE rol = 'admin') THEN
        RAISE EXCEPTION 'Önce uygulamadan bir kullanıcı kaydı açın (ilk kullanıcı yönetici olur).';
    END IF;
END $$;

INSERT INTO gozlemler (kullanici_id, tur_id, nokta_id, gozlem_zamani, adet, adet_tahmini, davranis, notlar)
SELECT k.kullanici_id, t.tur_id, n.nokta_id, v.zaman::timestamptz, v.adet, v.tahmini, v.davranis, v.notlar
FROM (VALUES
    -- 2025
    ('Tichodroma muraria',     'Van Kalesi çevresi', '2025-01-14 10:20+03',   1, false, 'beslenme', 'Kale kayalığında; açılan kanatlarda kırmızı lekeler belirgin.'),
    ('Tadorna ferruginea',     'Arin Gölü',          '2025-03-11 08:45+03',  28, false, 'dinlenme', 'Kıyıdaki çayırda çiftler hâlinde.'),
    ('Ciconia ciconia',        'Bendimahi Deltası',  '2025-04-02 16:30+03',   4, false, 'ucus',     'Kuzeye doğru süzülerek geçtiler.'),
    ('Larus armenicus',        'Van Sazlığı',        '2025-04-18 08:10+03', 120, true,  'dinlenme', 'Kıyıda büyük grup; çoğu ergin.'),
    ('Upupa epops',            'Van Kalesi çevresi', '2025-04-21 09:05+03',   1, false, 'beslenme', 'Bahçede yerde böcek arıyordu.'),
    ('Recurvirostra avosetta', 'Erçek Gölü',         '2025-05-10 07:30+03',  22, false, 'beslenme', 'Sığ suda gagasını iki yana sallayarak besleniyor.'),
    ('Oxyura leucocephala',    'Erçek Gölü',         '2025-05-22 09:15+03',   6, false, 'beslenme', 'Üç erkek, üç dişi; erkeklerin gagası parlak mavi.'),
    ('Merops apiaster',        'Van Kalesi çevresi', '2025-05-26 11:00+03',  15, true,  'ucus',     'Önce sesleri duyuldu; tellerde de tüneyenler vardı.'),
    ('Ciconia ciconia',        'Erciş Sazlığı',      '2025-05-28 18:10+03',   2, false, 'yuva',     'Elektrik direğindeki yuvada çift.'),
    ('Phoenicopterus roseus',  'Erçek Gölü',         '2025-06-14 07:40+03', 350, true,  'beslenme', 'Sığ kesimde sürü hâlinde beslenme.'),
    ('Podiceps cristatus',     'Ahlat Sazlığı',      '2025-07-08 08:00+03',   9, false, 'ureme',    'İki çift yavrularıyla; yavrulardan biri sırtta taşınıyordu.'),
    ('Alectoris chukar',       'Nemrut Krater Gölü', '2025-08-03 06:40+03',   7, false, 'sarki',    'Yamaçta öten keklikler.'),
    ('Pelecanus onocrotalus',  'Erçek Gölü',         '2025-09-06 12:15+03',  45, true,  'dinlenme', 'Göç sırasında adacık üzerinde dinleniyorlar.'),
    ('Grus grus',              'Bendimahi Deltası',  '2025-09-27 17:45+03',  60, true,  'ucus',     'Güneye doğru V düzeninde, seslenerek geçiş.'),
    ('Anser albifrons',        'Bendimahi Deltası',  '2025-11-15 09:30+03',  80, true,  'beslenme', 'Delta çevresindeki tarlada otlayan sürü.'),
    ('Cygnus cygnus',          'Erçek Gölü',         '2025-12-20 10:30+03',  12, false, 'beslenme', 'Donmamış kıyı şeridinde.'),
    -- 2026
    ('Aythya ferina',          'Arin Gölü',          '2026-01-23 11:10+03',  65, true,  'beslenme', 'Dalarak besleniyorlar; çoğu erkek.'),
    ('Fulica atra',            'Van Sazlığı',        '2026-02-10 09:50+03', 400, true,  'dinlenme', 'Açık suda yoğun sürü.'),
    ('Vanellus vanellus',      'Bendimahi Deltası',  '2026-03-08 08:20+03',  17, false, 'beslenme', 'Islak çayırda; tepelikleri belirgin.'),
    ('Hirundo rustica',        'Erciş Sazlığı',      '2026-04-12 17:00+03',  40, true,  'ucus',     'Sazlık üzerinde alçaktan böcek avı.'),
    ('Neophron percnopterus',  'Van Kalesi çevresi', '2026-04-25 13:30+03',   1, false, 'ucus',     'Kaleden yükselen termikte süzülüyordu.'),
    ('Platalea leucorodia',    'Ahlat Sazlığı',      '2026-05-16 07:15+03',  11, false, 'beslenme', 'Kaşık gagalarını suda yana sallayarak.'),
    ('Coracias garrulus',      'Van Kalesi çevresi', '2026-06-05 10:40+03',   2, false, 'dinlenme', 'Telde tünemiş çift.'),
    ('Emberiza melanocephala', 'Van Kalesi çevresi', '2026-06-11 06:50+03',   3, false, 'sarki',    'Çalılık tepesinde öten erkekler.'),
    ('Larus armenicus',        'Nemrut Krater Gölü', '2026-07-19 14:00+03',  35, false, 'dinlenme', 'Krater gölünün kıyısında.'),
    ('Tringa glareola',        'Erciş Sazlığı',      '2026-08-14 07:55+03',   8, false, 'beslenme', 'Çamurlukta, göç yolunda.'),
    ('Chroicocephalus ridibundus', 'Van Sazlığı',    '2026-10-04 15:00+03', 150, true,  'beslenme', 'Kış tüyündeler; başlar artık beyaz.'),
    ('Spatula clypeata',       'Erçek Gölü',         '2026-11-09 10:05+03',  30, true,  'beslenme', 'Daire çizerek yüzeyden süzme beslenme.'),
    ('Erithacus rubecula',     'Van Kalesi çevresi', '2026-11-28 08:30+03',   1, false, 'beslenme', 'Bahçe duvarında tek birey.'),
    -- Dönem dışı (olağandışı) kayıtlar
    ('Cygnus cygnus',          'Arin Gölü',          '2026-06-02 09:00+03',   1, false, 'dinlenme', 'Yaz ortasında tek ötücü kuğu; yaralı olabilir, uçmadı.'),
    ('Hirundo rustica',        'Van Sazlığı',        '2026-11-21 13:20+03',   1, false, 'ucus',     'Kasım sonunda geç kalmış tek kırlangıç.'),
    ('Phoenicopterus roseus',  'Erçek Gölü',         '2026-12-06 11:20+03',   3, false, 'dinlenme', 'Aralıkta kalan üç birey; olağandışı geç kayıt.')
) AS v(bilimsel, nokta, zaman, adet, tahmini, davranis, notlar)
JOIN turler           t ON t.bilimsel_ad = v.bilimsel
JOIN gozlem_noktalari n ON n.ad = v.nokta
CROSS JOIN (SELECT min(kullanici_id) AS kullanici_id FROM kullanicilar WHERE rol = 'admin') k;

COMMIT;
