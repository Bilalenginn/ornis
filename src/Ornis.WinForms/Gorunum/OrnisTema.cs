using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace Ornis.WinForms.Gorunum;

/// <summary>
/// Uygulamanın görsel kimliği: renkler, WXI temasına eklenen "göl" paleti,
/// tablo görünümü, ikonlar ve renkli rozetler. Formlar renk kodu yazmaz,
/// buradaki sabitleri ve yardımcıları kullanır.
/// </summary>
public static class OrnisTema
{
    public const string PaletAdi = "Ornis Göl";

    // Van Gölü'nün turkuaz suyu, akşam gölü ve kıyı kumundan esinlenen renkler.
    public static readonly Color Gol = Color.FromArgb(13, 118, 110);
    public static readonly Color GolKoyu = Color.FromArgb(9, 86, 81);
    public static readonly Color GolAcik = Color.FromArgb(214, 238, 234);
    public static readonly Color GolCokAcik = Color.FromArgb(244, 250, 249);
    public static readonly Color Gece = Color.FromArgb(22, 50, 79);
    public static readonly Color Gunbatimi = Color.FromArgb(234, 124, 60);
    public static readonly Color GunbatimiAcik = Color.FromArgb(253, 236, 222);
    public static readonly Color Metin = Color.FromArgb(33, 37, 41);
    public static readonly Color MetinSoluk = Color.FromArgb(108, 117, 125);

    // Nötrler: tek (soğuk) gri ailesi.
    public static readonly Color Zemin = Color.FromArgb(246, 248, 249);      // sayfa zemini
    public static readonly Color Kenar = Color.FromArgb(222, 226, 230);      // kart çerçevesi, ayraç
    public static readonly Color Iskelet = Color.FromArgb(233, 236, 239);    // yükleniyor iskeleti
    public static readonly Color Hata = Color.FromArgb(176, 36, 36);
    public static readonly Color HataAcik = Color.FromArgb(253, 236, 236);

    // Köşe ölçeği (kural): rozet ve ilerleme çubuğu = hap, kart = 12, küçük resim ve alan = 6.
    public const int KoseKart = 12;
    public const int KoseKucuk = 6;

    /// <summary>DPI'ya göre ölçeklenmiş piksel.</summary>
    public static int Olcek(Control kontrol, int piksel) => (int)Math.Round(piksel * kontrol.DeviceDpi / 96f);

    /// <summary>WXI temasını özel göl paletiyle etkinleştirir (Program açılışında bir kez).</summary>
    public static void Uygula()
    {
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        var skin = CommonSkins.GetSkin(UserLookAndFeel.Default);
        var kaynak = skin.SvgPalettes[Skin.DefaultSkinPaletteName];

        var palet = new SvgPalette();
        foreach (var renk in kaynak.Colors)
            if (!string.IsNullOrWhiteSpace(renk.Name))
                palet.Colors.Add(new SvgColor(renk.Name, renk.Value));

        void Ata(string ad, Color renk)
        {
            if (palet.Colors.FirstOrDefault(c => c.Name == ad) is { } c)
                c.Value = renk;
        }

        foreach (var tur in new[] { "Primary", "Secondary" })
        {
            Ata($"{tur} Background 100", GolAcik);
            Ata($"{tur} Background 0", Gol);
            Ata($"{tur} Background -100", Color.FromArgb(11, 102, 95));
            Ata($"{tur} Background -200", GolKoyu);
            Ata($"{tur} Foreground 25", Color.FromArgb(120, 200, 190));
        }
        Ata("Edit Background -100", Color.FromArgb(232, 246, 243));
        Ata("Edit Background -200", GolAcik);
        Ata("Blue", Gol);

        skin.CustomSvgPalettes.Add(new SvgPaletteKey(skin.CustomSvgPalettes.Count, PaletAdi), palet);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI.ToString(), PaletAdi);
    }

    /// <summary>DevExpress'in hazır SVG ikonlarından birini getirir (ör. "icon%20builder/actions_add.svg").</summary>
    public static SvgImage? Ikon(string ad) =>
        DevExpress.Images.ImageResourceCache.Default.GetSvgImage("svgimages/" + ad);

    /// <summary>Ana işlem düğmesi: göl renginde, beyaz yazılı.</summary>
    public static void BirincilButon(SimpleButton buton)
    {
        buton.Appearance.BackColor = Gol;
        buton.Appearance.ForeColor = Color.White;
        buton.Appearance.Font = new Font(buton.Font.FontFamily, buton.Font.Size + 1, FontStyle.Bold);
        buton.Appearance.Options.UseBackColor = true;
        buton.Appearance.Options.UseForeColor = true;
        buton.Appearance.Options.UseFont = true;
        buton.AppearanceHovered.BackColor = Color.FromArgb(11, 102, 95);
        buton.AppearanceHovered.Options.UseBackColor = true;
        buton.AppearancePressed.BackColor = GolKoyu;
        buton.AppearancePressed.Options.UseBackColor = true;
        // Pasifken de okunur kalsın: soluk göl rengi üstünde beyaz yazı
        buton.AppearanceDisabled.BackColor = Color.FromArgb(150, 194, 189);
        buton.AppearanceDisabled.ForeColor = Color.White;
        buton.AppearanceDisabled.Options.UseBackColor = true;
        buton.AppearanceDisabled.Options.UseForeColor = true;
    }

    /// <summary>Tabloları ferah ve sade gösterir: dikey çizgi yok, çizgili satırlar, yumuşak seçim rengi.</summary>
    public static void TabloyuSusle(GridView gorunum)
    {
        gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsView.EnableAppearanceEvenRow = true;
        gorunum.FocusRectStyle = DrawFocusRectStyle.None;
        gorunum.RowHeight = 30;
        gorunum.ColumnPanelRowHeight = 34;

        gorunum.Appearance.EvenRow.BackColor = GolCokAcik;
        gorunum.Appearance.EvenRow.Options.UseBackColor = true;
        gorunum.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9F);
        gorunum.Appearance.HeaderPanel.ForeColor = GolKoyu;
        gorunum.Appearance.HeaderPanel.Options.UseFont = true;
        gorunum.Appearance.HeaderPanel.Options.UseForeColor = true;

        foreach (var secili in new[] { gorunum.Appearance.FocusedRow, gorunum.Appearance.HideSelectionRow, gorunum.Appearance.SelectedRow })
        {
            secili.BackColor = GolAcik;
            secili.ForeColor = Metin;
            secili.Options.UseBackColor = true;
            secili.Options.UseForeColor = true;
        }
    }

    /// <summary>
    /// Boş tabloda "No data" yerine ortalanmış başlık ve ne yapılacağını söyleyen
    /// bir cümle gösterir (filtre sonucu boşsa farklı bir mesaj).
    /// </summary>
    public static void BosDurumYazisi(GridView gorunum, string baslik, string aciklama)
    {
        gorunum.CustomDrawEmptyForeground += (_, e) =>
        {
            bool filtreli = !string.IsNullOrEmpty(gorunum.FindFilterText) || gorunum.ActiveFilterEnabled && !gorunum.ActiveFilter.IsEmpty;
            string b = filtreli ? "Eşleşen kayıt yok" : baslik;
            string a = filtreli ? "Arama ya da filtre koşullarını değiştirin." : aciklama;

            var alan = e.Bounds;
            int genislik = Math.Min(alan.Width - 40, 440);
            int x = alan.X + (alan.Width - genislik) / 2, y = alan.Y + Math.Max(24, alan.Height / 2 - 60);
            using var bf = new Font("Segoe UI Semibold", 12F);
            using var af = new Font("Segoe UI", 9.5F);
            using (var nokta = new SolidBrush(GolAcik))
                e.Graphics.FillEllipse(nokta, alan.X + alan.Width / 2 - 20, y, 40, 40);
            using (var ic = new SolidBrush(Gol))
                e.Graphics.FillEllipse(ic, alan.X + alan.Width / 2 - 5, y + 15, 10, 10);
            y += 54;
            TextRenderer.DrawText(e.Graphics, b, bf, new Rectangle(x, y, genislik, 26), Metin, TextFormatFlags.HorizontalCenter);
            TextRenderer.DrawText(e.Graphics, a, af, new Rectangle(x, y + 30, genislik, 60), MetinSoluk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak);
            e.Handled = true;
        };
    }

    // ================= Rozetler =================

    /// <summary>IUCN koruma durumunun rengi (yeşilden kırmızıya).</summary>
    public static (Color Zemin, Color Yazi) KorumaRengi(string? kod) => kod switch
    {
        "LC" => (Color.FromArgb(220, 242, 228), Color.FromArgb(25, 110, 60)),
        "NT" => (Color.FromArgb(255, 243, 205), Color.FromArgb(133, 100, 4)),
        "VU" => (Color.FromArgb(255, 228, 204), Color.FromArgb(170, 80, 10)),
        "EN" => (Color.FromArgb(253, 215, 215), Color.FromArgb(176, 36, 36)),
        "CR" => (Color.FromArgb(176, 36, 36), Color.White),
        _ => (Color.FromArgb(233, 236, 239), MetinSoluk)
    };

    /// <summary>Göçmenlik durumunun rengi.</summary>
    public static (Color Zemin, Color Yazi) GocmenlikRengi(string? kod) => kod switch
    {
        "YERLI" => (Color.FromArgb(220, 242, 228), Color.FromArgb(25, 110, 60)),
        "YAZ" => (GunbatimiAcik, Color.FromArgb(166, 75, 20)),
        "KIS" => (Color.FromArgb(219, 234, 254), Color.FromArgb(30, 64, 175)),
        "TRANSIT" => (Color.FromArgb(237, 228, 255), Color.FromArgb(91, 33, 182)),
        _ => (Color.FromArgb(233, 236, 239), MetinSoluk)
    };

    /// <summary>Tablo hücresine yuvarlak köşeli renkli etiket çizer.</summary>
    public static void RozetCiz(RowCellCustomDrawEventArgs e, Color zemin, Color yazi)
    {
        string metin = e.DisplayText;
        if (string.IsNullOrEmpty(metin) || e.Graphics is null)
            return;

        // Hücre zeminini (çizgili satır / seçim rengi) kendimiz boyuyoruz; varsayılan yazı çizilmez.
        e.Appearance.FillRectangle(e.Cache, e.Bounds);
        var font = e.Appearance.GetFont();
        var boyut = TextRenderer.MeasureText(metin, font);
        int yukseklik = Math.Min(e.Bounds.Height - 6, boyut.Height + 6);
        var kutu = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + (e.Bounds.Height - yukseklik) / 2,
                                 Math.Min(boyut.Width + 14, e.Bounds.Width - 8), yukseklik);

        var eskiMod = e.Graphics.SmoothingMode;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using (var yol = YuvarlakDikdortgen(kutu, yukseklik / 2))
        using (var firca = new SolidBrush(zemin))
            e.Graphics.FillPath(firca, yol);
        e.Graphics.SmoothingMode = eskiMod;

        TextRenderer.DrawText(e.Graphics, metin, font, kutu, yazi,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        e.Handled = true;
    }

    public static GraphicsPath YuvarlakDikdortgen(Rectangle r, int yaricap)
    {
        int cap = Math.Max(1, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
