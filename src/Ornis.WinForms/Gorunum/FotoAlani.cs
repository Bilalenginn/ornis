using System.Drawing.Drawing2D;
using DevExpress.XtraEditors;

namespace Ornis.WinForms.Gorunum;

/// <summary>
/// Fotoğraf bırakma alanı: tıklayınca dosya seçtirir, sürükle-bırak ve
/// Ctrl+V (panodan yapıştır) kabul eder. Fotoğraf seçilince alanı doldurur;
/// sağ altta "Değiştir" ve "Kaldır" ipucu görünür.
/// </summary>
public sealed class FotoAlani : Control
{
    private static readonly string[] Uzantilar = { ".jpg", ".jpeg", ".png", ".bmp", ".webp", ".gif" };

    private Image? _resim;
    private bool _uzerinde;
    private bool _surukleniyor;

    /// <summary>Seçilen fotoğraf (yoksa null).</summary>
    public Image? Resim => _resim;

    /// <summary>Fotoğraf dosyadan seçildiyse yolu (panodan geldiyse null).</summary>
    public string? DosyaYolu { get; private set; }

    public event EventHandler? ResimDegisti;

    public FotoAlani()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable, true);
        AllowDrop = true;
        Cursor = Cursors.Hand;
        TabStop = true;
    }

    public void Temizle()
    {
        _resim = null;
        DosyaYolu = null;
        Invalidate();
        ResimDegisti?.Invoke(this, EventArgs.Empty);
    }

    public bool DosyadanYukle(string yol)
    {
        if (!Uzantilar.Contains(Path.GetExtension(yol).ToLowerInvariant()))
            return false;
        var resim = TurGorselleri.DosyadanOku(yol);
        if (resim is null)
            return false;
        _resim = resim;
        DosyaYolu = yol;
        Invalidate();
        ResimDegisti?.Invoke(this, EventArgs.Empty);
        return true;
    }

    public void DosyaSec()
    {
        using var dialog = new XtraOpenFileDialog
        {
            Title = "Kuş fotoğrafı seçin",
            Filter = "Fotoğraflar|*.jpg;*.jpeg;*.png;*.bmp;*.webp;*.gif|Tüm dosyalar|*.*"
        };
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK && !DosyadanYukle(dialog.FileName))
            XtraMessageBox.Show(FindForm(), "Bu dosya fotoğraf olarak açılamadı.", "Fotoğraf", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>Panoda resim varsa onu alır (Ctrl+V).</summary>
    public bool PanodanYapistir()
    {
        if (Clipboard.ContainsImage() && Clipboard.GetImage() is { } resim)
        {
            _resim = new Bitmap(resim);
            DosyaYolu = null;
            Invalidate();
            ResimDegisti?.Invoke(this, EventArgs.Empty);
            return true;
        }
        if (Clipboard.ContainsFileDropList() && Clipboard.GetFileDropList() is { Count: > 0 } liste)
            return DosyadanYukle(liste[0]!);
        return false;
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        Focus();
        DosyaSec();
    }

    protected override bool IsInputKey(Keys keyData) => keyData is (Keys.Control | Keys.V) or Keys.Delete || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyData == (Keys.Control | Keys.V)) e.Handled = PanodanYapistir();
        else if (e.KeyData == Keys.Delete && _resim is not null) Temizle();
        else if (e.KeyData is Keys.Enter or Keys.Space) DosyaSec();
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _uzerinde = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _uzerinde = false; Invalidate(); }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

    protected override void OnDragEnter(DragEventArgs e)
    {
        base.OnDragEnter(e);
        bool uygun = e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } d &&
                     Uzantilar.Contains(Path.GetExtension(d[0]).ToLowerInvariant());
        e.Effect = uygun ? DragDropEffects.Copy : DragDropEffects.None;
        _surukleniyor = uygun;
        Invalidate();
    }

    protected override void OnDragLeave(EventArgs e) { base.OnDragLeave(e); _surukleniyor = false; Invalidate(); }

    protected override void OnDragDrop(DragEventArgs e)
    {
        base.OnDragDrop(e);
        _surukleniyor = false;
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } dosyalar)
            DosyadanYukle(dosyalar[0]);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        int s(int v) => OrnisTema.Olcek(this, v);

        g.Clear(Parent?.BackColor ?? Color.White);
        var kutu = new Rectangle(1, 1, Width - 3, Height - 3);
        using var sekil = OrnisTema.YuvarlakDikdortgen(kutu, s(OrnisTema.KoseKart));

        if (_resim is not null)
        {
            var eski = g.Clip;
            g.SetClip(sekil);
            g.DrawImage(_resim, kutu, KapakPaneli.KirpmaAlani(_resim.Size, kutu.Size), GraphicsUnit.Pixel);

            // Alt şerit: hafif koyu perde + ipucu
            var serit = new Rectangle(kutu.X, kutu.Bottom - s(34), kutu.Width, s(34));
            using (var perde = new LinearGradientBrush(serit, Color.FromArgb(0, 0, 0, 0), Color.FromArgb(150, 0, 0, 0), LinearGradientMode.Vertical))
                g.FillRectangle(perde, serit);
            using var font = new Font("Segoe UI", 8.5F);
            TextRenderer.DrawText(g, "Değiştir: tıklayın  ·  Kaldır: Delete", font,
                new Rectangle(serit.X + s(12), serit.Y, serit.Width - s(24), serit.Height), Color.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            g.Clip = eski;

            if (Focused)
                using (var odak = new Pen(OrnisTema.Gol, s(2)))
                    g.DrawPath(odak, sekil);
            return;
        }

        // Boş durum: kesikli çerçeve, simge ve yönlendirici metin
        bool vurgu = _uzerinde || _surukleniyor || Focused;
        using (var zemin = new SolidBrush(_surukleniyor ? OrnisTema.GolAcik : vurgu ? OrnisTema.GolCokAcik : OrnisTema.Zemin))
            g.FillPath(zemin, sekil);
        using (var cizgi = new Pen(vurgu ? OrnisTema.Gol : OrnisTema.Kenar, s(_surukleniyor ? 2 : 1)) { DashStyle = DashStyle.Dash })
            g.DrawPath(cizgi, sekil);

        int ortaX = kutu.X + kutu.Width / 2, ortaY = kutu.Y + kutu.Height / 2;
        var simgeKutu = new Rectangle(ortaX - s(24), ortaY - s(52), s(48), s(48));
        using (var daire = new SolidBrush(OrnisTema.GolAcik))
            g.FillEllipse(daire, simgeKutu);
        // Basit kamera simgesi
        using (var kalem = new Pen(OrnisTema.Gol, s(2)))
        {
            var govde = new Rectangle(simgeKutu.X + s(12), simgeKutu.Y + s(17), s(24), s(17));
            using var govdeYol = OrnisTema.YuvarlakDikdortgen(govde, s(3));
            g.DrawPath(kalem, govdeYol);
            g.DrawEllipse(kalem, govde.X + s(8), govde.Y + s(4), s(8), s(8));
            g.DrawLine(kalem, govde.X + s(7), govde.Y, govde.X + s(10), govde.Y - s(3));
            g.DrawLine(kalem, govde.X + s(10), govde.Y - s(3), govde.X + s(15), govde.Y - s(3));
            g.DrawLine(kalem, govde.X + s(15), govde.Y - s(3), govde.X + s(17), govde.Y);
        }

        using var baslik = new Font("Segoe UI Semibold", 10.5F);
        using var alt = new Font("Segoe UI", 8.5F);
        TextRenderer.DrawText(g, _surukleniyor ? "Bırakın, fotoğraf eklensin" : "Fotoğrafı buraya sürükleyin",
            baslik, new Rectangle(kutu.X, ortaY + s(6), kutu.Width, s(22)), OrnisTema.Metin, TextFormatFlags.HorizontalCenter);
        TextRenderer.DrawText(g, "ya da seçmek için tıklayın · Ctrl+V ile yapıştırın", alt,
            new Rectangle(kutu.X, ortaY + s(30), kutu.Width, s(20)), OrnisTema.MetinSoluk, TextFormatFlags.HorizontalCenter);
        TextRenderer.DrawText(g, "JPG, PNG · net ve kuşun yakından göründüğü bir kare en iyi sonucu verir", alt,
            new Rectangle(kutu.X + s(12), kutu.Bottom - s(30), kutu.Width - s(24), s(20)), OrnisTema.MetinSoluk,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
    }
}
