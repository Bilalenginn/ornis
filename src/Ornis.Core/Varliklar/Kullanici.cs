namespace Ornis.Core.Varliklar;

public enum KullaniciRolu
{
    Gozlemci,
    Admin
}

/// <summary>
/// Veritabanındaki kullanıcı satırı. Şifre hash'ini taşıdığı için sadece
/// veri ve kimlik doğrulama katmanında dolaşır; formlara HİÇ gitmez.
/// Formlar <see cref="OturumKullanicisi"/> görür.
/// </summary>
public sealed class Kullanici
{
    public int Id { get; init; }
    public required string KullaniciAdi { get; init; }
    public required string Eposta { get; init; }
    public required string AdSoyad { get; init; }
    public required string SifreHash { get; init; }
    public KullaniciRolu Rol { get; init; }
    public bool Aktif { get; init; } = true;
    public int BasarisizGiris { get; init; }
    public DateTimeOffset? SonGirisZamani { get; init; }
    public DateTimeOffset OlusturmaZamani { get; init; }
}

/// <summary>
/// Giriş yapmış kullanıcının arayüze açılan, salt okunur hâli.
/// Hash yok, değiştirilebilir alan yok: kapsülleme.
/// </summary>
public sealed class OturumKullanicisi
{
    public int Id { get; }
    public string KullaniciAdi { get; }
    public string AdSoyad { get; }
    public KullaniciRolu Rol { get; }
    public bool AdminMi => Rol == KullaniciRolu.Admin;

    public OturumKullanicisi(int id, string kullaniciAdi, string adSoyad, KullaniciRolu rol)
    {
        Id = id;
        KullaniciAdi = kullaniciAdi;
        AdSoyad = adSoyad;
        Rol = rol;
    }

    public static OturumKullanicisi Kullanicidan(Kullanici k) =>
        new(k.Id, k.KullaniciAdi, k.AdSoyad, k.Rol);

    public override string ToString() => $"{AdSoyad} ({KullaniciAdi})";
}

/// <summary>Kayıt formundan gelen ham bilgi. Doğrulama servis katmanında yapılır.</summary>
public sealed record KayitBilgisi(
    string KullaniciAdi,
    string Eposta,
    string AdSoyad,
    string Sifre,
    string SifreTekrar);

/// <summary>Yönetici ekranındaki kullanıcı listesi satırı (hash içermez).</summary>
public sealed class KullaniciOzeti
{
    public int Id { get; init; }
    public string KullaniciAdi { get; init; } = "";
    public string AdSoyad { get; init; } = "";
    public string Eposta { get; init; } = "";
    public KullaniciRolu Rol { get; init; }
    public bool Aktif { get; init; }
    public int BasarisizGiris { get; init; }
    public DateTime? SonGiris { get; init; }
    public int GozlemSayisi { get; init; }
}
