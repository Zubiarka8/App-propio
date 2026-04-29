using SQLite;

namespace Proiektua.DatuBasea.Ereduak;

/// <summary>
/// Bidaia-txosten bateko gastu-lerroa.
/// Zergatik: gastu bakoitzaren xehetasunak gordetzeko.
/// </summary>
[Table("GastuLerroak")]
public sealed class GastuLerroa
{
    [PrimaryKey]
    public string GastuId { get; set; } = string.Empty;

    // BidaiaTxostenak taularekiko FK.
    [Indexed]
    public string TxostenId { get; set; } = string.Empty;

    // GastuKontzeptuak taularekiko FK.
    [Indexed]
    public int KategoriaId { get; set; }

    public string GastuData { get; set; } = string.Empty;

    public string? GarraioBidea { get; set; }

    public double Zenbatekoa_Guztira { get; set; } = 0;

    public int Kilometroak { get; set; } = 0;

    public string? TicketArgazkiBidea { get; set; }

    public string? Oharrak { get; set; }

    public int? KontzeptuId { get; set; }
}

