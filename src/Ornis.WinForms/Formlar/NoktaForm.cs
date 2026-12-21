using DevExpress.XtraEditors.Controls;
using Ornis.Altyapi;
using Ornis.Core.Varliklar;

namespace Ornis.WinForms.Formlar;

/// <summary>
/// Yeni gözlem noktası. Gözlemcinin eklediği nokta yönetici onaylayana kadar
/// sadece kendisine görünür; yöneticinin eklediği nokta doğrudan onaylı olur.
/// </summary>
public partial class NoktaForm : OrnisFormTabani
{
    private readonly UygulamaBaglami? _baglam;
    private readonly OturumKullanicisi? _oturum;

    public int? YeniNoktaId { get; private set; }

    public NoktaForm()
    {
        InitializeComponent();
        OrnisTema.BirincilButon(btnKaydet);

        lueHabitat.Properties.Columns.Add(new LookUpColumnInfo(nameof(Habitat.Ad), "Habitat"));
        lueHabitat.Properties.DisplayMember = nameof(Habitat.Ad);
        lueHabitat.Properties.ValueMember = nameof(Habitat.Id);

        AlanEsle(nameof(GozlemNoktasi.Ad), txtAd);
        AlanEsle(nameof(GozlemNoktasi.Il), cmbIl);
        AlanEsle(nameof(GozlemNoktasi.Enlem), speEnlem);
        AlanEsle(nameof(GozlemNoktasi.Boylam), speBoylam);
        AlanEsle(nameof(GozlemNoktasi.RakimM), speRakim);
    }

    public NoktaForm(UygulamaBaglami baglam, OturumKullanicisi oturum) : this()
    {
        _baglam = baglam;
        _oturum = oturum;
    }

    protected override async Task VerileriYukleAsync()
    {
        if (_baglam is null || _oturum is null) return;

        lueHabitat.Properties.DataSource = await _baglam.Noktalar.HabitatlariGetirAsync();
        lblOnayBilgi.Text = _oturum.AdminMi
            ? "Yönetici olarak eklediğiniz nokta hemen herkese açılır."
            : "Nokta yönetici onaylayana kadar sadece size görünür.";
    }

    private async void btnKaydet_Click(object sender, EventArgs e)
    {
        if (_baglam is null || _oturum is null) return;

        var nokta = new GozlemNoktasi
        {
            Ad = txtAd.Text.Trim(),
            Il = cmbIl.Text.Trim(),
            Ilce = string.IsNullOrWhiteSpace(txtIlce.Text) ? null : txtIlce.Text.Trim(),
            HabitatId = lueHabitat.EditValue is short h ? h : null,
            Enlem = speEnlem.Value,
            Boylam = speBoylam.Value,
            RakimM = speRakim.EditValue is null ? null : (short)speRakim.Value,
            Aciklama = string.IsNullOrWhiteSpace(memAciklama.Text) ? null : memAciklama.Text.Trim(),
            EkleyenKullaniciId = _oturum.Id,
            Onayli = _oturum.AdminMi
        };

        btnKaydet.Enabled = false;
        bool basarili = await GuvenliCalistirAsync(async () =>
        {
            YeniNoktaId = await _baglam.Noktalar.EkleAsync(nokta);   // Dogrula() depoda da çağrılır
        });
        btnKaydet.Enabled = true;

        if (!basarili) return;
        DialogResult = DialogResult.OK;
        Close();
    }
}
