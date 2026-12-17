using System.Text;
using Ornis.Altyapi;
using Ornis.Core.Hatalar;
using Ornis.Core.Varliklar;

// Arayüz yazılmadan önce veri katmanını, girişi ve Ollama'yı denemek için
// küçük konsol aracı. Teslimin parçası değil; geliştirme aracı.

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

await using var baglam = UygulamaBaglami.Olustur();

string? sorun = await baglam.VeritabaniniDenetleAsync();
if (sorun is not null)
{
    Yaz(ConsoleColor.Red, "Veritabanı sorunu: " + sorun);
    return;
}
Yaz(ConsoleColor.Green, "Veritabanı bağlantısı tamam.");

OturumKullanicisi? oturum = null;

while (true)
{
    Console.WriteLine();
    Console.WriteLine(oturum is null ? "Oturum: yok" : $"Oturum: {oturum} [{oturum.Rol}]");
    Console.WriteLine("1) Türleri listele   2) Kayıt ol   3) Giriş yap   4) Örnek gözlem ekle");
    Console.WriteLine("5) Gözlemlerimi listele   6) Yapay zekâ ile tür tanı   0) Çıkış");
    Console.Write("Seçim: ");
    string? secim = Console.ReadLine();

    try
    {
        switch (secim)
        {
            case "1":
                foreach (var t in await baglam.Turler.TumunuGetirAsync())
                    Console.WriteLine($"{t.Id,3}  {t.TurkceAd,-25} {t.BilimselAd,-30} {t.GocmenlikAdi,-15} {t.KorumaKodu}");
                break;

            case "2":
                var bilgi = new KayitBilgisi(
                    Sor("Kullanıcı adı"), Sor("E-posta"), Sor("Ad soyad"),
                    SifreOku("Şifre"), SifreOku("Şifre tekrar"));
                oturum = await baglam.KimlikDogrulama.KayitOlAsync(bilgi);
                Yaz(ConsoleColor.Green, $"Kayıt tamam. Rol: {oturum.Rol}");
                break;

            case "3":
                oturum = await baglam.KimlikDogrulama.GirisYapAsync(Sor("Kullanıcı adı"), SifreOku("Şifre"));
                Yaz(ConsoleColor.Green, $"Hoş geldin {oturum.AdSoyad}.");
                break;

            case "4":
                if (oturum is null) { Yaz(ConsoleColor.Yellow, "Önce giriş yapın."); break; }
                var noktalar = await baglam.Noktalar.KullanilabilirleriGetirAsync(oturum.Id);
                if (noktalar.Count == 0) { Yaz(ConsoleColor.Yellow, "Hiç gözlem noktası yok: ornis_noktalar_seed.sql çalıştırın."); break; }
                var turler = await baglam.Turler.TumunuGetirAsync();
                var girdi = new GozlemGirdisi(
                    TurId: turler[0].Id,
                    NoktaId: noktalar[0].Id,
                    GozlemZamani: DateTimeOffset.Now.AddHours(-1),
                    Adet: 2,
                    AdetTahmini: false,
                    Davranis: Davranis.Beslenme,
                    Notlar: "Konsol deneme kaydı",
                    FotografYolu: null);
                var sonuc = await baglam.GozlemServisiOlustur(oturum).EkleAsync(girdi);
                Yaz(ConsoleColor.Green, $"Gözlem kaydedildi, no: {sonuc.GozlemId} ({turler[0].TurkceAd}, {noktalar[0].Ad})");
                if (sonuc.DonemUyarisi is not null) Yaz(ConsoleColor.Yellow, sonuc.DonemUyarisi);
                break;

            case "5":
                if (oturum is null) { Yaz(ConsoleColor.Yellow, "Önce giriş yapın."); break; }
                foreach (var g in await baglam.GozlemServisiOlustur(oturum).GecmisGozlemlerimAsync())
                    Console.WriteLine($"{g.GozlemId,4}  {g.GozlemZamani:dd.MM.yyyy HH:mm}  {g.TurkceAd,-22} {g.AdetMetni,6}  {g.Nokta}");
                break;

            case "6":
                if (!await baglam.TurTani.HazirMiAsync())
                {
                    Yaz(ConsoleColor.Yellow, $"Ollama kapalı ya da '{baglam.Ayarlar.OllamaModeli}' modeli indirilmemiş.");
                    break;
                }
                string tarif = Sor("Kuşu tarif edin");
                Console.WriteLine("Model düşünüyor (ilk seferde 10-30 sn sürebilir)...");
                foreach (var aday in await baglam.TurTani.OnerAsync(tarif, DateTime.Today, habitat: null))
                    Console.WriteLine($"%{aday.GuvenYuzdesi,3}  {aday.TurkceAd} ({aday.BilimselAd}) - {aday.Gerekce}");
                break;

            case "0":
                return;
        }
    }
    catch (OrnisHatasi e)
    {
        // Bizim hatalarımız: mesaj kullanıcıya gösterilebilir.
        Yaz(ConsoleColor.Yellow, e.Message);
    }
}

static string Sor(string etiket)
{
    Console.Write(etiket + ": ");
    return Console.ReadLine() ?? "";
}

static string SifreOku(string etiket)
{
    Console.Write(etiket + ": ");
    var sb = new StringBuilder();
    while (true)
    {
        var tus = Console.ReadKey(intercept: true);
        if (tus.Key == ConsoleKey.Enter) break;
        if (tus.Key == ConsoleKey.Backspace) { if (sb.Length > 0) sb.Length--; continue; }
        if (!char.IsControl(tus.KeyChar)) sb.Append(tus.KeyChar);
    }
    Console.WriteLine();
    return sb.ToString();
}

static void Yaz(ConsoleColor renk, string metin)
{
    var eski = Console.ForegroundColor;
    Console.ForegroundColor = renk;
    Console.WriteLine(metin);
    Console.ForegroundColor = eski;
}
