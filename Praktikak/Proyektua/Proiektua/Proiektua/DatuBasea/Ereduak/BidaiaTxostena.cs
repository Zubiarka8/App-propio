using SQLite;

namespace Proiektua.DatuBasea.Ereduak;

/// <summary>
/// Bidaia-txostenaren goiburua.
/// Zergatik: bidaia bateko gastu guztiak multzokatzeko.
/// </summary>
[Table("BidaiaTxostenak")]
public sealed class BidaiaTxostena
{
    [PrimaryKey]
    public string TxostenId { get; set; } = string.Empty;

    // Erabiltzaileak taularekiko FK.
    [Indexed]
    public string ErabiltzaileId { get; set; } = string.Empty;

    public string? LangileDNI { get; set; }

    public string? Saila { get; set; }

    public string? Helmuga { get; set; }

    public string? BidaiaHelburua { get; set; }

    public string HasieraData { get; set; } = string.Empty;

    public string AmaieraData { get; set; } = string.Empty;

    public int PertsonaKopurua { get; set; } = 1;

    public double JasoAurrerakina { get; set; } = 0;

    public string Egoera { get; set; } = "Zirriborroa";

    public string MonetaKodea { get; set; } = "EUR";

    public string SorkuntzaData { get; set; } = string.Empty;

    public string? AzkenEguneraketa { get; set; }

    public string? DataAprobazioa { get; set; }
}

