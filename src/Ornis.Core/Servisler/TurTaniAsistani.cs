using Ornis.Core.Arayuzler;
using Ornis.Core.Hatalar;
using Ornis.Core.Varliklar;

namespace Ornis.Core.Servisler;

/// <summary>
/// Kullanıcının "gördüğüm kuş şöyleydi" tarifinden tür adayı önerir.
/// Tür listesini veritabanından alır, yapay zekâ servisine verir.
/// Hangi yapay zekânın kullanıldığını bilmez (ITurTaniServisi).
/// </summary>
public sealed class TurTaniAsistani
{
    public const int TarifEnKisa = 10;
    public const int TarifEnUzun = 1000;

    private readonly ITurDeposu _turler;
    private readonly ITurTaniServisi _yapayZeka;

    public TurTaniAsistani(ITurDeposu turler, ITurTaniServisi yapayZeka)
    {
        _turler = turler ?? throw new ArgumentNullException(nameof(turler));
        _yapayZeka = yapayZeka ?? throw new ArgumentNullException(nameof(yapayZeka));
    }

    /// <summary>Fotoğraf en fazla bu kadar bayt olabilir (arayüz zaten küçültüp gönderir).</summary>
    public const int GorselEnBuyukBayt = 8 * 1024 * 1024;

    public Task<bool> HazirMiAsync(CancellationToken ct = default) => _yapayZeka.ErisilebilirMiAsync(ct);

    public Task<bool> GorselHazirMiAsync(CancellationToken ct = default) => _yapayZeka.GorselModelHazirMiAsync(ct);

    /// <summary>Fotoğraftan tür tanı. Ek not (ör. "sazlıkta, ötüşü cıvıl cıvıl") isteğe bağlıdır.</summary>
    public async Task<GorselTaniSonucu> GorseldenOnerAsync(byte[] gorsel, string? ekNot, DateTime gozlemTarihi,
        string? habitat, CancellationToken ct = default)
    {
        if (gorsel is null || gorsel.Length == 0)
            throw new DogrulamaHatasi("Önce kuşun fotoğrafını seçin.", nameof(gorsel));
        if (gorsel.Length > GorselEnBuyukBayt)
            throw new DogrulamaHatasi("Fotoğraf çok büyük (en fazla 8 MB).", nameof(gorsel));

        ekNot = string.IsNullOrWhiteSpace(ekNot) ? null : ekNot.Trim();
        if (ekNot is { Length: > TarifEnUzun })
            throw new DogrulamaHatasi($"Not en fazla {TarifEnUzun} karakter olabilir.", nameof(ekNot));

        var turler = await _turler.TumunuGetirAsync(sadeceAktif: true, ct);
        var donemler = await _turler.TumDonemleriGetirAsync(ct);
        var istek = new GorselTaniIstegi(gorsel, ekNot, turler, donemler, gozlemTarihi.Month, habitat);
        return await _yapayZeka.GorseldenOnerAsync(istek, ct);
    }

    public async Task<IReadOnlyList<TurAdayi>> OnerAsync(string tarif, DateTime gozlemTarihi, string? habitat,
        CancellationToken ct = default)
    {
        tarif = (tarif ?? "").Trim();
        if (tarif.Length < TarifEnKisa)
            throw new DogrulamaHatasi("Kuşu biraz daha ayrıntılı tarif edin (renk, boy, gaga, nerede gördünüz...).", nameof(tarif));
        if (tarif.Length > TarifEnUzun)
            throw new DogrulamaHatasi($"Tarif en fazla {TarifEnUzun} karakter olabilir.", nameof(tarif));

        var turler = await _turler.TumunuGetirAsync(sadeceAktif: true, ct);
        var donemler = await _turler.TumDonemleriGetirAsync(ct);

        var istek = new TurTaniIstegi(tarif, turler, donemler, gozlemTarihi.Month, habitat);
        return await _yapayZeka.TurOnerAsync(istek, ct);
    }
}
