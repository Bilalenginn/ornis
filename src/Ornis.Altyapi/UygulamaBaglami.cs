using Npgsql;
using Ornis.Altyapi.Ayarlar;
using Ornis.Altyapi.Guvenlik;
using Ornis.Altyapi.Veri;
using Ornis.Altyapi.YapayZeka;
using Ornis.Core.Arayuzler;
using Ornis.Core.Servisler;
using Ornis.Core.Varliklar;

namespace Ornis.Altyapi;

/// <summary>
/// "Kompozisyon kökü": somut sınıfların TEK yerde oluşturulduğu yer.
/// Formlar burada kurulan arayüzleri ve servisleri kullanır, hiçbir form
/// "new KullaniciDeposu(...)" yazmaz. Bağımlılık enjeksiyonunu bir
/// kütüphane (DI container) olmadan, elle yapıyoruz: ne olduğu görünsün diye.
/// </summary>
public sealed class UygulamaBaglami : IAsyncDisposable
{
    private readonly NpgsqlDataSource _veriKaynagi;
    private readonly OllamaTurTaniServisi _ollama;

    public OrnisAyarlari Ayarlar { get; }

    public IKullaniciDeposu Kullanicilar { get; }
    public ITurDeposu Turler { get; }
    public IGozlemNoktasiDeposu Noktalar { get; }
    public IGozlemDeposu Gozlemler { get; }

    public KimlikDogrulamaServisi KimlikDogrulama { get; }
    public TurTaniAsistani TurTani { get; }

    private UygulamaBaglami(OrnisAyarlari ayarlar)
    {
        Ayarlar = ayarlar;
        _veriKaynagi = VeriKaynagiFabrikasi.Olustur(ayarlar.BaglantiMetni);

        Kullanicilar = new KullaniciDeposu(_veriKaynagi);
        Turler = new TurDeposu(_veriKaynagi);
        Noktalar = new GozlemNoktasiDeposu(_veriKaynagi);
        Gozlemler = new GozlemDeposu(_veriKaynagi);

        KimlikDogrulama = new KimlikDogrulamaServisi(Kullanicilar, new BCryptSifreHashleyici());

        _ollama = new OllamaTurTaniServisi(ayarlar.OllamaAdresi, ayarlar.OllamaModeli, ayarlar.OllamaGorselModeli,
            TimeSpan.FromSeconds(ayarlar.OllamaZamanAsimiSaniye));
        TurTani = new TurTaniAsistani(Turler, _ollama);
    }

    /// <summary>Ayar dosyasını okuyup bağlamı kurar.</summary>
    public static UygulamaBaglami Olustur(OrnisAyarlari? ayarlar = null) =>
        new(ayarlar ?? OrnisAyarlari.Yukle());

    /// <summary>Giriş yapan kullanıcı adına çalışan gözlem servisi.</summary>
    public GozlemServisi GozlemServisiOlustur(OturumKullanicisi kullanici) =>
        new(Gozlemler, Turler, kullanici);

    /// <summary>Veritabanına bağlanılabiliyor mu ve şema kurulu mu? Hata mesajı ya da null döner.</summary>
    public async Task<string?> VeritabaniniDenetleAsync(CancellationToken ct = default)
    {
        try
        {
            await using var komut = _veriKaynagi.CreateCommand("SELECT count(*) FROM turler");
            long turSayisi = (long)(await komut.ExecuteScalarAsync(ct))!;
            return turSayisi == 0 ? "Veritabanı boş: ornis_turler_seed.sql çalıştırılmamış." : null;
        }
        catch (PostgresException e) when (e.SqlState == "42P01")     // tablo yok
        {
            return "Veritabanında 'ornis' şeması yok: önce ornis_sema.sql çalıştırılmalı.";
        }
        catch (PostgresException e) when (e.SqlState == "28P01")     // şifre hatalı
        {
            return "Veritabanı şifresi hatalı: ornis.ayarlar.json dosyasındaki BaglantiMetni'ni kontrol edin.";
        }
        catch (PostgresException e) when (e.SqlState == "3D000")     // veritabanı yok
        {
            return "'ornis' veritabanı yok: CREATE DATABASE ornis komutu çalıştırılmalı.";
        }
        catch (NpgsqlException e)
        {
            return "PostgreSQL'e bağlanılamadı (servis çalışıyor mu?): " + e.Message;
        }
    }

    public async ValueTask DisposeAsync()
    {
        _ollama.Dispose();
        await _veriKaynagi.DisposeAsync();
    }
}
