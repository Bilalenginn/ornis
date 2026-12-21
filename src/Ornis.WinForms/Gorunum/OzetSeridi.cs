using System.Drawing.Drawing2D;

namespace Ornis.WinForms.Gorunum;

/// <summary>Özet şeridindeki tek kutu: büyük sayı + açıklama.</summary>
public sealed record OzetKutusu(string Deger, string Aciklama, Color Vurgu);

/// <summary>
/// Ana ekranın üstündeki renkli şerit: selamlama ve birkaç özet sayı
/// (toplam gözlem, tür sayısı, olağandışı kayıt...). Tamamen kendisi çizer.
/// </summary>
public sealed class OzetSeridi : Control
{
    private string _selam = "";
    private string _altSatir = "";
    private IReadOnlyList<OzetKutusu> _kutular = Array.Empty<OzetKutusu>();

    public OzetSeridi()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        Height = 104;
    }

    public void Goster(string selam, string altSatir, IReadOnlyList<OzetKutusu> kutular)
    {
        _selam = selam;
        _altSatir = altSatir;
        _kutular = kutular;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var alan = ClientRectangle;
        if (alan.Width <= 0 || alan.Height <= 0) return;

        using (var zemin = new LinearGradientBrush(alan, OrnisTema.Gol, OrnisTema.Gece, LinearGradientMode.Horizontal))
            g.FillRectangle(zemin, alan);

        // Sağ tarafta hafif dalga süsü (göl yüzeyi)
        using (var dalga = new Pen(Color.FromArgb(28, 255, 255, 255), 2f))
            for (int i = 0; i < 4; i++)
            {
                int y = alan.Height / 2 + i * 14 - 14;
                g.DrawBezier(dalga, alan.Width * 0.55f, y, alan.Width * 0.7f, y - 18, alan.Width * 0.85f, y + 18, alan.Width, y);
            }

        float olcek = DeviceDpi / 96f;
        int kenar = (int)(24 * olcek);

        using var selamFont = new Font("Segoe UI Semibold", 15F);
        using var altFont = new Font("Segoe UI", 9.5F);
        var selamBoyut = TextRenderer.MeasureText(_selam, selamFont);
        int yaziY = (alan.Height - selamBoyut.Height - (int)(22 * olcek)) / 2;
        TextRenderer.DrawText(g, _selam, selamFont, new Point(kenar, yaziY), Color.White);
        TextRenderer.DrawText(g, _altSatir, altFont, new Point(kenar + 2, yaziY + selamBoyut.Height),
            Color.FromArgb(215, 255, 255, 255));

        // Kutular sağdan sola
        using var degerFont = new Font("Segoe UI", 18F, FontStyle.Bold);
        using var aciklamaFont = new Font("Segoe UI", 8.5F);
        int kutuG = (int)(128 * olcek), kutuY = (int)(66 * olcek), bosluk = (int)(10 * olcek);
        int x = alan.Width - kenar - kutuG;
        int ust = (alan.Height - kutuY) / 2;

        foreach (var kutu in _kutular.Reverse())
        {
            if (x < kenar + selamBoyut.Width + bosluk) break;   // dar pencerede sığmayanı çizme
            var r = new Rectangle(x, ust, kutuG, kutuY);
            using (var yol = OrnisTema.YuvarlakDikdortgen(r, (int)(10 * olcek)))
            using (var firca = new SolidBrush(Color.FromArgb(38, 255, 255, 255)))
                g.FillPath(firca, yol);
            using (var vurgu = new SolidBrush(kutu.Vurgu))
                g.FillRectangle(vurgu, r.X + (int)(12 * olcek), r.Y + (int)(10 * olcek), (int)(4 * olcek), r.Height - (int)(20 * olcek));

            var icerik = new Rectangle(r.X + (int)(22 * olcek), r.Y + (int)(6 * olcek), r.Width - (int)(26 * olcek), r.Height - (int)(12 * olcek));
            TextRenderer.DrawText(g, kutu.Deger, degerFont, new Rectangle(icerik.X, icerik.Y, icerik.Width, icerik.Height * 6 / 10),
                Color.White, TextFormatFlags.Left | TextFormatFlags.Bottom | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, kutu.Aciklama, aciklamaFont,
                new Rectangle(icerik.X, icerik.Y + icerik.Height * 6 / 10, icerik.Width, icerik.Height * 4 / 10),
                Color.FromArgb(220, 255, 255, 255), TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis);

            x -= kutuG + bosluk;
        }
    }
}
