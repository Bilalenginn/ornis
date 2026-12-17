using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Ornis.Core.Arayuzler;
using Ornis.Core.Hatalar;
using Ornis.Core.Varliklar;

namespace Ornis.Altyapi.YapayZeka;

/// <summary>
/// Yerelde çalışan Ollama ile tür tanı. İnternet ve ücret yok; model
/// bilgisayarda çalışır (http://localhost:11434).
///
/// Halüsinasyona karşı üç önlem:
///  1) Model sadece bizim verdiğimiz listeden seçebilir (istemde yazıyor).
///  2) Cevap JSON şemasıyla zorlanır (Ollama "format" alanı).
///  3) Dönen her tur_id veritabanındaki listeyle karşılaştırılır; listede
///     olmayan id sessizce atılır. Model ne derse desin ekrana sadece
///     gerçek türler gelir.
/// </summary>
public sealed class OllamaTurTaniServisi : ITurTaniServisi, IDisposable
{
    public const int EnFazlaAday = 3;

    private readonly HttpClient _http;
    private readonly string _model;
    private readonly string _gorselModel;

    public OllamaTurTaniServisi(string adres, string model, string gorselModel, TimeSpan zamanAsimi)
    {
        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model adı boş.", nameof(model));

        _model = model;
        _gorselModel = string.IsNullOrWhiteSpace(gorselModel) ? model : gorselModel;
        // İlk istekte model belleğe yükleneceği için zaman aşımı uzun tutuluyor.
        _http = new HttpClient { BaseAddress = new Uri(adres.TrimEnd('/') + "/"), Timeout = zamanAsimi };
    }

    public Task<bool> ErisilebilirMiAsync(CancellationToken ct = default) => ModelVarMiAsync(_model, ct);

    public Task<bool> GorselModelHazirMiAsync(CancellationToken ct = default) => ModelVarMiAsync(_gorselModel, ct);

    private async Task<bool> ModelVarMiAsync(string model, CancellationToken ct)
    {
        try
        {
            using var cevap = await _http.GetAsync("api/tags", ct);
            if (!cevap.IsSuccessStatusCode) return false;

            var govde = await cevap.Content.ReadFromJsonAsync<JsonObject>(cancellationToken: ct);
            var modeller = govde?["models"]?.AsArray() ?? new JsonArray();
            // "qwen2.5:7b" ve "qwen2.5:7b-instruct-..." gibi adları kabul et.
            return modeller.Any(m => (m?["name"]?.GetValue<string>() ?? "")
                .StartsWith(model, StringComparison.OrdinalIgnoreCase));
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }

    public async Task<IReadOnlyList<TurAdayi>> TurOnerAsync(TurTaniIstegi istek, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(istek);
        if (istek.Turler.Count == 0)
            throw new TurTaniHatasi("Veritabanında tür yok; önce tür listesini yükleyin.");

        string icerik = await SohbetAsync(_model, SistemIstemi(istek), KullaniciIstemi(istek), null, CevapSemasi(false), ct);
        return CevabiCoz(icerik, istek.Turler);
    }

    public async Task<GorselTaniSonucu> GorseldenOnerAsync(GorselTaniIstegi istek, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(istek);
        if (istek.Turler.Count == 0)
            throw new TurTaniHatasi("Veritabanında tür yok; önce tür listesini yükleyin.");

        var ozet = new TurTaniIstegi("", istek.Turler, istek.Donemler, istek.Ay, istek.Habitat);
        string sistem = GorselSistemIstemi(ozet);
        string kullanici = "Fotoğraftaki kuş hangi tür?" +
                           (istek.EkNot is null ? "" : $"\nGözlemcinin notu: {istek.EkNot}") +
                           (string.IsNullOrWhiteSpace(istek.Habitat) ? "" : $"\nGörüldüğü yer: {istek.Habitat}");

        string icerik = await SohbetAsync(_gorselModel, sistem, kullanici, istek.Gorsel, CevapSemasi(true), ct);

        string betimleme = "";
        try { betimleme = JsonNode.Parse(icerik)?["betimleme"]?.GetValue<string>()?.Trim() ?? ""; }
        catch (Exception e) when (e is JsonException or InvalidOperationException) { }

        IReadOnlyList<TurAdayi> adaylar;
        try
        {
            adaylar = CevabiCoz(icerik, istek.Turler);
        }
        catch (TurTaniHatasi) when (betimleme.Length > 0)
        {
            adaylar = Array.Empty<TurAdayi>();   // kuşu betimledi ama listeden seçemedi: betimleme yine gösterilir
        }
        return new GorselTaniSonucu(betimleme, adaylar);
    }

    /// <summary>Ollama /api/chat çağrısı; JSON şemalı cevabın içeriğini döndürür.</summary>
    private async Task<string> SohbetAsync(string model, string sistem, string kullanici, byte[]? gorsel,
        JsonObject sema, CancellationToken ct)
    {
        var kullaniciMesaji = new JsonObject { ["role"] = "user", ["content"] = kullanici };
        if (gorsel is not null)
            kullaniciMesaji["images"] = new JsonArray(Convert.ToBase64String(gorsel));

        var govde = new JsonObject
        {
            ["model"] = model,
            ["stream"] = false,
            ["think"] = false,          // "düşünen" modellerde uzun iç monoloğu kapat: daha hızlı cevap
            ["format"] = sema,
            ["options"] = new JsonObject { ["temperature"] = 0.2 },
            ["messages"] = new JsonArray
            {
                new JsonObject { ["role"] = "system", ["content"] = sistem },
                kullaniciMesaji
            }
        };

        try
        {
            using var cevap = await _http.PostAsJsonAsync("api/chat", govde, ct);
            if (!cevap.IsSuccessStatusCode)
            {
                string hata = await cevap.Content.ReadAsStringAsync(ct);
                throw new TurTaniHatasi($"Ollama hata döndürdü ({(int)cevap.StatusCode}): {hata}. " +
                                        $"Model indirildi mi? Komut: ollama pull {model}");
            }

            var json = await cevap.Content.ReadFromJsonAsync<JsonObject>(cancellationToken: ct);
            return json?["message"]?["content"]?.GetValue<string>()
                   ?? throw new TurTaniHatasi("Ollama boş cevap döndürdü.");
        }
        catch (HttpRequestException e)
        {
            throw new TurTaniHatasi("Ollama'ya ulaşılamadı. Ollama açık mı? (Başlat menüsünden Ollama'yı çalıştırın.)", e);
        }
        catch (TaskCanceledException e) when (!ct.IsCancellationRequested)
        {
            throw new TurTaniHatasi("Ollama zamanında cevap vermedi. İlk istekte model yükleniyor olabilir, tekrar deneyin.", e);
        }
    }

    /// <summary>Model cevabını gerçek türlerle eşleştirir; listede olmayanları atar.</summary>
    internal static IReadOnlyList<TurAdayi> CevabiCoz(string icerik, IReadOnlyList<Tur> turler)
    {
        JsonNode? kok;
        try
        {
            kok = JsonNode.Parse(icerik);
        }
        catch (JsonException e)
        {
            throw new TurTaniHatasi("Modelin cevabı okunamadı (geçersiz JSON).", e);
        }

        var turSozlugu = turler.ToDictionary(t => t.Id);
        var adaylar = new List<TurAdayi>();

        foreach (var oge in kok?["adaylar"]?.AsArray() ?? new JsonArray())
        {
            if (oge is null) continue;
            int? id = SayiOku(oge["tur_id"]);
            if (id is null || !turSozlugu.TryGetValue(id.Value, out var tur)) continue;    // uydurma id
            if (adaylar.Any(a => a.Tur.Id == tur.Id)) continue;                            // tekrar

            int guven = Math.Clamp(SayiOku(oge["guven"]) ?? 0, 0, 100);
            string gerekce = oge["gerekce"]?.GetValue<string>()?.Trim() ?? "";
            adaylar.Add(new TurAdayi(tur, guven, gerekce));
        }

        if (adaylar.Count == 0)
            throw new TurTaniHatasi("Model listedeki türlerden birini öneremedi. Tarifi biraz daha ayrıntılandırıp tekrar deneyin.");

        return adaylar.OrderByDescending(a => a.GuvenYuzdesi).Take(EnFazlaAday).ToList();
    }

    private static int? SayiOku(JsonNode? dugum)
    {
        if (dugum is not JsonValue deger) return null;
        if (deger.TryGetValue<int>(out int i)) return i;
        if (deger.TryGetValue<double>(out double d)) return (int)Math.Round(d);
        if (deger.TryGetValue<string>(out string? s) && int.TryParse(s, out i)) return i;
        return null;
    }

    private static JsonObject CevapSemasi(bool betimlemeli)
    {
        var sema = TemelSema();
        if (betimlemeli)
        {
            sema["properties"]!["betimleme"] = new JsonObject { ["type"] = "string" };
            sema["required"] = new JsonArray("betimleme", "adaylar");
        }
        return sema;
    }

    private static JsonObject TemelSema() => new()
    {
        ["type"] = "object",
        ["properties"] = new JsonObject
        {
            ["adaylar"] = new JsonObject
            {
                ["type"] = "array",
                ["items"] = new JsonObject
                {
                    ["type"] = "object",
                    ["properties"] = new JsonObject
                    {
                        ["tur_id"] = new JsonObject { ["type"] = "integer" },
                        ["guven"] = new JsonObject { ["type"] = "integer" },
                        ["gerekce"] = new JsonObject { ["type"] = "string" }
                    },
                    ["required"] = new JsonArray("tur_id", "guven", "gerekce")
                }
            }
        },
        ["required"] = new JsonArray("adaylar")
    };

    private static string GorselSistemIstemi(TurTaniIstegi istek)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Sen Van Gölü Havzası (Türkiye) kuşları konusunda uzman bir ornitologsun.");
        sb.AppendLine("Kullanıcı bir kuş fotoğrafı gönderecek. Önce fotoğrafta GÖRDÜKLERİNİ betimle, sonra AŞAĞIDAKİ LİSTEDEN en olası türleri seç.");
        sb.AppendLine("Kurallar:");
        sb.AppendLine("- betimleme: Türkçe 2-3 cümle; tüy renkleri, gaga, bacak, boy, duruş, ortam gibi fotoğrafta gerçekten görülen ayırt edici özellikler.");
        sb.AppendLine("- Fotoğrafta kuş yoksa ya da çok bulanıksa betimlemede bunu söyle ve adaylar listesini boş bırak.");
        sb.AppendLine("- SADECE listedeki tur_id değerlerini kullan. Listede olmayan tür önerme.");
        sb.AppendLine($"- En fazla {EnFazlaAday} aday ver, en olası olan önce.");
        sb.AppendLine("- guven: 1-100 arası tahmini olasılık (ör. çok eminsen 85-95, kararsızsan 30-50). 0 verme.");
        sb.AppendLine("- gerekce: Türkçe, tek cümle; fotoğraftaki hangi özelliğin türe uyduğunu söyle.");
        sb.AppendLine("- 'Bu ay' bilgisi ipucudur: beklenmeyen ayda görülen türün olasılığını biraz düşür ama tamamen eleme.");
        sb.AppendLine();
        TurListesiniEkle(sb, istek);
        return sb.ToString();
    }

    private static string SistemIstemi(TurTaniIstegi istek)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Sen Van Gölü Havzası (Türkiye) kuşları konusunda uzman bir ornitologsun.");
        sb.AppendLine("Kullanıcı sahada gördüğü bir kuşu tarif edecek. Görevin, AŞAĞIDAKİ LİSTEDEN en olası türleri seçmek.");
        sb.AppendLine("Kurallar:");
        sb.AppendLine("- SADECE listedeki tur_id değerlerini kullan. Listede olmayan tür önerme.");
        sb.AppendLine($"- En fazla {EnFazlaAday} aday ver, en olası olan önce.");
        sb.AppendLine("- guven: 0-100 arası tahmini olasılık. Emin değilsen düşük ver.");
        sb.AppendLine("- gerekce: Türkçe, tek cümle; tarifteki hangi özelliğin türe uyduğunu söyle.");
        sb.AppendLine("- Türlerin görünüşünü bilimsel adlarından kendi bilginle değerlendir.");
        sb.AppendLine("- 'Bu ay' bilgisi ipucudur: beklenmeyen ayda görülen türün olasılığını biraz düşür ama tamamen eleme.");
        sb.AppendLine();
        TurListesiniEkle(sb, istek);
        return sb.ToString();
    }

    private static void TurListesiniEkle(StringBuilder sb, TurTaniIstegi istek)
    {
        sb.AppendLine($"Gözlem ayı: {TurDonemi.AyAdi(istek.Ay)}");
        sb.AppendLine("Liste (tur_id | Türkçe ad | bilimsel ad | familya | havzadaki durum | bu ay):");

        var donemlerTure = istek.Donemler.ToLookup(d => d.TurId);
        foreach (var t in istek.Turler)
        {
            var donemler = donemlerTure[t.Id].ToList();
            string buAy = donemler.Count == 0
                ? (t.GocmenlikKodu == "YERLI" ? "yıl boyu" : "bilinmiyor")
                : (donemler.Any(d => d.AyIcindeMi(istek.Ay)) ? "beklenir" : "beklenmez");
            sb.AppendLine($"{t.Id} | {t.TurkceAd} | {t.BilimselAd} | {t.FamilyaAdi} | {t.GocmenlikAdi} | {buAy}");
        }
    }

    private static string KullaniciIstemi(TurTaniIstegi istek)
    {
        string habitat = string.IsNullOrWhiteSpace(istek.Habitat) ? "" : $"\nGörüldüğü yer: {istek.Habitat}";
        return $"Gördüğüm kuşun tarifi: {istek.Tarif}{habitat}";
    }

    public void Dispose() => _http.Dispose();
}
