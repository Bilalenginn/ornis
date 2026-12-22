using System.Drawing.Drawing2D;

namespace Ornis.WinForms.Gorunum;

/// <summary>
/// İki ya da daha fazla seçenekten birini seçtiren hap biçimli düğme grubu
/// (ör. "Fotoğraf ile" / "Tarif ile"). Seçili seçenek beyaz zeminde öne çıkar.
/// Ok tuşlarıyla da değiştirilebilir.
/// </summary>
public sealed class SegmentSecici : Control
{
    private string[] _secenekler = Array.Empty<string>();
    private int _secili;
    private int _uzerinde = -1;

    public event EventHandler? SeciliDegisti;

    public SegmentSecici()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable, true);
        TabStop = true;
        Cursor = Cursors.Hand;
        Height = 36;
    }

    public string[] Secenekler
    {
        get => _secenekler;
        set { _secenekler = value; Invalidate(); }
    }

    public int Secili
    {
        get => _secili;
        set
        {
            if (_secenekler.Length == 0) return;
            value = Math.Clamp(value, 0, _secenekler.Length - 1);
            if (value == _secili) return;
            _secili = value;
            Invalidate();
            SeciliDegisti?.Invoke(this, EventArgs.Empty);
        }
    }

    private Rectangle Dilim(int i)
    {
        int p = OrnisTema.Olcek(this, 3);
        int w = (Width - 2 * p) / Math.Max(1, _secenekler.Length);
        return new Rectangle(p + i * w, p, w, Height - 2 * p);
    }

    private int DilimBul(Point nokta)
    {
        for (int i = 0; i < _secenekler.Length; i++)
            if (Dilim(i).Contains(nokta)) return i;
        return -1;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int i = DilimBul(e.Location);
        if (i != _uzerinde) { _uzerinde = i; Invalidate(); }
    }

    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _uzerinde = -1; Invalidate(); }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        if (DilimBul(e.Location) is int i and >= 0) Secili = i;
    }

    protected override bool IsInputKey(Keys keyData) => keyData is Keys.Left or Keys.Right || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Left) Secili--;
        else if (e.KeyCode == Keys.Right) Secili++;
    }

    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Color.White);

        var dis = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var yol = OrnisTema.YuvarlakDikdortgen(dis, dis.Height / 2))
        using (var zemin = new SolidBrush(OrnisTema.Iskelet))
            g.FillPath(zemin, yol);

        using var font = new Font("Segoe UI Semibold", 9.5F);
        for (int i = 0; i < _secenekler.Length; i++)
        {
            var r = Dilim(i);
            if (i == _secili)
            {
                using var yol = OrnisTema.YuvarlakDikdortgen(r, r.Height / 2);
                using var golge = new SolidBrush(Color.FromArgb(18, 0, 0, 0));
                using var golgeYol = OrnisTema.YuvarlakDikdortgen(new Rectangle(r.X, r.Y + 1, r.Width, r.Height), r.Height / 2);
                g.FillPath(golge, golgeYol);
                using var beyaz = new SolidBrush(Color.White);
                g.FillPath(beyaz, yol);
                if (Focused)
                    using (var kalem = new Pen(OrnisTema.Gol, 1.5f))
                        g.DrawPath(kalem, yol);
            }
            var renk = i == _secili ? OrnisTema.GolKoyu : i == _uzerinde ? OrnisTema.Metin : OrnisTema.MetinSoluk;
            TextRenderer.DrawText(g, _secenekler[i], font, r, renk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
