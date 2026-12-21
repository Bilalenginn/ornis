-- Ornis: tür tanıtım fotoğrafları. Tür tohumundan SONRA çalıştırın.
-- Yol, uygulama klasörüne göre görelidir (Ornis.WinForms/Gorseller/Turler); dosya adı türün Türkçe adıdır.
-- Fotoğrafçı ve lisans bilgisi: Gorseller/Turler/KAYNAKLAR.md
--   psql -U postgres -d ornis -f ornis_gorseller_seed.sql
BEGIN;
SET search_path TO ornis;

UPDATE turler t SET gorsel_yolu = 'Gorseller/Turler/' || v.dosya
FROM (VALUES
    ('Pelecanus onocrotalus', 'Ak pelikan.jpg'),
    ('Chlidonias leucopterus', 'Akkanatlı sumru.jpg'),
    ('Tadorna ferruginea', 'Angıt.jpg'),
    ('Pernis apivorus', 'Arı şahini.jpg'),
    ('Merops apiaster', 'Arıkuşu.jpg'),
    ('Podiceps cristatus', 'Bahri.jpg'),
    ('Otis tarda', 'Büyük toy.jpg'),
    ('Fringilla montifringilla', 'Dağ ispinozu.jpg'),
    ('Oxyura leucocephala', 'Dikkuyruk.jpg'),
    ('Tichodroma muraria', 'Duvar tırmaşıkkuşu.jpg'),
    ('Aythya ferina', 'Elmabaş patka.jpg'),
    ('Phoenicopterus roseus', 'Flamingo.jpg'),
    ('Coracias garrulus', 'Gökkuzgun.jpg'),
    ('Chroicocephalus ridibundus', 'Karabaş martı.jpg'),
    ('Emberiza melanocephala', 'Karabaşlı çinte.jpg'),
    ('Spatula clypeata', 'Kaşıkgaga.jpg'),
    ('Platalea leucorodia', 'Kaşıkçı.jpg'),
    ('Neophron percnopterus', 'Küçük akbaba.jpg'),
    ('Calidris minuta', 'Küçük kumkuşu.jpg'),
    ('Anas acuta', 'Kılkuyruk.jpg'),
    ('Recurvirostra avosetta', 'Kılıçgaga.jpg'),
    ('Alectoris chukar', 'Kınalı keklik.jpg'),
    ('Hirundo rustica', 'Kır kırlangıcı.jpg'),
    ('Vanellus vanellus', 'Kızkuşu.jpg'),
    ('Buteo rufinus', 'Kızıl şahin.jpg'),
    ('Erithacus rubecula', 'Kızılgerdan.jpg'),
    ('Ciconia ciconia', 'Leylek.jpg'),
    ('Tringa glareola', 'Orman düdükçünü.jpg'),
    ('Anser albifrons', 'Sakarca.jpg'),
    ('Fulica atra', 'Sakarmeke.jpg'),
    ('Pica pica', 'Saksağan.jpg'),
    ('Passer domesticus', 'Serçe.jpg'),
    ('Sterna hirundo', 'Sumru.jpg'),
    ('Tadorna tadorna', 'Suna.jpg'),
    ('Grus grus', 'Turna.jpg'),
    ('Larus armenicus', 'Van Gölü martısı.jpg'),
    ('Anas platyrhynchos', 'Yeşilbaş.jpg'),
    ('Anas crecca', 'Çamurcun.jpg'),
    ('Cygnus cygnus', 'Ötücü kuğu.jpg'),
    ('Upupa epops', 'İbibik.jpg')
) AS v(bilimsel, dosya)
WHERE t.bilimsel_ad = v.bilimsel;

COMMIT;
