namespace Proiektua.DatuBasea.SortzeAginduak;

/// <summary>
/// GastuLerroak taula sortzeko SQL-a.
/// </summary>
public static class GastuLerroakSortuSql
{
    public static string Sql =>
        """
        CREATE TABLE IF NOT EXISTS GastuLerroak (
            GastuId TEXT NOT NULL PRIMARY KEY,
            TxostenId TEXT NOT NULL,
            KategoriaId INTEGER NOT NULL,
            GastuData TEXT NOT NULL,
            GarraioBidea TEXT,
            Zenbatekoa_Guztira REAL NOT NULL DEFAULT 0,
            Kilometroak INTEGER NOT NULL DEFAULT 0,
            TicketArgazkiBidea TEXT,
            Oharrak TEXT,
            KontzeptuId INTEGER,
            FOREIGN KEY (TxostenId) REFERENCES BidaiaTxostenak(TxostenId) ON DELETE CASCADE ON UPDATE CASCADE,
            FOREIGN KEY (KategoriaId) REFERENCES GastuKontzeptuak(KategoriaId) ON DELETE RESTRICT ON UPDATE CASCADE
        );
        """;
}

