using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace Ornis.WinForms.Gorunum;

/// <summary>İskeletin şekli: son görünümün şekline benzesin (tablo satırları ya da sonuç kartları).</summary>
public enum IskeletBicimi { Tablo, Kartlar }

/// <summary>
/// Yükleniyor katmanı: hedef kontrolün üstüne iskelet (skeleton) çizer ve
/// üzerinden yavaşça geçen yumuşak bir parıltı (shimmer) oynatır. Dönen çark
/// yerine iskelet kullanılır: göz, gelecek içeriğin yerini önceden görür ve
/// bekleme daha kısa hissedilir.
///
/// Kısa işlerde yanıp sönmesin diye 150 ms gecikmeyle görünür; bir kez
/// göründüyse en az 350 ms kalır. Uzun beklemelerde (yapay zekâ) sırayla
/// değişen durum mesajları ve geçen süre gösterilir.
/// </summary>
public sealed class YukleniyorKatmani : Control
{
    private const int GosterGecikmesiMs = 150;
    private const int EnAzGorunurMs = 350;
    private const float ParilitiSuresiSn = 1.8f;    // sakin bir tempo: göz yormasın

    private readonly Control _hedef;
    private readonly IskeletBicimi _bicim;
    private readonly System.Windows.Forms.Timer _zamanlayici = new() { Interval = 33 };
    private readonly Stopwatch _sure = Stopwatch.StartNew();
    private readonly string[] _mesajlar;
    private long _gorundugu = -1;

    private YukleniyorKatmani(Control hedef, IskeletBicimi bicim, string[] mesajlar)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        _hedef = hedef;
        _bicim = bicim;
        _mesajlar = mesajlar;
        Visible = false;
        BackColor = hedef.BackColor == Color.Transparent || hedef.BackColor.A < 255 ? Color.White : hedef.BackColor;
        _zamanlayici.Tick += (_, _) => Adim();
    }

    /// <summary>Hedefin üstünde katmanı başlatır. Bitince <see cref="KapatAsync"/> çağrılır.</summary>
    public static YukleniyorKatmani Baslat(Control hedef, IskeletBicimi bicim, params string[] mesajlar)
    {
        var katman = new YukleniyorKatmani(hedef, bicim, mesajlar);
        var ebeveyn = hedef.Parent ?? hedef;
        ebeveyn.Controls.Add(katman);
        katman.KonumuEsle();
        hedef.SizeChanged += katman.HedefDegisti;
        hedef.LocationChanged += katman.HedefDegisti;
        katman._zamanlayici.Start();
        return katman;
    }

    public Color ZeminRengi { get => BackColor; set => BackColor = value; }

    private void HedefDegisti(object? sender, EventArgs e) => KonumuEsle();

    private void KonumuEsle()
    {
        Bounds = _hedef.Parent is null ? new Rectangle(Point.Empty, _hedef.Size) : _hedef.Bounds;
        BringToFront();
    }

    private void Adim()
    {
        if (!Visible && _sure.ElapsedMilliseconds >= GosterGecikmesiMs)
        {
            Visible = true;
            BringToFront();
            _gorundugu = _sure.ElapsedMilliseconds;
        }
        if (Visible)
            Invalidate();
    }

    /// <summary>Katmanı kaldırır (göründüyse en az süreyi doldurduktan sonra).</summary>
    public async Task KapatAsync()
    {
        if (_gorundugu >= 0)
        {
            long kalan = EnAzGorunurMs - (_sure.ElapsedMilliseconds - _gorundugu);
            if (kalan > 0)
                await Task.Delay((int)kalan);
        }
        _zamanlayici.Stop();
        _hedef.SizeChanged -= HedefDegisti;
        _hedef.LocationChanged -= HedefDegisti;
        Parent?.Controls.Remove(this);
        Dispose();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _zamanlayici.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var alan = ClientRectangle;
        if (alan.Width < 10 || alan.Height < 10) return;

        // Önce iskelet şekillerini bir yola topla, sonra hepsini tek fırçayla boya:
        // parıltı bütün şekillerin üzerinden aynı anda geçer.
        using var sekiller = new GraphicsPath();
        int y = _bicim == IskeletBicimi.Tablo ? TabloIskeleti(sekiller, alan) : KartIskeleti(sekiller, alan);

        using (var temel = new SolidBrush(OrnisTema.Iskelet))
            g.FillPath(temel, sekiller);

        // Parıltı: soldan sağa kayan açık bir bant
        float ilerleme = (float)(_sure.Elapsed.TotalSeconds % ParilitiSuresiSn / ParilitiSuresiSn);
        int bant = Math.Max(160, alan.Width / 3);
        int x = (int)(-bant + ilerleme * (alan.Width + 2 * bant));
        var bantAlani = new Rectangle(x, alan.Y, bant, alan.Height);
        using (var parilti = new LinearGradientBrush(bantAlani, Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
        {
            parilti.InterpolationColors = new ColorBlend
            {
                Colors = new[] { Color.FromArgb(0, 255, 255, 255), Color.FromArgb(150, 255, 255, 255), Color.FromArgb(0, 255, 255, 255) },
                Positions = new[] { 0f, 0.5f, 1f }
            };
            var eski = g.Clip;
            g.SetClip(sekiller);
            g.FillRectangle(parilti, bantAlani);
            g.Clip = eski;
        }

        MesajCiz(g, alan, y);
    }

    // Tablo: başlık satırı + satırlar (her satırda farklı genişlikte hücreler)
    private int TabloIskeleti(GraphicsPath p, Rectangle alan)
    {
        int s(int v) => OrnisTema.Olcek(this, v);
        int kenar = s(16), satir = s(36), y = alan.Y + s(16);
        float[] kolonlar = { 0.14f, 0.16f, 0.18f, 0.12f, 0.1f, 0.14f };

        int sayi = Math.Min(12, (alan.Height - s(32)) / satir);
        for (int i = 0; i < sayi; i++)
        {
            int x = alan.X + kenar;
            for (int k = 0; k < kolonlar.Length; k++)
            {
                int w = (int)((alan.Width - 2 * kenar) * kolonlar[k]);
                // satırdan satıra hafif farklı uzunluk: gerçek metin gibi dursun
                int dolu = (int)(w * (0.55 + 0.35 * ((i * 7 + k * 3) % 5) / 4.0));
                int h = i == 0 ? s(12) : s(10);
                p.AddPath(OrnisTema.YuvarlakDikdortgen(new Rectangle(x, y + (satir - h) / 2, dolu, h), h / 2), false);
                x += w + s(12);
            }
            y += satir;
        }
        return alan.Y + s(16);
    }

    // Kartlar: üstte açıklama bloğu + 3 sonuç kartı (resim + satırlar + güven çubuğu)
    private int KartIskeleti(GraphicsPath p, Rectangle alan)
    {
        int s(int v) => OrnisTema.Olcek(this, v);
        int kenar = s(4), y = alan.Y + s(56);
        int w = alan.Width - 2 * kenar;

        // "Yapay zekânın gördükleri" bloğu: üç satır metin
        for (int i = 0; i < 3; i++)
            p.AddPath(OrnisTema.YuvarlakDikdortgen(new Rectangle(alan.X + kenar, y + i * s(18), (int)(w * (i == 2 ? 0.6 : 0.95)), s(10)), s(5)), false);
        y += s(74);

        for (int k = 0; k < 3 && y + s(120) < alan.Bottom; k++)
        {
            var kart = new Rectangle(alan.X + kenar, y, w, s(118));
            var resim = new Rectangle(kart.X + s(14), kart.Y + s(14), s(120), s(90));
            p.AddPath(OrnisTema.YuvarlakDikdortgen(resim, s(OrnisTema.KoseKucuk)), false);
            int tx = resim.Right + s(16), tw = kart.Right - tx - s(14);
            p.AddPath(OrnisTema.YuvarlakDikdortgen(new Rectangle(tx, kart.Y + s(18), (int)(tw * 0.45), s(14)), s(7)), false);
            p.AddPath(OrnisTema.YuvarlakDikdortgen(new Rectangle(tx, kart.Y + s(42), (int)(tw * 0.3), s(10)), s(5)), false);
            p.AddPath(OrnisTema.YuvarlakDikdortgen(new Rectangle(tx, kart.Y + s(64), (int)(tw * 0.9), s(8)), s(4)), false);
            p.AddPath(OrnisTema.YuvarlakDikdortgen(new Rectangle(tx, kart.Y + s(84), (int)(tw * 0.7), s(8)), s(4)), false);
            y += s(130);
        }
        return alan.Y + s(8);
    }

    // Uzun beklemede: sırayla değişen kısa mesaj + geçen süre (iskeletin üstünde)
    private void MesajCiz(Graphics g, Rectangle alan, int y)
    {
        if (_mesajlar.Length == 0) return;

        double sn = _sure.Elapsed.TotalSeconds;
        int sira = Math.Min(_mesajlar.Length - 1, (int)(sn / 6));   // her 6 saniyede bir sonraki adım
        string mesaj = _mesajlar[sira] + (sn >= 3 ? $"  ·  {(int)sn} sn" : "");

        using var font = new Font("Segoe UI", 9.5F);
        int s(int v) => OrnisTema.Olcek(this, v);

        // Nabız gibi atan küçük nokta: çalıştığını sakin bir şekilde gösterir
        float nabiz = (float)(0.5 + 0.5 * Math.Sin(sn * Math.PI));
        using (var nokta = new SolidBrush(Color.FromArgb((int)(110 + 145 * nabiz), OrnisTema.Gol)))
            g.FillEllipse(nokta, alan.X + s(6), y + s(6), s(8), s(8));
        TextRenderer.DrawText(g, mesaj, font, new Point(alan.X + s(20), y + s(1)), OrnisTema.Gol);
    }
}
