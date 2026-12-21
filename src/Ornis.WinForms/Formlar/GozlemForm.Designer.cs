#nullable disable

namespace Ornis.WinForms.Formlar;

partial class GozlemForm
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
        this.lblTur = new DevExpress.XtraEditors.LabelControl();
        this.lueTur = new DevExpress.XtraEditors.LookUpEdit();
        this.btnTurTani = new DevExpress.XtraEditors.SimpleButton();
        this.lblDonemBilgi = new DevExpress.XtraEditors.LabelControl();
        this.lblNokta = new DevExpress.XtraEditors.LabelControl();
        this.lueNokta = new DevExpress.XtraEditors.LookUpEdit();
        this.btnYeniNokta = new DevExpress.XtraEditors.SimpleButton();
        this.lblTarih = new DevExpress.XtraEditors.LabelControl();
        this.dteTarih = new DevExpress.XtraEditors.DateEdit();
        this.teSaat = new DevExpress.XtraEditors.TimeEdit();
        this.lblAdet = new DevExpress.XtraEditors.LabelControl();
        this.speAdet = new DevExpress.XtraEditors.SpinEdit();
        this.chkTahmini = new DevExpress.XtraEditors.CheckEdit();
        this.lblDavranis = new DevExpress.XtraEditors.LabelControl();
        this.lueDavranis = new DevExpress.XtraEditors.LookUpEdit();
        this.lblNotlar = new DevExpress.XtraEditors.LabelControl();
        this.memNotlar = new DevExpress.XtraEditors.MemoEdit();
        this.lblFoto = new DevExpress.XtraEditors.LabelControl();
        this.btnFoto = new DevExpress.XtraEditors.ButtonEdit();
        this.picFoto = new DevExpress.XtraEditors.PictureEdit();
        this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)(this.lueTur.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.lueNokta.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dteTarih.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.teSaat.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.speAdet.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.chkTahmini.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.lueDavranis.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.memNotlar.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.btnFoto.Properties)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.picFoto.Properties)).BeginInit();
        this.SuspendLayout();
        //
        // lblTur
        //
        this.lblTur.Location = new System.Drawing.Point(20, 20);
        this.lblTur.Name = "lblTur";
        this.lblTur.Text = "Tür";
        //
        // lueTur
        //
        this.lueTur.Location = new System.Drawing.Point(130, 17);
        this.lueTur.Name = "lueTur";
        this.lueTur.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        this.lueTur.Properties.NullText = "Tür seçin...";
        this.lueTur.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoFilter;
        this.lueTur.Properties.DropDownRows = 12;
        this.lueTur.EditValueChanged += new System.EventHandler(this.lueTur_EditValueChanged);
        this.lueTur.Size = new System.Drawing.Size(260, 22);
        this.lueTur.TabIndex = 0;
        //
        // btnTurTani
        //
        this.btnTurTani.Location = new System.Drawing.Point(400, 16);
        this.btnTurTani.Name = "btnTurTani";
        this.btnTurTani.Size = new System.Drawing.Size(210, 24);
        this.btnTurTani.TabIndex = 1;
        this.btnTurTani.Text = "Türü bilmiyorum, yapay zekâya sor";
        this.btnTurTani.Click += new System.EventHandler(this.btnTurTani_Click);
        //
        // lblDonemBilgi
        //
        this.lblDonemBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        this.lblDonemBilgi.Location = new System.Drawing.Point(130, 46);
        this.lblDonemBilgi.Name = "lblDonemBilgi";
        this.lblDonemBilgi.Size = new System.Drawing.Size(480, 16);
        this.lblDonemBilgi.Appearance.Options.UseForeColor = true;
        //
        // lblNokta
        //
        this.lblNokta.Location = new System.Drawing.Point(20, 84);
        this.lblNokta.Name = "lblNokta";
        this.lblNokta.Text = "Gözlem noktası";
        //
        // lueNokta
        //
        this.lueNokta.Location = new System.Drawing.Point(130, 81);
        this.lueNokta.Name = "lueNokta";
        this.lueNokta.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        this.lueNokta.Properties.NullText = "Nokta seçin...";
        this.lueNokta.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoFilter;
        this.lueNokta.Size = new System.Drawing.Size(260, 22);
        this.lueNokta.TabIndex = 2;
        //
        // btnYeniNokta
        //
        this.btnYeniNokta.Location = new System.Drawing.Point(400, 80);
        this.btnYeniNokta.Name = "btnYeniNokta";
        this.btnYeniNokta.Size = new System.Drawing.Size(120, 24);
        this.btnYeniNokta.TabIndex = 3;
        this.btnYeniNokta.Text = "Yeni nokta...";
        this.btnYeniNokta.Click += new System.EventHandler(this.btnYeniNokta_Click);
        //
        // lblTarih
        //
        this.lblTarih.Location = new System.Drawing.Point(20, 120);
        this.lblTarih.Name = "lblTarih";
        this.lblTarih.Text = "Tarih / saat";
        //
        // dteTarih
        //
        this.dteTarih.EditValue = null;
        this.dteTarih.Location = new System.Drawing.Point(130, 117);
        this.dteTarih.Name = "dteTarih";
        this.dteTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        this.dteTarih.Size = new System.Drawing.Size(150, 22);
        this.dteTarih.TabIndex = 4;
        this.dteTarih.EditValueChanged += new System.EventHandler(this.dteTarih_EditValueChanged);
        //
        // teSaat
        //
        this.teSaat.EditValue = new System.DateTime(2026, 1, 1, 0, 0, 0, 0);
        this.teSaat.Location = new System.Drawing.Point(290, 117);
        this.teSaat.Name = "teSaat";
        this.teSaat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
        this.teSaat.Size = new System.Drawing.Size(100, 22);
        this.teSaat.TabIndex = 5;
        //
        // lblAdet
        //
        this.lblAdet.Location = new System.Drawing.Point(20, 156);
        this.lblAdet.Name = "lblAdet";
        this.lblAdet.Text = "Adet";
        //
        // speAdet
        //
        this.speAdet.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
        this.speAdet.Location = new System.Drawing.Point(130, 153);
        this.speAdet.Name = "speAdet";
        this.speAdet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
        this.speAdet.Properties.IsFloatValue = false;
        this.speAdet.Properties.MaxValue = new decimal(new int[] { 100000, 0, 0, 0 });
        this.speAdet.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
        this.speAdet.Size = new System.Drawing.Size(100, 22);
        this.speAdet.TabIndex = 6;
        //
        // chkTahmini
        //
        this.chkTahmini.Location = new System.Drawing.Point(240, 153);
        this.chkTahmini.Name = "chkTahmini";
        this.chkTahmini.Properties.Caption = "Sayı tahmini (~)";
        this.chkTahmini.Size = new System.Drawing.Size(150, 22);
        this.chkTahmini.TabIndex = 7;
        //
        // lblDavranis
        //
        this.lblDavranis.Location = new System.Drawing.Point(20, 192);
        this.lblDavranis.Name = "lblDavranis";
        this.lblDavranis.Text = "Davranış";
        //
        // lueDavranis
        //
        this.lueDavranis.Location = new System.Drawing.Point(130, 189);
        this.lueDavranis.Name = "lueDavranis";
        this.lueDavranis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        this.lueDavranis.Properties.NullText = "(belirtilmedi)";
        this.lueDavranis.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
        this.lueDavranis.Properties.ShowHeader = false;
        this.lueDavranis.Size = new System.Drawing.Size(260, 22);
        this.lueDavranis.TabIndex = 8;
        //
        // lblNotlar
        //
        this.lblNotlar.Location = new System.Drawing.Point(20, 228);
        this.lblNotlar.Name = "lblNotlar";
        this.lblNotlar.Text = "Notlar";
        //
        // memNotlar
        //
        this.memNotlar.Location = new System.Drawing.Point(130, 225);
        this.memNotlar.Name = "memNotlar";
        this.memNotlar.Properties.MaxLength = 2000;
        this.memNotlar.Size = new System.Drawing.Size(260, 80);
        this.memNotlar.TabIndex = 9;
        //
        // lblFoto
        //
        this.lblFoto.Location = new System.Drawing.Point(20, 320);
        this.lblFoto.Name = "lblFoto";
        this.lblFoto.Text = "Fotoğraf";
        //
        // btnFoto
        //
        this.btnFoto.Location = new System.Drawing.Point(130, 317);
        this.btnFoto.Name = "btnFoto";
        this.btnFoto.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
        this.btnFoto.Properties.MaxLength = 260;
        this.btnFoto.Size = new System.Drawing.Size(260, 22);
        this.btnFoto.TabIndex = 10;
        this.btnFoto.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.btnFoto_ButtonClick);
        this.btnFoto.EditValueChanged += new System.EventHandler(this.btnFoto_EditValueChanged);
        //
        // picFoto
        //
        this.picFoto.Location = new System.Drawing.Point(410, 117);
        this.picFoto.Name = "picFoto";
        this.picFoto.Properties.NullText = "Fotoğraf yok";
        this.picFoto.Properties.ShowMenu = false;
        this.picFoto.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
        this.picFoto.Size = new System.Drawing.Size(200, 222);
        this.picFoto.TabIndex = 13;
        //
        // btnKaydet
        //
        this.btnKaydet.Location = new System.Drawing.Point(380, 364);
        this.btnKaydet.Name = "btnKaydet";
        this.btnKaydet.Size = new System.Drawing.Size(110, 30);
        this.btnKaydet.TabIndex = 11;
        this.btnKaydet.Text = "Kaydet";
        this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
        //
        // btnIptal
        //
        this.btnIptal.Location = new System.Drawing.Point(500, 364);
        this.btnIptal.Name = "btnIptal";
        this.btnIptal.Size = new System.Drawing.Size(110, 30);
        this.btnIptal.TabIndex = 12;
        this.btnIptal.Text = "Vazgeç";
        this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        //
        // GozlemForm
        //
        this.AcceptButton = this.btnKaydet;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnIptal;
        this.ClientSize = new System.Drawing.Size(634, 412);
        this.Controls.Add(this.btnIptal);
        this.Controls.Add(this.btnKaydet);
        this.Controls.Add(this.picFoto);
        this.Controls.Add(this.btnFoto);
        this.Controls.Add(this.lblFoto);
        this.Controls.Add(this.memNotlar);
        this.Controls.Add(this.lblNotlar);
        this.Controls.Add(this.lueDavranis);
        this.Controls.Add(this.lblDavranis);
        this.Controls.Add(this.chkTahmini);
        this.Controls.Add(this.speAdet);
        this.Controls.Add(this.lblAdet);
        this.Controls.Add(this.teSaat);
        this.Controls.Add(this.dteTarih);
        this.Controls.Add(this.lblTarih);
        this.Controls.Add(this.btnYeniNokta);
        this.Controls.Add(this.lueNokta);
        this.Controls.Add(this.lblNokta);
        this.Controls.Add(this.lblDonemBilgi);
        this.Controls.Add(this.btnTurTani);
        this.Controls.Add(this.lueTur);
        this.Controls.Add(this.lblTur);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "GozlemForm";
        this.Text = "Gözlem";
        ((System.ComponentModel.ISupportInitialize)(this.lueTur.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.lueNokta.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dteTarih.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.teSaat.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.speAdet.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.chkTahmini.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.lueDavranis.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.memNotlar.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.btnFoto.Properties)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.picFoto.Properties)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblTur;
    private DevExpress.XtraEditors.LookUpEdit lueTur;
    private DevExpress.XtraEditors.SimpleButton btnTurTani;
    private DevExpress.XtraEditors.LabelControl lblDonemBilgi;
    private DevExpress.XtraEditors.LabelControl lblNokta;
    private DevExpress.XtraEditors.LookUpEdit lueNokta;
    private DevExpress.XtraEditors.SimpleButton btnYeniNokta;
    private DevExpress.XtraEditors.LabelControl lblTarih;
    private DevExpress.XtraEditors.DateEdit dteTarih;
    private DevExpress.XtraEditors.TimeEdit teSaat;
    private DevExpress.XtraEditors.LabelControl lblAdet;
    private DevExpress.XtraEditors.SpinEdit speAdet;
    private DevExpress.XtraEditors.CheckEdit chkTahmini;
    private DevExpress.XtraEditors.LabelControl lblDavranis;
    private DevExpress.XtraEditors.LookUpEdit lueDavranis;
    private DevExpress.XtraEditors.LabelControl lblNotlar;
    private DevExpress.XtraEditors.MemoEdit memNotlar;
    private DevExpress.XtraEditors.LabelControl lblFoto;
    private DevExpress.XtraEditors.ButtonEdit btnFoto;
    private DevExpress.XtraEditors.PictureEdit picFoto;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
