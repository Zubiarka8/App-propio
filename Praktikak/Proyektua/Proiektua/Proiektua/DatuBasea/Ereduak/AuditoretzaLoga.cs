using SQLite;

namespace Proiektua.DatuBasea.Ereduak;

/// <summary>
/// Auditoretza-ekintzen erregistroa.
/// Zergatik: aldaketak eta ekintzak trazagarriak izateko.
/// </summary>
[Table("AuditoretzaLoga")]
public sealed class AuditoretzaLoga
{
    [PrimaryKey, AutoIncrement]
    public int LogId { get; set; }

    public string? EntitateId { get; set; }

    // Erabiltzaileak taularekiko FK.
    [Indexed]
    public string? ErabiltzaileId { get; set; }

    public string Ekintza { get; set; } = string.Empty;

    public string DataOrdua { get; set; } = string.Empty;

    public string? Deskribapena { get; set; }

    public string? IP_Helbidea { get; set; }
}

