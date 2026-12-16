namespace Ornis.Core.Varliklar;

/// <summary>Gözlem anındaki davranış. Veritabanında küçük harfli kod olarak durur.</summary>
public enum Davranis
{
    Beslenme,
    Ucus,
    Dinlenme,
    Ureme,
    Yuva,
    Sarki,
    Diger
}

/// <summary>Enum ile veritabanı kodu ve ekranda görünen ad arasında çeviri.</summary>
public static class DavranisDonusturucu
{
    private static readonly Dictionary<Davranis, (string Kod, string Ad)> Tablo = new()
    {
        [Davranis.Beslenme] = ("beslenme", "Beslenme"),
        [Davranis.Ucus]     = ("ucus",     "Uçuş"),
        [Davranis.Dinlenme] = ("dinlenme", "Dinlenme"),
        [Davranis.Ureme]    = ("ureme",    "Üreme / kur"),
        [Davranis.Yuva]     = ("yuva",     "Yuva"),
        [Davranis.Sarki]    = ("sarki",    "Ötüş"),
        [Davranis.Diger]    = ("diger",    "Diğer"),
    };

    public static string VeritabaniKodu(this Davranis d) => Tablo[d].Kod;

    public static string GorunenAd(this Davranis d) => Tablo[d].Ad;

    public static Davranis? KoddanCevir(string? kod)
    {
        if (string.IsNullOrEmpty(kod)) return null;
        foreach (var (davranis, deger) in Tablo)
            if (deger.Kod == kod) return davranis;
        throw new ArgumentException($"Bilinmeyen davranış kodu: {kod}", nameof(kod));
    }

    /// <summary>Açılır liste için (değer, ad) çiftleri.</summary>
    public static IReadOnlyList<KeyValuePair<Davranis, string>> Secenekler() =>
        Tablo.Select(x => new KeyValuePair<Davranis, string>(x.Key, x.Value.Ad)).ToList();
}
