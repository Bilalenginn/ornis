-- Ornis: örnek gözlemlere temsilî fotoğraflar (ornis_ornek_gozlemler.sql'den SONRA).
-- Gözlem, tür + gözlem tarihiyle bulunur. Kaynaklar: Gorseller/Gozlemler/KAYNAKLAR.md
BEGIN;
SET search_path TO ornis;

UPDATE gozlemler g SET fotograf_yolu = 'Gorseller/Gozlemler/' || v.dosya
FROM (VALUES
    ('Tichodroma muraria', '2025-01-14', '2025-01-14 Duvar tırmaşıkkuşu, Van Kalesi çevresi.jpg'),
    ('Tadorna ferruginea', '2025-03-11', '2025-03-11 Angıt, Arin Gölü.jpg'),
    ('Ciconia ciconia', '2025-04-02', '2025-04-02 Leylek, Bendimahi Deltası.jpg'),
    ('Larus armenicus', '2025-04-18', '2025-04-18 Van Gölü martısı, Van Sazlığı.jpg'),
    ('Upupa epops', '2025-04-21', '2025-04-21 İbibik, Van Kalesi çevresi.jpg'),
    ('Recurvirostra avosetta', '2025-05-10', '2025-05-10 Kılıçgaga, Erçek Gölü.jpg'),
    ('Oxyura leucocephala', '2025-05-22', '2025-05-22 Dikkuyruk, Erçek Gölü.jpg'),
    ('Merops apiaster', '2025-05-26', '2025-05-26 Arıkuşu, Van Kalesi çevresi.jpg'),
    ('Ciconia ciconia', '2025-05-28', '2025-05-28 Leylek, Erciş Sazlığı.jpg'),
    ('Phoenicopterus roseus', '2025-06-14', '2025-06-14 Flamingo, Erçek Gölü.jpg'),
    ('Podiceps cristatus', '2025-07-08', '2025-07-08 Bahri, Ahlat Sazlığı.jpg'),
    ('Alectoris chukar', '2025-08-03', '2025-08-03 Kınalı keklik, Nemrut Krater Gölü.jpg'),
    ('Pelecanus onocrotalus', '2025-09-06', '2025-09-06 Ak pelikan, Erçek Gölü.jpg'),
    ('Grus grus', '2025-09-27', '2025-09-27 Turna, Bendimahi Deltası.jpg'),
    ('Anser albifrons', '2025-11-15', '2025-11-15 Sakarca, Bendimahi Deltası.jpg'),
    ('Cygnus cygnus', '2025-12-20', '2025-12-20 Ötücü kuğu, Erçek Gölü.jpg'),
    ('Aythya ferina', '2026-01-23', '2026-01-23 Elmabaş patka, Arin Gölü.jpg'),
    ('Fulica atra', '2026-02-10', '2026-02-10 Sakarmeke, Van Sazlığı.jpg'),
    ('Vanellus vanellus', '2026-03-08', '2026-03-08 Kızkuşu, Bendimahi Deltası.jpg'),
    ('Hirundo rustica', '2026-04-12', '2026-04-12 Kır kırlangıcı, Erciş Sazlığı.jpg'),
    ('Neophron percnopterus', '2026-04-25', '2026-04-25 Küçük akbaba, Van Kalesi çevresi.jpg'),
    ('Platalea leucorodia', '2026-05-16', '2026-05-16 Kaşıkçı, Ahlat Sazlığı.jpg'),
    ('Cygnus cygnus', '2026-06-02', '2026-06-02 Ötücü kuğu, Arin Gölü.jpg'),
    ('Coracias garrulus', '2026-06-05', '2026-06-05 Gökkuzgun, Van Kalesi çevresi.jpg'),
    ('Emberiza melanocephala', '2026-06-11', '2026-06-11 Karabaşlı çinte, Van Kalesi çevresi.jpg'),
    ('Larus armenicus', '2026-07-19', '2026-07-19 Van Gölü martısı, Nemrut Krater Gölü.jpg'),
    ('Tringa glareola', '2026-08-14', '2026-08-14 Orman düdükçünü, Erciş Sazlığı.jpg'),
    ('Chroicocephalus ridibundus', '2026-10-04', '2026-10-04 Karabaş martı, Van Sazlığı.jpg'),
    ('Spatula clypeata', '2026-11-09', '2026-11-09 Kaşıkgaga, Erçek Gölü.jpg'),
    ('Hirundo rustica', '2026-11-21', '2026-11-21 Kır kırlangıcı, Van Sazlığı.jpg'),
    ('Erithacus rubecula', '2026-11-28', '2026-11-28 Kızılgerdan, Van Kalesi çevresi.jpg'),
    ('Phoenicopterus roseus', '2026-12-06', '2026-12-06 Flamingo, Erçek Gölü.jpg')
) AS v(bilimsel, tarih, dosya)
JOIN turler t ON t.bilimsel_ad = v.bilimsel
WHERE g.tur_id = t.tur_id
  AND (g.gozlem_zamani AT TIME ZONE 'Europe/Istanbul')::date = v.tarih::date
  AND g.fotograf_yolu IS NULL;

COMMIT;
