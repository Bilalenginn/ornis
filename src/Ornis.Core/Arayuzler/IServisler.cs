using Ornis.Core.Varliklar;

namespace Ornis.Core.Arayuzler;

/// <summary>
/// Şifre hash'leme. Core hangi algoritmanın kullanıldığını bilmez;
/// Altyapı BCrypt ile gerçekler. Algoritma değişirse sadece o sınıf değişir.
/// </summary>
public interface ISifreHashleyici
{
    string Hashle(string sifre);
    bool Dogrula(string sifre, string hash);
}

/// <summary>Kullanıcının serbest tarifinden tür adayı öneren servis (Ollama).</summary>
public interface ITurTaniServisi
{
    Task<IReadOnlyList<TurAdayi>> TurOnerAsync(TurTaniIstegi istek, CancellationToken ct = default);
    Task<bool> ErisilebilirMiAsync(CancellationToken ct = default);

    /// <summary>Fotoğraftaki kuşu tanır: görülen özellikler + listeden adaylar.</summary>
    Task<GorselTaniSonucu> GorseldenOnerAsync(GorselTaniIstegi istek, CancellationToken ct = default);

    /// <summary>Görüntü anlayabilen model kurulu ve çalışıyor mu?</summary>
    Task<bool> GorselModelHazirMiAsync(CancellationToken ct = default);
}

/// <summary>Fotoğrafla tür tanı isteği. Görsel JPEG/PNG baytlarıdır.</summary>
public sealed record GorselTaniIstegi(
    byte[] Gorsel,
    string? EkNot,
    IReadOnlyList<Tur> Turler,
    IReadOnlyList<TurDonemi> Donemler,
    int Ay,
    string? Habitat);

/// <summary>Modelin fotoğrafta gördükleri (betimleme) ve listeden seçtiği adaylar.</summary>
public sealed record GorselTaniSonucu(string Betimleme, IReadOnlyList<TurAdayi> Adaylar);

/// <summary>Yapay zekâya gönderilen istek: tarif + aday listesi + ay.</summary>
public sealed record TurTaniIstegi(
    string Tarif,
    IReadOnlyList<Tur> Turler,
    IReadOnlyList<TurDonemi> Donemler,
    int Ay,
    string? Habitat);

/// <summary>Yapay zekânın önerdiği tek aday. Tur nesnesi veritabanındaki gerçek türdür.</summary>
public sealed record TurAdayi(Tur Tur, int GuvenYuzdesi, string Gerekce)
{
    public string TurkceAd => Tur.TurkceAd;
    public string BilimselAd => Tur.BilimselAd;
}
