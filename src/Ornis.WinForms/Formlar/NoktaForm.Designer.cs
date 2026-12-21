#nullable disable

namespace Ornis.WinForms.Formlar;

partial class NoktaForm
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
        this.lblAd = new DevExpress.XtraEditors.LabelControl();
        this.txtAd = new DevExpress.XtraEditors.TextEdit();
        this.lblIl = new DevExpress.XtraEditors.LabelControl();
        this.cmbIl = new DevExpress.XtraEditors.ComboBoxEdit();
        this.lblIlce = new DevExpress.XtraEditors.LabelControl();
        this.txtIlce = new DevExpress.XtraEditors.TextEdit();
        this.lblHabitat = new DevExpress.XtraEditors.LabelControl();
        this.lueHabitat = new DevExpress.XtraEditors.LookUpEdit();
        this.lblEnlem = new DevExpress.XtraEditors.LabelControl();
        this.speEnlem = new DevExpress.XtraEditors.SpinEdit();
        this.lblBoylam = new DevExpress.XtraEditors.LabelControl();
        this.speBoylam = new DevExpress.XtraEditors.SpinEdit();
        this.lblRakim = new DevExpress.XtraEditors.LabelControl();
        this.speRakim = new DevExpress.XtraEditors.SpinEdit();
        this.lblAciklama = new DevExpress.XtraEditors.LabelControl();
        this.memAciklama = new DevExpress.XtraEditors.MemoEdit();
        this.lblOnayBilgi = new DevExpress.XtraEditors.LabelControl();
        this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.cmbIl.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.txtIlce.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.lueHabitat.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.speEnlem.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.speBoylam.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.speRakim.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.memAciklama.Properties)).BeginInit();
        this.SuspendLayout();
        //
        // lblAd
        //
        this.lblAd.Location = new System.Drawing.Point(20, 22);
        this.lblAd.Name = "lblAd";
        this.lblAd.Text = "Nokta adı";
        //
        // txtAd
        //
        this.txtAd.Location = new System.Drawing.Point(130, 19);
        this.txtAd.Name = "txtAd";
        this.txtAd.Properties.MaxLength = 100;
        this.txtAd.Size = new System.Drawing.Size(280, 22);
        this.txtAd.TabIndex = 0;
        //
        // lblIl
        //
        this.lblIl.Location = new System.Drawing.Point(20, 58);
        this.lblIl.Name = "lblIl";
        this.lblIl.Text = "İl";
        //
        // cmbIl
        //
        this.cmbIl.EditValue = "Van";
        this.cmbIl.Location = new System.Drawing.Point(130, 55);
        this.cmbIl.Name = "cmbIl";
        this.cmbIl.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        this.cmbIl.Properties.Items.AddRange(new object[] {
            "Van",
            "Bitlis",
            "Muş",
            "Ağrı"});
        this.cmbIl.Properties.MaxLength = 30;
        this.cmbIl.Size = new System.Drawing.Size(120, 22);
        this.cmbIl.TabIndex = 1;
        //
        // lblIlce
        //
        this.lblIlce.Location = new System.Drawing.Point(262, 58);
        this.lblIlce.Name = "lblIlce";
        this.lblIlce.Text = "İlçe";
        //
        // txtIlce
        //
        this.txtIlce.Location = new System.Drawing.Point(300, 55);
        this.txtIlce.Name = "txtIlce";
        this.txtIlce.Properties.MaxLength = 50;
        this.txtIlce.Size = new System.Drawing.Size(110, 22);
        this.txtIlce.TabIndex = 2;
        //
        // lblHabitat
        //
        this.lblHabitat.Location = new System.Drawing.Point(20, 94);
        this.lblHabitat.Name = "lblHabitat";
        this.lblHabitat.Text = "Habitat";
        //
        // lueHabitat
        //
        this.lueHabitat.Location = new System.Drawing.Point(130, 91);
        this.lueHabitat.Name = "lueHabitat";
        this.lueHabitat.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
        this.lueHabitat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        this.lueHabitat.Properties.NullText = "(seçilmedi)";
        this.lueHabitat.Properties.ShowHeader = false;
        this.lueHabitat.Size = new System.Drawing.Size(280, 22);
        this.lueHabitat.TabIndex = 3;
        //
        // lblEnlem
        //
        this.lblEnlem.Location = new System.Drawing.Point(20, 130);
        this.lblEnlem.Name = "lblEnlem";
        this.lblEnlem.Text = "Enlem";
        //
        // speEnlem
        //
        this.speEnlem.EditValue = 38.5000m;
        this.speEnlem.Location = new System.Drawing.Point(130, 127);
        this.speEnlem.Name = "speEnlem";
        this.speEnlem.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
        this.speEnlem.Properties.IsFloatValue = true;
        this.speEnlem.Properties.DisplayFormat.FormatString = "0.0000";
        this.speEnlem.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        this.speEnlem.Properties.EditFormat.FormatString = "0.0000";
        this.speEnlem.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        this.speEnlem.Properties.Increment = 0.0001m;
        this.speEnlem.Size = new System.Drawing.Size(120, 22);
        this.speEnlem.TabIndex = 4;
        //
        // lblBoylam
        //
        this.lblBoylam.Location = new System.Drawing.Point(262, 130);
        this.lblBoylam.Name = "lblBoylam";
        this.lblBoylam.Text = "Boylam";
        //
        // speBoylam
        //
        this.speBoylam.EditValue = 43.0000m;
        this.speBoylam.Location = new System.Drawing.Point(310, 127);
        this.speBoylam.Name = "speBoylam";
        this.speBoylam.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
        this.speBoylam.Properties.IsFloatValue = true;
        this.speBoylam.Properties.DisplayFormat.FormatString = "0.0000";
        this.speBoylam.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        this.speBoylam.Properties.EditFormat.FormatString = "0.0000";
        this.speBoylam.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        this.speBoylam.Properties.Increment = 0.0001m;
        this.speBoylam.Size = new System.Drawing.Size(100, 22);
        this.speBoylam.TabIndex = 5;
        //
        // lblRakim
        //
        this.lblRakim.Location = new System.Drawing.Point(20, 166);
        this.lblRakim.Name = "lblRakim";
        this.lblRakim.Text = "Rakım (m)";
        //
        // speRakim
        //
        this.speRakim.EditValue = null;
        this.speRakim.Location = new System.Drawing.Point(130, 163);
        this.speRakim.Name = "speRakim";
        this.speRakim.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
        this.speRakim.Properties.IsFloatValue = false;
        this.speRakim.Properties.DisplayFormat.FormatString = "0";
        this.speRakim.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        this.speRakim.Properties.EditFormat.FormatString = "0";
        this.speRakim.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        this.speRakim.Properties.Increment = 10m;
        this.speRakim.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
        this.speRakim.Size = new System.Drawing.Size(120, 22);
        this.speRakim.TabIndex = 6;
        //
        // lblAciklama
        //
        this.lblAciklama.Location = new System.Drawing.Point(20, 202);
        this.lblAciklama.Name = "lblAciklama";
        this.lblAciklama.Text = "Açıklama";
        //
        // memAciklama
        //
        this.memAciklama.Location = new System.Drawing.Point(130, 199);
        this.memAciklama.Name = "memAciklama";
        this.memAciklama.Properties.MaxLength = 500;
        this.memAciklama.Size = new System.Drawing.Size(280, 60);
        this.memAciklama.TabIndex = 7;
        //
        // lblOnayBilgi
        //
        this.lblOnayBilgi.Appearance.ForeColor = System.Drawing.Color.Gray;
        this.lblOnayBilgi.Appearance.Options.UseForeColor = true;
        this.lblOnayBilgi.Location = new System.Drawing.Point(20, 272);
        this.lblOnayBilgi.Name = "lblOnayBilgi";
        //
        // btnKaydet
        //
        this.btnKaydet.Location = new System.Drawing.Point(180, 300);
        this.btnKaydet.Name = "btnKaydet";
        this.btnKaydet.Size = new System.Drawing.Size(110, 30);
        this.btnKaydet.TabIndex = 8;
        this.btnKaydet.Text = "Kaydet";
        this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
        //
        // btnIptal
        //
        this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnIptal.Location = new System.Drawing.Point(300, 300);
        this.btnIptal.Name = "btnIptal";
        this.btnIptal.Size = new System.Drawing.Size(110, 30);
        this.btnIptal.TabIndex = 9;
        this.btnIptal.Text = "Vazgeç";
        //
        // NoktaForm
        //
        this.AcceptButton = this.btnKaydet;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnIptal;
        this.ClientSize = new System.Drawing.Size(434, 350);
        this.Controls.Add(this.btnIptal);
        this.Controls.Add(this.btnKaydet);
        this.Controls.Add(this.lblOnayBilgi);
        this.Controls.Add(this.memAciklama);
        this.Controls.Add(this.lblAciklama);
        this.Controls.Add(this.speRakim);
        this.Controls.Add(this.lblRakim);
        this.Controls.Add(this.speBoylam);
        this.Controls.Add(this.lblBoylam);
        this.Controls.Add(this.speEnlem);
        this.Controls.Add(this.lblEnlem);
        this.Controls.Add(this.lueHabitat);
        this.Controls.Add(this.lblHabitat);
        this.Controls.Add(this.txtIlce);
        this.Controls.Add(this.lblIlce);
        this.Controls.Add(this.cmbIl);
        this.Controls.Add(this.lblIl);
        this.Controls.Add(this.txtAd);
        this.Controls.Add(this.lblAd);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "NoktaForm";
        this.Text = "Yeni gözlem noktası";
        ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.cmbIl.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.txtIlce.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.lueHabitat.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.speEnlem.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.speBoylam.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.speRakim.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.memAciklama.Properties)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblIl;
    private DevExpress.XtraEditors.ComboBoxEdit cmbIl;
    private DevExpress.XtraEditors.LabelControl lblIlce;
    private DevExpress.XtraEditors.TextEdit txtIlce;
    private DevExpress.XtraEditors.LabelControl lblHabitat;
    private DevExpress.XtraEditors.LookUpEdit lueHabitat;
    private DevExpress.XtraEditors.LabelControl lblEnlem;
    private DevExpress.XtraEditors.SpinEdit speEnlem;
    private DevExpress.XtraEditors.LabelControl lblBoylam;
    private DevExpress.XtraEditors.SpinEdit speBoylam;
    private DevExpress.XtraEditors.LabelControl lblRakim;
    private DevExpress.XtraEditors.SpinEdit speRakim;
    private DevExpress.XtraEditors.LabelControl lblAciklama;
    private DevExpress.XtraEditors.MemoEdit memAciklama;
    private DevExpress.XtraEditors.LabelControl lblOnayBilgi;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
