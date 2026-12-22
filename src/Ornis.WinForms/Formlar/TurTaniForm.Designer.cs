namespace Ornis.WinForms.Formlar;

partial class TurTaniForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    // Bu formun düzeni koddan kurulur (TurTaniForm.cs, ArayuzuKur): kartlar,
    // iskelet katmanı ve fotoğraf alanı çalışma anında oluşturulan özel kontroller.
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.SuspendLayout();
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1120, 720);
        this.MinimumSize = new System.Drawing.Size(940, 620);
        this.Name = "TurTaniForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Yapay zekâ ile tür tanıma";
        this.ResumeLayout(false);
    }
}
