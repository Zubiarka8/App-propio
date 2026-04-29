namespace Proiektua.Zerbitzuak;

/// <summary>
/// Aplikazioaren saioa (erabiltzaile aktiboa) kudeatzen du gailuan.
/// Zergatik: DB eskema aldatu gabe, erabiltzaile bakoitzaren datuak isolatzeko.
/// </summary>
public sealed class SaioaZerbitzua
{
    private const string ErabiltzaileIdGakoa = "Saioa.ErabiltzaileId";

    public string? EskatuErabiltzaileId()
    {
        string balioa = Preferences.Default.Get(ErabiltzaileIdGakoa, string.Empty);
        return string.IsNullOrWhiteSpace(balioa) ? null : balioa;
    }

    public bool BadagoSaioa() => !string.IsNullOrWhiteSpace(EskatuErabiltzaileId());

    public void EzarriErabiltzaileId(string erabiltzaileId)
    {
        if (string.IsNullOrWhiteSpace(erabiltzaileId))
        {
            Preferences.Default.Remove(ErabiltzaileIdGakoa);
            return;
        }

        Preferences.Default.Set(ErabiltzaileIdGakoa, erabiltzaileId);
    }

    public void ItxiSaioa()
    {
        Preferences.Default.Remove(ErabiltzaileIdGakoa);
    }
}

