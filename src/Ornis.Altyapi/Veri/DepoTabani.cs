using Npgsql;

namespace Ornis.Altyapi.Veri;

/// <summary>
/// Tüm depoların ortak atası (kalıtım). Bağlantı açma, komut çalıştırma,
/// okuyucuyu nesneye çevirme gibi tekrar eden ADO.NET kodu burada; alt
/// sınıflar sadece SQL'i ve satır -> nesne eşlemesini yazar.
///
/// NpgsqlDataSource bağlantı havuzunu (connection pool) yönetir: her
/// sorguda bağlantı "açılır", aslında havuzdan alınır ve geri verilir.
/// </summary>
public abstract class DepoTabani
{
    private readonly NpgsqlDataSource _veriKaynagi;

    protected DepoTabani(NpgsqlDataSource veriKaynagi)
    {
        _veriKaynagi = veriKaynagi ?? throw new ArgumentNullException(nameof(veriKaynagi));
    }

    /// <summary>SELECT çalıştırır, her satırı <paramref name="esle"/> ile nesneye çevirir.</summary>
    protected async Task<List<T>> ListeOkuAsync<T>(string sql, Func<NpgsqlDataReader, T> esle,
        Action<NpgsqlParameterCollection>? parametreler = null, CancellationToken ct = default)
    {
        await using var komut = _veriKaynagi.CreateCommand(sql);
        parametreler?.Invoke(komut.Parameters);

        await using var okuyucu = await komut.ExecuteReaderAsync(ct);
        var liste = new List<T>();
        while (await okuyucu.ReadAsync(ct))
            liste.Add(esle(okuyucu));
        return liste;
    }

    /// <summary>Tek satır bekleyen SELECT. Satır yoksa null.</summary>
    protected async Task<T?> TekOkuAsync<T>(string sql, Func<NpgsqlDataReader, T> esle,
        Action<NpgsqlParameterCollection>? parametreler = null, CancellationToken ct = default) where T : class
    {
        var liste = await ListeOkuAsync(sql, esle, parametreler, ct);
        return liste.Count == 0 ? null : liste[0];
    }

    /// <summary>INSERT/UPDATE/DELETE çalıştırır, etkilenen satır sayısını döndürür.</summary>
    protected async Task<int> CalistirAsync(string sql,
        Action<NpgsqlParameterCollection>? parametreler = null, CancellationToken ct = default)
    {
        await using var komut = _veriKaynagi.CreateCommand(sql);
        parametreler?.Invoke(komut.Parameters);
        return await komut.ExecuteNonQueryAsync(ct);
    }

    /// <summary>Tek değer döndüren sorgu (COUNT, EXISTS, INSERT ... RETURNING id).</summary>
    protected async Task<T> TekDegerAsync<T>(string sql,
        Action<NpgsqlParameterCollection>? parametreler = null, CancellationToken ct = default)
    {
        await using var komut = _veriKaynagi.CreateCommand(sql);
        parametreler?.Invoke(komut.Parameters);
        object? sonuc = await komut.ExecuteScalarAsync(ct);
        if (sonuc is null || sonuc is DBNull)
            throw new InvalidOperationException("Sorgu değer döndürmedi: " + sql);
        return (T)Convert.ChangeType(sonuc, typeof(T));
    }

    // ---- Okuyucu yardımcıları: NULL kolonları güvenle okumak için ----

    protected static string? MetinVeyaNull(NpgsqlDataReader r, string kolon)
    {
        int i = r.GetOrdinal(kolon);
        return r.IsDBNull(i) ? null : r.GetString(i);
    }

    protected static short? KisaSayiVeyaNull(NpgsqlDataReader r, string kolon)
    {
        int i = r.GetOrdinal(kolon);
        return r.IsDBNull(i) ? null : r.GetInt16(i);
    }

    protected static int? SayiVeyaNull(NpgsqlDataReader r, string kolon)
    {
        int i = r.GetOrdinal(kolon);
        return r.IsDBNull(i) ? null : r.GetInt32(i);
    }

    /// <summary>
    /// timestamptz kolonu. Npgsql bunu UTC olarak verir; ekranda yerel saat
    /// gösterilsin diye yerel saate çeviriyoruz.
    /// </summary>
    protected static DateTimeOffset ZamanOku(NpgsqlDataReader r, string kolon) =>
        r.GetFieldValue<DateTimeOffset>(r.GetOrdinal(kolon)).ToLocalTime();

    protected static DateTimeOffset? ZamanVeyaNull(NpgsqlDataReader r, string kolon)
    {
        int i = r.GetOrdinal(kolon);
        return r.IsDBNull(i) ? null : r.GetFieldValue<DateTimeOffset>(i).ToLocalTime();
    }

    /// <summary>Grid'e bağlanacak DateTime (yerel saat).</summary>
    protected static DateTime YerelZamanOku(NpgsqlDataReader r, string kolon) =>
        ZamanOku(r, kolon).LocalDateTime;

    /// <summary>
    /// Npgsql timestamptz'ye sadece UTC (offset 0) DateTimeOffset yazar;
    /// +03:00'lü değer gönderirsek hata verir. Yazmadan önce çeviriyoruz.
    /// </summary>
    protected static DateTimeOffset Utc(DateTimeOffset zaman) => zaman.ToUniversalTime();

    /// <summary>C# null'ı SQL NULL'a çevirir (AddWithValue null kabul etmez).</summary>
    protected static object DbDeger(object? deger) => deger ?? DBNull.Value;
}
