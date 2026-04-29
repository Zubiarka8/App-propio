namespace Proiektua.DatuBasea.SortzeAginduak;

/// <summary>
/// AuditoretzaLoga taula sortzeko SQL-a.
/// </summary>
public static class AuditoretzaLogaSortuSql
{
    public static string Sql =>
        """
        CREATE TABLE IF NOT EXISTS AuditoretzaLoga (
            LogId INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
            EntitateId TEXT,
            ErabiltzaileId TEXT,
            Ekintza TEXT NOT NULL,
            DataOrdua TEXT NOT NULL,
            Deskribapena TEXT,
            IP_Helbidea TEXT,
            FOREIGN KEY (ErabiltzaileId) REFERENCES Erabiltzaileak(ErabiltzaileId) ON DELETE SET NULL ON UPDATE CASCADE
        );
        """;
}

