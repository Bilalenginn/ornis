using Ornis.Core.Varliklar;

namespace Ornis.Core.Arayuzler;

// Depo (repository) arayüzleri. Servisler ve formlar SADECE bu arayüzleri
// bilir; PostgreSQL'i bilen tek yer Ornis.Altyapi. Yarın veritabanı
// değişse (ya da testte sahte depo kullanılsa) servis kodu değişmez:
// bağımlılığı tersine çevirme (Dependency Inversion).

public interface IKullaniciDeposu
{
    Task<Kullanici?> KullaniciAdiylaGetirAsync(string kullaniciAdi, CancellationToken ct = default);
    Task<bool> KullaniciAdiVarMiAsync(string kullaniciAdi, CancellationToken ct = default);
    Task<bool> EpostaVarMiAsync(string eposta, CancellationToken ct = default);
    Task<int> KullaniciSayisiAsync(CancellationToken ct = default);

    /// <summary>Yeni kullanıcı ekler, veritabanının verdiği kimliği döndürür.</summary>
    Task<int> EkleAsync(string kullaniciAdi, string eposta, string adSoyad, string sifreHash,
        KullaniciRolu rol, CancellationToken ct = default);

    Task BasariliGirisKaydetAsync(int kullaniciId, CancellationToken ct = default);

    /// <summary>Hatalı deneme sayacını bir artırır, yeni değeri döndürür.</summary>
    Task<int> BasarisizGirisKaydetAsync(int kullaniciId, CancellationToken ct = default);

    // Yönetici işlemleri
    Task<IReadOnlyList<KullaniciOzeti>> TumunuListeleAsync(CancellationToken ct = default);
    Task KilidiAcAsync(int kullaniciId, CancellationToken ct = default);
    Task AktiflikAyarlaAsync(int kullaniciId, bool aktif, CancellationToken ct = default);
}

public interface ITurDeposu
{
    Task<IReadOnlyList<Tur>> TumunuGetirAsync(bool sadeceAktif = true, CancellationToken ct = default);
    Task<Tur?> GetirAsync(int turId, CancellationToken ct = default);
    Task<IReadOnlyList<TurDonemi>> DonemleriGetirAsync(int turId, CancellationToken ct = default);

    /// <summary>Tüm türlerin dönemleri tek sorguda (yapay zekâ istemi için).</summary>
    Task<IReadOnlyList<TurDonemi>> TumDonemleriGetirAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Familya>> FamilyalariGetirAsync(CancellationToken ct = default);
    Task<IReadOnlyList<KodAd>> KorumaDurumlariniGetirAsync(CancellationToken ct = default);
}

public interface IGozlemNoktasiDeposu
{
    /// <summary>Onaylı noktalar + bu kullanıcının eklediği (henüz onaysız) noktalar.</summary>
    Task<IReadOnlyList<GozlemNoktasi>> KullanilabilirleriGetirAsync(int kullaniciId, CancellationToken ct = default);
    Task<IReadOnlyList<GozlemNoktasi>> OnayBekleyenleriGetirAsync(CancellationToken ct = default);
    Task<int> EkleAsync(GozlemNoktasi nokta, CancellationToken ct = default);
    Task OnaylaAsync(int noktaId, CancellationToken ct = default);
    Task<IReadOnlyList<Habitat>> HabitatlariGetirAsync(CancellationToken ct = default);
}

public interface IGozlemDeposu
{
    Task<Gozlem?> GetirAsync(long gozlemId, CancellationToken ct = default);

    /// <summary>Yeni gözlemi yazar ve nesneye veritabanı kimliğini atar.</summary>
    Task EkleAsync(Gozlem gozlem, CancellationToken ct = default);
    Task GuncelleAsync(Gozlem gozlem, CancellationToken ct = default);
    Task<bool> SilAsync(long gozlemId, CancellationToken ct = default);

    Task<IReadOnlyList<GozlemListeOgesi>> KullanicininGozlemleriAsync(int kullaniciId, CancellationToken ct = default);
    Task<IReadOnlyList<GozlemListeOgesi>> TumGozlemlerAsync(CancellationToken ct = default);
    Task<IReadOnlyList<DonemDisiGozlem>> DonemDisiGozlemlerAsync(int? kullaniciId, CancellationToken ct = default);
    Task<IReadOnlyList<YillikGorulme>> YillikIlkSonGorulmeAsync(int? turId, CancellationToken ct = default);
}
