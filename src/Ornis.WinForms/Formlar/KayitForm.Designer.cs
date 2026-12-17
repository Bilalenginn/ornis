#nullable disable

namespace Ornis.WinForms.Formlar;

partial class KayitForm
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
        this.lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
        this.txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
        this.lblEposta = new DevExpress.XtraEditors.LabelControl();
        this.txtEposta = new DevExpress.XtraEditors.TextEdit();
        this.lblAdSoyad = new DevExpress.XtraEditors.LabelControl();
        this.txtAdSoyad = new DevExpress.XtraEditors.TextEdit();
        this.lblSifre = new DevExpress.XtraEditors.LabelControl();
        this.txtSifre = new DevExpress.XtraEditors.TextEdit();
        this.lblSifreTekrar = new DevExpress.XtraEditors.LabelControl();
        this.txtSifreTekrar = new DevExpress.XtraEditors.TextEdit();
        this.lblIpucu = new DevExpress.XtraEditors.LabelControl();
        this.btnKayit = new DevExpress.XtraEditors.SimpleButton();
        this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)(this.txtKullaniciAdi.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.txtEposta.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.txtAdSoyad.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.txtSifreTekrar.Properties)).BeginInit();
        this.SuspendLayout();
        //
        // lblKullaniciAdi
        //
        this.lblKullaniciAdi.Location = new System.Drawing.Point(24, 24);
        this.lblKullaniciAdi.Name = "lblKullaniciAdi";
        this.lblKullaniciAdi.TabIndex = 0;
        this.lblKullaniciAdi.Text = "Kullanıcı adı";
        //
        // txtKullaniciAdi
        //
        this.txtKullaniciAdi.Location = new System.Drawing.Point(150, 21);
        this.txtKullaniciAdi.Name = "txtKullaniciAdi";
        this.txtKullaniciAdi.Properties.MaxLength = 40;
        this.txtKullaniciAdi.Size = new System.Drawing.Size(240, 22);
        this.txtKullaniciAdi.TabIndex = 1;
        //
        // lblEposta
        //
        this.lblEposta.Location = new System.Drawing.Point(24, 60);
        this.lblEposta.Name = "lblEposta";
        this.lblEposta.TabIndex = 2;
        this.lblEposta.Text = "E-posta";
        //
        // txtEposta
        //
        this.txtEposta.Location = new System.Drawing.Point(150, 57);
        this.txtEposta.Name = "txtEposta";
        this.txtEposta.Properties.MaxLength = 254;
        this.txtEposta.Size = new System.Drawing.Size(240, 22);
        this.txtEposta.TabIndex = 3;
        //
        // lblAdSoyad
        //
        this.lblAdSoyad.Location = new System.Drawing.Point(24, 96);
        this.lblAdSoyad.Name = "lblAdSoyad";
        this.lblAdSoyad.TabIndex = 4;
        this.lblAdSoyad.Text = "Ad soyad";
        //
        // txtAdSoyad
        //
        this.txtAdSoyad.Location = new System.Drawing.Point(150, 93);
        this.txtAdSoyad.Name = "txtAdSoyad";
        this.txtAdSoyad.Properties.MaxLength = 100;
        this.txtAdSoyad.Size = new System.Drawing.Size(240, 22);
        this.txtAdSoyad.TabIndex = 5;
        //
        // lblSifre
        //
        this.lblSifre.Location = new System.Drawing.Point(24, 132);
        this.lblSifre.Name = "lblSifre";
        this.lblSifre.TabIndex = 6;
        this.lblSifre.Text = "Şifre";
        //
        // txtSifre
        //
        this.txtSifre.Location = new System.Drawing.Point(150, 129);
        this.txtSifre.Name = "txtSifre";
        this.txtSifre.Properties.MaxLength = 72;
        this.txtSifre.Properties.UseSystemPasswordChar = true;
        this.txtSifre.Size = new System.Drawing.Size(240, 22);
        this.txtSifre.TabIndex = 7;
        //
        // lblSifreTekrar
        //
        this.lblSifreTekrar.Location = new System.Drawing.Point(24, 168);
        this.lblSifreTekrar.Name = "lblSifreTekrar";
        this.lblSifreTekrar.TabIndex = 8;
        this.lblSifreTekrar.Text = "Şifre (tekrar)";
        //
        // txtSifreTekrar
        //
        this.txtSifreTekrar.Location = new System.Drawing.Point(150, 165);
        this.txtSifreTekrar.Name = "txtSifreTekrar";
        this.txtSifreTekrar.Properties.MaxLength = 72;
        this.txtSifreTekrar.Properties.UseSystemPasswordChar = true;
        this.txtSifreTekrar.Size = new System.Drawing.Size(240, 22);
        this.txtSifreTekrar.TabIndex = 9;
        //
        // lblIpucu
        //
        this.lblIpucu.Appearance.ForeColor = System.Drawing.Color.Gray;
        this.lblIpucu.Appearance.Options.UseForeColor = true;
        this.lblIpucu.Location = new System.Drawing.Point(150, 195);
        this.lblIpucu.Name = "lblIpucu";
        this.lblIpucu.TabIndex = 10;
        this.lblIpucu.Text = "En az 8 karakter, en az bir harf ve bir rakam.";
        //
        // btnKayit
        //
        this.btnKayit.Location = new System.Drawing.Point(150, 228);
        this.btnKayit.Name = "btnKayit";
        this.btnKayit.Size = new System.Drawing.Size(130, 30);
        this.btnKayit.TabIndex = 11;
        this.btnKayit.Text = "Kayıt ol";
        this.btnKayit.Click += new System.EventHandler(this.btnKayit_Click);
        //
        // btnIptal
        //
        this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnIptal.Location = new System.Drawing.Point(290, 228);
        this.btnIptal.Name = "btnIptal";
        this.btnIptal.Size = new System.Drawing.Size(100, 30);
        this.btnIptal.TabIndex = 12;
        this.btnIptal.Text = "Vazgeç";
        //
        // KayitForm
        //
        this.AcceptButton = this.btnKayit;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnIptal;
        this.ClientSize = new System.Drawing.Size(420, 280);
        this.Controls.Add(this.btnIptal);
        this.Controls.Add(this.btnKayit);
        this.Controls.Add(this.lblIpucu);
        this.Controls.Add(this.txtSifreTekrar);
        this.Controls.Add(this.lblSifreTekrar);
        this.Controls.Add(this.txtSifre);
        this.Controls.Add(this.lblSifre);
        this.Controls.Add(this.txtAdSoyad);
        this.Controls.Add(this.lblAdSoyad);
        this.Controls.Add(this.txtEposta);
        this.Controls.Add(this.lblEposta);
        this.Controls.Add(this.txtKullaniciAdi);
        this.Controls.Add(this.lblKullaniciAdi);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "KayitForm";
        this.Text = "Ornis - Yeni hesap";
        ((System.ComponentModel.ISupportInitialize)(this.txtKullaniciAdi.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.txtEposta.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.txtAdSoyad.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.txtSifreTekrar.Properties)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
    private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
    private DevExpress.XtraEditors.LabelControl lblEposta;
    private DevExpress.XtraEditors.TextEdit txtEposta;
    private DevExpress.XtraEditors.LabelControl lblAdSoyad;
    private DevExpress.XtraEditors.TextEdit txtAdSoyad;
    private DevExpress.XtraEditors.LabelControl lblSifre;
    private DevExpress.XtraEditors.TextEdit txtSifre;
    private DevExpress.XtraEditors.LabelControl lblSifreTekrar;
    private DevExpress.XtraEditors.TextEdit txtSifreTekrar;
    private DevExpress.XtraEditors.LabelControl lblIpucu;
    private DevExpress.XtraEditors.SimpleButton btnKayit;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
