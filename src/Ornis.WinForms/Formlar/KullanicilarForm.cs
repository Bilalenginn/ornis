using Ornis.Altyapi;
using Ornis.Core.Hatalar;
using Ornis.Core.Servisler;
using Ornis.Core.Varliklar;

namespace Ornis.WinForms.Formlar;

/// <summary>Yönetici ekranı: kullanıcıları listeler, kilit açar, hesabı pasif/aktif yapar.</summary>
public partial class KullanicilarForm : OrnisFormTabani
{
    private readonly UygulamaBaglami? _baglam;
    private readonly OturumKullanicisi? _oturum;

    public KullanicilarForm()
    {
        InitializeComponent();
        OrnisTema.TabloyuSusle(gvKullanicilar);
    }

    public KullanicilarForm(UygulamaBaglami baglam, OturumKullanicisi oturum) : this()
    {
        if (!oturum.AdminMi)
            throw new YetkiHatasi("Bu ekranı sadece yöneticiler açabilir.");
        _baglam = baglam;
        _oturum = oturum;
    }

    protected override async Task VerileriYukleAsync()
    {
        if (_baglam is null) return;

        gridKullanicilar.DataSource = await _baglam.Kullanicilar.TumunuListeleAsync();
        KolonlariAyarla(gvKullanicilar,
            (nameof(KullaniciOzeti.KullaniciAdi), "Kullanıcı adı"),
            (nameof(KullaniciOzeti.AdSoyad), "Ad soyad"),
            (nameof(KullaniciOzeti.Eposta), "E-posta"),
            (nameof(KullaniciOzeti.Rol), "Rol"),
            (nameof(KullaniciOzeti.Aktif), "Aktif"),
            (nameof(KullaniciOzeti.BasarisizGiris), "Hatalı deneme"),
            (nameof(KullaniciOzeti.SonGiris), "Son giriş"),
            (nameof(KullaniciOzeti.GozlemSayisi), "Gözlem"));
    }

    private KullaniciOzeti? Secili => gvKullanicilar.GetFocusedRow() as KullaniciOzeti;

    private async void btnKilitAc_Click(object sender, EventArgs e)
    {
        if (_baglam is null || Secili is not { } k) return;
        if (k.BasarisizGiris < KimlikDogrulamaServisi.EnFazlaHataliDeneme)
        {
            Bilgi($"{k.KullaniciAdi} hesabı kilitli değil.");
            return;
        }

        if (await GuvenliCalistirAsync(() => _baglam.Kullanicilar.KilidiAcAsync(k.Id)))
            await GuvenliCalistirAsync(VerileriYukleAsync);
    }

    private async void btnAktiflik_Click(object sender, EventArgs e)
    {
        if (_baglam is null || _oturum is null || Secili is not { } k) return;
        if (k.Id == _oturum.Id)
        {
            Uyari("Kendi hesabınızı pasif yapamazsınız.");
            return;
        }

        string islem = k.Aktif ? "pasif" : "aktif";
        if (!Onayla($"{k.KullaniciAdi} hesabı {islem} yapılsın mı?"))
            return;

        if (await GuvenliCalistirAsync(() => _baglam.Kullanicilar.AktiflikAyarlaAsync(k.Id, !k.Aktif)))
            await GuvenliCalistirAsync(VerileriYukleAsync);
    }
}
