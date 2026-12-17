using Npgsql;
using Ornis.Core.Arayuzler;
using Ornis.Core.Varliklar;

namespace Ornis.Altyapi.Veri;

public sealed class KullaniciDeposu : DepoTabani, IKullaniciDeposu
{
    public KullaniciDeposu(NpgsqlDataSource veriKaynagi) : base(veriKaynagi) { }

    // Tüm sorgular parametreli (@ad): kullanıcı girdisi SQL metnine HİÇ
    // eklenmez, bu yüzden SQL injection mümkün değil.

    public Task<Kullanici?> KullaniciAdiylaGetirAsync(string kullaniciAdi, CancellationToken ct = default) =>
        TekOkuAsync(
            """
            SELECT kullanici_id, kullanici_adi, eposta, ad_soyad, sifre_hash, rol, aktif,
                   basarisiz_giris, son_giris_zamani, olusturma_zamani
            FROM kullanicilar
            WHERE lower(kullanici_adi) = lower(@ad)
            """,
            Esle,
            p => p.AddWithValue("ad", kullaniciAdi), ct);

    public Task<bool> KullaniciAdiVarMiAsync(string kullaniciAdi, CancellationToken ct = default) =>
        TekDegerAsync<bool>(
            "SELECT EXISTS (SELECT 1 FROM kullanicilar WHERE lower(kullanici_adi) = lower(@ad))",
            p => p.AddWithValue("ad", kullaniciAdi), ct);

    public Task<bool> EpostaVarMiAsync(string eposta, CancellationToken ct = default) =>
        TekDegerAsync<bool>(
            "SELECT EXISTS (SELECT 1 FROM kullanicilar WHERE lower(eposta) = lower(@eposta))",
            p => p.AddWithValue("eposta", eposta), ct);

    public Task<int> KullaniciSayisiAsync(CancellationToken ct = default) =>
        TekDegerAsync<int>("SELECT count(*) FROM kullanicilar", ct: ct);

    public Task<int> EkleAsync(string kullaniciAdi, string eposta, string adSoyad, string sifreHash,
        KullaniciRolu rol, CancellationToken ct = default) =>
        TekDegerAsync<int>(
            """
            INSERT INTO kullanicilar (kullanici_adi, eposta, ad_soyad, sifre_hash, rol)
            VALUES (@ad, @eposta, @adSoyad, @hash, @rol)
            RETURNING kullanici_id
            """,
            p =>
            {
                p.AddWithValue("ad", kullaniciAdi);
                p.AddWithValue("eposta", eposta);
                p.AddWithValue("adSoyad", adSoyad);
                p.AddWithValue("hash", sifreHash);
                p.AddWithValue("rol", RolKodu(rol));
            }, ct);

    public Task BasariliGirisKaydetAsync(int kullaniciId, CancellationToken ct = default) =>
        CalistirAsync(
            "UPDATE kullanicilar SET basarisiz_giris = 0, son_giris_zamani = now() WHERE kullanici_id = @id",
            p => p.AddWithValue("id", kullaniciId), ct);

    public Task<int> BasarisizGirisKaydetAsync(int kullaniciId, CancellationToken ct = default) =>
        TekDegerAsync<int>(
            """
            UPDATE kullanicilar SET basarisiz_giris = basarisiz_giris + 1
            WHERE kullanici_id = @id
            RETURNING basarisiz_giris
            """,
            p => p.AddWithValue("id", kullaniciId), ct);

    public async Task<IReadOnlyList<KullaniciOzeti>> TumunuListeleAsync(CancellationToken ct = default) =>
        await ListeOkuAsync(
            """
            SELECT k.kullanici_id, k.kullanici_adi, k.ad_soyad, k.eposta, k.rol, k.aktif,
                   k.basarisiz_giris, k.son_giris_zamani,
                   (SELECT count(*) FROM gozlemler g WHERE g.kullanici_id = k.kullanici_id) AS gozlem_sayisi
            FROM kullanicilar k
            ORDER BY k.kullanici_adi
            """,
            r => new KullaniciOzeti
            {
                Id = r.GetInt32(r.GetOrdinal("kullanici_id")),
                KullaniciAdi = r.GetString(r.GetOrdinal("kullanici_adi")),
                AdSoyad = r.GetString(r.GetOrdinal("ad_soyad")),
                Eposta = r.GetString(r.GetOrdinal("eposta")),
                Rol = RolCevir(r.GetString(r.GetOrdinal("rol"))),
                Aktif = r.GetBoolean(r.GetOrdinal("aktif")),
                BasarisizGiris = r.GetInt16(r.GetOrdinal("basarisiz_giris")),
                SonGiris = ZamanVeyaNull(r, "son_giris_zamani")?.LocalDateTime,
                GozlemSayisi = (int)r.GetInt64(r.GetOrdinal("gozlem_sayisi"))
            }, ct: ct);

    public Task KilidiAcAsync(int kullaniciId, CancellationToken ct = default) =>
        CalistirAsync("UPDATE kullanicilar SET basarisiz_giris = 0 WHERE kullanici_id = @id",
            p => p.AddWithValue("id", kullaniciId), ct);

    public Task AktiflikAyarlaAsync(int kullaniciId, bool aktif, CancellationToken ct = default) =>
        CalistirAsync("UPDATE kullanicilar SET aktif = @aktif WHERE kullanici_id = @id",
            p =>
            {
                p.AddWithValue("aktif", aktif);
                p.AddWithValue("id", kullaniciId);
            }, ct);

    private static Kullanici Esle(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("kullanici_id")),
        KullaniciAdi = r.GetString(r.GetOrdinal("kullanici_adi")),
        Eposta = r.GetString(r.GetOrdinal("eposta")),
        AdSoyad = r.GetString(r.GetOrdinal("ad_soyad")),
        SifreHash = r.GetString(r.GetOrdinal("sifre_hash")),
        Rol = RolCevir(r.GetString(r.GetOrdinal("rol"))),
        Aktif = r.GetBoolean(r.GetOrdinal("aktif")),
        BasarisizGiris = r.GetInt16(r.GetOrdinal("basarisiz_giris")),
        SonGirisZamani = ZamanVeyaNull(r, "son_giris_zamani"),
        OlusturmaZamani = ZamanOku(r, "olusturma_zamani")
    };

    private static string RolKodu(KullaniciRolu rol) => rol == KullaniciRolu.Admin ? "admin" : "gozlemci";

    private static KullaniciRolu RolCevir(string kod) => kod == "admin" ? KullaniciRolu.Admin : KullaniciRolu.Gozlemci;
}
