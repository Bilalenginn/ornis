using System.Drawing.Drawing2D;

namespace Ornis.WinForms.Gorunum;

/// <summary>
/// Giriş ekranının sol tarafı: bir kuş fotoğrafı, üzerinde koyulaşan göl
/// renginde perde ve uygulamanın adı. Resim kutuyu dolduracak şekilde kırpılır.
/// </summary>
public sealed class KapakPaneli : Control
{
    public Image? Resim { get; set; }
    public string Baslik { get; set; } = "Ornis";
    public string AltBaslik { get; set; } = "";
    public string AltYazi { get; set; } = "";

    public KapakPaneli()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        BackColor = OrnisTema.GolKoyu;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        var alan = ClientRectangle;

        if (Resim is not null)
            g.DrawImage(Resim, alan, KirpmaAlani(Resim.Size, alan.Size), GraphicsUnit.Pixel);

        // Alttan yukarı koyulaşan perde: yazı her fotoğrafta okunsun.
        using (var perde = new LinearGradientBrush(alan, Color.FromArgb(40, OrnisTema.Gece),
                   Color.FromArgb(225, OrnisTema.GolKoyu), LinearGradientMode.Vertical))
            g.FillRectangle(perde, alan);

        float olcek = DeviceDpi / 96f;
        int kenar = (int)(28 * olcek);
        using var baslikFont = new Font("Segoe UI", 30F, FontStyle.Bold);
        using var altFont = new Font("Segoe UI", 11F);
        using var kucukFont = new Font("Segoe UI", 8F);

        var altYaziBoyut = TextRenderer.MeasureText(AltYazi, kucukFont, new Size(alan.Width - 2 * kenar, 0), TextFormatFlags.WordBreak);
        var altBoyut = TextRenderer.MeasureText(AltBaslik, altFont, new Size(alan.Width - 2 * kenar, 0), TextFormatFlags.WordBreak);
        var baslikBoyut = TextRenderer.MeasureText(Baslik, baslikFont);

        int y = alan.Bottom - kenar - altYaziBoyut.Height;
        TextRenderer.DrawText(g, AltYazi, kucukFont, new Rectangle(kenar, y, alan.Width - 2 * kenar, altYaziBoyut.Height),
            Color.FromArgb(200, 255, 255, 255), TextFormatFlags.WordBreak);

        y -= altBoyut.Height + (int)(18 * olcek);
        TextRenderer.DrawText(g, AltBaslik, altFont, new Rectangle(kenar, y, alan.Width - 2 * kenar, altBoyut.Height),
            Color.White, TextFormatFlags.WordBreak);

        y -= baslikBoyut.Height;
        TextRenderer.DrawText(g, Baslik, baslikFont, new Point(kenar - 4, y), Color.White);

        // Başlığın altında gün batımı renginde kısa çizgi
        using var cizgi = new SolidBrush(OrnisTema.Gunbatimi);
        g.FillRectangle(cizgi, kenar, y + baslikBoyut.Height - (int)(4 * olcek), (int)(48 * olcek), (int)(4 * olcek));
    }

    /// <summary>Resmin, oranı bozulmadan kutuyu dolduracak ortadaki parçası.</summary>
    public static Rectangle KirpmaAlani(Size resim, Size kutu)
    {
        float oran = Math.Max((float)kutu.Width / resim.Width, (float)kutu.Height / resim.Height);
        int w = (int)(kutu.Width / oran), h = (int)(kutu.Height / oran);
        return new Rectangle((resim.Width - w) / 2, (resim.Height - h) / 2, w, h);
    }
}
