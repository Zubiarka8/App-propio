using SQLite;

namespace Proiektua.DatuBasea.Ereduak;

/// <summary>
/// Erabiltzaile baten erregistroa.
/// Zergatik: autentifikazioa eta baimenak DBn gordetzeko.
/// </summary>
[Table("Erabiltzaileak")]
public sealed class Erabiltzailea
{
    [PrimaryKey]
    public string ErabiltzaileId { get; set; } = string.Empty;

    public string Izena { get; set; } = string.Empty;

    public string? Abizena { get; set; }

    public string? Abizena2 { get; set; }

    public string? DNI { get; set; }

    public string? HelbideElektronikoa { get; set; }

    public string? Kargoa { get; set; }

    public string? Rola { get; set; }

    public string SorkuntzaData { get; set; } = string.Empty;

    public string? PasahitzHash { get; set; }

    public string? PasahitzGatza { get; set; }

    public int? PasahitzIterazioak { get; set; }

    public string? PasahitzaAldatuAzkena { get; set; }
}

