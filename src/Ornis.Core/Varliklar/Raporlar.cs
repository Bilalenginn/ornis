namespace Ornis.Core.Varliklar;

// Bu sınıflar veritabanındaki görünümlerin (VIEW) satırlarıdır.
// Sadece okunur; GridControl'e doğrudan bağlanır.

/// <summary>v_gozlem_listesi: gözlem, okunur adlarıyla.</summary>
public sealed class GozlemListeOgesi
{
    public long GozlemId { get; init; }
    public int KullaniciId { get; init; }
    public string KullaniciAdi { get; init; } = "";
    public DateTime GozlemZamani { get; init; }      // yerel saat
    public string TurkceAd { get; init; } = "";
    public string BilimselAd { get; init; } = "";
    public string Familya { get; init; } = "";
    public string Nokta { get; init; } = "";
    public string Il { get; init; } = "";
    public int Adet { get; init; }
    public bool AdetTahmini { get; init; }
    public string? Davranis { get; init; }            // ekranda görünen ad
    public string? Notlar { get; init; }
    public string? FotografYolu { get; init; }

    /// <summary>"~120" ya da "3" gibi ekranda gösterilecek adet.</summary>
    public string AdetMetni => AdetTahmini ? $"~{Adet}" : Adet.ToString();
}

/// <summary>v_donem_disi_gozlemler: beklenen dönem dışındaki (olağandışı) kayıtlar.</summary>
public sealed class DonemDisiGozlem
{
    public long GozlemId { get; init; }
    public DateTime GozlemZamani { get; init; }
    public string TurkceAd { get; init; } = "";
    public int Adet { get; init; }
    public int KullaniciId { get; init; }
}

/// <summary>v_yillik_ilk_son_gorulme: tür başına her yıl ilk/son görülme.</summary>
public sealed class YillikGorulme
{
    public int TurId { get; init; }
    public string TurkceAd { get; init; } = "";
    public int Yil { get; init; }
    public DateTime IlkGorulme { get; init; }
    public DateTime SonGorulme { get; init; }
    public long GozlemSayisi { get; init; }
    public long ToplamBirey { get; init; }
}
