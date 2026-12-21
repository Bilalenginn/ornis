#nullable disable

namespace Ornis.WinForms.Formlar;

partial class KullanicilarForm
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
        this.gridKullanicilar = new DevExpress.XtraGrid.GridControl();
        this.gvKullanicilar = new DevExpress.XtraGrid.Views.Grid.GridView();
        this.pnlAlt = new DevExpress.XtraEditors.PanelControl();
        this.btnKilitAc = new DevExpress.XtraEditors.SimpleButton();
        this.btnAktiflik = new DevExpress.XtraEditors.SimpleButton();
        this.btnKapat = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)(this.gridKullanicilar)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.gvKullanicilar)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).BeginInit();
        this.pnlAlt.SuspendLayout();
        this.SuspendLayout();
        //
        // gridKullanicilar
        //
        this.gridKullanicilar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridKullanicilar.Location = new System.Drawing.Point(0, 0);
        this.gridKullanicilar.MainView = this.gvKullanicilar;
        this.gridKullanicilar.Name = "gridKullanicilar";
        this.gridKullanicilar.Size = new System.Drawing.Size(820, 380);
        this.gridKullanicilar.TabIndex = 0;
        this.gridKullanicilar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvKullanicilar});
        //
        // gvKullanicilar
        //
        this.gvKullanicilar.GridControl = this.gridKullanicilar;
        this.gvKullanicilar.Name = "gvKullanicilar";
        this.gvKullanicilar.OptionsBehavior.Editable = false;
        this.gvKullanicilar.OptionsView.ShowGroupPanel = false;
        //
        // pnlAlt
        //
        this.pnlAlt.Controls.Add(this.btnKapat);
        this.pnlAlt.Controls.Add(this.btnAktiflik);
        this.pnlAlt.Controls.Add(this.btnKilitAc);
        this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlAlt.Location = new System.Drawing.Point(0, 380);
        this.pnlAlt.Name = "pnlAlt";
        this.pnlAlt.Size = new System.Drawing.Size(820, 50);
        this.pnlAlt.TabIndex = 1;
        //
        // btnKilitAc
        //
        this.btnKilitAc.Location = new System.Drawing.Point(12, 10);
        this.btnKilitAc.Name = "btnKilitAc";
        this.btnKilitAc.Size = new System.Drawing.Size(140, 30);
        this.btnKilitAc.TabIndex = 0;
        this.btnKilitAc.Text = "Kilidi aç";
        this.btnKilitAc.Click += new System.EventHandler(this.btnKilitAc_Click);
        //
        // btnAktiflik
        //
        this.btnAktiflik.Location = new System.Drawing.Point(162, 10);
        this.btnAktiflik.Name = "btnAktiflik";
        this.btnAktiflik.Size = new System.Drawing.Size(160, 30);
        this.btnAktiflik.TabIndex = 1;
        this.btnAktiflik.Text = "Aktif / pasif yap";
        this.btnAktiflik.Click += new System.EventHandler(this.btnAktiflik_Click);
        //
        // btnKapat
        //
        this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnKapat.Location = new System.Drawing.Point(698, 10);
        this.btnKapat.Name = "btnKapat";
        this.btnKapat.Size = new System.Drawing.Size(110, 30);
        this.btnKapat.TabIndex = 2;
        this.btnKapat.Text = "Kapat";
        //
        // KullanicilarForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnKapat;
        this.ClientSize = new System.Drawing.Size(820, 430);
        this.Controls.Add(this.gridKullanicilar);
        this.Controls.Add(this.pnlAlt);
        this.Name = "KullanicilarForm";
        this.Text = "Kullanıcılar";
        ((System.ComponentModel.ISupportInitialize)(this.gridKullanicilar)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.gvKullanicilar)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).EndInit();
        this.pnlAlt.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraGrid.GridControl gridKullanicilar;
    private DevExpress.XtraGrid.Views.Grid.GridView gvKullanicilar;
    private DevExpress.XtraEditors.PanelControl pnlAlt;
    private DevExpress.XtraEditors.SimpleButton btnKilitAc;
    private DevExpress.XtraEditors.SimpleButton btnAktiflik;
    private DevExpress.XtraEditors.SimpleButton btnKapat;
}
