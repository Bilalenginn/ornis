using Ornis.Core.Arayuzler;
using Ornis.Core.Hatalar;
using Ornis.Core.Varliklar;

namespace Ornis.Core.Servisler;

/// <summary>Kaydetme sonucu: kimlik + (varsa) "bu tür bu ayda beklenmiyor" uyarısı.</summary>
public sealed record GozlemKayitSonucu(long GozlemId, string? DonemUyarisi);

/// <summary>
/// Gözlem iş kuralları: kim neyi ekleyebilir, düzenleyebilir, silebilir.
/// Oturumdaki kullanıcıyla kurulur; her işlem o kullanıcı adına yapılır.
/// </summary>
public sealed class GozlemServisi
{
    private readonly IGozlemDeposu _gozlemler;
    private readonly ITurDeposu _turler;
    private readonly OturumKullanicisi _kullanici;

    public GozlemServisi(IGozlemDeposu gozlemler, ITurDeposu turler, OturumKullanicisi kullanici)
    {
        _gozlemler = gozlemler ?? throw new ArgumentNullException(nameof(gozlemler));
        _turler = turler ?? throw new ArgumentNullException(nameof(turler));
        _kullanici = kullanici ?? throw new ArgumentNullException(nameof(kullanici));
    }

    public async Task<GozlemKayitSonucu> EkleAsync(GozlemGirdisi girdi, CancellationToken ct = default)
    {
        var gozlem = Gozlem.YeniOlustur(_kullanici.Id, girdi);   // doğrulama burada
        await _gozlemler.EkleAsync(gozlem, ct);
        return new GozlemKayitSonucu(gozlem.Id, await DonemUyarisiAsync(gozlem, ct));
    }

    public async Task<GozlemKayitSonucu> GuncelleAsync(long gozlemId, GozlemGirdisi girdi, CancellationToken ct = default)
    {
        var gozlem = await SahipliGozlemiGetirAsync(gozlemId, ct);
        gozlem.Degistir(girdi);
        await _gozlemler.GuncelleAsync(gozlem, ct);
        return new GozlemKayitSonucu(gozlem.Id, await DonemUyarisiAsync(gozlem, ct));
    }

    public async Task SilAsync(long gozlemId, CancellationToken ct = default)
    {
        await SahipliGozlemiGetirAsync(gozlemId, ct);
        if (!await _gozlemler.SilAsync(gozlemId, ct))
            throw new OrnisHatasi("Gözlem silinemedi; başka bir oturumda silinmiş olabilir.");
    }

    public Task<Gozlem?> GetirAsync(long gozlemId, CancellationToken ct = default) =>
        _gozlemler.GetirAsync(gozlemId, ct);

    /// <summary>"Geçmiş gözlemlerim" ekranı.</summary>
    public Task<IReadOnlyList<GozlemListeOgesi>> GecmisGozlemlerimAsync(CancellationToken ct = default) =>
        _gozlemler.KullanicininGozlemleriAsync(_kullanici.Id, ct);

    /// <summary>Yönetici herkesinkini, gözlemci sadece kendisininkini görür.</summary>
    public Task<IReadOnlyList<GozlemListeOgesi>> TumGozlemlerAsync(CancellationToken ct = default) =>
        _kullanici.AdminMi
            ? _gozlemler.TumGozlemlerAsync(ct)
            : _gozlemler.KullanicininGozlemleriAsync(_kullanici.Id, ct);

    public Task<IReadOnlyList<DonemDisiGozlem>> DonemDisiGozlemlerAsync(CancellationToken ct = default) =>
        _gozlemler.DonemDisiGozlemlerAsync(_kullanici.AdminMi ? null : _kullanici.Id, ct);

    public Task<IReadOnlyList<YillikGorulme>> YillikGorulmelerAsync(int? turId = null, CancellationToken ct = default) =>
        _gozlemler.YillikIlkSonGorulmeAsync(turId, ct);

    // Gözlem yoksa ya da başkasınınsa (ve kullanıcı yönetici değilse) hata.
    private async Task<Gozlem> SahipliGozlemiGetirAsync(long gozlemId, CancellationToken ct)
    {
        var gozlem = await _gozlemler.GetirAsync(gozlemId, ct)
                     ?? throw new OrnisHatasi("Gözlem bulunamadı.");
        if (gozlem.KullaniciId != _kullanici.Id && !_kullanici.AdminMi)
            throw new YetkiHatasi("Sadece kendi gözlemlerinizi değiştirebilir veya silebilirsiniz.");
        return gozlem;
    }

    // Kayıt yine de yapılır; olağandışı kayıt bilimsel olarak değerli olabilir.
    private async Task<string?> DonemUyarisiAsync(Gozlem gozlem, CancellationToken ct)
    {
        var donemler = await _turler.DonemleriGetirAsync(gozlem.TurId, ct);
        if (donemler.Count == 0)
            return null;   // yerli tür ya da dönem bilgisi yok: değerlendirilmez

        int ay = gozlem.GozlemZamani.ToLocalTime().Month;
        if (donemler.Any(d => d.AyIcindeMi(ay)))
            return null;

        string beklenen = string.Join(", ", donemler.Select(d => d.ToString()));
        return $"Bu tür {TurDonemi.AyAdi(ay)} ayında havzada beklenmiyor ({beklenen}). " +
               "Kayıt yapıldı ve olağandışı gözlemler listesine eklendi; tür tanımını bir kez daha kontrol edin.";
    }
}
