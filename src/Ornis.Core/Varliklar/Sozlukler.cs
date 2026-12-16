namespace Ornis.Core.Varliklar;

/// <summary>
/// Kod-ad çifti tutan sözlük (lookup) kayıtları: koruma durumu (IUCN),
/// göçmenlik durumu, dönem tipi. DevExpress LookUpEdit'e doğrudan bağlanır.
/// </summary>
public sealed record KodAd(string Kod, string Ad)
{
    public override string ToString() => Ad;
}

public sealed record Habitat(short Id, string Ad)
{
    public override string ToString() => Ad;
}

public sealed record Familya(short Id, string BilimselAd, string TurkceAd, string Takim)
{
    public override string ToString() => $"{TurkceAd} ({BilimselAd})";
}
