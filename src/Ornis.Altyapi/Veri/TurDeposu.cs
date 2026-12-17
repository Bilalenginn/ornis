using Npgsql;
using Ornis.Core.Arayuzler;
using Ornis.Core.Varliklar;

namespace Ornis.Altyapi.Veri;

public sealed class TurDeposu : DepoTabani, ITurDeposu
{
    public TurDeposu(NpgsqlDataSource veriKaynagi) : base(veriKaynagi) { }

    private const string TurSecimi =
        """
        SELECT t.tur_id, t.turkce_ad, t.bilimsel_ad, t.ingilizce_ad, t.familya_id,
               f.turkce_ad AS familya_adi, t.koruma_kodu, k.ad AS koruma_adi,
               t.gocmenlik_kodu, g.ad AS gocmenlik_adi, t.aciklama, t.gorsel_yolu, t.aktif
        FROM turler t
        JOIN familyalar          f ON f.familya_id = t.familya_id
        JOIN koruma_durumlari    k ON k.kod        = t.koruma_kodu
        JOIN gocmenlik_durumlari g ON g.kod        = t.gocmenlik_kodu
        """;

    private const string DonemSecimi =
        """
        SELECT d.tur_donem_id, d.tur_id, d.donem_kodu, dt.ad AS donem_adi,
               d.baslangic_ay, d.bitis_ay, d.kaynak
        FROM tur_donemleri d
        JOIN donem_tipleri dt ON dt.kod = d.donem_kodu
        """;

    public async Task<IReadOnlyList<Tur>> TumunuGetirAsync(bool sadeceAktif = true, CancellationToken ct = default) =>
        await ListeOkuAsync(
            TurSecimi + " WHERE (@hepsi OR t.aktif) ORDER BY t.turkce_ad",
            TurEsle,
            p => p.AddWithValue("hepsi", !sadeceAktif), ct);

    public Task<Tur?> GetirAsync(int turId, CancellationToken ct = default) =>
        TekOkuAsync(TurSecimi + " WHERE t.tur_id = @id", TurEsle,
            p => p.AddWithValue("id", turId), ct);

    public async Task<IReadOnlyList<TurDonemi>> DonemleriGetirAsync(int turId, CancellationToken ct = default) =>
        await ListeOkuAsync(DonemSecimi + " WHERE d.tur_id = @id ORDER BY d.baslangic_ay", DonemEsle,
            p => p.AddWithValue("id", turId), ct);

    public async Task<IReadOnlyList<TurDonemi>> TumDonemleriGetirAsync(CancellationToken ct = default) =>
        await ListeOkuAsync(DonemSecimi + " ORDER BY d.tur_id, d.baslangic_ay", DonemEsle, ct: ct);

    public async Task<IReadOnlyList<Familya>> FamilyalariGetirAsync(CancellationToken ct = default) =>
        await ListeOkuAsync(
            "SELECT familya_id, bilimsel_ad, turkce_ad, takim FROM familyalar ORDER BY turkce_ad",
            r => new Familya(r.GetInt16(0), r.GetString(1), r.GetString(2), r.GetString(3)), ct: ct);

    public async Task<IReadOnlyList<KodAd>> KorumaDurumlariniGetirAsync(CancellationToken ct = default) =>
        await ListeOkuAsync("SELECT kod, ad FROM koruma_durumlari ORDER BY sira",
            r => new KodAd(r.GetString(0).Trim(), r.GetString(1)), ct: ct);

    private static Tur TurEsle(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("tur_id")),
        TurkceAd = r.GetString(r.GetOrdinal("turkce_ad")),
        BilimselAd = r.GetString(r.GetOrdinal("bilimsel_ad")),
        IngilizceAd = MetinVeyaNull(r, "ingilizce_ad"),
        FamilyaId = r.GetInt16(r.GetOrdinal("familya_id")),
        FamilyaAdi = r.GetString(r.GetOrdinal("familya_adi")),
        KorumaKodu = r.GetString(r.GetOrdinal("koruma_kodu")).Trim(),   // char(2)
        KorumaAdi = r.GetString(r.GetOrdinal("koruma_adi")),
        GocmenlikKodu = r.GetString(r.GetOrdinal("gocmenlik_kodu")),
        GocmenlikAdi = r.GetString(r.GetOrdinal("gocmenlik_adi")),
        Aciklama = MetinVeyaNull(r, "aciklama"),
        GorselYolu = MetinVeyaNull(r, "gorsel_yolu"),
        Aktif = r.GetBoolean(r.GetOrdinal("aktif"))
    };

    private static TurDonemi DonemEsle(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("tur_donem_id")),
        TurId = r.GetInt32(r.GetOrdinal("tur_id")),
        DonemKodu = r.GetString(r.GetOrdinal("donem_kodu")),
        DonemAdi = r.GetString(r.GetOrdinal("donem_adi")),
        BaslangicAy = r.GetInt16(r.GetOrdinal("baslangic_ay")),
        BitisAy = r.GetInt16(r.GetOrdinal("bitis_ay")),
        Kaynak = MetinVeyaNull(r, "kaynak")
    };
}
