using Ornis.Altyapi;
using Ornis.Core.Varliklar;

namespace Ornis.WinForms.Formlar;

/// <summary>Yeni gözlemci hesabı. Kuralları servis kontrol eder, form sadece hatalı alanı gösterir.</summary>
public partial class KayitForm : OrnisFormTabani
{
    private readonly UygulamaBaglami? _baglam;

    public OturumKullanicisi? Oturum { get; private set; }

    public KayitForm()
    {
        InitializeComponent();
        OrnisTema.BirincilButon(btnKayit);

        // Servisin hata verdiği alan adı -> formdaki kutu
        AlanEsle(nameof(KayitBilgisi.KullaniciAdi), txtKullaniciAdi);
        AlanEsle(nameof(KayitBilgisi.Eposta), txtEposta);
        AlanEsle(nameof(KayitBilgisi.AdSoyad), txtAdSoyad);
        AlanEsle(nameof(KayitBilgisi.Sifre), txtSifre);
        AlanEsle(nameof(KayitBilgisi.SifreTekrar), txtSifreTekrar);
    }

    public KayitForm(UygulamaBaglami baglam) : this()
    {
        _baglam = baglam;
    }

    private async void btnKayit_Click(object sender, EventArgs e)
    {
        if (_baglam is null) return;

        var bilgi = new KayitBilgisi(
            txtKullaniciAdi.Text, txtEposta.Text, txtAdSoyad.Text, txtSifre.Text, txtSifreTekrar.Text);

        btnKayit.Enabled = false;
        bool basarili = await GuvenliCalistirAsync(async () =>
        {
            Oturum = await _baglam.KimlikDogrulama.KayitOlAsync(bilgi);
        });
        btnKayit.Enabled = true;

        if (!basarili || Oturum is null) return;

        string ek = Oturum.AdminMi
            ? "\n\nSistemdeki ilk kullanıcı olduğunuz için yönetici yetkisi verildi."
            : "";
        Bilgi($"Hoş geldiniz {Oturum.AdSoyad}, hesabınız oluşturuldu.{ek}", "Kayıt tamam");
        DialogResult = DialogResult.OK;
        Close();
    }
}
