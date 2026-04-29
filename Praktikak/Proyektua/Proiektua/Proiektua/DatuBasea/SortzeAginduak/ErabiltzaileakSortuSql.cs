namespace Proiektua.DatuBasea.SortzeAginduak;

/// <summary>
/// Erabiltzaileak taula sortzeko SQL-a.
/// </summary>
public static class ErabiltzaileakSortuSql
{
    public static string Sql =>
        """
        CREATE TABLE IF NOT EXISTS Erabiltzaileak (
            ErabiltzaileId TEXT NOT NULL PRIMARY KEY,
            Izena TEXT NOT NULL,
            Abizena TEXT,
            Abizena2 TEXT,
            DNI TEXT,
            HelbideElektronikoa TEXT,
            Kargoa TEXT,
            Rola TEXT,
            SorkuntzaData TEXT NOT NULL,
            PasahitzHash TEXT,
            PasahitzGatza TEXT,
            PasahitzIterazioak INTEGER,
            PasahitzaAldatuAzkena TEXT
        );
        """;
}

