using System.Diagnostics;
using DevExpress.XtraEditors;
using Ornis.Core.Varliklar;

namespace Ornis.WinForms.Gorunum;

/// <summary>
/// Türler sekmesinin sağındaki tanıtım kartı: fotoğraf, adlar, göçmenlik ve
/// koruma rozetleri, havzada görülme dönemleri, açıklama ve fotoğraf kaynağı.
/// </summary>
public sealed class TurKarti : XtraUserControl
{
    private readonly KartResmi _resim = new() { Dock = DockStyle.Top, Height = 230 };
    private readonly LabelControl _ad = Etiket(15F, FontStyle.Bold, OrnisTema.Metin);
    private readonly LabelControl _bilimsel = Etiket(10F, FontStyle.Italic, OrnisTema.MetinSoluk);
    private readonly FlowLayoutPanel _rozetler = new() { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(12, 6, 12, 2), WrapContents = true };
    private readonly LabelControl _donemler = Etiket(9F, FontStyle.Regular, OrnisTema.Metin);
    private readonly LabelControl _aciklama = Etiket(8.5F, FontStyle.Regular, OrnisTema.MetinSoluk);
    private readonly HyperlinkLabelControl _kaynak = new() { Dock = DockStyle.Bottom, Padding = new Padding(12, 6, 12, 10) };
    private string? _kaynakAdresi;

    public TurKarti()
    {
        BackColor = Color.White;
        Padding = new Padding(0, 0, 0, 0);

        // Uzun açıklama (kaynakçalar) kaydırılabilir alanda.
        var aciklamaKutusu = new XtraScrollableControl { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 0) };
        aciklamaKutusu.Appearance.BackColor = Color.White;
        aciklamaKutusu.Appearance.Options.UseBackColor = true;
        _aciklama.Padding = new Padding(12, 0, 12, 8);
        aciklamaKutusu.Controls.Add(_aciklama);

        _kaynak.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _kaynak.Appearance.Font = new Font("Segoe UI", 7.5F);
        _kaynak.Appearance.ForeColor = OrnisTema.MetinSoluk;
        _kaynak.Appearance.Options.UseFont = true;
        _kaynak.Appearance.Options.UseForeColor = true;
        _kaynak.HyperlinkClick += (_, _) =>
        {
            if (_kaynakAdresi is not null)
                Process.Start(new ProcessStartInfo(_kaynakAdresi) { UseShellExecute = true });
        };

        _ad.Padding = new Padding(12, 12, 12, 0);
        _bilimsel.Padding = new Padding(13, 0, 12, 0);
        _donemler.Padding = new Padding(12, 8, 12, 4);

        // Dock=Top kontroller ters sırayla eklenir (sonra eklenen en üste gelir).
        Controls.Add(aciklamaKutusu);
        Controls.Add(_kaynak);
        Controls.Add(_donemler);
        Controls.Add(_rozetler);
        Controls.Add(_bilimsel);
        Controls.Add(_ad);
        Controls.Add(_resim);

        Goster(null, Array.Empty<TurDonemi>());
    }

    public void Goster(Tur? tur, IEnumerable<TurDonemi> donemler)
    {
        SuspendLayout();
        _rozetler.Controls.Clear();

        if (tur is null)
        {
            _resim.Resim = null;
            _resim.Invalidate();
            _ad.Text = "Bir tür seçin";
            _bilimsel.Text = "Soldaki listeden bir türe tıklayın.";
            _donemler.Text = "";
            _aciklama.Text = "";
            _kaynak.Text = "";
            _kaynakAdresi = null;
            ResumeLayout(true);
            return;
        }

        _resim.Resim = TurGorselleri.Getir(tur.GorselYolu);
        _resim.Invalidate();
        _ad.Text = tur.TurkceAd;
        _bilimsel.Text = string.IsNullOrWhiteSpace(tur.IngilizceAd)
            ? tur.BilimselAd
            : $"{tur.BilimselAd} · {tur.IngilizceAd}";

        var (gz, gy) = OrnisTema.GocmenlikRengi(tur.GocmenlikKodu);
        _rozetler.Controls.Add(Rozet(tur.GocmenlikAdi, gz, gy));
        var (kz, ky) = OrnisTema.KorumaRengi(tur.KorumaKodu);
        _rozetler.Controls.Add(Rozet($"{tur.KorumaKodu} · {tur.KorumaAdi}", kz, ky));
        if (!string.IsNullOrWhiteSpace(tur.FamilyaAdi))
            _rozetler.Controls.Add(Rozet(tur.FamilyaAdi, Color.FromArgb(241, 243, 245), OrnisTema.MetinSoluk));

        var liste = donemler.OrderBy(d => d.BaslangicAy).ToList();
        _donemler.Text = liste.Count == 0
            ? "Havzada yıl boyu görülebilir."
            : "Havzada görülme dönemleri:\n" + string.Join("\n", liste.Select(d => "•  " + d));

        _aciklama.Text = tur.Aciklama ?? "";

        var kaynak = TurGorselleri.Kaynak(tur.GorselYolu);
        _kaynakAdresi = kaynak?.Kaynak;
        _kaynak.Text = kaynak is null
            ? ""
            : $"Fotoğraf: {Kisalt(kaynak.Yazar, 60)} · {kaynak.Lisans} · <href={kaynak.Kaynak}>Wikimedia Commons</href>";
        ResumeLayout(true);
    }

    private static string Kisalt(string metin, int uzunluk) =>
        metin.Length <= uzunluk ? metin : metin[..(uzunluk - 1)] + "…";

    private static LabelControl Etiket(float boyut, FontStyle stil, Color renk)
    {
        var etiket = new LabelControl
        {
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical
        };
        etiket.Appearance.Font = new Font("Segoe UI", boyut, stil);
        etiket.Appearance.ForeColor = renk;
        etiket.Appearance.Options.UseFont = true;
        etiket.Appearance.Options.UseForeColor = true;
        etiket.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        return etiket;
    }

    private static LabelControl Rozet(string metin, Color zemin, Color yazi)
    {
        var rozet = new LabelControl
        {
            Text = metin,
            Padding = new Padding(8, 3, 8, 3),
            Margin = new Padding(0, 0, 6, 6)
        };
        rozet.Appearance.BackColor = zemin;
        rozet.Appearance.ForeColor = yazi;
        rozet.Appearance.Font = new Font("Segoe UI Semibold", 8.5F);
        rozet.Appearance.Options.UseBackColor = true;
        rozet.Appearance.Options.UseForeColor = true;
        rozet.Appearance.Options.UseFont = true;
        return rozet;
    }

    /// <summary>Kartın üstündeki fotoğraf: kutuyu doldurur, yoksa göl renginde yer tutucu.</summary>
    private sealed class KartResmi : Control
    {
        public Image? Resim { get; set; }

        public KartResmi()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            var alan = ClientRectangle;
            if (Resim is not null)
            {
                g.DrawImage(Resim, alan, KapakPaneli.KirpmaAlani(Resim.Size, alan.Size), GraphicsUnit.Pixel);
                return;
            }

            using var zemin = new System.Drawing.Drawing2D.LinearGradientBrush(alan, OrnisTema.GolAcik, OrnisTema.GolCokAcik,
                System.Drawing.Drawing2D.LinearGradientMode.Vertical);
            g.FillRectangle(zemin, alan);
            using var font = new Font("Segoe UI", 10F);
            TextRenderer.DrawText(g, "Fotoğraf yok", font, alan, OrnisTema.Gol,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
