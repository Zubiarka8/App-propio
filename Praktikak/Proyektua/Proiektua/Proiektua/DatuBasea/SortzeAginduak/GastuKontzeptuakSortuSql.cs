namespace Proiektua.DatuBasea.SortzeAginduak;

/// <summary>
/// GastuKontzeptuak taula sortzeko SQL-a.
/// </summary>
public static class GastuKontzeptuakSortuSql
{
    public static string Sql =>
        """
        CREATE TABLE IF NOT EXISTS GastuKontzeptuak (
            KategoriaId INTEGER NOT NULL PRIMARY KEY,
            Izena TEXT NOT NULL,
            Deskribapena TEXT,
            IbilgailuaBeharDu TEXT NOT NULL DEFAULT 'Ez',
            Estatusa TEXT NOT NULL DEFAULT 'Aktibo'
        );
        """;
}

