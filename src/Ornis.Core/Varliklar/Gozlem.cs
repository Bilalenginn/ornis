using Ornis.Core.Hatalar;

namespace Ornis.Core.Varliklar;

/// <summary>
/// Sistemin kalbi: bir kullanıcının bir noktada bir türü görmesi.
///
/// Kapsülleme: alanların set'i private. Nesne sadece <see cref="YeniOlustur"/>
/// ile kurulur ve sadece <see cref="Degistir"/> ile değişir; ikisi de aynı
/// <see cref="Dogrula"/> metodundan geçer. Böylece geçersiz bir Gozlem
/// nesnesi bellekte hiç var olamaz. Veritabanındaki CHECK kısıtları ikinci
/// savunma hattıdır.
/// </summary>
public sealed class Gozlem
{
    public const int EnAzAdet = 1;
    public const int EnCokAdet = 100_000;
    public const int NotEnUzun = 2000;
    private static readonly DateTimeOffset EnEskiTarih = new(1950, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan SaatFarkiPayi = TimeSpan.FromMinutes(5);

    public long Id { get; private set; }
    public int KullaniciId { get; }
    public int TurId { get; private set; }
    public int NoktaId { get; private set; }
    public DateTimeOffset GozlemZamani { get; private set; }
    public int Adet { get; private set; }
    public bool AdetTahmini { get; private set; }
    public Davranis? Davranis { get; private set; }
    public string? Notlar { get; private set; }
    public string? FotografYolu { get; private set; }

    /// <summary>Henüz veritabanına yazılmadı mı?</summary>
    public bool YeniMi => Id == 0;

    private Gozlem(int kullaniciId)
    {
        if (kullaniciId <= 0)
            throw new ArgumentOutOfRangeException(nameof(kullaniciId));
        KullaniciId = kullaniciId;
    }

    /// <summary>Formdan gelen bilgiyle yeni gözlem kurar (doğrulayarak).</summary>
    public static Gozlem YeniOlustur(int kullaniciId, GozlemGirdisi girdi)
    {
        var gozlem = new Gozlem(kullaniciId);
        gozlem.Degistir(girdi);
        return gozlem;
    }

    /// <summary>
    /// Veritabanından okunan satırı nesneye çevirir. Burada doğrulama
    /// yapılmaz: satır zaten veritabanı kısıtlarından geçerek yazıldı.
    /// Sadece veri katmanı kullanır.
    /// </summary>
    public static Gozlem VeritabanindanYukle(long id, int kullaniciId, int turId, int noktaId,
        DateTimeOffset zaman, int adet, bool adetTahmini, Davranis? davranis, string? notlar, string? fotografYolu)
    {
        return new Gozlem(kullaniciId)
        {
            Id = id,
            TurId = turId,
            NoktaId = noktaId,
            GozlemZamani = zaman,
            Adet = adet,
            AdetTahmini = adetTahmini,
            Davranis = davranis,
            Notlar = notlar,
            FotografYolu = fotografYolu
        };
    }

    /// <summary>Var olan gözlemin bilgilerini doğrulayarak değiştirir.</summary>
    public void Degistir(GozlemGirdisi girdi)
    {
        Dogrula(girdi);

        TurId = girdi.TurId;
        NoktaId = girdi.NoktaId;
        GozlemZamani = girdi.GozlemZamani;
        Adet = girdi.Adet;
        AdetTahmini = girdi.AdetTahmini;
        Davranis = girdi.Davranis;
        Notlar = string.IsNullOrWhiteSpace(girdi.Notlar) ? null : girdi.Notlar.Trim();
        FotografYolu = string.IsNullOrWhiteSpace(girdi.FotografYolu) ? null : girdi.FotografYolu.Trim();
    }

    /// <summary>Veritabanı yeni kaydın kimliğini verdikten sonra bir kez çağrılır.</summary>
    public void KimlikAta(long id)
    {
        if (!YeniMi)
            throw new InvalidOperationException("Bu gözlemin kimliği zaten atanmış.");
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id));
        Id = id;
    }

    private static void Dogrula(GozlemGirdisi g)
    {
        if (g.TurId <= 0)
            throw new DogrulamaHatasi("Bir tür seçmelisiniz.", nameof(g.TurId));
        if (g.NoktaId <= 0)
            throw new DogrulamaHatasi("Bir gözlem noktası seçmelisiniz.", nameof(g.NoktaId));
        if (g.Adet < EnAzAdet || g.Adet > EnCokAdet)
            throw new DogrulamaHatasi($"Adet {EnAzAdet} ile {EnCokAdet} arasında olmalı.", nameof(g.Adet));
        if (g.GozlemZamani > DateTimeOffset.Now + SaatFarkiPayi)
            throw new DogrulamaHatasi("Gözlem zamanı gelecekte olamaz.", nameof(g.GozlemZamani));
        if (g.GozlemZamani < EnEskiTarih)
            throw new DogrulamaHatasi("Gözlem zamanı 1950'den önce olamaz.", nameof(g.GozlemZamani));
        if (g.Notlar is { Length: > NotEnUzun })
            throw new DogrulamaHatasi($"Notlar en fazla {NotEnUzun} karakter olabilir.", nameof(g.Notlar));
        if (g.FotografYolu is { Length: > 260 })
            throw new DogrulamaHatasi("Fotoğraf yolu çok uzun (en fazla 260 karakter).", nameof(g.FotografYolu));
    }
}

/// <summary>Gözlem formundan servise taşınan bilgi (kimlik ve kullanıcı içermez).</summary>
public sealed record GozlemGirdisi(
    int TurId,
    int NoktaId,
    DateTimeOffset GozlemZamani,
    int Adet,
    bool AdetTahmini,
    Davranis? Davranis,
    string? Notlar,
    string? FotografYolu);
