#nullable disable

namespace Ornis.WinForms.Formlar;

partial class GirisForm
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
        this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
        this.lblAltBaslik = new DevExpress.XtraEditors.LabelControl();
        this.lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
        this.txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
        this.lblSifre = new DevExpress.XtraEditors.LabelControl();
        this.txtSifre = new DevExpress.XtraEditors.TextEdit();
        this.btnGiris = new DevExpress.XtraEditors.SimpleButton();
        this.btnKayit = new DevExpress.XtraEditors.SimpleButton();
        this.btnCikis = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)(this.txtKullaniciAdi.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).BeginInit();
        this.SuspendLayout();
        //
        // lblBaslik
        //
        this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblBaslik.Appearance.Options.UseFont = true;
        this.lblBaslik.Location = new System.Drawing.Point(30, 24);
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Size = new System.Drawing.Size(80, 37);
        this.lblBaslik.TabIndex = 0;
        this.lblBaslik.Text = "Ornis";
        //
        // lblAltBaslik
        //
        this.lblAltBaslik.Location = new System.Drawing.Point(32, 68);
        this.lblAltBaslik.Name = "lblAltBaslik";
        this.lblAltBaslik.Size = new System.Drawing.Size(280, 16);
        this.lblAltBaslik.TabIndex = 1;
        this.lblAltBaslik.Text = "Van Gölü Havzası kuş gözlem ve göç kayıt sistemi";
        //
        // lblKullaniciAdi
        //
        this.lblKullaniciAdi.Location = new System.Drawing.Point(32, 110);
        this.lblKullaniciAdi.Name = "lblKullaniciAdi";
        this.lblKullaniciAdi.Size = new System.Drawing.Size(70, 16);
        this.lblKullaniciAdi.TabIndex = 2;
        this.lblKullaniciAdi.Text = "Kullanıcı adı";
        //
        // txtKullaniciAdi
        //
        this.txtKullaniciAdi.Location = new System.Drawing.Point(32, 130);
        this.txtKullaniciAdi.Name = "txtKullaniciAdi";
        this.txtKullaniciAdi.Properties.MaxLength = 40;
        this.txtKullaniciAdi.Size = new System.Drawing.Size(316, 22);
        this.txtKullaniciAdi.TabIndex = 3;
        //
        // lblSifre
        //
        this.lblSifre.Location = new System.Drawing.Point(32, 166);
        this.lblSifre.Name = "lblSifre";
        this.lblSifre.Size = new System.Drawing.Size(30, 16);
        this.lblSifre.TabIndex = 4;
        this.lblSifre.Text = "Şifre";
        //
        // txtSifre
        //
        this.txtSifre.Location = new System.Drawing.Point(32, 186);
        this.txtSifre.Name = "txtSifre";
        this.txtSifre.Properties.MaxLength = 72;
        this.txtSifre.Properties.UseSystemPasswordChar = true;
        this.txtSifre.Size = new System.Drawing.Size(316, 22);
        this.txtSifre.TabIndex = 5;
        //
        // btnGiris
        //
        this.btnGiris.Location = new System.Drawing.Point(32, 228);
        this.btnGiris.Name = "btnGiris";
        this.btnGiris.Size = new System.Drawing.Size(316, 32);
        this.btnGiris.TabIndex = 6;
        this.btnGiris.Text = "Giriş yap";
        this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
        //
        // btnKayit
        //
        this.btnKayit.Location = new System.Drawing.Point(32, 270);
        this.btnKayit.Name = "btnKayit";
        this.btnKayit.Size = new System.Drawing.Size(200, 28);
        this.btnKayit.TabIndex = 7;
        this.btnKayit.Text = "Hesabın yok mu? Kayıt ol";
        this.btnKayit.Click += new System.EventHandler(this.btnKayit_Click);
        //
        // btnCikis
        //
        this.btnCikis.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCikis.Location = new System.Drawing.Point(248, 270);
        this.btnCikis.Name = "btnCikis";
        this.btnCikis.Size = new System.Drawing.Size(100, 28);
        this.btnCikis.TabIndex = 8;
        this.btnCikis.Text = "Çıkış";
        this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
        //
        // GirisForm
        //
        this.AcceptButton = this.btnGiris;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnCikis;
        this.ClientSize = new System.Drawing.Size(380, 324);
        this.Controls.Add(this.btnCikis);
        this.Controls.Add(this.btnKayit);
        this.Controls.Add(this.btnGiris);
        this.Controls.Add(this.txtSifre);
        this.Controls.Add(this.lblSifre);
        this.Controls.Add(this.txtKullaniciAdi);
        this.Controls.Add(this.lblKullaniciAdi);
        this.Controls.Add(this.lblAltBaslik);
        this.Controls.Add(this.lblBaslik);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "GirisForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Ornis - Giriş";
        ((System.ComponentModel.ISupportInitialize)(this.txtKullaniciAdi.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.LabelControl lblAltBaslik;
    private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
    private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
    private DevExpress.XtraEditors.LabelControl lblSifre;
    private DevExpress.XtraEditors.TextEdit txtSifre;
    private DevExpress.XtraEditors.SimpleButton btnGiris;
    private DevExpress.XtraEditors.SimpleButton btnKayit;
    private DevExpress.XtraEditors.SimpleButton btnCikis;
}
