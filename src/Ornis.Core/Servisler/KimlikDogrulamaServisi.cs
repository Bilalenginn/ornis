using System.Text.RegularExpressions;
using Ornis.Core.Arayuzler;
using Ornis.Core.Hatalar;
using Ornis.Core.Varliklar;

namespace Ornis.Core.Servisler;

/// <summary>
/// Giriş ve kayıt kuralları. Veritabanını ve BCrypt'i doğrudan bilmez,
/// yapıcıda verilen arayüzler üzerinden çalışır (constructor injection).
/// </summary>
public sealed class KimlikDogrulamaServisi
{
    /// <summary>Bu kadar hatalı denemeden sonra hesap kilitlenir, yönetici açar.</summary>
    public const int EnFazlaHataliDeneme = 5;
    public const int SifreEnKisa = 8;

    // Veritabanındaki CHECK kısıtlarının aynısı: kullanıcı hatayı formda görsün,
    // veritabanı hatası olarak değil.
    private static readonly Regex KullaniciAdiKalibi = new(@"^[A-Za-z0-9_.]{3,40}$", RegexOptions.Compiled);
    private static readonly Regex EpostaKalibi = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    private const string GenelGirisHatasi = "Kullanıcı adı veya şifre hatalı.";

    private readonly IKullaniciDeposu _kullanicilar;
    private readonly ISifreHashleyici _hashleyici;

    public KimlikDogrulamaServisi(IKullaniciDeposu kullanicilar, ISifreHashleyici hashleyici)
    {
        _kullanicilar = kullanicilar ?? throw new ArgumentNullException(nameof(kullanicilar));
        _hashleyici = hashleyici ?? throw new ArgumentNullException(nameof(hashleyici));
    }

    public async Task<OturumKullanicisi> GirisYapAsync(string kullaniciAdi, string sifre, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            throw new GirisHatasi("Kullanıcı adı ve şifre boş olamaz.");

        var kullanici = await _kullanicilar.KullaniciAdiylaGetirAsync(kullaniciAdi.Trim(), ct);

        // Kullanıcı yoksa da aynı mesaj: "böyle bir kullanıcı yok" demek,
        // saldırgana hangi kullanıcı adlarının var olduğunu söyler.
        if (kullanici is null)
            throw new GirisHatasi(GenelGirisHatasi);

        if (!kullanici.Aktif)
            throw new GirisHatasi("Bu hesap pasif. Yöneticiye başvurun.");

        if (kullanici.BasarisizGiris >= EnFazlaHataliDeneme)
            throw new GirisHatasi("Çok fazla hatalı deneme yapıldığı için hesap kilitlendi. Yöneticiye başvurun.");

        if (!_hashleyici.Dogrula(sifre, kullanici.SifreHash))
        {
            int deneme = await _kullanicilar.BasarisizGirisKaydetAsync(kullanici.Id, ct);
            int kalan = EnFazlaHataliDeneme - deneme;
            throw new GirisHatasi(kalan > 0
                ? $"{GenelGirisHatasi} Kalan deneme hakkı: {kalan}."
                : "Çok fazla hatalı deneme yapıldığı için hesap kilitlendi. Yöneticiye başvurun.");
        }

        await _kullanicilar.BasariliGirisKaydetAsync(kullanici.Id, ct);
        return OturumKullanicisi.Kullanicidan(kullanici);
    }

    /// <summary>
    /// Yeni hesap açar ve oturum döndürür. Sistemdeki İLK kullanıcı yönetici
    /// olur; böylece kurulumda elle hash üretip veritabanına yazmak gerekmez.
    /// </summary>
    public async Task<OturumKullanicisi> KayitOlAsync(KayitBilgisi bilgi, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(bilgi);

        string kullaniciAdi = (bilgi.KullaniciAdi ?? "").Trim();
        string eposta = (bilgi.Eposta ?? "").Trim();
        string adSoyad = (bilgi.AdSoyad ?? "").Trim();

        if (!KullaniciAdiKalibi.IsMatch(kullaniciAdi))
            throw new DogrulamaHatasi("Kullanıcı adı 3-40 karakter olmalı; sadece harf, rakam, nokta ve alt çizgi (Türkçe karakter yok).", nameof(bilgi.KullaniciAdi));
        if (eposta.Length > 120 || !EpostaKalibi.IsMatch(eposta))
            throw new DogrulamaHatasi("Geçerli bir e-posta adresi girin.", nameof(bilgi.Eposta));
        if (adSoyad.Length is < 3 or > 100)
            throw new DogrulamaHatasi("Ad soyad 3-100 karakter olmalı.", nameof(bilgi.AdSoyad));

        SifreKuraliniDenetle(bilgi.Sifre);
        if (bilgi.Sifre != bilgi.SifreTekrar)
            throw new DogrulamaHatasi("Şifreler eşleşmiyor.", nameof(bilgi.SifreTekrar));

        if (await _kullanicilar.KullaniciAdiVarMiAsync(kullaniciAdi, ct))
            throw new DogrulamaHatasi("Bu kullanıcı adı alınmış.", nameof(bilgi.KullaniciAdi));
        if (await _kullanicilar.EpostaVarMiAsync(eposta, ct))
            throw new DogrulamaHatasi("Bu e-posta ile kayıtlı bir hesap var.", nameof(bilgi.Eposta));

        var rol = await _kullanicilar.KullaniciSayisiAsync(ct) == 0 ? KullaniciRolu.Admin : KullaniciRolu.Gozlemci;
        string hash = _hashleyici.Hashle(bilgi.Sifre);

        int id = await _kullanicilar.EkleAsync(kullaniciAdi, eposta, adSoyad, hash, rol, ct);
        return new OturumKullanicisi(id, kullaniciAdi, adSoyad, rol);
    }

    private static void SifreKuraliniDenetle(string? sifre)
    {
        if (string.IsNullOrEmpty(sifre) || sifre.Length < SifreEnKisa)
            throw new DogrulamaHatasi($"Şifre en az {SifreEnKisa} karakter olmalı.", nameof(KayitBilgisi.Sifre));
        if (!sifre.Any(char.IsLetter) || !sifre.Any(char.IsDigit))
            throw new DogrulamaHatasi("Şifrede en az bir harf ve bir rakam olmalı.", nameof(KayitBilgisi.Sifre));
        // BCrypt 72 bayttan sonrasını yok sayar; uzun şifreyi sessizce kırpmak yerine reddediyoruz.
        if (System.Text.Encoding.UTF8.GetByteCount(sifre) > 72)
            throw new DogrulamaHatasi("Şifre çok uzun (en fazla 72 bayt).", nameof(KayitBilgisi.Sifre));
    }
}
