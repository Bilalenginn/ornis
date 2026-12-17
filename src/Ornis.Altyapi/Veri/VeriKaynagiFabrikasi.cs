using Npgsql;

namespace Ornis.Altyapi.Veri;

public static class VeriKaynagiFabrikasi
{
    /// <summary>
    /// Bağlantı metninden NpgsqlDataSource kurar. "Search Path=ornis" eklenir,
    /// böylece SQL'lerde her tabloya "ornis." yazmak gerekmez.
    /// </summary>
    public static NpgsqlDataSource Olustur(string baglantiMetni)
    {
        if (string.IsNullOrWhiteSpace(baglantiMetni))
            throw new ArgumentException("Bağlantı metni boş.", nameof(baglantiMetni));

        var kurucu = new NpgsqlConnectionStringBuilder(baglantiMetni);
        if (string.IsNullOrEmpty(kurucu.SearchPath))
            kurucu.SearchPath = "ornis";

        return NpgsqlDataSource.Create(kurucu.ConnectionString);
    }
}
