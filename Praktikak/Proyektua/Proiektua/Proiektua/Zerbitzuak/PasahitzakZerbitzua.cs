using System.Security.Cryptography;
using System.Text;

namespace Proiektua.Zerbitzuak;

/// <summary>
/// Pasahitzak hash eta egiaztatzeko laguntza.
/// Zergatik: pasahitza ez gordetzeko testu lauan, baizik eta PBKDF2 bidez.
/// </summary>
public sealed class PasahitzakZerbitzua
{
    private const int GatzaTamainaByte = 16;
    private const int HashTamainaByte = 32;
    private const int IterazioakLehenetsia = 120_000;

    public bool PasahitzaBaliozkoaDa(string? pasahitza)
    {
        if (string.IsNullOrWhiteSpace(pasahitza)) return false;

        string garbia = pasahitza.Trim();
        if (garbia.Length < 8) return false;

        bool baduLetra = false;
        bool baduZenbakia = false;

        foreach (char karakterea in garbia)
        {
            if (char.IsLetter(karakterea)) baduLetra = true;
            else if (char.IsDigit(karakterea)) baduZenbakia = true;
        }

        return baduLetra && baduZenbakia;
    }

    public (string HashBase64, string GatzaBase64, int Iterazioak) SortuHash(string pasahitza)
    {
        if (!PasahitzaBaliozkoaDa(pasahitza)) throw new ArgumentException("Pasahitza ez da baliozkoa.", nameof(pasahitza));

        byte[] gatza = RandomNumberGenerator.GetBytes(GatzaTamainaByte);
        byte[] hash = KalkulatuHash(pasahitza, gatza, IterazioakLehenetsia);

        return (Convert.ToBase64String(hash), Convert.ToBase64String(gatza), IterazioakLehenetsia);
    }

    public bool EgiaztatuPasahitza(
        string pasahitza,
        string? hashBase64,
        string? gatzaBase64,
        int? iterazioak)
    {
        if (string.IsNullOrWhiteSpace(pasahitza)) return false;
        if (string.IsNullOrWhiteSpace(hashBase64)) return false;
        if (string.IsNullOrWhiteSpace(gatzaBase64)) return false;
        if (iterazioak is null || iterazioak <= 0) return false;

        byte[] esperoDenHash;
        byte[] gatza;
        try
        {
            esperoDenHash = Convert.FromBase64String(hashBase64);
            gatza = Convert.FromBase64String(gatzaBase64);
        }
        catch
        {
            return false;
        }

        byte[] kalkulatua = KalkulatuHash(pasahitza, gatza, iterazioak.Value);
        return CryptographicOperations.FixedTimeEquals(kalkulatua, esperoDenHash);
    }

    private static byte[] KalkulatuHash(string pasahitza, byte[] gatza, int iterazioak)
    {
        byte[] pasahitzaBytes = Encoding.UTF8.GetBytes(pasahitza);
        using var pbkdf2 = new Rfc2898DeriveBytes(pasahitzaBytes, gatza, iterazioak, HashAlgorithmName.SHA256);
        return pbkdf2.GetBytes(HashTamainaByte);
    }
}

