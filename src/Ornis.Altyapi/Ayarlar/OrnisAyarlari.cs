using System.Text.Json;

namespace Ornis.Altyapi.Ayarlar;

/// <summary>
/// ornis.ayarlar.json dosyasındaki ayarlar. Veritabanı şifresi bu dosyada
/// durduğu için dosya GitHub'a yüklenmez (.gitignore); depoda sadece
/// ornis.ayarlar.ornek.json bulunur.
/// </summary>
public sealed class OrnisAyarlari
{
    public const string DosyaAdi = "ornis.ayarlar.json";

    public string BaglantiMetni { get; set; } = "";
    public string OllamaAdresi { get; set; } = "http://localhost:11434";
    public string OllamaModeli { get; set; } = "qwen2.5:7b";

    /// <summary>Fotoğraftan tür tanı için görüntü anlayabilen model (ör. qwen3.5:9b).</summary>
    public string OllamaGorselModeli { get; set; } = "qwen3.5:9b";
    public int OllamaZamanAsimiSaniye { get; set; } = 120;

    /// <summary>Uygulamanın çalıştığı klasördeki ayar dosyasını okur.</summary>
    public static OrnisAyarlari Yukle(string? klasor = null)
    {
        string yol = Path.Combine(klasor ?? AppContext.BaseDirectory, DosyaAdi);
        if (!File.Exists(yol))
            throw new FileNotFoundException(
                $"Ayar dosyası bulunamadı: {yol}\n" +
                "ornis.ayarlar.ornek.json dosyasını ornis.ayarlar.json adıyla kopyalayıp veritabanı şifrenizi yazın.", yol);

        var secenekler = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip };
        var ayarlar = JsonSerializer.Deserialize<OrnisAyarlari>(File.ReadAllText(yol), secenekler)
                      ?? throw new InvalidDataException("Ayar dosyası okunamadı: " + yol);

        if (string.IsNullOrWhiteSpace(ayarlar.BaglantiMetni))
            throw new InvalidDataException("Ayar dosyasında BaglantiMetni boş.");
        return ayarlar;
    }
}
