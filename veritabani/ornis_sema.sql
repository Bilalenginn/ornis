-- =====================================================================
-- Ornis: Van Gölü Havzası Kuş Gözlem ve Göç Kayıt Sistemi
-- PostgreSQL 16 şeması  (PostgreSQL 14+ ile de çalışır, eklenti gerektirmez)
--
-- Çalıştırma:  psql -U postgres -d ornis -f ornis_sema.sql
--
-- DİKKAT: Betik en başta "ornis" şemasını SİLİP yeniden kurar.
-- Geliştirme sırasında tekrar tekrar çalıştırmak için böyle; içinde
-- gerçek veri varken çalıştırma.
-- =====================================================================

BEGIN;

DROP SCHEMA IF EXISTS ornis CASCADE;
CREATE SCHEMA ornis;
SET search_path TO ornis;

-- ---------------------------------------------------------------------
-- 1) KULLANICILAR
-- Parola ASLA düz metin tutulmaz. Hash uygulama tarafında üretilir
-- (C#: BCrypt.Net-Next ya da Konscious Argon2). Kolon, algoritmayı ve
-- salt'ı içinde taşıyan standart hash metnini saklar
-- (ör. "$2a$11$..." ya da "$argon2id$v=19$...").
-- ---------------------------------------------------------------------
CREATE TABLE kullanicilar (
    kullanici_id      integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kullanici_adi     varchar(40)  NOT NULL,
    eposta            varchar(120) NOT NULL,
    ad_soyad          varchar(100) NOT NULL,
    sifre_hash        text         NOT NULL,
    rol               varchar(10)  NOT NULL DEFAULT 'gozlemci',
    aktif             boolean      NOT NULL DEFAULT true,
    basarisiz_giris   smallint     NOT NULL DEFAULT 0,
    son_giris_zamani  timestamptz,
    olusturma_zamani  timestamptz  NOT NULL DEFAULT now(),

    CONSTRAINT ck_kullanici_rol       CHECK (rol IN ('gozlemci', 'admin')),
    CONSTRAINT ck_kullanici_adi_bicim CHECK (kullanici_adi ~ '^[A-Za-z0-9_.]{3,40}$'),
    CONSTRAINT ck_kullanici_eposta    CHECK (eposta ~ '^[^@\s]+@[^@\s]+\.[^@\s]+$'),
    -- bcrypt hash'i 60, argon2id hash'i ~95 karakter. Kısa bir değer
    -- büyük ihtimalle yanlışlıkla yazılmış düz parola demektir.
    CONSTRAINT ck_sifre_hash_uzunluk  CHECK (char_length(sifre_hash) >= 50),
    CONSTRAINT ck_basarisiz_giris     CHECK (basarisiz_giris >= 0)
);

-- Büyük/küçük harf duyarsız tekillik: "Bilal" ve "bilal" aynı hesap sayılır.
CREATE UNIQUE INDEX ux_kullanici_adi ON kullanicilar (lower(kullanici_adi));
CREATE UNIQUE INDEX ux_kullanici_eposta ON kullanicilar (lower(eposta));


-- ---------------------------------------------------------------------
-- 2) SÖZLÜK (LOOKUP) TABLOLARI
-- Sabit kod listeleri ENUM yerine tablo: yeni değer eklemek ALTER TYPE
-- gerektirmez, DevExpress LookUpEdit'e doğrudan bağlanır.
-- ---------------------------------------------------------------------

-- IUCN Kırmızı Liste kategorileri (standart kodlar)
CREATE TABLE koruma_durumlari (
    kod        char(2)     PRIMARY KEY,
    ad         varchar(50) NOT NULL UNIQUE,
    sira       smallint    NOT NULL UNIQUE      -- ekranda sıralama için
);

-- Türün HAVZADAKİ göç davranışı
CREATE TABLE gocmenlik_durumlari (
    kod        varchar(12)  PRIMARY KEY,
    ad         varchar(50)  NOT NULL UNIQUE,
    aciklama   varchar(200)
);

-- Göç dönemi tipleri (tur_donemleri tablosu kullanır)
CREATE TABLE donem_tipleri (
    kod        varchar(12) PRIMARY KEY,
    ad         varchar(50) NOT NULL UNIQUE
);

CREATE TABLE habitat_tipleri (
    habitat_id smallint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    ad         varchar(60) NOT NULL UNIQUE
);


-- ---------------------------------------------------------------------
-- 3) TAKSONOMİ: FAMİLYA ve TÜR
-- Takım (order) bilgisi familyanın özelliğidir, bu yüzden türde değil
-- familyada durur (3NF: tür -> familya -> takım geçişli bağımlılığı).
-- ---------------------------------------------------------------------
CREATE TABLE familyalar (
    familya_id    smallint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    bilimsel_ad   varchar(60) NOT NULL UNIQUE,     -- ör. Anatidae
    turkce_ad     varchar(60) NOT NULL,            -- ör. Ördekgiller
    takim         varchar(60) NOT NULL             -- ör. Anseriformes
);

CREATE TABLE turler (
    tur_id            integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    turkce_ad         varchar(80)  NOT NULL,
    bilimsel_ad       varchar(100) NOT NULL,
    ingilizce_ad      varchar(80),
    familya_id        smallint     NOT NULL REFERENCES familyalar (familya_id),
    koruma_kodu       char(2)      NOT NULL DEFAULT 'NE' REFERENCES koruma_durumlari (kod),
    gocmenlik_kodu    varchar(12)  NOT NULL REFERENCES gocmenlik_durumlari (kod),
    aciklama          text,
    gorsel_yolu       varchar(260),                 -- türün tanıtım görseli (dosya yolu)
    aktif             boolean      NOT NULL DEFAULT true,  -- listeden kaldırmak için silme değil pasif yap

    -- Bilimsel ad iki ya da üç kelime: "Cins tür" veya "Cins tür alttür"
    CONSTRAINT ck_bilimsel_ad_bicim CHECK (bilimsel_ad ~ '^[A-Z][a-z]+ [a-z]+( [a-z]+)?$')
);

CREATE UNIQUE INDEX ux_tur_bilimsel_ad ON turler (lower(bilimsel_ad));
CREATE UNIQUE INDEX ux_tur_turkce_ad   ON turler (lower(turkce_ad));
CREATE INDEX ix_tur_familya ON turler (familya_id);


-- ---------------------------------------------------------------------
-- 4) GÖÇ DÖNEMİ VERİSİ
-- Bir türün havzada BEKLENEN dönemleri (ör. ilkbahar göçü Mart-Mayıs).
-- Ay aralığı yıl sınırını geçebilir: kışlama Kasım(11) -> Şubat(2) geçerli.
-- Gerçek göç kayıtları zaten gozlemler tablosunda; bu tablo "beklenen"
-- takvimi tutar, aşağıdaki görünüm ikisini karşılaştırır.
-- ---------------------------------------------------------------------
CREATE TABLE tur_donemleri (
    tur_donem_id   integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    tur_id         integer     NOT NULL REFERENCES turler (tur_id) ON DELETE CASCADE,
    donem_kodu     varchar(12) NOT NULL REFERENCES donem_tipleri (kod),
    baslangic_ay   smallint    NOT NULL,
    bitis_ay       smallint    NOT NULL,
    kaynak         varchar(200),        -- bilginin geldiği kaynak (kitap, makale, uzman)

    CONSTRAINT ck_baslangic_ay CHECK (baslangic_ay BETWEEN 1 AND 12),
    CONSTRAINT ck_bitis_ay     CHECK (bitis_ay BETWEEN 1 AND 12),
    CONSTRAINT uq_tur_donem    UNIQUE (tur_id, donem_kodu)
);

-- Ay, (bas, bit) aralığında mı? Yıl sınırını geçen aralıkları da doğru okur.
CREATE FUNCTION ay_aralikta(p_ay int, p_bas int, p_bit int)
RETURNS boolean
LANGUAGE sql IMMUTABLE STRICT
AS $$
    SELECT CASE WHEN p_bas <= p_bit THEN p_ay BETWEEN p_bas AND p_bit
                ELSE p_ay >= p_bas OR p_ay <= p_bit
           END;
$$;


-- ---------------------------------------------------------------------
-- 5) GÖZLEM NOKTALARI
-- Koordinat için PostGIS yerine iki numeric kolon: kurulum gerektirmez,
-- havza ölçeğinde mesafe hesabı uygulamada yapılabilir. Harita/alan
-- sorgusu gerekirse ileride PostGIS'e geçilir.
-- ---------------------------------------------------------------------
CREATE TABLE gozlem_noktalari (
    nokta_id          integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    ad                varchar(100) NOT NULL,
    il                varchar(30)  NOT NULL,
    ilce              varchar(40),
    habitat_id        smallint     REFERENCES habitat_tipleri (habitat_id),
    enlem             numeric(8,6) NOT NULL,
    boylam            numeric(9,6) NOT NULL,
    rakim_m           smallint,
    aciklama          text,
    ekleyen_kullanici integer      REFERENCES kullanicilar (kullanici_id) ON DELETE SET NULL,
    onayli            boolean      NOT NULL DEFAULT false,  -- kullanıcının eklediği nokta admin onayıyla listeye girer
    olusturma_zamani  timestamptz  NOT NULL DEFAULT now(),

    -- Van Gölü Havzası'nı kabaca kapsayan kutu (yanlış girilmiş
    -- koordinatı yakalamak için; havza sınırı değil, güvenlik payı bol).
    CONSTRAINT ck_enlem  CHECK (enlem  BETWEEN 37.5 AND 40.0),
    CONSTRAINT ck_boylam CHECK (boylam BETWEEN 41.5 AND 44.5),
    CONSTRAINT ck_rakim  CHECK (rakim_m BETWEEN 1500 AND 4100),
    CONSTRAINT uq_nokta_ad_il UNIQUE (il, ad)
);

CREATE INDEX ix_nokta_ekleyen ON gozlem_noktalari (ekleyen_kullanici);


-- ---------------------------------------------------------------------
-- 6) GÖZLEMLER (sistemin kalbi)
-- Fotoğrafın kendisi değil yolu tutulur: veritabanı şişmez, yedek küçük
-- kalır. Bedeli: dosya silinirse kayıt boşa düşer, uygulama kontrol etmeli.
-- ---------------------------------------------------------------------
CREATE TABLE gozlemler (
    gozlem_id         bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kullanici_id      integer      NOT NULL REFERENCES kullanicilar (kullanici_id) ON DELETE RESTRICT,
    tur_id            integer      NOT NULL REFERENCES turler (tur_id) ON DELETE RESTRICT,
    nokta_id          integer      NOT NULL REFERENCES gozlem_noktalari (nokta_id) ON DELETE RESTRICT,
    gozlem_zamani     timestamptz  NOT NULL,
    adet              integer      NOT NULL DEFAULT 1,
    adet_tahmini      boolean      NOT NULL DEFAULT false,  -- sürü sayımlarında "yaklaşık" işareti
    davranis          varchar(20),
    notlar            text,
    fotograf_yolu     varchar(260),
    kayit_zamani      timestamptz  NOT NULL DEFAULT now(),
    guncelleme_zamani timestamptz,

    CONSTRAINT ck_adet     CHECK (adet BETWEEN 1 AND 100000),
    CONSTRAINT ck_davranis CHECK (davranis IN ('beslenme', 'ucus', 'dinlenme', 'ureme', 'yuva', 'sarki', 'diger')),
    -- Gözlem, kayıttan sonra olamaz (5 dk saat farkı payı).
    -- now() yerine kayit_zamani ile karşılaştırılır: CHECK içinde now()
    -- kullanmak yedekten geri yüklemede eski kayıtları bozar.
    CONSTRAINT ck_gozlem_gelecekte_degil CHECK (gozlem_zamani <= kayit_zamani + interval '5 minutes'),
    CONSTRAINT ck_gozlem_cok_eski       CHECK (gozlem_zamani >= timestamptz '1950-01-01')
);

-- PostgreSQL yabancı anahtarlara otomatik indeks AÇMAZ; elle açıyoruz.
-- "Benim geçmiş gözlemlerim" ekranı: kullanıcıya göre, en yeni önce.
CREATE INDEX ix_gozlem_kullanici_zaman ON gozlemler (kullanici_id, gozlem_zamani DESC);
-- Tür sayfası / göç analizi: türe göre zaman sırası.
CREATE INDEX ix_gozlem_tur_zaman       ON gozlemler (tur_id, gozlem_zamani);
-- Nokta bazlı listeler ve nokta silme kontrolü.
CREATE INDEX ix_gozlem_nokta           ON gozlemler (nokta_id);

-- Güncelleme zamanını otomatik doldur.
CREATE FUNCTION trg_guncelleme_zamani() RETURNS trigger
LANGUAGE plpgsql AS $$
BEGIN
    NEW.guncelleme_zamani := now();
    RETURN NEW;
END;
$$;

CREATE TRIGGER gozlemler_guncelleme
    BEFORE UPDATE ON gozlemler
    FOR EACH ROW EXECUTE FUNCTION trg_guncelleme_zamani();


-- ---------------------------------------------------------------------
-- 7) GÖRÜNÜMLER (DevExpress GridControl'e doğrudan bağlanabilir)
-- ---------------------------------------------------------------------

-- Kullanıcının geçmiş gözlemleri, okunur adlarla.
CREATE VIEW v_gozlem_listesi AS
SELECT g.gozlem_id,
       g.kullanici_id,
       k.kullanici_adi,
       g.gozlem_zamani,
       t.turkce_ad,
       t.bilimsel_ad,
       f.turkce_ad AS familya,
       n.ad        AS nokta,
       n.il,
       g.adet,
       g.adet_tahmini,
       g.davranis,
       g.notlar,
       g.fotograf_yolu
FROM gozlemler g
JOIN kullanicilar     k ON k.kullanici_id = g.kullanici_id
JOIN turler           t ON t.tur_id       = g.tur_id
JOIN familyalar       f ON f.familya_id   = t.familya_id
JOIN gozlem_noktalari n ON n.nokta_id     = g.nokta_id;

-- Beklenen dönem dışındaki gözlemler: "olağandışı kayıt" adayı.
-- Türün hiç dönem bilgisi yoksa değerlendirilmez (listeye girmez).
CREATE VIEW v_donem_disi_gozlemler AS
SELECT g.gozlem_id, g.gozlem_zamani, t.turkce_ad, g.adet, g.kullanici_id
FROM gozlemler g
JOIN turler t ON t.tur_id = g.tur_id
WHERE EXISTS (SELECT 1 FROM tur_donemleri d WHERE d.tur_id = g.tur_id)
  AND NOT EXISTS (
        SELECT 1 FROM tur_donemleri d
        WHERE d.tur_id = g.tur_id
          AND ay_aralikta(extract(month FROM g.gozlem_zamani AT TIME ZONE 'Europe/Istanbul')::int,
                          d.baslangic_ay, d.bitis_ay));

-- Fenoloji: her tür için her yıl ilk ve son görülme tarihi.
-- Göçmen türlerde "bu yıl ilk ne zaman geldi" sorusunun cevabı.
CREATE VIEW v_yillik_ilk_son_gorulme AS
SELECT t.tur_id,
       t.turkce_ad,
       extract(year FROM g.gozlem_zamani AT TIME ZONE 'Europe/Istanbul')::int AS yil,
       min(g.gozlem_zamani) AS ilk_gorulme,
       max(g.gozlem_zamani) AS son_gorulme,
       count(*)             AS gozlem_sayisi,
       sum(g.adet)          AS toplam_birey
FROM gozlemler g
JOIN turler t ON t.tur_id = g.tur_id
GROUP BY t.tur_id, t.turkce_ad, yil;


-- =====================================================================
-- 8) REFERANS VERİ (gerçek, standart kodlar)
-- =====================================================================
INSERT INTO koruma_durumlari (kod, ad, sira) VALUES
    ('LC', 'Asgari Endişe', 1),
    ('NT', 'Tehdide Yakın', 2),
    ('VU', 'Hassas', 3),
    ('EN', 'Tehlikede', 4),
    ('CR', 'Kritik Tehlikede', 5),
    ('EW', 'Doğada Tükenmiş', 6),
    ('EX', 'Tükenmiş', 7),
    ('DD', 'Yetersiz Veri', 8),
    ('NE', 'Değerlendirilmemiş', 9);

INSERT INTO gocmenlik_durumlari (kod, ad, aciklama) VALUES
    ('YERLI',  'Yerli',             'Yıl boyu havzada bulunur'),
    ('YAZ',    'Yaz göçmeni',       'Havzada ürer, kışı başka yerde geçirir'),
    ('KIS',    'Kış göçmeni',       'Havzada kışlar, başka yerde ürer'),
    ('TRANSIT','Transit göçmen',    'Göç sırasında havzadan geçer, kısa süre kalır'),
    ('RASTLANTI','Rastlantısal',    'Düzenli dağılım alanı dışında, nadir görülür');

INSERT INTO donem_tipleri (kod, ad) VALUES
    ('ILKBAHAR', 'İlkbahar göçü'),
    ('SONBAHAR', 'Sonbahar göçü'),
    ('UREME',    'Üreme dönemi'),
    ('KISLAMA',  'Kışlama dönemi');

INSERT INTO habitat_tipleri (ad) VALUES
    ('Göl kıyısı'), ('Sazlık / bataklık'), ('Akarsu ağzı / delta'),
    ('Step / mera'), ('Tarım alanı'), ('Kayalık / dağ'), ('Yerleşim alanı');

COMMIT;


