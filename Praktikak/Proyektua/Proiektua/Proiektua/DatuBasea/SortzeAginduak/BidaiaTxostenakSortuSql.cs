namespace Proiektua.DatuBasea.SortzeAginduak;

/// <summary>
/// BidaiaTxostenak taula sortzeko SQL-a.
/// </summary>
public static class BidaiaTxostenakSortuSql
{
    public static string Sql =>
        """
        CREATE TABLE IF NOT EXISTS BidaiaTxostenak (
            TxostenId TEXT NOT NULL PRIMARY KEY,
            ErabiltzaileId TEXT NOT NULL,
            LangileDNI TEXT,
            Saila TEXT,
            Helmuga TEXT,
            BidaiaHelburua TEXT,
            HasieraData TEXT NOT NULL,
            AmaieraData TEXT NOT NULL,
            PertsonaKopurua INTEGER NOT NULL DEFAULT 1,
            JasoAurrerakina REAL NOT NULL DEFAULT 0,
            Egoera TEXT NOT NULL DEFAULT 'Zirriborroa',
            MonetaKodea TEXT NOT NULL DEFAULT 'EUR',
            SorkuntzaData TEXT NOT NULL,
            AzkenEguneraketa TEXT,
            DataAprobazioa TEXT,
            FOREIGN KEY (ErabiltzaileId) REFERENCES Erabiltzaileak(ErabiltzaileId) ON DELETE RESTRICT ON UPDATE CASCADE
        );
        """;
}

