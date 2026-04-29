using SQLite;

namespace Proiektua.DatuBasea.Ereduak;

/// <summary>
/// Gastuaren kategoria/kontzeptua.
/// Zergatik: gastuak sailkatzeko eta validazioak sinplifikatzeko.
/// </summary>
[Table("GastuKontzeptuak")]
public sealed class GastuKontzeptua
{
    [PrimaryKey]
    public int KategoriaId { get; set; }

    public string Izena { get; set; } = string.Empty;

    public string? Deskribapena { get; set; }

    public string IbilgailuaBeharDu { get; set; } = "Ez";

    public string Estatusa { get; set; } = "Aktibo";
}

