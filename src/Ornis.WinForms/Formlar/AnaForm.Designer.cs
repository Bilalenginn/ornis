#nullable disable

namespace Ornis.WinForms.Formlar;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
        this.bbiYeni = new DevExpress.XtraBars.BarButtonItem();
        this.bbiDuzenle = new DevExpress.XtraBars.BarButtonItem();
        this.bbiSil = new DevExpress.XtraBars.BarButtonItem();
        this.bbiTurTani = new DevExpress.XtraBars.BarButtonItem();
        this.bbiYenile = new DevExpress.XtraBars.BarButtonItem();
        this.bbiExcel = new DevExpress.XtraBars.BarButtonItem();
        this.bbiPdf = new DevExpress.XtraBars.BarButtonItem();
        this.bbiYeniNokta = new DevExpress.XtraBars.BarButtonItem();
        this.bbiNoktaOnayla = new DevExpress.XtraBars.BarButtonItem();
        this.bbiKullanicilar = new DevExpress.XtraBars.BarButtonItem();
        this.bbiOturumKapat = new DevExpress.XtraBars.BarButtonItem();
        this.bsiKullanici = new DevExpress.XtraBars.BarStaticItem();
        this.bsiKayit = new DevExpress.XtraBars.BarStaticItem();
        this.rpAna = new DevExpress.XtraBars.Ribbon.RibbonPage();
        this.rpgGozlem = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        this.rpgYapayZeka = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        this.rpgGorunum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        this.rpgDisaAktar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        this.rpgNokta = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        this.rpgYonetim = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        this.rpgOturum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
        this.tabAna = new DevExpress.XtraTab.XtraTabControl();
        this.tpGozlemler = new DevExpress.XtraTab.XtraTabPage();
        this.gridGozlemler = new DevExpress.XtraGrid.GridControl();
        this.gvGozlemler = new DevExpress.XtraGrid.Views.Grid.GridView();
        this.tpDonemDisi = new DevExpress.XtraTab.XtraTabPage();
        this.gridDonemDisi = new DevExpress.XtraGrid.GridControl();
        this.gvDonemDisi = new DevExpress.XtraGrid.Views.Grid.GridView();
        this.tpTurler = new DevExpress.XtraTab.XtraTabPage();
        this.gridTurler = new DevExpress.XtraGrid.GridControl();
        this.gvTurler = new DevExpress.XtraGrid.Views.Grid.GridView();
        this.tpNoktalar = new DevExpress.XtraTab.XtraTabPage();
        this.gridNoktalar = new DevExpress.XtraGrid.GridControl();
        this.gvNoktalar = new DevExpress.XtraGrid.Views.Grid.GridView();
        this.tpYillik = new DevExpress.XtraTab.XtraTabPage();
        this.gridYillik = new DevExpress.XtraGrid.GridControl();
        this.gvYillik = new DevExpress.XtraGrid.Views.Grid.GridView();
        ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.tabAna)).BeginInit();
        this.tabAna.SuspendLayout();
        this.tpGozlemler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridGozlemler)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.gvGozlemler)).BeginInit();
        this.tpDonemDisi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridDonemDisi)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.gvDonemDisi)).BeginInit();
        this.tpTurler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridTurler)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.gvTurler)).BeginInit();
        this.tpNoktalar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridNoktalar)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.gvNoktalar)).BeginInit();
        this.tpYillik.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridYillik)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.gvYillik)).BeginInit();
        this.SuspendLayout();
        //
        // ribbon
        //
        this.ribbon.ExpandCollapseItem.Id = 0;
        this.ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbon.ExpandCollapseItem,
            this.bbiYeni,
            this.bbiDuzenle,
            this.bbiSil,
            this.bbiTurTani,
            this.bbiYenile,
            this.bbiExcel,
            this.bbiPdf,
            this.bbiYeniNokta,
            this.bbiNoktaOnayla,
            this.bbiKullanicilar,
            this.bbiOturumKapat,
            this.bsiKullanici,
            this.bsiKayit});
        this.ribbon.Location = new System.Drawing.Point(0, 0);
        this.ribbon.MaxItemId = 14;
        this.ribbon.Name = "ribbon";
        this.ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.rpAna});
        this.ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
        this.ribbon.ShowToolbarCustomizeItem = false;
        this.ribbon.Size = new System.Drawing.Size(1100, 158);
        this.ribbon.StatusBar = this.ribbonStatusBar;
        this.ribbon.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
        //
        // bbiYeni
        //
        this.bbiYeni.Caption = "Yeni gözlem";
        this.bbiYeni.Id = 1;
        this.bbiYeni.Name = "bbiYeni";
        this.bbiYeni.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        this.bbiYeni.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiYeni_ItemClick);
        //
        // bbiDuzenle
        //
        this.bbiDuzenle.Caption = "Düzenle";
        this.bbiDuzenle.Id = 2;
        this.bbiDuzenle.Name = "bbiDuzenle";
        this.bbiDuzenle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        this.bbiDuzenle.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiDuzenle_ItemClick);
        //
        // bbiSil
        //
        this.bbiSil.Caption = "Sil";
        this.bbiSil.Id = 3;
        this.bbiSil.Name = "bbiSil";
        this.bbiSil.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        this.bbiSil.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiSil_ItemClick);
        //
        // bbiTurTani
        //
        this.bbiTurTani.Caption = "Yapay zekâ ile tür tanı";
        this.bbiTurTani.Id = 4;
        this.bbiTurTani.Name = "bbiTurTani";
        this.bbiTurTani.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        this.bbiTurTani.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiTurTani_ItemClick);
        //
        // bbiYenile
        //
        this.bbiYenile.Caption = "Yenile";
        this.bbiYenile.Id = 5;
        this.bbiYenile.Name = "bbiYenile";
        this.bbiYenile.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        this.bbiYenile.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiYenile_ItemClick);
        //
        // bbiExcel
        //
        this.bbiExcel.Caption = "Excel'e aktar";
        this.bbiExcel.Id = 6;
        this.bbiExcel.Name = "bbiExcel";
        this.bbiExcel.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        this.bbiExcel.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiExcel_ItemClick);
        //
        // bbiPdf
        //
        this.bbiPdf.Caption = "PDF'e aktar";
        this.bbiPdf.Id = 7;
        this.bbiPdf.Name = "bbiPdf";
        this.bbiPdf.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        this.bbiPdf.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiPdf_ItemClick);
        //
        // bbiYeniNokta
        //
        this.bbiYeniNokta.Caption = "Yeni nokta";
        this.bbiYeniNokta.Id = 8;
        this.bbiYeniNokta.Name = "bbiYeniNokta";
        this.bbiYeniNokta.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        this.bbiYeniNokta.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiYeniNokta_ItemClick);
        //
        // bbiNoktaOnayla
        //
        this.bbiNoktaOnayla.Caption = "Noktayı onayla";
        this.bbiNoktaOnayla.Id = 9;
        this.bbiNoktaOnayla.Name = "bbiNoktaOnayla";
        this.bbiNoktaOnayla.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        this.bbiNoktaOnayla.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiNoktaOnayla_ItemClick);
        //
        // bbiKullanicilar
        //
        this.bbiKullanicilar.Caption = "Kullanıcılar";
        this.bbiKullanicilar.Id = 10;
        this.bbiKullanicilar.Name = "bbiKullanicilar";
        this.bbiKullanicilar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        this.bbiKullanicilar.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiKullanicilar_ItemClick);
        //
        // bbiOturumKapat
        //
        this.bbiOturumKapat.Caption = "Oturumu kapat";
        this.bbiOturumKapat.Id = 11;
        this.bbiOturumKapat.Name = "bbiOturumKapat";
        this.bbiOturumKapat.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        this.bbiOturumKapat.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiOturumKapat_ItemClick);
        //
        // bsiKullanici
        //
        this.bsiKullanici.Caption = "Kullanıcı";
        this.bsiKullanici.Id = 12;
        this.bsiKullanici.Name = "bsiKullanici";
        //
        // bsiKayit
        //
        this.bsiKayit.Caption = "";
        this.bsiKayit.Id = 13;
        this.bsiKayit.Name = "bsiKayit";
        //
        // rpAna
        //
        this.rpAna.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.rpgGozlem,
            this.rpgYapayZeka,
            this.rpgGorunum,
            this.rpgDisaAktar,
            this.rpgNokta,
            this.rpgYonetim,
            this.rpgOturum});
        this.rpAna.Name = "rpAna";
        this.rpAna.Text = "Ornis";
        //
        // rpgGozlem
        //
        this.rpgGozlem.ItemLinks.Add(this.bbiYeni);
        this.rpgGozlem.ItemLinks.Add(this.bbiDuzenle);
        this.rpgGozlem.ItemLinks.Add(this.bbiSil);
        this.rpgGozlem.Name = "rpgGozlem";
        this.rpgGozlem.Text = "Gözlem";
        //
        // rpgYapayZeka
        //
        this.rpgYapayZeka.ItemLinks.Add(this.bbiTurTani);
        this.rpgYapayZeka.Name = "rpgYapayZeka";
        this.rpgYapayZeka.Text = "Yapay zekâ";
        //
        // rpgGorunum
        //
        this.rpgGorunum.ItemLinks.Add(this.bbiYenile);
        this.rpgGorunum.Name = "rpgGorunum";
        this.rpgGorunum.Text = "Görünüm";
        //
        // rpgDisaAktar
        //
        this.rpgDisaAktar.ItemLinks.Add(this.bbiExcel);
        this.rpgDisaAktar.ItemLinks.Add(this.bbiPdf);
        this.rpgDisaAktar.Name = "rpgDisaAktar";
        this.rpgDisaAktar.Text = "Dışa aktar";
        //
        // rpgNokta
        //
        this.rpgNokta.ItemLinks.Add(this.bbiYeniNokta);
        this.rpgNokta.ItemLinks.Add(this.bbiNoktaOnayla);
        this.rpgNokta.Name = "rpgNokta";
        this.rpgNokta.Text = "Noktalar";
        //
        // rpgYonetim
        //
        this.rpgYonetim.ItemLinks.Add(this.bbiKullanicilar);
        this.rpgYonetim.Name = "rpgYonetim";
        this.rpgYonetim.Text = "Yönetim";
        //
        // rpgOturum
        //
        this.rpgOturum.ItemLinks.Add(this.bbiOturumKapat);
        this.rpgOturum.Name = "rpgOturum";
        this.rpgOturum.Text = "Oturum";
        //
        // ribbonStatusBar
        //
        this.ribbonStatusBar.ItemLinks.Add(this.bsiKullanici);
        this.ribbonStatusBar.ItemLinks.Add(this.bsiKayit);
        this.ribbonStatusBar.Location = new System.Drawing.Point(0, 676);
        this.ribbonStatusBar.Name = "ribbonStatusBar";
        this.ribbonStatusBar.Ribbon = this.ribbon;
        this.ribbonStatusBar.Size = new System.Drawing.Size(1100, 24);
        //
        // tabAna
        //
        this.tabAna.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabAna.Location = new System.Drawing.Point(0, 158);
        this.tabAna.Name = "tabAna";
        this.tabAna.SelectedTabPage = this.tpGozlemler;
        this.tabAna.Size = new System.Drawing.Size(1100, 518);
        this.tabAna.TabIndex = 2;
        this.tabAna.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.tpGozlemler,
            this.tpDonemDisi,
            this.tpTurler,
            this.tpNoktalar,
            this.tpYillik});
        //
        // tpGozlemler
        //
        this.tpGozlemler.Controls.Add(this.gridGozlemler);
        this.tpGozlemler.Name = "tpGozlemler";
        this.tpGozlemler.Size = new System.Drawing.Size(1098, 487);
        this.tpGozlemler.Text = "Gözlemlerim";
        //
        // gridGozlemler
        //
        this.gridGozlemler.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridGozlemler.Location = new System.Drawing.Point(0, 0);
        this.gridGozlemler.MainView = this.gvGozlemler;
        this.gridGozlemler.MenuManager = this.ribbon;
        this.gridGozlemler.Name = "gridGozlemler";
        this.gridGozlemler.Size = new System.Drawing.Size(1098, 487);
        this.gridGozlemler.TabIndex = 0;
        this.gridGozlemler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvGozlemler});
        //
        // gvGozlemler
        //
        this.gvGozlemler.GridControl = this.gridGozlemler;
        this.gvGozlemler.Name = "gvGozlemler";
        this.gvGozlemler.DoubleClick += new System.EventHandler(this.gvGozlem_DoubleClick);
        this.gvGozlemler.RowStyle += new DevExpress.XtraGrid.Views.Grid.RowStyleEventHandler(this.gvGozlemler_RowStyle);
        //
        // tpDonemDisi
        //
        this.tpDonemDisi.Controls.Add(this.gridDonemDisi);
        this.tpDonemDisi.Name = "tpDonemDisi";
        this.tpDonemDisi.Size = new System.Drawing.Size(1098, 487);
        this.tpDonemDisi.Text = "Olağandışı";
        //
        // gridDonemDisi
        //
        this.gridDonemDisi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridDonemDisi.Location = new System.Drawing.Point(0, 0);
        this.gridDonemDisi.MainView = this.gvDonemDisi;
        this.gridDonemDisi.MenuManager = this.ribbon;
        this.gridDonemDisi.Name = "gridDonemDisi";
        this.gridDonemDisi.Size = new System.Drawing.Size(1098, 487);
        this.gridDonemDisi.TabIndex = 0;
        this.gridDonemDisi.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDonemDisi});
        //
        // gvDonemDisi
        //
        this.gvDonemDisi.GridControl = this.gridDonemDisi;
        this.gvDonemDisi.Name = "gvDonemDisi";
        this.gvDonemDisi.DoubleClick += new System.EventHandler(this.gvGozlem_DoubleClick);
        //
        // tpTurler
        //
        this.tpTurler.Controls.Add(this.gridTurler);
        this.tpTurler.Name = "tpTurler";
        this.tpTurler.Size = new System.Drawing.Size(1098, 487);
        this.tpTurler.Text = "Türler";
        //
        // gridTurler
        //
        this.gridTurler.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridTurler.Location = new System.Drawing.Point(0, 0);
        this.gridTurler.MainView = this.gvTurler;
        this.gridTurler.MenuManager = this.ribbon;
        this.gridTurler.Name = "gridTurler";
        this.gridTurler.Size = new System.Drawing.Size(1098, 487);
        this.gridTurler.TabIndex = 0;
        this.gridTurler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvTurler});
        //
        // gvTurler
        //
        this.gvTurler.GridControl = this.gridTurler;
        this.gvTurler.Name = "gvTurler";
        this.gvTurler.RowStyle += new DevExpress.XtraGrid.Views.Grid.RowStyleEventHandler(this.gvTurler_RowStyle);
        //
        // tpNoktalar
        //
        this.tpNoktalar.Controls.Add(this.gridNoktalar);
        this.tpNoktalar.Name = "tpNoktalar";
        this.tpNoktalar.Size = new System.Drawing.Size(1098, 487);
        this.tpNoktalar.Text = "Noktalar";
        //
        // gridNoktalar
        //
        this.gridNoktalar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridNoktalar.Location = new System.Drawing.Point(0, 0);
        this.gridNoktalar.MainView = this.gvNoktalar;
        this.gridNoktalar.MenuManager = this.ribbon;
        this.gridNoktalar.Name = "gridNoktalar";
        this.gridNoktalar.Size = new System.Drawing.Size(1098, 487);
        this.gridNoktalar.TabIndex = 0;
        this.gridNoktalar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvNoktalar});
        //
        // gvNoktalar
        //
        this.gvNoktalar.GridControl = this.gridNoktalar;
        this.gvNoktalar.Name = "gvNoktalar";
        this.gvNoktalar.RowStyle += new DevExpress.XtraGrid.Views.Grid.RowStyleEventHandler(this.gvNoktalar_RowStyle);
        //
        // tpYillik
        //
        this.tpYillik.Controls.Add(this.gridYillik);
        this.tpYillik.Name = "tpYillik";
        this.tpYillik.Size = new System.Drawing.Size(1098, 487);
        this.tpYillik.Text = "Yıllık ilk / son görülme";
        //
        // gridYillik
        //
        this.gridYillik.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridYillik.Location = new System.Drawing.Point(0, 0);
        this.gridYillik.MainView = this.gvYillik;
        this.gridYillik.MenuManager = this.ribbon;
        this.gridYillik.Name = "gridYillik";
        this.gridYillik.Size = new System.Drawing.Size(1098, 487);
        this.gridYillik.TabIndex = 0;
        this.gridYillik.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvYillik});
        //
        // gvYillik
        //
        this.gvYillik.GridControl = this.gridYillik;
        this.gvYillik.Name = "gvYillik";
        //
        // AnaForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1100, 700);
        this.Controls.Add(this.tabAna);
        this.Controls.Add(this.ribbonStatusBar);
        this.Controls.Add(this.ribbon);
        this.Name = "AnaForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Ornis";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.tabAna)).EndInit();
        this.tabAna.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.gridGozlemler)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.gvGozlemler)).EndInit();
        this.tpGozlemler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.gridDonemDisi)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.gvDonemDisi)).EndInit();
        this.tpDonemDisi.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.gridTurler)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.gvTurler)).EndInit();
        this.tpTurler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.gridNoktalar)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.gvNoktalar)).EndInit();
        this.tpNoktalar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.gridYillik)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.gvYillik)).EndInit();
        this.tpYillik.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
    private DevExpress.XtraBars.BarButtonItem bbiYeni;
    private DevExpress.XtraBars.BarButtonItem bbiDuzenle;
    private DevExpress.XtraBars.BarButtonItem bbiSil;
    private DevExpress.XtraBars.BarButtonItem bbiTurTani;
    private DevExpress.XtraBars.BarButtonItem bbiYenile;
    private DevExpress.XtraBars.BarButtonItem bbiExcel;
    private DevExpress.XtraBars.BarButtonItem bbiPdf;
    private DevExpress.XtraBars.BarButtonItem bbiYeniNokta;
    private DevExpress.XtraBars.BarButtonItem bbiNoktaOnayla;
    private DevExpress.XtraBars.BarButtonItem bbiKullanicilar;
    private DevExpress.XtraBars.BarButtonItem bbiOturumKapat;
    private DevExpress.XtraBars.BarStaticItem bsiKullanici;
    private DevExpress.XtraBars.BarStaticItem bsiKayit;
    private DevExpress.XtraBars.Ribbon.RibbonPage rpAna;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgGozlem;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgYapayZeka;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgGorunum;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgDisaAktar;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgNokta;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgYonetim;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgOturum;
    private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
    private DevExpress.XtraTab.XtraTabControl tabAna;
    private DevExpress.XtraTab.XtraTabPage tpGozlemler;
    private DevExpress.XtraGrid.GridControl gridGozlemler;
    private DevExpress.XtraGrid.Views.Grid.GridView gvGozlemler;
    private DevExpress.XtraTab.XtraTabPage tpDonemDisi;
    private DevExpress.XtraGrid.GridControl gridDonemDisi;
    private DevExpress.XtraGrid.Views.Grid.GridView gvDonemDisi;
    private DevExpress.XtraTab.XtraTabPage tpTurler;
    private DevExpress.XtraGrid.GridControl gridTurler;
    private DevExpress.XtraGrid.Views.Grid.GridView gvTurler;
    private DevExpress.XtraTab.XtraTabPage tpNoktalar;
    private DevExpress.XtraGrid.GridControl gridNoktalar;
    private DevExpress.XtraGrid.Views.Grid.GridView gvNoktalar;
    private DevExpress.XtraTab.XtraTabPage tpYillik;
    private DevExpress.XtraGrid.GridControl gridYillik;
    private DevExpress.XtraGrid.Views.Grid.GridView gvYillik;
}
