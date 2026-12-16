namespace Ornis.Core.Varliklar;

/// <summary>Bir kuş türü (familya, koruma ve göç bilgisi okunur adlarıyla).</summary>
public sealed class Tur
{
    public int Id { get; init; }
    public required string TurkceAd { get; init; }
    public required string BilimselAd { get; init; }
    public string? IngilizceAd { get; init; }
    public short FamilyaId { get; init; }
    public string FamilyaAdi { get; init; } = "";
    public string KorumaKodu { get; init; } = "NE";
    public string KorumaAdi { get; init; } = "";
    public string GocmenlikKodu { get; init; } = "";
    public string GocmenlikAdi { get; init; } = "";
    public string? Aciklama { get; init; }
    public string? GorselYolu { get; init; }
    public bool Aktif { get; init; } = true;

    /// <summary>IUCN'de VU, EN veya CR: koruma altında dikkat isteyen tür.</summary>
    public bool TehditAltinda => KorumaKodu is "VU" or "EN" or "CR";

    public override string ToString() => $"{TurkceAd} ({BilimselAd})";
}

/// <summary>
/// Bir türün havzada BEKLENEN dönemi (ör. ilkbahar göçü Mart-Mayıs).
/// Aralık yıl sınırını geçebilir: kışlama Kasım(11) -> Şubat(2).
/// </summary>
public sealed class TurDonemi
{
    public int Id { get; init; }
    public int TurId { get; init; }
    public required string DonemKodu { get; init; }
    public string DonemAdi { get; init; } = "";
    public int BaslangicAy { get; init; }
    public int BitisAy { get; init; }
    public string? Kaynak { get; init; }

    /// <summary>
    /// Verilen ay bu dönemin içinde mi? Veritabanındaki ay_aralikta()
    /// fonksiyonunun C# karşılığı; aynı kuralı iki yerde test ediyoruz.
    /// </summary>
    public bool AyIcindeMi(int ay)
    {
        if (ay is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(ay), "Ay 1 ile 12 arasında olmalı.");

        return BaslangicAy <= BitisAy
            ? ay >= BaslangicAy && ay <= BitisAy        // normal aralık: 3..5
            : ay >= BaslangicAy || ay <= BitisAy;       // yılı geçen aralık: 11..2
    }

    public override string ToString() => $"{DonemAdi}: {AyAdi(BaslangicAy)} - {AyAdi(BitisAy)}";

    public static string AyAdi(int ay) => ay switch
    {
        1 => "Ocak", 2 => "Şubat", 3 => "Mart", 4 => "Nisan", 5 => "Mayıs", 6 => "Haziran",
        7 => "Temmuz", 8 => "Ağustos", 9 => "Eylül", 10 => "Ekim", 11 => "Kasım", 12 => "Aralık",
        _ => ay.ToString()
    };
}
