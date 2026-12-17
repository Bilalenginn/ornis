using Ornis.Core.Arayuzler;

namespace Ornis.Altyapi.Guvenlik;

/// <summary>
/// BCrypt ile şifre hash'leme. BCrypt her hash için rastgele salt üretir ve
/// salt'ı hash metninin içine yazar ("$2a$11$<salt><hash>"), ayrı kolon gerekmez.
/// İş faktörü (11) her artışta süreyi ikiye katlar: kaba kuvvet saldırısını yavaşlatır.
/// </summary>
public sealed class BCryptSifreHashleyici : ISifreHashleyici
{
    private readonly int _isFaktoru;

    public BCryptSifreHashleyici(int isFaktoru = 11)
    {
        if (isFaktoru is < 10 or > 14)
            throw new ArgumentOutOfRangeException(nameof(isFaktoru), "İş faktörü 10-14 arasında olmalı.");
        _isFaktoru = isFaktoru;
    }

    public string Hashle(string sifre) => BCrypt.Net.BCrypt.HashPassword(sifre, _isFaktoru);

    public bool Dogrula(string sifre, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(sifre, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            // Veritabanında bozuk/sahte hash varsa (ör. test verisi) giriş reddedilir, uygulama çökmez.
            return false;
        }
    }
}
