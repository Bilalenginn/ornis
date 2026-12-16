namespace Ornis.Core.Hatalar;

/// <summary>
/// Uygulamanın kendi hatalarının ortak atası. Arayüz katmanı bu tipi
/// yakalayıp mesajını kullanıcıya doğrudan gösterebilir; beklenmeyen
/// (programcı) hataları ise ayrı ele alınır.
/// </summary>
public class OrnisHatasi : Exception
{
    public OrnisHatasi(string mesaj) : base(mesaj) { }
    public OrnisHatasi(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}

/// <summary>Kullanıcının girdiği veri kurallara uymuyor.</summary>
public sealed class DogrulamaHatasi : OrnisHatasi
{
    /// <summary>Hatanın ait olduğu alan (form bu alanı işaretleyebilir).</summary>
    public string? Alan { get; }

    public DogrulamaHatasi(string mesaj, string? alan = null) : base(mesaj) => Alan = alan;
}

/// <summary>Kullanıcı adı/şifre hatalı ya da hesap kullanılamıyor.</summary>
public sealed class GirisHatasi : OrnisHatasi
{
    public GirisHatasi(string mesaj) : base(mesaj) { }
}

/// <summary>Kullanıcı bu işlemi yapmaya yetkili değil (ör. başkasının gözlemini silmek).</summary>
public sealed class YetkiHatasi : OrnisHatasi
{
    public YetkiHatasi(string mesaj) : base(mesaj) { }
}

/// <summary>Yapay zekâ servisine (Ollama) ulaşılamadı ya da anlamsız cevap döndü.</summary>
public sealed class TurTaniHatasi : OrnisHatasi
{
    public TurTaniHatasi(string mesaj) : base(mesaj) { }
    public TurTaniHatasi(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}
