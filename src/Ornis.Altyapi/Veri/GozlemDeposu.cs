using Npgsql;
using Ornis.Core.Arayuzler;
using Ornis.Core.Varliklar;

namespace Ornis.Altyapi.Veri;

public sealed class GozlemDeposu : DepoTabani, IGozlemDeposu
{
    public GozlemDeposu(NpgsqlDataSource veriKaynagi) : base(veriKaynagi) { }

    private const string ListeSecimi =
        """
        SELECT gozlem_id, kullanici_id, kullanici_adi, gozlem_zamani, turkce_ad, bilimsel_ad,
               familya, nokta, il, adet, adet_tahmini, davranis, notlar, fotograf_yolu
        FROM v_gozlem_listesi
        """;

    public Task<Gozlem?> GetirAsync(long gozlemId, CancellationToken ct = default) =>
        TekOkuAsync(
            """
            SELECT gozlem_id, kullanici_id, tur_id, nokta_id, gozlem_zamani, adet, adet_tahmini,
                   davranis, notlar, fotograf_yolu
            FROM gozlemler
            WHERE gozlem_id = @id
            """,
            r => Gozlem.VeritabanindanYukle(
                id: r.GetInt64(r.GetOrdinal("gozlem_id")),
                kullaniciId: r.GetInt32(r.GetOrdinal("kullanici_id")),
                turId: r.GetInt32(r.GetOrdinal("tur_id")),
                noktaId: r.GetInt32(r.GetOrdinal("nokta_id")),
                zaman: ZamanOku(r, "gozlem_zamani"),
                adet: r.GetInt32(r.GetOrdinal("adet")),
                adetTahmini: r.GetBoolean(r.GetOrdinal("adet_tahmini")),
                davranis: DavranisDonusturucu.KoddanCevir(MetinVeyaNull(r, "davranis")),
                notlar: MetinVeyaNull(r, "notlar"),
                fotografYolu: MetinVeyaNull(r, "fotograf_yolu")),
            p => p.AddWithValue("id", gozlemId), ct);

    public async Task EkleAsync(Gozlem gozlem, CancellationToken ct = default)
    {
        if (!gozlem.YeniMi)
            throw new InvalidOperationException("Bu gözlem zaten kayıtlı; GuncelleAsync kullanın.");

        long id = await TekDegerAsync<long>(
            """
            INSERT INTO gozlemler (kullanici_id, tur_id, nokta_id, gozlem_zamani, adet, adet_tahmini,
                                   davranis, notlar, fotograf_yolu)
            VALUES (@kullanici, @tur, @nokta, @zaman, @adet, @tahmini, @davranis, @notlar, @foto)
            RETURNING gozlem_id
            """,
            p =>
            {
                p.AddWithValue("kullanici", gozlem.KullaniciId);
                OrtakParametreler(p, gozlem);
            }, ct);

        gozlem.KimlikAta(id);
    }

    public async Task GuncelleAsync(Gozlem gozlem, CancellationToken ct = default)
    {
        // guncelleme_zamani'nı veritabanındaki tetikleyici (trigger) doldurur.
        int etkilenen = await CalistirAsync(
            """
            UPDATE gozlemler
            SET tur_id = @tur, nokta_id = @nokta, gozlem_zamani = @zaman, adet = @adet,
                adet_tahmini = @tahmini, davranis = @davranis, notlar = @notlar, fotograf_yolu = @foto
            WHERE gozlem_id = @id
            """,
            p =>
            {
                p.AddWithValue("id", gozlem.Id);
                OrtakParametreler(p, gozlem);
            }, ct);

        if (etkilenen == 0)
            throw new InvalidOperationException($"Gözlem bulunamadı: {gozlem.Id}");
    }

    public async Task<bool> SilAsync(long gozlemId, CancellationToken ct = default) =>
        await CalistirAsync("DELETE FROM gozlemler WHERE gozlem_id = @id",
            p => p.AddWithValue("id", gozlemId), ct) > 0;

    public async Task<IReadOnlyList<GozlemListeOgesi>> KullanicininGozlemleriAsync(int kullaniciId, CancellationToken ct = default) =>
        await ListeOkuAsync(ListeSecimi + " WHERE kullanici_id = @kullanici ORDER BY gozlem_zamani DESC",
            ListeEsle, p => p.AddWithValue("kullanici", kullaniciId), ct);

    public async Task<IReadOnlyList<GozlemListeOgesi>> TumGozlemlerAsync(CancellationToken ct = default) =>
        await ListeOkuAsync(ListeSecimi + " ORDER BY gozlem_zamani DESC", ListeEsle, ct: ct);

    public async Task<IReadOnlyList<DonemDisiGozlem>> DonemDisiGozlemlerAsync(int? kullaniciId, CancellationToken ct = default) =>
        await ListeOkuAsync(
            """
            SELECT gozlem_id, gozlem_zamani, turkce_ad, adet, kullanici_id
            FROM v_donem_disi_gozlemler
            WHERE (@kullanici::int IS NULL OR kullanici_id = @kullanici::int)
            ORDER BY gozlem_zamani DESC
            """,
            r => new DonemDisiGozlem
            {
                GozlemId = r.GetInt64(r.GetOrdinal("gozlem_id")),
                GozlemZamani = YerelZamanOku(r, "gozlem_zamani"),
                TurkceAd = r.GetString(r.GetOrdinal("turkce_ad")),
                Adet = r.GetInt32(r.GetOrdinal("adet")),
                KullaniciId = r.GetInt32(r.GetOrdinal("kullanici_id"))
            },
            p => p.AddWithValue("kullanici", DbDeger(kullaniciId)), ct);

    public async Task<IReadOnlyList<YillikGorulme>> YillikIlkSonGorulmeAsync(int? turId, CancellationToken ct = default) =>
        await ListeOkuAsync(
            """
            SELECT tur_id, turkce_ad, yil, ilk_gorulme, son_gorulme, gozlem_sayisi, toplam_birey
            FROM v_yillik_ilk_son_gorulme
            WHERE (@tur::int IS NULL OR tur_id = @tur::int)
            ORDER BY yil DESC, turkce_ad
            """,
            r => new YillikGorulme
            {
                TurId = r.GetInt32(r.GetOrdinal("tur_id")),
                TurkceAd = r.GetString(r.GetOrdinal("turkce_ad")),
                Yil = r.GetInt32(r.GetOrdinal("yil")),
                IlkGorulme = YerelZamanOku(r, "ilk_gorulme"),
                SonGorulme = YerelZamanOku(r, "son_gorulme"),
                GozlemSayisi = r.GetInt64(r.GetOrdinal("gozlem_sayisi")),
                ToplamBirey = r.GetInt64(r.GetOrdinal("toplam_birey"))
            },
            p => p.AddWithValue("tur", DbDeger(turId)), ct);

    private static void OrtakParametreler(NpgsqlParameterCollection p, Gozlem g)
    {
        p.AddWithValue("tur", g.TurId);
        p.AddWithValue("nokta", g.NoktaId);
        p.AddWithValue("zaman", Utc(g.GozlemZamani));
        p.AddWithValue("adet", g.Adet);
        p.AddWithValue("tahmini", g.AdetTahmini);
        p.AddWithValue("davranis", DbDeger(g.Davranis?.VeritabaniKodu()));
        p.AddWithValue("notlar", DbDeger(g.Notlar));
        p.AddWithValue("foto", DbDeger(g.FotografYolu));
    }

    private static GozlemListeOgesi ListeEsle(NpgsqlDataReader r)
    {
        string? davranisKodu = MetinVeyaNull(r, "davranis");
        return new GozlemListeOgesi
        {
            GozlemId = r.GetInt64(r.GetOrdinal("gozlem_id")),
            KullaniciId = r.GetInt32(r.GetOrdinal("kullanici_id")),
            KullaniciAdi = r.GetString(r.GetOrdinal("kullanici_adi")),
            GozlemZamani = YerelZamanOku(r, "gozlem_zamani"),
            TurkceAd = r.GetString(r.GetOrdinal("turkce_ad")),
            BilimselAd = r.GetString(r.GetOrdinal("bilimsel_ad")),
            Familya = r.GetString(r.GetOrdinal("familya")),
            Nokta = r.GetString(r.GetOrdinal("nokta")),
            Il = r.GetString(r.GetOrdinal("il")),
            Adet = r.GetInt32(r.GetOrdinal("adet")),
            AdetTahmini = r.GetBoolean(r.GetOrdinal("adet_tahmini")),
            Davranis = DavranisDonusturucu.KoddanCevir(davranisKodu)?.GorunenAd(),
            Notlar = MetinVeyaNull(r, "notlar"),
            FotografYolu = MetinVeyaNull(r, "fotograf_yolu")
        };
    }
}
