using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Text.Json;

namespace Ornis.WinForms.Gorunum;

/// <summary>Fotoğrafçı ve lisans bilgisi (Creative Commons fotoğraflar kaynak göstermeyi şart koşar).</summary>
public sealed record GorselKaynagi(string Yazar, string Lisans, string Kaynak);

/// <summary>
/// Tür ve gözlem fotoğraflarını yükler. Veritabanındaki yol uygulama klasörüne
/// göre görelidir (ör. "Gorseller/Turler/Turna.jpg"); tam yol da kabul edilir.
/// Resimler ve küçük önizlemeler bir kez okunup bellekte tutulur.
/// </summary>
public static class TurGorselleri
{
    private static readonly Dictionary<string, Image?> _onbellek = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, Image?> _kucukler = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, Dictionary<string, GorselKaynagi>> _kaynaklar = new(StringComparer.OrdinalIgnoreCase);

    public static string? TamYol(string? yol)
    {
        if (string.IsNullOrWhiteSpace(yol))
            return null;
        return Path.IsPathRooted(yol) ? yol : Path.Combine(AppContext.BaseDirectory, yol);
    }

    /// <summary>Resmi getirir; dosya yoksa ya da bozuksa null.</summary>
    public static Image? Getir(string? yol)
    {
        var tam = TamYol(yol);
        if (tam is null)
            return null;
        if (_onbellek.TryGetValue(tam, out var hazir))
            return hazir;

        var resim = DosyadanOku(tam);
        _onbellek[tam] = resim;
        return resim;
    }

    /// <summary>Dosyayı kilitlemeden okur; okunamazsa null.</summary>
    public static Image? DosyadanOku(string tamYol)
    {
        try
        {
            return File.Exists(tamYol) ? Image.FromStream(new MemoryStream(File.ReadAllBytes(tamYol))) : null;
        }
        catch (Exception hata) when (hata is ArgumentException or IOException or OutOfMemoryException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Tablo satırları için kırpılmış küçük önizleme (ör. 72x52).</summary>
    public static Image? Kucuk(string? yol, Size boyut)
    {
        var tam = TamYol(yol);
        if (tam is null)
            return null;
        string anahtar = $"{tam}|{boyut.Width}x{boyut.Height}";
        if (_kucukler.TryGetValue(anahtar, out var hazir))
            return hazir;

        Bitmap? kucuk = null;
        if (Getir(yol) is { } resim)
        {
            kucuk = new Bitmap(boyut.Width, boyut.Height);
            using var g = Graphics.FromImage(kucuk);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using var yolSekli = OrnisTema.YuvarlakDikdortgen(new Rectangle(0, 0, boyut.Width - 1, boyut.Height - 1), OrnisTema.KoseKucuk);
            g.SetClip(yolSekli);
            g.DrawImage(resim, new Rectangle(Point.Empty, boyut), KapakPaneli.KirpmaAlani(resim.Size, boyut), GraphicsUnit.Pixel);
        }
        _kucukler[anahtar] = kucuk;
        return kucuk;
    }

    /// <summary>
    /// Yapay zekâya gönderilecek fotoğrafı hazırlar: uzun kenarı en fazla
    /// <paramref name="enUzunKenar"/> piksel olacak şekilde küçültür ve JPEG yapar.
    /// Küçük resim hem isteği hızlandırır hem de modelin belleğini korur.
    /// </summary>
    public static byte[] YapayZekaIcinHazirla(Image resim, int enUzunKenar = 1024)
    {
        float oran = Math.Min(1f, (float)enUzunKenar / Math.Max(resim.Width, resim.Height));
        int w = Math.Max(1, (int)(resim.Width * oran)), h = Math.Max(1, (int)(resim.Height * oran));

        using var kucuk = new Bitmap(w, h);
        using (var g = Graphics.FromImage(kucuk))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.Clear(Color.White);
            g.DrawImage(resim, 0, 0, w, h);
        }

        var kodlayici = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
        using var parametreler = new EncoderParameters(1);
        parametreler.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 88L);
        using var akis = new MemoryStream();
        kucuk.Save(akis, kodlayici, parametreler);
        return akis.ToArray();
    }

    /// <summary>Fotoğrafın kaynak bilgisi: dosyanın bulunduğu klasördeki kaynaklar.json içinden.</summary>
    public static GorselKaynagi? Kaynak(string? yol)
    {
        var tam = TamYol(yol);
        if (tam is null || Path.GetDirectoryName(tam) is not { } klasor)
            return null;

        if (!_kaynaklar.TryGetValue(klasor, out var liste))
        {
            liste = new(StringComparer.OrdinalIgnoreCase);
            try
            {
                string dosya = Path.Combine(klasor, "kaynaklar.json");
                if (File.Exists(dosya))
                {
                    var okunan = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(File.ReadAllText(dosya));
                    foreach (var (ad, bilgi) in okunan ?? new())
                        liste[ad] = new GorselKaynagi(
                            bilgi.GetProperty("yazar").GetString() ?? "",
                            bilgi.GetProperty("lisans").GetString() ?? "",
                            bilgi.GetProperty("kaynak").GetString() ?? "");
                }
            }
            catch (Exception hata) when (hata is IOException or JsonException or KeyNotFoundException or InvalidOperationException)
            {
                // Kaynak listesi okunamazsa sadece alt yazı gösterilmez.
            }
            _kaynaklar[klasor] = liste;
        }
        return liste.TryGetValue(Path.GetFileName(tam), out var k) ? k : null;
    }
}
