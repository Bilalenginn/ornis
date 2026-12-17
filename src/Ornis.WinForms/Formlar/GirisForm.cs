using Ornis.Altyapi;
using Ornis.Core.Varliklar;

namespace Ornis.WinForms.Formlar;

/// <summary>Giriş ekranı. Başarılı girişte <see cref="Oturum"/> dolar ve form OK ile kapanır.</summary>
public partial class GirisForm : OrnisFormTabani
{
    private readonly UygulamaBaglami? _baglam;

    /// <summary>Giriş yapan kullanıcı (giriş olmadıysa null).</summary>
    public OturumKullanicisi? Oturum { get; private set; }

    // Tasarımcı için
    public GirisForm()
    {
        InitializeComponent();
        KapagiEkle();
    }

    // Solda flamingo fotoğraflı kapak; giriş alanları sağa kayar.
    private void KapagiEkle()
    {
        const int kapakGenisligi = 340;
        foreach (Control kontrol in Controls)
            kontrol.Left += kapakGenisligi;

        Controls.Add(new KapakPaneli
        {
            Dock = DockStyle.Left,
            Width = kapakGenisligi,
            Resim = TasarimModunda ? null : TurGorselleri.Getir("Gorseller/Turler/Flamingo.jpg"),
            Baslik = "Ornis",
            AltBaslik = "Van Gölü Havzası'nın kuşlarını birlikte kayda geçiriyoruz.",
            AltYazi = "Fotoğraf: Flamingo (Phoenicopterus roseus) · Giles Laurent · Wikimedia Commons, CC BY-SA 4.0"
        });

        ClientSize = new Size(ClientSize.Width + kapakGenisligi, Math.Max(ClientSize.Height, 360));
        lblBaslik.Text = "Hoş geldiniz";
        lblBaslik.Appearance.ForeColor = OrnisTema.GolKoyu;
        lblBaslik.Appearance.Options.UseForeColor = true;
        lblAltBaslik.Text = "Devam etmek için hesabınızla giriş yapın.";
        OrnisTema.BirincilButon(btnGiris);
    }

    public GirisForm(UygulamaBaglami baglam) : this()
    {
        _baglam = baglam;
    }

    private async void btnGiris_Click(object sender, EventArgs e)
    {
        if (_baglam is null) return;

        btnGiris.Enabled = false;
        btnGiris.Text = "Giriş yapılıyor…";
        bool basarili = await GuvenliCalistirAsync(async () =>
        {
            Oturum = await _baglam.KimlikDogrulama.GirisYapAsync(txtKullaniciAdi.Text, txtSifre.Text);
        });
        btnGiris.Enabled = true;
        btnGiris.Text = "Giriş yap";

        if (basarili && Oturum is not null)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            txtSifre.Text = "";
            txtSifre.Focus();
        }
    }

    private void btnKayit_Click(object sender, EventArgs e)
    {
        if (_baglam is null) return;

        using var kayit = new KayitForm(_baglam);
        if (kayit.ShowDialog(this) == DialogResult.OK && kayit.Oturum is not null)
        {
            // Kayıt olan kullanıcıyı ayrıca şifre sormadan içeri al.
            Oturum = kayit.Oturum;
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private void btnCikis_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
