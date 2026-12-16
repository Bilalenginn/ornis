namespace Ornis.Core.Varliklar;

/// <summary>
/// Gözlemin yapıldığı yer. Kullanıcının eklediği nokta yönetici onayına
/// kadar sadece ekleyen kullanıcıya görünür.
/// </summary>
public sealed class GozlemNoktasi
{
    // Veritabanındaki CHECK kısıtlarıyla aynı sınırlar (havzayı kabaca kapsayan kutu).
    public const decimal EnlemMin = 37.5m, EnlemMax = 40.0m;
    public const decimal BoylamMin = 41.5m, BoylamMax = 44.5m;
    public const int RakimMin = 1500, RakimMax = 4100;

    public int Id { get; init; }
    public required string Ad { get; init; }
    public required string Il { get; init; }
    public string? Ilce { get; init; }
    public short? HabitatId { get; init; }
    public string? HabitatAdi { get; init; }
    public decimal Enlem { get; init; }
    public decimal Boylam { get; init; }
    public short? RakimM { get; init; }
    public string? Aciklama { get; init; }
    public int? EkleyenKullaniciId { get; init; }
    public bool Onayli { get; init; }

    /// <summary>Kurallara uymayan alan varsa <see cref="Hatalar.DogrulamaHatasi"/> fırlatır.</summary>
    public void Dogrula()
    {
        if (string.IsNullOrWhiteSpace(Ad) || Ad.Trim().Length > 100)
            throw new Hatalar.DogrulamaHatasi("Nokta adı boş olamaz ve en fazla 100 karakter olabilir.", nameof(Ad));
        if (string.IsNullOrWhiteSpace(Il) || Il.Trim().Length > 30)
            throw new Hatalar.DogrulamaHatasi("İl boş olamaz.", nameof(Il));
        if (Enlem < EnlemMin || Enlem > EnlemMax)
            throw new Hatalar.DogrulamaHatasi($"Enlem {EnlemMin}-{EnlemMax} arasında olmalı (Van Gölü Havzası).", nameof(Enlem));
        if (Boylam < BoylamMin || Boylam > BoylamMax)
            throw new Hatalar.DogrulamaHatasi($"Boylam {BoylamMin}-{BoylamMax} arasında olmalı (Van Gölü Havzası).", nameof(Boylam));
        if (RakimM is { } r && (r < RakimMin || r > RakimMax))
            throw new Hatalar.DogrulamaHatasi($"Rakım {RakimMin}-{RakimMax} m arasında olmalı.", nameof(RakimM));
    }

    public override string ToString() => Onayli ? $"{Ad} ({Il})" : $"{Ad} ({Il}) - onay bekliyor";
}
