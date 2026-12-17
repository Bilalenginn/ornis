-- =====================================================================
-- Ornis: başlangıç gözlem noktaları (havzanın bilinen sulak alanları)
-- ornis_sema.sql'den SONRA çalıştırılır:
--   psql -U postgres -d ornis -f ornis_noktalar_seed.sql
-- Tekrar çalıştırılabilir (aynı il + ad varsa atlanır).
--
-- DİKKAT: Koordinatlar ve rakımlar YAKLAŞIKTIR (alanın genel konumu).
-- Teslimden önce Google Haritalar'da kontrol edip gerekirse düzeltin.
-- =====================================================================
BEGIN;
SET search_path TO ornis;

INSERT INTO gozlem_noktalari (ad, il, ilce, habitat_id, enlem, boylam, rakim_m, aciklama, onayli)
SELECT v.ad, v.il, v.ilce, h.habitat_id, v.enlem, v.boylam, v.rakim, v.aciklama, true
FROM (VALUES
    ('Van Sazlığı',          'Van',    'Edremit',  'Sazlık / bataklık',   38.470000, 43.290000, 1650::smallint, 'Göl kıyısındaki sazlık. Koordinat yaklaşık.'),
    ('Erçek Gölü',           'Van',    'Tuşba',    'Göl kıyısı',          38.660000, 43.580000, 1805::smallint, 'Sodalı göl; kışın su kuşları, yazın flamingo. Koordinat yaklaşık.'),
    ('Bendimahi Deltası',    'Van',    'Muradiye', 'Akarsu ağzı / delta', 38.960000, 43.680000, 1650::smallint, 'Bendimahi Çayı''nın göle döküldüğü yer. Koordinat yaklaşık.'),
    ('Erciş Sazlığı',        'Van',    'Erciş',    'Sazlık / bataklık',   39.000000, 43.340000, 1650::smallint, 'Kuzey kıyıdaki sazlık. Koordinat yaklaşık.'),
    ('Van Kalesi çevresi',   'Van',    'Tuşba',    'Kayalık / dağ',       38.502000, 43.340000, 1730::smallint, 'Kale kayalığı ve çevresindeki bahçeler. Koordinat yaklaşık.'),
    ('Ahlat Sazlığı',        'Bitlis', 'Ahlat',    'Sazlık / bataklık',   38.740000, 42.500000, 1650::smallint, 'Batı kıyıdaki sazlık. Koordinat yaklaşık.'),
    ('Arin Gölü',            'Bitlis', 'Adilcevaz','Göl kıyısı',          38.830000, 42.700000, 1660::smallint, 'Van Gölü''nün kuzeybatısındaki küçük göl. Koordinat yaklaşık.'),
    ('Nemrut Krater Gölü',   'Bitlis', 'Tatvan',   'Göl kıyısı',          38.620000, 42.230000, 2250::smallint, 'Kraterdeki tatlı su gölü. Koordinat yaklaşık.')
) AS v(ad, il, ilce, habitat, enlem, boylam, rakim, aciklama)
JOIN habitat_tipleri h ON h.ad = v.habitat
ON CONFLICT (il, ad) DO NOTHING;

COMMIT;
