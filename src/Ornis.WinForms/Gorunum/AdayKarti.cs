using System.Drawing.Drawing2D;
using DevExpress.XtraEditors;
using Ornis.Core.Arayuzler;

namespace Ornis.WinForms.Gorunum;

/// <summary>
/// Yapay zekânın önerdiği tek aday: türün fotoğrafı, adları, rozetler,
/// güven çubuğu, gerekçe ve "Bu türü seç" düğmesi. İlk aday vurgulanır.
/// Yükseklik, gerekçe metninin genişliğe göre kaç satır tuttuğuna göre hesaplanır.
/// </summary>
public sealed class AdayKarti : Control
{
    private readonly TurAdayi _aday;
    private readonly bool _enOlasi;
    private readonly string? _ayBilgisi;
    private readonly bool _ayUygun;
    private readonly SimpleButton _sec = new() { Text = "Bu türü seç" };
    private bool _uzerinde;

    public event EventHandler? Secildi;

    public TurAdayi Aday => _aday;

    public AdayKarti(TurAdayi aday, bool enOlasi, string? ayBilgisi, bool ayUygun)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        _aday = aday;
        _enOlasi = enOlasi;
        _ayBilgisi = ayBilgisi;
        _ayUygun = ayUygun;

        if (enOlasi) OrnisTema.BirincilButon(_sec);
        _sec.Click += (_, _) => Secildi?.Invoke(this, EventArgs.Empty);
        Controls.Add(_sec);
        Cursor = Cursors.Default;
    }

    private int S(int v) => OrnisTema.Olcek(this, v);

    private Rectangle ResimAlani => new(S(16), S(16), S(132), S(100));
    private int MetinX => ResimAlani.Right + S(18);
    private int MetinGenislik => Math.Max(S(120), Width - MetinX - S(18));

    private static Font GerekceFont => _gerekceFont ??= new Font("Segoe UI", 9F);
    private static Font? _gerekceFont;

    /// <summary>Verilen genişlikte kartın ihtiyaç duyduğu yükseklik.</summary>
    public int YukseklikHesapla(int genislik)
    {
        int metinG = Math.Max(S(120), genislik - (S(16) + S(132) + S(18)) - S(18));
        var olcu = TextRenderer.MeasureText(Gerekce, GerekceFont, new Size(metinG, 0), TextFormatFlags.WordBreak);
        int metinAlt = S(116) + olcu.Height + S(10) + S(32) + S(14);
        return Math.Max(S(132), metinAlt);
    }

    private string Gerekce => string.IsNullOrWhiteSpace(_aday.Gerekce) ? "Model gerekçe yazmadı." : _aday.Gerekce;

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        _sec.Size = new Size(S(124), S(32));
        _sec.Location = new Point(Width - _sec.Width - S(16), Height - _sec.Height - S(14));
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _uzerinde = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (!ClientRectangle.Contains(PointToClient(MousePosition))) { _uzerinde = false; Invalidate(); }
    }

    protected override void OnDoubleClick(EventArgs e)
    {
        base.OnDoubleClick(e);
        Secildi?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.Clear(Parent?.BackColor ?? OrnisTema.Zemin);

        // Kart zemini + çerçeve (ilk aday ve üzerine gelinen kart göl renginde)
        var kart = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var yol = OrnisTema.YuvarlakDikdortgen(kart, S(OrnisTema.KoseKart)))
        {
            using var beyaz = new SolidBrush(Color.White);
            g.FillPath(beyaz, yol);
            using var cerceve = new Pen(_enOlasi || _uzerinde ? OrnisTema.Gol : OrnisTema.Kenar, _enOlasi ? S(2) : 1);
            g.DrawPath(cerceve, yol);
        }

        // Fotoğraf
        var resimAlani = ResimAlani;
        using (var resimYol = OrnisTema.YuvarlakDikdortgen(resimAlani, S(OrnisTema.KoseKucuk)))
        {
            var eski = g.Clip;
            g.SetClip(resimYol);
            if (TurGorselleri.Getir(_aday.Tur.GorselYolu) is { } resim)
                g.DrawImage(resim, resimAlani, KapakPaneli.KirpmaAlani(resim.Size, resimAlani.Size), GraphicsUnit.Pixel);
            else
                using (var bos = new SolidBrush(OrnisTema.GolAcik)) g.FillRectangle(bos, resimAlani);
            g.Clip = eski;
        }

        int x = MetinX, w = MetinGenislik, y = S(14);

        // Ad + "En olası" çipi
        using var adFont = new Font("Segoe UI Semibold", 12.5F);
        using var bilimselFont = new Font("Segoe UI", 9F, FontStyle.Italic);
        using var kucukFont = new Font("Segoe UI Semibold", 8F);
        var adOlcu = TextRenderer.MeasureText(_aday.TurkceAd, adFont);
        TextRenderer.DrawText(g, _aday.TurkceAd, adFont, new Point(x - S(2), y), OrnisTema.Metin);
        if (_enOlasi)
            Hap(g, "En olası", kucukFont, new Point(x + adOlcu.Width + S(4), y + S(5)), OrnisTema.Gol, Color.White);
        y += adOlcu.Height;
        TextRenderer.DrawText(g, _aday.BilimselAd, bilimselFont, new Point(x, y), OrnisTema.MetinSoluk);
        y += S(24);

        // Rozetler
        int rx = x;
        var (gz, gy) = OrnisTema.GocmenlikRengi(_aday.Tur.GocmenlikKodu);
        rx = Hap(g, _aday.Tur.GocmenlikAdi, kucukFont, new Point(rx, y), gz, gy) + S(6);
        var (kz, ky) = OrnisTema.KorumaRengi(_aday.Tur.KorumaKodu);
        rx = Hap(g, _aday.Tur.KorumaAdi, kucukFont, new Point(rx, y), kz, ky) + S(6);
        if (_ayBilgisi is not null)
            Hap(g, _ayBilgisi, kucukFont, new Point(rx, y),
                _ayUygun ? Color.FromArgb(241, 243, 245) : OrnisTema.GunbatimiAcik,
                _ayUygun ? OrnisTema.MetinSoluk : Color.FromArgb(166, 75, 20));
        y += S(28);

        // Güven çubuğu (hap biçimli)
        using var guvenFont = new Font("Segoe UI Semibold", 9F);
        string yuzde = $"%{_aday.GuvenYuzdesi}";
        var yOlcu = TextRenderer.MeasureText(yuzde, guvenFont);
        int cubukG = Math.Min(S(260), w - yOlcu.Width - S(10));
        var cubuk = new Rectangle(x, y + S(5), cubukG, S(8));
        using (var bosYol = OrnisTema.YuvarlakDikdortgen(cubuk, cubuk.Height / 2))
        using (var bos = new SolidBrush(OrnisTema.Iskelet))
            g.FillPath(bos, bosYol);
        int dolu = Math.Max(cubuk.Height, cubuk.Width * Math.Clamp(_aday.GuvenYuzdesi, 0, 100) / 100);
        using (var doluYol = OrnisTema.YuvarlakDikdortgen(new Rectangle(cubuk.X, cubuk.Y, dolu, cubuk.Height), cubuk.Height / 2))
        using (var doluF = new SolidBrush(OrnisTema.Gol))
            g.FillPath(doluF, doluYol);
        TextRenderer.DrawText(g, yuzde, guvenFont, new Point(cubuk.Right + S(8), y), OrnisTema.GolKoyu);
        y += S(24);

        // Gerekçe
        TextRenderer.DrawText(g, Gerekce, GerekceFont, new Rectangle(x, y, w, Height - y - S(52)),
            OrnisTema.Metin, TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
    }

    /// <summary>Hap biçimli etiket çizer, sağ kenarını döndürür.</summary>
    private int Hap(Graphics g, string metin, Font font, Point konum, Color zemin, Color yazi)
    {
        if (string.IsNullOrEmpty(metin)) return konum.X;
        var olcu = TextRenderer.MeasureText(metin, font);
        var r = new Rectangle(konum.X, konum.Y, olcu.Width + S(12), olcu.Height + S(4));
        using (var yol = OrnisTema.YuvarlakDikdortgen(r, r.Height / 2))
        using (var f = new SolidBrush(zemin))
            g.FillPath(f, yol);
        TextRenderer.DrawText(g, metin, font, r, yazi, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        return r.Right;
    }
}
