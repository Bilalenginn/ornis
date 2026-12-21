using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Ornis.Altyapi;
using Ornis.Core.Hatalar;
using Ornis.Core.Servisler;
using Ornis.Core.Varliklar;

namespace Ornis.WinForms.Formlar;

/// <summary>
/// Gözlem ekleme ve düzenleme. Aynı form iki iş görür:
/// gözlem kimliği verilirse düzenleme, verilmezse yeni kayıt.
/// </summary>
public partial class GozlemForm : OrnisFormTabani
{
    private readonly UygulamaBaglami? _baglam;
    private readonly OturumKullanicisi? _oturum;
    private readonly GozlemServisi? _servis;
    private readonly long? _gozlemId;
    private readonly int? _baslangicTurId;
    private readonly string? _baslangicFoto;

    // Tür seçilince "bu tür ne zaman beklenir" bilgisini göstermek için.
    private ILookup<int, TurDonemi> _donemler = Array.Empty<TurDonemi>().ToLookup(d => d.TurId);

    public GozlemForm()
    {
        InitializeComponent();
        OrnisTema.BirincilButon(btnKaydet);

        AlanEsle(nameof(GozlemGirdisi.TurId), lueTur);
        AlanEsle(nameof(GozlemGirdisi.NoktaId), lueNokta);
        AlanEsle(nameof(GozlemGirdisi.GozlemZamani), dteTarih);
        AlanEsle(nameof(GozlemGirdisi.Adet), speAdet);
        AlanEsle(nameof(GozlemGirdisi.Notlar), memNotlar);
        AlanEsle(nameof(GozlemGirdisi.FotografYolu), btnFoto);

        LookupKolonlariniKur();
    }

    public GozlemForm(UygulamaBaglami baglam, OturumKullanicisi oturum, GozlemServisi servis,
        long? gozlemId = null, int? baslangicTurId = null, string? baslangicFoto = null) : this()
    {
        _baglam = baglam;
        _oturum = oturum;
        _servis = servis;
        _gozlemId = gozlemId;
        _baslangicTurId = baslangicTurId;
        _baslangicFoto = baslangicFoto;
        Text = gozlemId is null ? "Yeni gözlem" : "Gözlemi düzenle";
    }

    private void LookupKolonlariniKur()
    {
        lueTur.Properties.Columns.Add(new LookUpColumnInfo(nameof(Tur.TurkceAd), "Tür"));
        lueTur.Properties.Columns.Add(new LookUpColumnInfo(nameof(Tur.BilimselAd), "Bilimsel ad"));
        lueTur.Properties.Columns.Add(new LookUpColumnInfo(nameof(Tur.FamilyaAdi), "Familya"));
        lueTur.Properties.DisplayMember = nameof(Tur.TurkceAd);
        lueTur.Properties.ValueMember = nameof(Tur.Id);

        lueNokta.Properties.Columns.Add(new LookUpColumnInfo(nameof(GozlemNoktasi.Ad), "Nokta"));
        lueNokta.Properties.Columns.Add(new LookUpColumnInfo(nameof(GozlemNoktasi.Il), "İl"));
        lueNokta.Properties.Columns.Add(new LookUpColumnInfo(nameof(GozlemNoktasi.HabitatAdi), "Habitat"));
        lueNokta.Properties.DisplayMember = nameof(GozlemNoktasi.Ad);
        lueNokta.Properties.ValueMember = nameof(GozlemNoktasi.Id);

        lueDavranis.Properties.Columns.Add(new LookUpColumnInfo("Value", "Davranış"));
        lueDavranis.Properties.DisplayMember = "Value";
        lueDavranis.Properties.ValueMember = "Key";
        lueDavranis.Properties.DataSource = DavranisDonusturucu.Secenekler();
    }

    protected override async Task VerileriYukleAsync()
    {
        if (_baglam is null || _oturum is null || _servis is null) return;

        lueTur.Properties.DataSource = await _baglam.Turler.TumunuGetirAsync();
        _donemler = (await _baglam.Turler.TumDonemleriGetirAsync()).ToLookup(d => d.TurId);
        await NoktalariYukleAsync();

        if (_gozlemId is long id)
        {
            var gozlem = await _servis.GetirAsync(id) ?? throw new OrnisHatasi("Gözlem bulunamadı; silinmiş olabilir.");
            var yerel = gozlem.GozlemZamani.LocalDateTime;
            lueTur.EditValue = gozlem.TurId;
            lueNokta.EditValue = gozlem.NoktaId;
            dteTarih.DateTime = yerel.Date;
            teSaat.Time = yerel;
            speAdet.Value = gozlem.Adet;
            chkTahmini.Checked = gozlem.AdetTahmini;
            lueDavranis.EditValue = gozlem.Davranis;
            memNotlar.Text = gozlem.Notlar ?? "";
            btnFoto.Text = gozlem.FotografYolu ?? "";
        }
        else
        {
            var simdi = DateTime.Now;
            dteTarih.DateTime = simdi.Date;
            teSaat.Time = simdi;
            speAdet.Value = 1;
            if (_baslangicTurId is int turId)
                lueTur.EditValue = turId;
            if (_baslangicFoto is not null)
                btnFoto.Text = _baslangicFoto;   // yapay zekâya gösterilen fotoğraf gözleme eklensin
        }
        DonemBilgisiniGoster();
    }

    private async Task NoktalariYukleAsync()
    {
        if (_baglam is null || _oturum is null) return;

        var noktalar = (await _baglam.Noktalar.KullanilabilirleriGetirAsync(_oturum.Id)).ToList();
        if (_oturum.AdminMi)
        {
            // Yönetici başkasının onaysız noktasındaki gözlemi de düzenleyebilsin.
            var bilinen = noktalar.Select(n => n.Id).ToHashSet();
            noktalar.AddRange((await _baglam.Noktalar.OnayBekleyenleriGetirAsync()).Where(n => !bilinen.Contains(n.Id)));
        }
        lueNokta.Properties.DataSource = noktalar;
    }

    /// <summary>Form alanlarından servise gidecek girdiyi kurar.</summary>
    private GozlemGirdisi GirdiOlustur()
    {
        if (dteTarih.EditValue is null)
            throw new DogrulamaHatasi("Gözlem tarihini seçin.", nameof(GozlemGirdisi.GozlemZamani));

        var zaman = dteTarih.DateTime.Date + teSaat.Time.TimeOfDay;
        string? foto = string.IsNullOrWhiteSpace(btnFoto.Text) ? null : btnFoto.Text.Trim();
        string? notlar = string.IsNullOrWhiteSpace(memNotlar.Text) ? null : memNotlar.Text.Trim();

        return new GozlemGirdisi(
            TurId: lueTur.EditValue is int t ? t : 0,
            NoktaId: lueNokta.EditValue is int n ? n : 0,
            GozlemZamani: new DateTimeOffset(zaman),
            Adet: (int)speAdet.Value,
            AdetTahmini: chkTahmini.Checked,
            Davranis: lueDavranis.EditValue is Davranis d ? d : null,
            Notlar: notlar,
            FotografYolu: foto);
    }

    private async void btnKaydet_Click(object sender, EventArgs e)
    {
        if (_servis is null) return;

        GozlemKayitSonucu? sonuc = null;
        btnKaydet.Enabled = false;
        bool basarili = await GuvenliCalistirAsync(async () =>
        {
            var girdi = GirdiOlustur();
            sonuc = _gozlemId is long id
                ? await _servis.GuncelleAsync(id, girdi)
                : await _servis.EkleAsync(girdi);
        });
        btnKaydet.Enabled = true;

        if (!basarili || sonuc is null) return;

        if (sonuc.DonemUyarisi is not null)
            Uyari(sonuc.DonemUyarisi, "Olağandışı gözlem");

        DialogResult = DialogResult.OK;
        Close();
    }

    // ---- Tür seçimi ve dönem bilgisi ----

    private void lueTur_EditValueChanged(object sender, EventArgs e) => DonemBilgisiniGoster();

    private void dteTarih_EditValueChanged(object sender, EventArgs e) => DonemBilgisiniGoster();

    private void DonemBilgisiniGoster()
    {
        if (lueTur.EditValue is not int turId)
        {
            lblDonemBilgi.Text = "";
            return;
        }

        var donemler = _donemler[turId].ToList();
        if (donemler.Count == 0)
        {
            lblDonemBilgi.Text = "Bu tür havzada yıl boyu görülebilir.";
            return;
        }

        int ay = (dteTarih.EditValue is null ? DateTime.Today : dteTarih.DateTime).Month;
        bool beklenir = donemler.Any(d => d.AyIcindeMi(ay));
        lblDonemBilgi.Text = (beklenir ? "Bu ay beklenir. " : "DİKKAT: bu ay beklenmez. ")
                             + string.Join(" | ", donemler.Select(d => d.ToString()));
        lblDonemBilgi.Appearance.ForeColor = beklenir ? Color.SeaGreen : Color.OrangeRed;
    }

    // ---- Yapay zekâ ile tür tanıma ----

    private void btnTurTani_Click(object sender, EventArgs e)
    {
        if (_baglam is null) return;

        DateTime tarih = dteTarih.EditValue is null ? DateTime.Today : dteTarih.DateTime;
        string? habitat = (lueNokta.GetSelectedDataRow() as GozlemNoktasi)?.HabitatAdi;

        using var tani = new TurTaniForm(_baglam, tarih, habitat);
        if (tani.ShowDialog(this) == DialogResult.OK && tani.SecilenTurId is int turId)
        {
            lueTur.EditValue = turId;
            if (tani.SecilenFotografYolu is { } foto && string.IsNullOrWhiteSpace(btnFoto.Text))
                btnFoto.Text = foto;
        }
    }

    // ---- Yeni gözlem noktası ----

    private async void btnYeniNokta_Click(object sender, EventArgs e)
    {
        if (_baglam is null || _oturum is null) return;

        using var form = new NoktaForm(_baglam, _oturum);
        if (form.ShowDialog(this) != DialogResult.OK || form.YeniNoktaId is not int yeniId)
            return;

        if (await GuvenliCalistirAsync(NoktalariYukleAsync))
            lueNokta.EditValue = yeniId;
    }

    // ---- Fotoğraf ----

    private void btnFoto_ButtonClick(object sender, ButtonPressedEventArgs e)
    {
        if (e.Button.Kind == ButtonPredefines.Delete)
        {
            btnFoto.Text = "";
            return;
        }

        using var dialog = new XtraOpenFileDialog
        {
            Title = "Gözlem fotoğrafı seçin",
            Filter = "Resimler|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            btnFoto.Text = dialog.FileName;
    }

    private void btnFoto_EditValueChanged(object sender, EventArgs e) => FotografGoster(btnFoto.Text);

    private void FotografGoster(string? yol)
    {
        picFoto.EditValue = null;
        var tam = TurGorselleri.TamYol(yol);   // örnek gözlemlerde yol uygulama klasörüne göre görelidir
        if (tam is null || !File.Exists(tam))
            return;

        try
        {
            // Dosyayı kilitlememek için önce belleğe alıyoruz.
            picFoto.Image = Image.FromStream(new MemoryStream(File.ReadAllBytes(tam)));
        }
        catch (Exception hata) when (hata is ArgumentException or IOException or OutOfMemoryException)
        {
            // Resim dosyası bozuk ya da resim değil: önizleme boş kalır, kayıt yine yapılabilir.
            picFoto.EditValue = null;
        }
    }
}
