using Npgsql;
using Ornis.Core.Arayuzler;
using Ornis.Core.Varliklar;

namespace Ornis.Altyapi.Veri;

public sealed class GozlemNoktasiDeposu : DepoTabani, IGozlemNoktasiDeposu
{
    public GozlemNoktasiDeposu(NpgsqlDataSource veriKaynagi) : base(veriKaynagi) { }

    private const string NoktaSecimi =
        """
        SELECT n.nokta_id, n.ad, n.il, n.ilce, n.habitat_id, h.ad AS habitat_adi,
               n.enlem, n.boylam, n.rakim_m, n.aciklama, n.ekleyen_kullanici, n.onayli
        FROM gozlem_noktalari n
        LEFT JOIN habitat_tipleri h ON h.habitat_id = n.habitat_id
        """;

    public async Task<IReadOnlyList<GozlemNoktasi>> KullanilabilirleriGetirAsync(int kullaniciId, CancellationToken ct = default) =>
        await ListeOkuAsync(
            NoktaSecimi + " WHERE n.onayli OR n.ekleyen_kullanici = @kullanici ORDER BY n.il, n.ad",
            Esle,
            p => p.AddWithValue("kullanici", kullaniciId), ct);

    public async Task<IReadOnlyList<GozlemNoktasi>> OnayBekleyenleriGetirAsync(CancellationToken ct = default) =>
        await ListeOkuAsync(NoktaSecimi + " WHERE NOT n.onayli ORDER BY n.olusturma_zamani", Esle, ct: ct);

    public Task<int> EkleAsync(GozlemNoktasi nokta, CancellationToken ct = default)
    {
        nokta.Dogrula();
        return TekDegerAsync<int>(
            """
            INSERT INTO gozlem_noktalari (ad, il, ilce, habitat_id, enlem, boylam, rakim_m, aciklama,
                                          ekleyen_kullanici, onayli)
            VALUES (@ad, @il, @ilce, @habitat, @enlem, @boylam, @rakim, @aciklama, @ekleyen, @onayli)
            RETURNING nokta_id
            """,
            p =>
            {
                p.AddWithValue("ad", nokta.Ad.Trim());
                p.AddWithValue("il", nokta.Il.Trim());
                p.AddWithValue("ilce", DbDeger(nokta.Ilce));
                p.AddWithValue("habitat", DbDeger(nokta.HabitatId));
                p.AddWithValue("enlem", nokta.Enlem);
                p.AddWithValue("boylam", nokta.Boylam);
                p.AddWithValue("rakim", DbDeger(nokta.RakimM));
                p.AddWithValue("aciklama", DbDeger(nokta.Aciklama));
                p.AddWithValue("ekleyen", DbDeger(nokta.EkleyenKullaniciId));
                p.AddWithValue("onayli", nokta.Onayli);
            }, ct);
    }

    public Task OnaylaAsync(int noktaId, CancellationToken ct = default) =>
        CalistirAsync("UPDATE gozlem_noktalari SET onayli = true WHERE nokta_id = @id",
            p => p.AddWithValue("id", noktaId), ct);

    public async Task<IReadOnlyList<Habitat>> HabitatlariGetirAsync(CancellationToken ct = default) =>
        await ListeOkuAsync("SELECT habitat_id, ad FROM habitat_tipleri ORDER BY ad",
            r => new Habitat(r.GetInt16(0), r.GetString(1)), ct: ct);

    private static GozlemNoktasi Esle(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("nokta_id")),
        Ad = r.GetString(r.GetOrdinal("ad")),
        Il = r.GetString(r.GetOrdinal("il")),
        Ilce = MetinVeyaNull(r, "ilce"),
        HabitatId = KisaSayiVeyaNull(r, "habitat_id"),
        HabitatAdi = MetinVeyaNull(r, "habitat_adi"),
        Enlem = r.GetDecimal(r.GetOrdinal("enlem")),
        Boylam = r.GetDecimal(r.GetOrdinal("boylam")),
        RakimM = KisaSayiVeyaNull(r, "rakim_m"),
        Aciklama = MetinVeyaNull(r, "aciklama"),
        EkleyenKullaniciId = SayiVeyaNull(r, "ekleyen_kullanici"),
        Onayli = r.GetBoolean(r.GetOrdinal("onayli"))
    };
}
