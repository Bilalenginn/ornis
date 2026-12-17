using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using Ornis.Altyapi;
using Ornis.WinForms.Formlar;

namespace Ornis.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        OrnisTema.Uygula();   // WXI + göl paleti

        UygulamaBaglami baglam;
        try
        {
            baglam = UygulamaBaglami.Olustur();
        }
        catch (Exception e) when (e is FileNotFoundException or InvalidDataException or System.Text.Json.JsonException)
        {
            XtraMessageBox.Show(e.Message, "Ornis - ayar dosyası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        try
        {
            // Mesaj döngüsü başlamadan önce olduğumuz için burada beklemek güvenli.
            string? sorun = baglam.VeritabaniniDenetleAsync().GetAwaiter().GetResult();
            if (sorun is not null)
            {
                XtraMessageBox.Show(sorun, "Ornis - veritabanı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // "Oturumu kapat" denirse giriş ekranına dönülür.
            while (true)
            {
                using var giris = new GirisForm(baglam);
                if (giris.ShowDialog() != DialogResult.OK || giris.Oturum is null)
                    break;

                using var ana = new AnaForm(baglam, giris.Oturum);
                Application.Run(ana);
                if (!ana.OturumKapatildi)
                    break;
            }
        }
        finally
        {
            baglam.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }
    }
}
