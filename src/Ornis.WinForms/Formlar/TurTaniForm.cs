using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Ornis.Altyapi;
using Ornis.Core.Arayuzler;
using Ornis.Core.Hatalar;
using Ornis.Core.Varliklar;

namespace Ornis.WinForms.Formlar;

/// <summary>
/// Yapay zekâ ile tür tanıma. İki yol var:
///  - Fotoğraf ile: kullanıcı fotoğraf yükler, görüntü anlayan yerel model
///    (Ollama, ör. qwen3.5:9b) fotoğrafta gördüklerini anlatır ve listeden aday seçer.
///  - Tarif ile: kullanıcı kuşu kelimelerle tarif eder (metin modeli).
/// Her iki yolda da model sadece veritabanındaki türlerden seçebilir; uydurma
/// tür dönerse altyapı atar. Sonuçlar fotoğraflı kartlar olarak gösterilir.
/// </summary>
public partial class TurTaniForm : OrnisFormTabani
{
    private enum Durum { Bos, Bekliyor, Sonuc, Hata }

    private readonly UygulamaBaglami? _baglam;
    private readonly DateTime _tarih = DateTime.Today;
    private readonly string? _habitat;
    private CancellationTokenSource? _iptal;
    private ILookup<int, TurDonemi> _donemler = Array.Empty<TurDonemi>().ToLookup(d => d.TurId);
    private bool _metinHazir, _gorselHazir;

    // Sol panel
    private readonly SegmentSecici _mod = new() { Secenekler = new[] { "Fotoğraf ile", "Tarif ile" } };
    private readonly FotoAlani _foto = new();
    private readonly MemoEdit _not = new();
    private readonly MemoEdit _tarif = new();
    private readonly LookUpEdit _habitatSec = new();
    private readonly SimpleButton _tani = new() { Text = "Türü tanı" };
    private readonly SimpleButton _iptalDugme = new() { Text = "İptal et", Visible = false };
    private readonly LabelControl _modelDurumu = new();
    private readonly LabelControl _ayBilgisi = new();
    private readonly LabelControl _notBaslik = Baslik("Ek not (isteğe bağlı)");
    private readonly LabelControl _tarifBaslik = Baslik("Kuşu tarif edin");

    // Sağ panel
    private readonly Panel _sonucAlani = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = OrnisTema.Zemin };
    private readonly LabelControl _sonucBaslik = new();
    private YukleniyorKatmani? _yukleniyor;

    /// <summary>Kullanıcının seçtiği aday (seçmediyse null).</summary>
    public int? SecilenTurId { get; private set; }

    /// <summary>Fotoğrafla tanındıysa ve fotoğraf bir dosyadan geldiyse onun yolu (gözleme eklenebilir).</summary>
    public string? SecilenFotografYolu { get; private set; }

    public TurTaniForm()
    {
        InitializeComponent();
        ArayuzuKur();
    }

    public TurTaniForm(UygulamaBaglami baglam, DateTime tarih, string? habitat) : this()
    {
        _baglam = baglam;
        _tarih = tarih;
        _habitat = habitat;
        _ayBilgisi.Text = AyMetni();
    }

    private string AyMetni() => $"Gözlem ayı: {TurDonemi.AyAdi(_tarih.Month)} {_tarih.Year} · model bu ayda beklenen türleri biraz öne alır";

    // ================= Düzen =================

    private void ArayuzuKur()
    {
        BackColor = Color.White;
        KeyPreview = true;

        // ---- Sol panel: giriş ----
        var sol = new Panel { Dock = DockStyle.Left, Width = 430, BackColor = Color.White, Padding = new Padding(28, 24, 28, 20) };
        var ayrac = new Panel { Dock = DockStyle.Left, Width = 1, BackColor = OrnisTema.Kenar };

        var baslik = new LabelControl { Text = "Kuşu tanıyalım", Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical };
        baslik.Appearance.Font = new Font("Segoe UI Semibold", 17F);
        baslik.Appearance.ForeColor = OrnisTema.Metin;
        var altBaslik = new LabelControl
        {
            Text = "Fotoğraf yükleyin ya da gördüğünüz kuşu tarif edin; yerel yapay zekâ listedeki 40 tür arasından en olası adayları önersin.",
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = new Padding(0, 2, 0, 16)
        };
        altBaslik.Appearance.ForeColor = OrnisTema.MetinSoluk;
        altBaslik.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

        _mod.Dock = DockStyle.Top;
        _mod.Height = 38;
        _mod.SeciliDegisti += (_, _) => ModuGoster();

        // Fotoğraf modu
        _foto.Dock = DockStyle.Top;
        _foto.Height = 236;
        _foto.ResimDegisti += (_, _) => DugmeleriGuncelle();
        _not.Dock = DockStyle.Top;
        _not.Height = 64;
        _not.Properties.NullValuePrompt = "ör. sazlıkta yüzüyordu, sesi tiz bir ıslık gibiydi";
        _not.Properties.MaxLength = 1000;

        // Tarif modu
        _tarif.Dock = DockStyle.Top;
        _tarif.Height = 200;
        _tarif.Properties.NullValuePrompt = "Boyu, renkleri, gagası, ne yapıyordu, nerede gördünüz...\nör. Güvercinden biraz büyük, sırtı gri, başı siyah, gölün üstünde süzülerek balık arıyordu.";
        _tarif.Properties.MaxLength = 1000;
        _tarif.TextChanged += (_, _) => DugmeleriGuncelle();

        var habitatBaslik = Baslik("Habitat");
        _habitatSec.Dock = DockStyle.Top;
        _habitatSec.Properties.NullText = "(bilinmiyor)";
        _habitatSec.Properties.Columns.Add(new LookUpColumnInfo(nameof(Habitat.Ad), "Habitat"));
        _habitatSec.Properties.DisplayMember = nameof(Habitat.Ad);
        _habitatSec.Properties.ValueMember = nameof(Habitat.Ad);
        _habitatSec.Properties.ShowHeader = false;
        _habitatSec.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Delete) { ToolTip = "Temizle" });
        _habitatSec.ButtonClick += (_, e) => { if (e.Button.Kind == ButtonPredefines.Delete) _habitatSec.EditValue = null; };

        var ay = _ayBilgisi;
        ay.Text = AyMetni();
        ay.Dock = DockStyle.Top;
        ay.AutoSizeMode = LabelAutoSizeMode.Vertical;
        ay.Padding = new Padding(0, 6, 0, 0);
        ay.Appearance.ForeColor = OrnisTema.MetinSoluk;
        ay.Appearance.Font = new Font("Segoe UI", 8.5F);
        ay.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

        OrnisTema.BirincilButon(_tani);
        // Düğme satırı: beklerken "İptal et" aynı satırda sağda belirir, düzen kaymaz.
        var dugmeSatiri = new Panel { Dock = DockStyle.Bottom, Height = 42 };
        _tani.Dock = DockStyle.Fill;
        _tani.Click += async (_, _) => await TaniAsync();
        _iptalDugme.Dock = DockStyle.Right;
        _iptalDugme.Width = 100;
        dugmeSatiri.Controls.Add(_tani);
        dugmeSatiri.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 8 });
        dugmeSatiri.Controls.Add(_iptalDugme);
        _iptalDugme.Click += (_, _) => _iptal?.Cancel();
        _modelDurumu.Dock = DockStyle.Bottom;
        _modelDurumu.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _modelDurumu.Padding = new Padding(0, 10, 0, 0);
        _modelDurumu.Appearance.Font = new Font("Segoe UI", 8.5F);
        _modelDurumu.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        _modelDurumu.AllowHtmlString = true;
        _modelDurumu.Text = "<color=108,117,125>Yapay zekâ modeli kontrol ediliyor…</color>";

        // Dock=Top olanlar ters sırayla eklenir (sonra eklenen en üstte).
        sol.Controls.AddRange(new Control[]
        {
            _modelDurumu, Bosluk(8), dugmeSatiri,
            ay, _habitatSec, habitatBaslik,
            _tarif, _tarifBaslik,
            _not, _notBaslik, _foto, Bosluk(16, DockStyle.Top), _mod,
            altBaslik, baslik
        });

        // ---- Sağ panel: sonuçlar ----
        var sag = new Panel { Dock = DockStyle.Fill, BackColor = OrnisTema.Zemin, Padding = new Padding(28, 24, 20, 0) };
        _sonucBaslik.Dock = DockStyle.Top;
        _sonucBaslik.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _sonucBaslik.Padding = new Padding(0, 0, 0, 12);
        _sonucBaslik.Appearance.Font = new Font("Segoe UI Semibold", 13F);
        _sonucBaslik.Appearance.ForeColor = OrnisTema.Metin;
        _sonucBaslik.Text = "Sonuçlar";
        _sonucAlani.Resize += (_, _) => KartlariDiz();
        sag.Controls.Add(_sonucAlani);
        sag.Controls.Add(_sonucBaslik);

        // ---- Alt çubuk ----
        var alt = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = Color.White, Padding = new Padding(20, 11, 20, 11) };
        var altCizgi = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = OrnisTema.Kenar };
        var kapat = new SimpleButton { Text = "Kapat", Dock = DockStyle.Right, Width = 110, DialogResult = DialogResult.Cancel };
        var ipucu = new LabelControl
        {
            Text = "Model bilgisayarınızda çalışır; fotoğraf ve tarif internete gönderilmez.",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        ipucu.Appearance.ForeColor = OrnisTema.MetinSoluk;
        ipucu.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        alt.Controls.Add(ipucu);
        alt.Controls.Add(kapat);
        CancelButton = kapat;

        Controls.Add(sag);
        Controls.Add(ayrac);
        Controls.Add(sol);
        Controls.Add(altCizgi);
        Controls.Add(alt);

        ModuGoster();
        DurumGoster(Durum.Bos);
    }

    private static LabelControl Baslik(string metin)
    {
        var etiket = new LabelControl { Text = metin, Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = new Padding(0, 14, 0, 6) };
        etiket.Appearance.Font = new Font("Segoe UI Semibold", 9F);
        etiket.Appearance.ForeColor = OrnisTema.Metin;
        return etiket;
    }

    private static Panel Bosluk(int yukseklik, DockStyle yer = DockStyle.Bottom) => new() { Dock = yer, Height = yukseklik };

    private bool FotoModu => _mod.Secili == 0;

    private void ModuGoster()
    {
        SuspendLayout();
        _foto.Visible = _not.Visible = _notBaslik.Visible = FotoModu;
        _tarif.Visible = _tarifBaslik.Visible = !FotoModu;
        ResumeLayout(true);
        ModelDurumunuGoster();
        DugmeleriGuncelle();
        if (_sonucAlani.Controls.Count == 0 || _sonucAlani.Controls[0] is BosDurum)
            DurumGoster(Durum.Bos);
    }

    private void DugmeleriGuncelle()
    {
        bool bekliyor = _iptal is not null;
        bool girdiVar = FotoModu ? _foto.Resim is not null : _tarif.Text.Trim().Length >= Core.Servisler.TurTaniAsistani.TarifEnKisa;
        bool modelHazir = FotoModu ? _gorselHazir : _metinHazir;
        _tani.Enabled = !bekliyor && girdiVar && modelHazir;
        _tani.Text = bekliyor ? "İnceleniyor…" : FotoModu ? "Fotoğraftan türü tanı" : "Tariften türü tahmin et";
        _iptalDugme.Visible = bekliyor;
        _mod.Enabled = _foto.Enabled = _tarif.Enabled = _not.Enabled = _habitatSec.Enabled = !bekliyor;
    }

    private void ModelDurumunuGoster()
    {
        if (_baglam is null) return;
        bool hazir = FotoModu ? _gorselHazir : _metinHazir;
        string model = FotoModu ? _baglam.Ayarlar.OllamaGorselModeli : _baglam.Ayarlar.OllamaModeli;
        _modelDurumu.Text = hazir
            ? $"<color=13,118,110>●</color> <color=108,117,125>Hazır: {model} · bilgisayarınızda çalışıyor</color>"
            : $"<color=176,36,36>●</color> <color=108,117,125>{model} bulunamadı. Ollama açık mı? Komut: ollama pull {model}</color>";
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        // Fotoğraf modunda pencerenin herhangi bir yerinde Ctrl+V fotoğraf yapıştırır.
        if (FotoModu && e.KeyData == (Keys.Control | Keys.V) && ActiveControl is not MemoEdit && _foto.PanodanYapistir())
            e.Handled = true;
    }

    // ================= Veri =================

    protected override async Task VerileriYukleAsync()
    {
        if (_baglam is null) return;

        _habitatSec.Properties.DataSource = await _baglam.Noktalar.HabitatlariGetirAsync();
        _habitatSec.EditValue = _habitat;
        _donemler = (await _baglam.Turler.TumDonemleriGetirAsync()).ToLookup(d => d.TurId);

        var metin = _baglam.TurTani.HazirMiAsync();
        var gorsel = _baglam.TurTani.GorselHazirMiAsync();
        _metinHazir = await metin;
        _gorselHazir = await gorsel;

        // Görsel model yoksa doğrudan tarif moduna geç.
        if (!_gorselHazir && _metinHazir)
            _mod.Secili = 1;
        ModelDurumunuGoster();
        DugmeleriGuncelle();
    }

    private async Task TaniAsync()
    {
        if (_baglam is null || _iptal is not null) return;

        var iptal = _iptal = new CancellationTokenSource();
        DugmeleriGuncelle();
        DurumGoster(Durum.Bekliyor);

        string? habitat = _habitatSec.EditValue as string;
        string? fotoYolu = FotoModu ? _foto.DosyaYolu : null;
        try
        {
            if (FotoModu && _foto.Resim is { } resim)
            {
                byte[] veri = TurGorselleri.YapayZekaIcinHazirla(resim);
                var sonuc = await _baglam.TurTani.GorseldenOnerAsync(veri, _not.Text, _tarih, habitat, iptal.Token);
                SonucGoster(sonuc.Betimleme, sonuc.Adaylar, fotoYolu);
            }
            else
            {
                var adaylar = await _baglam.TurTani.OnerAsync(_tarif.Text, _tarih, habitat, iptal.Token);
                SonucGoster(null, adaylar, null);
            }
        }
        catch (OperationCanceledException)
        {
            DurumGoster(Durum.Bos, "İstek iptal edildi.");
        }
        catch (DogrulamaHatasi hata)
        {
            DurumGoster(Durum.Bos);
            Uyari(hata.Message, "Eksik bilgi");
        }
        catch (OrnisHatasi hata)
        {
            DurumGoster(Durum.Hata, hata.Message);
        }
        catch (Exception hata) when (hata is IOException or ArgumentException or OutOfMemoryException)
        {
            DurumGoster(Durum.Hata, "Fotoğraf işlenemedi: " + hata.Message);
        }
        finally
        {
            if (_yukleniyor is not null)
            {
                var katman = _yukleniyor;
                _yukleniyor = null;
                await katman.KapatAsync();
            }
            _iptal = null;
            iptal.Dispose();
            DugmeleriGuncelle();
        }
    }

    // ================= Sonuç alanı durumları =================

    private void DurumGoster(Durum durum, string? mesaj = null)
    {
        _sonucAlani.SuspendLayout();
        foreach (Control c in _sonucAlani.Controls.Cast<Control>().ToList())
        {
            _sonucAlani.Controls.Remove(c);
            c.Dispose();
        }

        switch (durum)
        {
            case Durum.Bos:
                _sonucBaslik.Text = "Sonuçlar";
                _sonucAlani.Controls.Add(new BosDurum(
                    FotoModu ? "Fotoğraf bekleniyor" : "Tarif bekleniyor",
                    mesaj ?? (FotoModu
                        ? "Soldaki alana kuşun fotoğrafını bırakın ve \"Fotoğraftan türü tanı\"ya basın. Yapay zekâ fotoğrafta gördüklerini anlatacak ve en olası 3 türü fotoğraflarıyla gösterecek."
                        : "Kuşu birkaç cümleyle tarif edin: boyu, renkleri, gagası, davranışı. Yapay zekâ en olası 3 türü gerekçesiyle önerecek."),
                    false));
                break;

            case Durum.Bekliyor:
                _sonucBaslik.Text = FotoModu ? "Fotoğraf inceleniyor" : "Tarif değerlendiriliyor";
                _yukleniyor = YukleniyorKatmani.Baslat(_sonucAlani, IskeletBicimi.Kartlar,
                    FotoModu
                        ? new[] { "Fotoğraf hazırlanıyor", "Model belleğe yükleniyor (ilk istekte biraz sürer)", "Tüy renkleri ve gaga inceleniyor", "Havzadaki 40 türle karşılaştırılıyor", "Neredeyse hazır" }
                        : new[] { "Tarif okunuyor", "Model belleğe yükleniyor (ilk istekte biraz sürer)", "Havzadaki 40 türle karşılaştırılıyor", "Neredeyse hazır" });
                _yukleniyor.ZeminRengi = OrnisTema.Zemin;
                break;

            case Durum.Hata:
                _sonucBaslik.Text = "Bir sorun çıktı";
                _sonucAlani.Controls.Add(new BosDurum("Yapay zekâdan cevap alınamadı", mesaj ?? "", true));
                break;
        }
        _sonucAlani.ResumeLayout(true);
        KartlariDiz();
    }

    private void SonucGoster(string? betimleme, IReadOnlyList<TurAdayi> adaylar, string? fotoYolu)
    {
        DurumGoster(Durum.Sonuc);
        _sonucBaslik.Text = adaylar.Count == 0 ? "Tür bulunamadı" : $"En olası {adaylar.Count} tür";

        _sonucAlani.SuspendLayout();
        if (!string.IsNullOrWhiteSpace(betimleme))
            _sonucAlani.Controls.Add(new BetimlemeKutusu(betimleme));

        if (adaylar.Count == 0)
            _sonucAlani.Controls.Add(new BosDurum("Listedeki türlerle eşleşmedi",
                "Model kuşu listedeki 40 türden biriyle eşleştiremedi. Kuşun daha yakından ve net göründüğü bir fotoğraf deneyin ya da tarif ile sorun.", false));

        for (int i = 0; i < adaylar.Count; i++)
        {
            var aday = adaylar[i];
            var donemler = _donemler[aday.Tur.Id].ToList();
            string? ayBilgisi = donemler.Count == 0
                ? (aday.Tur.GocmenlikKodu == "YERLI" ? "Yıl boyu görülür" : null)
                : donemler.Any(d => d.AyIcindeMi(_tarih.Month)) ? $"{TurDonemi.AyAdi(_tarih.Month)} ayında beklenir" : $"{TurDonemi.AyAdi(_tarih.Month)} ayında beklenmez";
            bool ayUygun = donemler.Count == 0 || donemler.Any(d => d.AyIcindeMi(_tarih.Month));

            var kart = new AdayKarti(aday, i == 0, ayBilgisi, ayUygun);
            kart.Secildi += (_, _) =>
            {
                SecilenTurId = aday.Tur.Id;
                SecilenFotografYolu = fotoYolu;
                DialogResult = DialogResult.OK;
                Close();
            };
            _sonucAlani.Controls.Add(kart);
        }
        _sonucAlani.ResumeLayout(true);
        KartlariDiz();
    }

    // Sonuç alanındaki kontrolleri alt alta, genişliğe göre yükseklik hesaplayarak dizer.
    private void KartlariDiz()
    {
        int s(int v) => OrnisTema.Olcek(this, v);
        int genislik = _sonucAlani.ClientSize.Width - s(10);
        if (genislik < 100) return;

        int y = _sonucAlani.AutoScrollPosition.Y;
        foreach (Control c in _sonucAlani.Controls)
        {
            int h = c switch
            {
                AdayKarti k => k.YukseklikHesapla(genislik),
                BetimlemeKutusu b => b.YukseklikHesapla(genislik),
                BosDurum => Math.Max(s(260), _sonucAlani.ClientSize.Height - s(40)),
                _ => c.Height
            };
            c.SetBounds(0, y, genislik, h);
            y += h + s(12);
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _iptal?.Cancel();     // pencere kapanırsa bekleyen isteği bırak
        base.OnFormClosing(e);
    }

    // ================= Küçük yardımcı görünümler =================

    /// <summary>"Yapay zekânın gördükleri": modelin fotoğraftan çıkardığı özellikler.</summary>
    private sealed class BetimlemeKutusu : Control
    {
        private readonly string _metin;
        private static readonly Font MetinFont = new("Segoe UI", 9.5F);
        private static readonly Font BaslikFont = new("Segoe UI Semibold", 9F);

        public BetimlemeKutusu(string metin)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            _metin = metin;
        }

        private int S(int v) => OrnisTema.Olcek(this, v);

        public int YukseklikHesapla(int genislik) =>
            S(44) + TextRenderer.MeasureText(_metin, MetinFont, new Size(genislik - S(40), 0), TextFormatFlags.WordBreak).Height + S(16);

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? OrnisTema.Zemin);
            var kutu = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var yol = OrnisTema.YuvarlakDikdortgen(kutu, S(OrnisTema.KoseKart)))
            using (var zemin = new SolidBrush(OrnisTema.GolCokAcik))
            using (var cerceve = new Pen(OrnisTema.GolAcik))
            {
                g.FillPath(zemin, yol);
                g.DrawPath(cerceve, yol);
            }
            using (var serit = new SolidBrush(OrnisTema.Gol))
                g.FillRectangle(serit, kutu.X + S(16), kutu.Y + S(18), S(3), S(14));
            TextRenderer.DrawText(g, "YAPAY ZEKÂNIN FOTOĞRAFTA GÖRDÜKLERİ", BaslikFont, new Point(kutu.X + S(26), kutu.Y + S(16)), OrnisTema.GolKoyu);
            TextRenderer.DrawText(g, _metin, MetinFont, new Rectangle(kutu.X + S(20), kutu.Y + S(44), kutu.Width - S(40), kutu.Height - S(52)),
                OrnisTema.Metin, TextFormatFlags.WordBreak);
        }
    }

    /// <summary>Boş ve hata durumu: ortalanmış simge, başlık ve yönlendirici açıklama.</summary>
    private sealed class BosDurum : Control
    {
        private readonly string _baslik, _aciklama;
        private readonly bool _hata;

        public BosDurum(string baslik, string aciklama, bool hata)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            _baslik = baslik;
            _aciklama = aciklama;
            _hata = hata;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? OrnisTema.Zemin);
            int s(int v) => OrnisTema.Olcek(this, v);

            int genislik = Math.Min(Width - s(40), s(420));
            int x = (Width - genislik) / 2, y = Math.Max(s(20), Height / 2 - s(110));

            var daire = new Rectangle(Width / 2 - s(32), y, s(64), s(64));
            using (var zemin = new SolidBrush(_hata ? OrnisTema.HataAcik : OrnisTema.GolAcik))
                g.FillEllipse(zemin, daire);
            using (var kalem = new Pen(_hata ? OrnisTema.Hata : OrnisTema.Gol, s(3)) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round })
            {
                if (_hata)
                {
                    g.DrawLine(kalem, daire.X + s(32), daire.Y + s(18), daire.X + s(32), daire.Y + s(36));
                    g.DrawLine(kalem, daire.X + s(32), daire.Y + s(45), daire.X + s(32), daire.Y + s(46));
                }
                else
                {
                    // Sade dürbün simgesi: iki mercek ve köprü
                    g.DrawEllipse(kalem, daire.X + s(14), daire.Y + s(26), s(14), s(14));
                    g.DrawEllipse(kalem, daire.X + s(36), daire.Y + s(26), s(14), s(14));
                    g.DrawLine(kalem, daire.X + s(28), daire.Y + s(31), daire.X + s(36), daire.Y + s(31));
                    g.DrawLine(kalem, daire.X + s(18), daire.Y + s(26), daire.X + s(22), daire.Y + s(18));
                    g.DrawLine(kalem, daire.X + s(46), daire.Y + s(26), daire.X + s(42), daire.Y + s(18));
                }
            }
            y = daire.Bottom + s(18);

            using var baslikFont = new Font("Segoe UI Semibold", 12F);
            using var aciklamaFont = new Font("Segoe UI", 9.5F);
            TextRenderer.DrawText(g, _baslik, baslikFont, new Rectangle(x, y, genislik, s(26)), OrnisTema.Metin, TextFormatFlags.HorizontalCenter);
            y += s(32);
            TextRenderer.DrawText(g, _aciklama, aciklamaFont, new Rectangle(x, y, genislik, Height - y),
                _hata ? OrnisTema.Hata : OrnisTema.MetinSoluk, TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak);
        }
    }
}
