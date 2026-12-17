using System.ComponentModel;
using System.Data.Common;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid.Views.Grid;
using Ornis.Core.Hatalar;

namespace Ornis.WinForms.Formlar;

/// <summary>
/// Uygulamadaki bütün formların atası (kalıtım).
///
/// Ortak iki iş burada:
///  1) Hata yönetimi: her buton işlemi <see cref="GuvenliCalistirAsync"/> içinden
///     çalışır; hatanın türüne göre (DogrulamaHatasi, YetkiHatasi, veritabanı...)
///     uygun mesaj gösterilir. Her formda ayrı try/catch yazılmaz.
///  2) Şablon metot (çok biçimlilik): form açılınca <see cref="VerileriYukleAsync"/>
///     çağrılır. Taban sınıf NE ZAMAN çağrılacağını bilir, alt sınıf NE
///     yükleneceğini override ederek söyler.
/// </summary>
public class OrnisFormTabani : XtraForm
{
    // Doğrulama hatasında ilgili alanın yanına kırmızı ikon koymak için.
    private readonly DXErrorProvider _hataGosterici = new();

    // Hata "alan adı" -> o alanı gösteren kontrol (ör. "Adet" -> speAdet).
    private readonly Dictionary<string, Control> _alanlar = new(StringComparer.OrdinalIgnoreCase);

    // Tasarımcı (designer) bu sınıfın parametresiz yapıcısını kullanır.
    public OrnisFormTabani()
    {
        StartPosition = FormStartPosition.CenterParent;
        _hataGosterici.ContainerControl = this;
    }

    /// <summary>
    /// Servis katmanının DogrulamaHatasi.Alan değerini formdaki bir kontrole bağlar.
    /// Böylece hata gelince o kontrol işaretlenir ve odaklanır.
    /// </summary>
    protected void AlanEsle(string alan, Control kontrol) => _alanlar[alan] = kontrol;

    /// <summary>Önceki doğrulama işaretlerini temizler (yeni kayıt denemesinden önce).</summary>
    protected void HatalariTemizle() => _hataGosterici.ClearErrors();

    /// <summary>Tasarımcıda mı açıldık? (Designer'da veritabanına gidilmesin.)</summary>
    protected bool TasarimModunda =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    /// <summary>Alt sınıflar form açılırken yüklenecek veriyi burada söyler.</summary>
    protected virtual Task VerileriYukleAsync() => Task.CompletedTask;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _hataGosterici.Dispose();
        base.Dispose(disposing);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!TasarimModunda)
            await GuvenliCalistirAsync(VerileriYukleAsync);
    }

    /// <summary>
    /// İşlemi çalıştırır, hatayı türüne göre kullanıcıya anlatır.
    /// Başarılıysa true döner.
    /// </summary>
    protected async Task<bool> GuvenliCalistirAsync(Func<Task> islem)
    {
        UseWaitCursor = true;
        HatalariTemizle();
        try
        {
            await islem();
            return true;
        }
        catch (OperationCanceledException)
        {
            // Kullanıcı işlemi kendisi iptal etti: mesaj gösterme.
        }
        catch (DogrulamaHatasi hata)
        {
            DogrulamaHatasiniGoster(hata);
        }
        catch (YetkiHatasi hata)
        {
            Uyari(hata.Message, "Yetki yok");
        }
        catch (OrnisHatasi hata)            // GirisHatasi, TurTaniHatasi ve diğerleri
        {
            Uyari(hata.Message);
        }
        catch (DbException hata)            // veritabanına ulaşılamadı, kısıt ihlali...
        {
            Hata("Veritabanı işlemi başarısız oldu:\n" + hata.Message);
        }
        catch (Exception hata)
        {
            Hata("Beklenmeyen bir hata oluştu:\n" + hata.Message);
        }
        finally
        {
            UseWaitCursor = false;
        }
        return false;
    }

    /// <summary>
    /// Doğrulama hatasını gösterir. Varsayılan: uyarı kutusu. Alanları olan
    /// formlar override edip hatalı alanı ayrıca işaretler (çok biçimlilik).
    /// </summary>
    protected virtual void DogrulamaHatasiniGoster(DogrulamaHatasi hata)
    {
        if (hata.Alan is not null && _alanlar.TryGetValue(hata.Alan, out var kontrol))
        {
            _hataGosterici.SetError(kontrol, hata.Message);
            kontrol.Focus();
        }
        Uyari(hata.Message, "Eksik ya da hatalı bilgi");
    }

    protected void Bilgi(string mesaj, string baslik = "Bilgi") =>
        XtraMessageBox.Show(this, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

    protected void Uyari(string mesaj, string baslik = "Uyarı") =>
        XtraMessageBox.Show(this, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    protected void Hata(string mesaj, string baslik = "Hata") =>
        XtraMessageBox.Show(this, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);

    protected bool Onayla(string soru, string baslik = "Onay") =>
        XtraMessageBox.Show(this, soru, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>
    /// Grid'de sadece verilen kolonları, verilen sırada ve başlıkla gösterir.
    /// Diğer bütün kolonları gizler. (Varlık sınıfındaki her property grid'e
    /// kolon olarak gelir; kullanıcı sadece anlamlı olanları görsün.)
    /// </summary>
    protected static void KolonlariAyarla(GridView gorunum, params (string Alan, string Baslik)[] kolonlar)
    {
        gorunum.BeginUpdate();
        try
        {
            if (gorunum.Columns.Count == 0)
                gorunum.PopulateColumns();

            foreach (DevExpress.XtraGrid.Columns.GridColumn kolon in gorunum.Columns)
                kolon.Visible = false;

            for (int i = 0; i < kolonlar.Length; i++)
            {
                var kolon = gorunum.Columns.ColumnByFieldName(kolonlar[i].Alan);
                if (kolon is null) continue;
                kolon.Caption = kolonlar[i].Baslik;
                kolon.VisibleIndex = i;   // >= 0 vermek kolonu da görünür yapar

                if (kolon.ColumnType == typeof(DateTime) || kolon.ColumnType == typeof(DateTime?))
                {
                    kolon.DisplayFormat.FormatType = FormatType.DateTime;
                    kolon.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                }
            }
            gorunum.BestFitColumns();
        }
        finally
        {
            gorunum.EndUpdate();
        }
    }
}
