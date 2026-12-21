using System.Diagnostics;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using Ornis.Altyapi;
using Ornis.Core.Servisler;
using Ornis.Core.Varliklar;

namespace Ornis.WinForms.Formlar;

/// <summary>
/// Ana ekran: ribbon menü + sekmeler (gözlemler, olağandışı gözlemler, türler,
/// noktalar, yıllık ilk/son görülme). Yönetici bütün gözlemleri görür ve
/// yönetim düğmelerine erişir; gözlemci sadece kendi kayıtlarını görür.
/// </summary>
public partial class AnaForm : OrnisFormTabani
{
    private readonly UygulamaBaglami? _baglam;
    private readonly OturumKullanicisi? _oturum;
    private readonly GozlemServisi? _servis;

    // Dönemi dışında görülen gözlemlerin kimlikleri: listede renkli gösterilir.
    private HashSet<long> _donemDisiIdleri = new();

    // Hangi sekmede hangi tablo var (dışa aktarma için).
    private readonly Dictionary<XtraTabPage, GridControl> _sekmeTablolari = new();

    /// <summary>Kullanıcı "Oturumu kapat" dediyse true; Program giriş ekranına döner.</summary>
    public bool OturumKapatildi { get; private set; }

    public AnaForm()
    {
        InitializeComponent();

        _sekmeTablolari[tpGozlemler] = gridGozlemler;
        _sekmeTablolari[tpDonemDisi] = gridDonemDisi;
        _sekmeTablolari[tpTurler] = gridTurler;
        _sekmeTablolari[tpNoktalar] = gridNoktalar;
        _sekmeTablolari[tpYillik] = gridYillik;

        foreach (var tablo in _sekmeTablolari.Values)
        {
            SadeceOkunur((GridView)tablo.MainView);
            OrnisTema.TabloyuSusle((GridView)tablo.MainView);
        }

        gvGozlemler.OptionsFind.AlwaysVisible = true;   // üstte arama kutusu
        gvGozlemler.OptionsFind.FindNullPrompt = "Gözlemlerde ara (tür, nokta, not...)";
        gvGozlemler.OptionsFind.ShowFindButton = false;
        gvGozlemler.OptionsFind.ShowClearButton = false;
        GorunumuKur();
    }

    // ================= Görünüm (ikonlar, özet şeridi, tür kartı) =================

    private readonly OzetSeridi _ozet = new() { Dock = DockStyle.Top };
    private readonly TurKarti _turKarti = new() { Dock = DockStyle.Right, Width = 380 };
    private ILookup<int, TurDonemi> _turDonemleri = Array.Empty<TurDonemi>().ToLookup(d => d.TurId);

    private void GorunumuKur()
    {
        (BarButtonItem Dugme, string Ikon)[] ikonlar =
        {
            (bbiYeni, "icon%20builder/actions_add.svg"),
            (bbiDuzenle, "icon%20builder/actions_edit.svg"),
            (bbiSil, "icon%20builder/actions_trash.svg"),
            (bbiTurTani, "icon%20builder/business_idea.svg"),
            (bbiYenile, "icon%20builder/actions_refresh.svg"),
            (bbiExcel, "export/exporttoxlsx.svg"),
            (bbiPdf, "export/exporttopdf.svg"),
            (bbiYeniNokta, "outlook%20inspired/mapit.svg"),
            (bbiNoktaOnayla, "icon%20builder/actions_checkcircled.svg"),
            (bbiKullanicilar, "outlook%20inspired/customers.svg"),
            (bbiOturumKapat, "icon%20builder/security_unlock.svg"),
        };
        foreach (var (dugme, ikon) in ikonlar)
            dugme.ImageOptions.SvgImage = OrnisTema.Ikon(ikon);

        FotoKolonunuKur();
        OrnisTema.BosDurumYazisi(gvGozlemler, "Henüz gözlem yok", "İlk kaydınızı \"Yeni gözlem\" ile ekleyin ya da kuşu \"Yapay zekâ ile tür tanı\" ile tanıyın.");
        OrnisTema.BosDurumYazisi(gvDonemDisi, "Olağandışı kayıt yok", "Göç dönemi dışında görülen türler burada listelenir.");
        OrnisTema.BosDurumYazisi(gvNoktalar, "Gözlem noktası yok", "\"Yeni nokta\" ile havzadaki bir gözlem noktasını ekleyin.");
        OrnisTema.BosDurumYazisi(gvYillik, "Henüz yıllık özet yok", "Gözlem ekledikçe her türün yıllık ilk ve son görülme tarihleri burada oluşur.");

        // Tek ribbon sayfası var: sayfa başlığı satırına gerek yok (sade görünüm).
        ribbon.ShowPageHeadersMode = DevExpress.XtraBars.Ribbon.ShowPageHeadersMode.Hide;

        // Ribbon en üstte, altında özet şeridi, kalan alan sekmeler.
        Controls.Add(_ozet);
        _ozet.SendToBack();
        ribbon.SendToBack();
        tabAna.BringToFront();

        // Türler sekmesi: solda liste, sağda fotoğraflı tanıtım kartı.
        tpTurler.Controls.Add(_turKarti);
        tpTurler.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 1, BackColor = OrnisTema.GolAcik });
        gridTurler.BringToFront();
        gvTurler.FocusedRowChanged += (_, _) => TurKartiniGuncelle();
        gvTurler.CustomDrawCell += Rozetler_CustomDrawCell;

        tabAna.AppearancePage.HeaderActive.ForeColor = OrnisTema.GolKoyu;
        tabAna.AppearancePage.HeaderActive.Font = new Font("Segoe UI Semibold", 9.5F);
        tabAna.AppearancePage.HeaderActive.Options.UseForeColor = true;
        tabAna.AppearancePage.HeaderActive.Options.UseFont = true;
    }

    private void TurKartiniGuncelle() =>
        _turKarti.Goster(gvTurler.GetFocusedRow() as Tur,
            gvTurler.GetFocusedRow() is Tur tur ? _turDonemleri[tur.Id] : Array.Empty<TurDonemi>());

    // Koruma ve göçmenlik kolonlarında renkli rozet
    private void Rozetler_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
    {
        if (gvTurler.GetRow(e.RowHandle) is not Tur tur) return;

        if (e.Column.FieldName == nameof(Tur.KorumaAdi))
        {
            var (zemin, yazi) = OrnisTema.KorumaRengi(tur.KorumaKodu);
            OrnisTema.RozetCiz(e, zemin, yazi);
        }
        else if (e.Column.FieldName == nameof(Tur.GocmenlikAdi))
        {
            var (zemin, yazi) = OrnisTema.GocmenlikRengi(tur.GocmenlikKodu);
            OrnisTema.RozetCiz(e, zemin, yazi);
        }
    }

    // ---- Gözlemler tablosunda fotoğraf küçük resmi ----

    private const string FotoKolonu = "KucukFoto";

    private void FotoKolonunuKur()
    {
        gvGozlemler.RowHeight = 60;
        gvGozlemler.CustomUnboundColumnData += (_, e) =>
        {
            if (e.Column.FieldName == FotoKolonu && e.IsGetData && e.Row is GozlemListeOgesi g)
                e.Value = g.FotografYolu ?? "";
        };
        gvGozlemler.CustomDrawCell += (_, e) =>
        {
            if (e.Column.FieldName != FotoKolonu || e.RowHandle == DevExpress.XtraGrid.GridControl.AutoFilterRowHandle) return;
            e.Appearance.FillRectangle(e.Cache, e.Bounds);
            var boyut = new Size(OrnisTema.Olcek(this, 72), OrnisTema.Olcek(this, 50));
            var r = new Rectangle(e.Bounds.X + OrnisTema.Olcek(this, 8), e.Bounds.Y + (e.Bounds.Height - boyut.Height) / 2, boyut.Width, boyut.Height);
            if (TurGorselleri.Kucuk(e.CellValue as string, boyut) is { } resim)
                e.Graphics.DrawImage(resim, r);
            else
                using (var bos = new SolidBrush(OrnisTema.Iskelet))
                using (var yol = OrnisTema.YuvarlakDikdortgen(r, OrnisTema.Olcek(this, OrnisTema.KoseKucuk)))
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(bos, yol);
                }
            e.Handled = true;
        };
    }

    private void FotoKolonunuGoster()
    {
        // Sütun veri bağlandıktan sonra eklenir: önce eklenirse tablo diğer sütunları otomatik oluşturmaz.
        if (gvGozlemler.Columns.ColumnByFieldName(FotoKolonu) is not { } kolon)
        {
            kolon = gvGozlemler.Columns.AddField(FotoKolonu);
            kolon.UnboundDataType = typeof(string);
            kolon.Caption = "Fotoğraf";
            kolon.OptionsColumn.FixedWidth = true;
            kolon.OptionsColumn.AllowEdit = false;
            kolon.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            kolon.OptionsFilter.AllowFilter = false;
            kolon.OptionsColumn.ShowCaption = false;
            // Küçük resim yalnız ekranda anlamlı; PDF ve Excel'e dosya yolu olarak düşmesin.
            kolon.OptionsColumn.Printable = DevExpress.Utils.DefaultBoolean.False;
        }
        kolon.VisibleIndex = 0;
        kolon.Width = OrnisTema.Olcek(this, 88);
    }

    private void OzetiGuncelle(IReadOnlyList<GozlemListeOgesi> gozlemler, int olagandisi, int turSayisi)
    {
        if (_oturum is null) return;

        int saat = DateTime.Now.Hour;
        string selam = saat < 6 ? "İyi geceler" : saat < 12 ? "Günaydın" : saat < 18 ? "İyi günler" : "İyi akşamlar";
        var son = gozlemler.OrderByDescending(g => g.GozlemZamani).FirstOrDefault();
        string altSatir = son is null
            ? "Henüz gözlem yok. İlk kaydınızı \"Yeni gözlem\" ile ekleyin."
            : $"Son gözlem: {son.TurkceAd} · {son.Nokta} · {son.GozlemZamani:dd MMMM yyyy}";

        _ozet.Goster($"{selam}, {_oturum.AdSoyad}", altSatir, new[]
        {
            new OzetKutusu(gozlemler.Count.ToString("N0"), _oturum.AdminMi ? "toplam gözlem" : "gözleminiz", Color.FromArgb(120, 220, 205)),
            new OzetKutusu($"{gozlemler.Select(g => g.TurkceAd).Distinct().Count()} / {turSayisi}", "gözlenen tür", Color.FromArgb(120, 220, 205)),
            new OzetKutusu(gozlemler.Sum(g => (long)g.Adet).ToString("N0"), "sayılan birey", Color.FromArgb(120, 220, 205)),
            new OzetKutusu(olagandisi.ToString(), "olağandışı kayıt", OrnisTema.Gunbatimi),
        });
    }

    public AnaForm(UygulamaBaglami baglam, OturumKullanicisi oturum) : this()
    {
        _baglam = baglam;
        _oturum = oturum;
        _servis = baglam.GozlemServisiOlustur(oturum);

        Text = $"Ornis - {oturum}";
        bsiKullanici.Caption = $"{oturum.AdSoyad} · {(oturum.AdminMi ? "Yönetici" : "Gözlemci")}";

        // Yönetici düğmeleri sadece yöneticiye görünür.
        var yonetici = oturum.AdminMi ? BarItemVisibility.Always : BarItemVisibility.Never;
        bbiNoktaOnayla.Visibility = yonetici;
        bbiKullanicilar.Visibility = yonetici;
        rpgYonetim.Visible = oturum.AdminMi;

        tpGozlemler.Text = oturum.AdminMi ? "Tüm gözlemler" : "Gözlemlerim";
    }

    private static void SadeceOkunur(GridView gorunum)
    {
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsView.ShowAutoFilterRow = true;      // her kolonda filtre satırı
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
    }

    // ================= Veri yükleme =================

    protected override async Task VerileriYukleAsync()
    {
        if (_baglam is null || _oturum is null || _servis is null) return;

        var yukleniyor = YukleniyorKatmani.Baslat(tabAna, IskeletBicimi.Tablo);
        try
        {
            await TumVerileriYukleAsync();
        }
        finally
        {
            await yukleniyor.KapatAsync();
        }
    }

    private async Task TumVerileriYukleAsync()
    {
        if (_baglam is null || _oturum is null || _servis is null) return;

        var gozlemler = await _servis.TumGozlemlerAsync();
        var donemDisi = await _servis.DonemDisiGozlemlerAsync();
        _donemDisiIdleri = donemDisi.Select(d => d.GozlemId).ToHashSet();

        gridGozlemler.DataSource = gozlemler;
        KolonlariAyarla(gvGozlemler,
            (nameof(GozlemListeOgesi.GozlemZamani), "Zaman"),
            (nameof(GozlemListeOgesi.TurkceAd), "Tür"),
            (nameof(GozlemListeOgesi.BilimselAd), "Bilimsel ad"),
            (nameof(GozlemListeOgesi.Familya), "Familya"),
            (nameof(GozlemListeOgesi.AdetMetni), "Adet"),
            (nameof(GozlemListeOgesi.Davranis), "Davranış"),
            (nameof(GozlemListeOgesi.Nokta), "Nokta"),
            (nameof(GozlemListeOgesi.Il), "İl"),
            (nameof(GozlemListeOgesi.KullaniciAdi), "Gözlemci"),
            (nameof(GozlemListeOgesi.Notlar), "Notlar"));
        if (!_oturum.AdminMi && gvGozlemler.Columns.ColumnByFieldName(nameof(GozlemListeOgesi.KullaniciAdi)) is { } k)
            k.Visible = false;   // kendi listesinde kendi adını görmesine gerek yok
        FotoKolonunuGoster();

        gridDonemDisi.DataSource = donemDisi;
        KolonlariAyarla(gvDonemDisi,
            (nameof(DonemDisiGozlem.GozlemZamani), "Zaman"),
            (nameof(DonemDisiGozlem.TurkceAd), "Tür"),
            (nameof(DonemDisiGozlem.Adet), "Adet"));

        var turler = await _baglam.Turler.TumunuGetirAsync();
        _turDonemleri = (await _baglam.Turler.TumDonemleriGetirAsync()).ToLookup(d => d.TurId);
        gridTurler.DataSource = turler;
        KolonlariAyarla(gvTurler,
            (nameof(Tur.TurkceAd), "Tür"),
            (nameof(Tur.BilimselAd), "Bilimsel ad"),
            (nameof(Tur.IngilizceAd), "İngilizce ad"),
            (nameof(Tur.FamilyaAdi), "Familya"),
            (nameof(Tur.KorumaAdi), "Koruma durumu"),
            (nameof(Tur.GocmenlikAdi), "Göçmenlik"));

        await NoktalariYukleAsync();

        gridYillik.DataSource = await _servis.YillikGorulmelerAsync();
        KolonlariAyarla(gvYillik,
            (nameof(YillikGorulme.Yil), "Yıl"),
            (nameof(YillikGorulme.TurkceAd), "Tür"),
            (nameof(YillikGorulme.IlkGorulme), "İlk görülme"),
            (nameof(YillikGorulme.SonGorulme), "Son görülme"),
            (nameof(YillikGorulme.GozlemSayisi), "Gözlem sayısı"),
            (nameof(YillikGorulme.ToplamBirey), "Toplam birey"));
        if (gvYillik.Columns.ColumnByFieldName(nameof(YillikGorulme.Yil)) is { } yil)
        {
            // Sayı sütunları sağa yaslanır; yıl sola yaslanmazsa yanındaki tür adına yapışık görünür.
            yil.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            yil.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            yil.Width = 80;
        }

        bsiKayit.Caption = $"{gozlemler.Count} gözlem · {donemDisi.Count} olağandışı";
        tpDonemDisi.Text = $"Olağandışı ({donemDisi.Count})";
        OzetiGuncelle(gozlemler, donemDisi.Count, turler.Count);
        TurKartiniGuncelle();
    }

    private async Task NoktalariYukleAsync()
    {
        if (_baglam is null || _oturum is null) return;

        var noktalar = (await _baglam.Noktalar.KullanilabilirleriGetirAsync(_oturum.Id)).ToList();
        if (_oturum.AdminMi)
        {
            var bilinen = noktalar.Select(n => n.Id).ToHashSet();
            noktalar.AddRange((await _baglam.Noktalar.OnayBekleyenleriGetirAsync()).Where(n => !bilinen.Contains(n.Id)));
        }

        gridNoktalar.DataSource = noktalar;
        KolonlariAyarla(gvNoktalar,
            (nameof(GozlemNoktasi.Ad), "Nokta"),
            (nameof(GozlemNoktasi.Il), "İl"),
            (nameof(GozlemNoktasi.Ilce), "İlçe"),
            (nameof(GozlemNoktasi.HabitatAdi), "Habitat"),
            (nameof(GozlemNoktasi.Enlem), "Enlem"),
            (nameof(GozlemNoktasi.Boylam), "Boylam"),
            (nameof(GozlemNoktasi.RakimM), "Rakım (m)"),
            (nameof(GozlemNoktasi.Onayli), "Onaylı"));
    }

    private Task YenileAsync() => GuvenliCalistirAsync(VerileriYukleAsync);

    // ================= Satır renkleri =================

    private void gvGozlemler_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gvGozlemler.GetRow(e.RowHandle) is GozlemListeOgesi g && _donemDisiIdleri.Contains(g.GozlemId))
        {
            e.Appearance.BackColor = Color.FromArgb(255, 236, 214);   // açık turuncu: dönem dışı
            e.HighPriority = true;
        }
    }

    private void gvTurler_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gvTurler.GetRow(e.RowHandle) is Tur { TehditAltinda: true })
        {
            e.Appearance.ForeColor = Color.Firebrick;                 // IUCN VU/EN/CR
            e.HighPriority = true;
        }
    }

    private void gvNoktalar_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gvNoktalar.GetRow(e.RowHandle) is GozlemNoktasi { Onayli: false })
        {
            e.Appearance.ForeColor = Color.Gray;                      // onay bekliyor
            e.HighPriority = true;
        }
    }

    // ================= Gözlem işlemleri (CRUD) =================

    /// <summary>Aktif sekmede seçili gözlemin kimliği (gözlem değilse null).</summary>
    private long? SeciliGozlemId()
    {
        if (tabAna.SelectedTabPage == tpGozlemler && gvGozlemler.GetFocusedRow() is GozlemListeOgesi g)
            return g.GozlemId;
        if (tabAna.SelectedTabPage == tpDonemDisi && gvDonemDisi.GetFocusedRow() is DonemDisiGozlem d)
            return d.GozlemId;
        return null;
    }

    private async Task GozlemFormuAcAsync(long? gozlemId, int? turId = null, string? foto = null)
    {
        if (_baglam is null || _oturum is null || _servis is null) return;

        using var form = new GozlemForm(_baglam, _oturum, _servis, gozlemId, turId, foto);
        if (form.ShowDialog(this) == DialogResult.OK)
            await YenileAsync();
    }

    private async void bbiYeni_ItemClick(object sender, ItemClickEventArgs e) => await GozlemFormuAcAsync(null);

    private async void bbiDuzenle_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (SeciliGozlemId() is long id)
            await GozlemFormuAcAsync(id);
        else
            Uyari("Düzenlemek için Gözlemler ya da Olağandışı sekmesinde bir satır seçin.");
    }

    private async void bbiSil_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (_servis is null) return;
        if (SeciliGozlemId() is not long id)
        {
            Uyari("Silmek için Gözlemler ya da Olağandışı sekmesinde bir satır seçin.");
            return;
        }
        if (!Onayla("Seçili gözlem kalıcı olarak silinsin mi?", "Silme onayı"))
            return;

        if (await GuvenliCalistirAsync(() => _servis.SilAsync(id)))
            await YenileAsync();
    }

    // Satıra çift tıklayınca düzenle
    private async void gvGozlem_DoubleClick(object sender, EventArgs e)
    {
        var gorunum = (GridView)sender;
        var nokta = gorunum.GridControl.PointToClient(MousePosition);
        if (gorunum.CalcHitInfo(nokta).InRow && SeciliGozlemId() is long id)
            await GozlemFormuAcAsync(id);
    }

    private async void bbiYenile_ItemClick(object sender, ItemClickEventArgs e) => await YenileAsync();

    // ================= Yapay zekâ =================

    private async void bbiTurTani_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (_baglam is null) return;

        int? turId;
        string? foto;
        using (var tani = new TurTaniForm(_baglam, DateTime.Today, null))
        {
            if (tani.ShowDialog(this) != DialogResult.OK) return;
            turId = tani.SecilenTurId;
            foto = tani.SecilenFotografYolu;
        }
        if (Onayla(foto is null ? "Bu türle yeni bir gözlem kaydı açılsın mı?" : "Bu tür ve fotoğrafla yeni bir gözlem kaydı açılsın mı?"))
            await GozlemFormuAcAsync(null, turId, foto);
    }

    // ================= Noktalar =================

    private async void bbiYeniNokta_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (_baglam is null || _oturum is null) return;

        using var form = new NoktaForm(_baglam, _oturum);
        if (form.ShowDialog(this) == DialogResult.OK)
            await GuvenliCalistirAsync(NoktalariYukleAsync);
    }

    private async void bbiNoktaOnayla_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (_baglam is null || _oturum is not { AdminMi: true }) return;

        tabAna.SelectedTabPage = tpNoktalar;
        if (gvNoktalar.GetFocusedRow() is not GozlemNoktasi nokta)
        {
            Uyari("Noktalar sekmesinde onaylanacak noktayı seçin.");
            return;
        }
        if (nokta.Onayli)
        {
            Bilgi($"{nokta.Ad} zaten onaylı.");
            return;
        }
        if (!Onayla($"{nokta.Ad} ({nokta.Il}) onaylansın ve herkese açılsın mı?"))
            return;

        if (await GuvenliCalistirAsync(() => _baglam.Noktalar.OnaylaAsync(nokta.Id)))
            await GuvenliCalistirAsync(NoktalariYukleAsync);
    }

    // ================= Yönetim ve oturum =================

    private void bbiKullanicilar_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (_baglam is null || _oturum is not { AdminMi: true }) return;

        using var form = new KullanicilarForm(_baglam, _oturum);
        form.ShowDialog(this);
    }

    private void bbiOturumKapat_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (!Onayla("Oturum kapatılsın mı?")) return;
        OturumKapatildi = true;
        Close();
    }

    // ================= Dışa aktarma =================

    private void bbiExcel_ItemClick(object sender, ItemClickEventArgs e) =>
        DisaAktar("Excel dosyası|*.xlsx", "xlsx", (tablo, yol) => tablo.ExportToXlsx(yol));

    private void bbiPdf_ItemClick(object sender, ItemClickEventArgs e) =>
        DisaAktar("PDF dosyası|*.pdf", "pdf", PdfRaporuYaz);

    /// <summary>
    /// Tabloyu yatay A4 sayfalara, başlık (sekme adı, tarih) ve sayfa numarasıyla yazar.
    /// Düz ExportToPdf dikey sayfaya sığdırmaya çalıştığı için sütunlar okunmaz hâle geliyordu.
    /// </summary>
    private void PdfRaporuYaz(GridControl tablo, string yol)
    {
        string baslik = tabAna.SelectedTabPage?.Text ?? "Gözlemler";
        using var sistem = new DevExpress.XtraPrinting.PrintingSystem();
        using var baglanti = new DevExpress.XtraPrinting.PrintableComponentLink(sistem)
        {
            Component = tablo,
            Landscape = true,
            PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4,
            Margins = new System.Drawing.Printing.Margins(40, 40, 70, 50)
        };

        var ustYazi = new DevExpress.XtraPrinting.PageHeaderArea(
            new[] { $"Ornis · {baslik}", "", $"Oluşturan: {_oturum?.AdSoyad} · {DateTime.Now:dd.MM.yyyy HH:mm}" },
            new Font("Segoe UI", 10f, FontStyle.Bold), DevExpress.XtraPrinting.BrickAlignment.Near);
        var altYazi = new DevExpress.XtraPrinting.PageFooterArea(
            new[] { "Van Gölü Havzası kuş gözlem kayıtları", "", "Sayfa [Page #] / [Pages #]" },
            new Font("Segoe UI", 8f), DevExpress.XtraPrinting.BrickAlignment.Near);
        baglanti.PageHeaderFooter = new DevExpress.XtraPrinting.PageHeaderFooter(ustYazi, altYazi);

        if (tablo.MainView is GridView gorunum)
        {
            gorunum.OptionsPrint.AutoWidth = true;
        }

        baglanti.CreateDocument();
        baglanti.ExportToPdf(yol);
    }

    /// <summary>Aktif sekmedeki tabloyu, ekranda görüldüğü gibi (filtre ve sıralama dahil) dosyaya yazar.</summary>
    private async void DisaAktar(string filtre, string uzanti, Action<GridControl, string> yaz)
    {
        if (tabAna.SelectedTabPage is not { } sayfa || !_sekmeTablolari.TryGetValue(sayfa, out var tablo))
            return;

        string sekme = sayfa.Name.Replace("tp", "").ToLowerInvariant();
        using var dialog = new XtraSaveFileDialog
        {
            Filter = filtre,
            FileName = $"ornis_{sekme}_{DateTime.Now:yyyyMMdd}.{uzanti}"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        bool basarili = await GuvenliCalistirAsync(() =>
        {
            yaz(tablo, dialog.FileName);
            return Task.CompletedTask;
        });

        if (basarili && Onayla("Dosya kaydedildi. Şimdi açılsın mı?"))
            Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
    }
}
