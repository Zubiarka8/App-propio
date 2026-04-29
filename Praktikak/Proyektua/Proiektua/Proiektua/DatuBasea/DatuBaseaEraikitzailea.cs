using Microsoft.Data.Sqlite;
using System.Diagnostics;
using Proiektua.DatuBasea.SortzeAginduak;

namespace Proiektua.DatuBasea;

/// <summary>
/// SQLite datu-basearen taulak, gako primarioak eta atzerriko gakoak sortzen ditu.
/// Zergatik: aplikazioa martxan jartzean eskema egonkor bat edukitzea.
/// </summary>
public static class DatuBaseaEraikitzailea
{
    private static readonly IReadOnlyList<(string Izena, string MotaSql)> ErabiltzaileakZutabeBerriak =
    [
        ("PasahitzHash", "TEXT"),
        ("PasahitzGatza", "TEXT"),
        ("PasahitzIterazioak", "INTEGER"),
        ("PasahitzaAldatuAzkena", "TEXT")
    ];

    /// <summary>
    /// Datu-basearen fitxategi osoaren bidea itzultzen du.
    /// Lehenetsia: aplikazioaren karpetaren barruan (proiektuan/banaketan).
    /// Oharra: idazteko baimenik ez badago, AppData karpetara egiten du fallback.
    /// </summary>
    public static string EskatuDbFitxategiarenBidea()
    {
        string fitxategiIzena = "BidaiaGastuak.sqlite3";

        // Garapenean (dotnet run), helburua proiektuaren Resources/Raw barruan sortzea da.
        // Plataformetan (Android/iOS), karpeta hori normalean irakurtzeko bakarrik denez,
        // AppData-ra egiten da fallback.
        string lehenAukera = EskatuResourcesRawKarpetaEdoHutsa();
        if (!string.IsNullOrWhiteSpace(lehenAukera) && SaiatuKarpetaIdazgarria(lehenAukera))
        {
            return Path.Combine(lehenAukera, fitxategiIzena);
        }

        string bigarrenAukera = Path.Combine(FileSystem.AppDataDirectory, "DatuBasea");
        SaiatuKarpetaIdazgarria(bigarrenAukera);
        return Path.Combine(bigarrenAukera, fitxategiIzena);
    }

    /// <summary>
    /// Proiektuaren `Resources/Raw` karpeta kalkulatzen saiatzen da.
    /// Helburua: garapenean DB fitxategia han sortzea.
    /// </summary>
    private static string EskatuResourcesRawKarpetaEdoHutsa()
    {
        try
        {
            // Normalean `dotnet run`-en lan-direktorioa proiektuaren erroa izaten da.
            string unekoDirektorioa = Directory.GetCurrentDirectory();
            string bidea = Path.Combine(unekoDirektorioa, "Resources", "Raw");
            return bidea;
        }
        catch
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// Hautatutako karpeta sortzen saiatzen da eta idazgarria dela egiaztatzen du.
    /// </summary>
    private static bool SaiatuKarpetaIdazgarria(string karpetaBidea)
    {
        try
        {
            Directory.CreateDirectory(karpetaBidea);

            string probaFitxategia = Path.Combine(karpetaBidea, ".idazketa-proba.tmp");
            File.WriteAllText(probaFitxategia, "ok");
            File.Delete(probaFitxategia);

            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Konexioa ireki, atzerriko gakoak gaitu eta taulak sortu gabe badaude.
    /// </summary>
    public static void SortuBeharrezkoa()
    {
        string bidea = EskatuDbFitxategiarenBidea();
        Inprimatu($"SQLite DB bidea: {bidea}");

        using SqliteConnection konexioa = new($"Data Source={bidea}");
        konexioa.Open();

        using (SqliteCommand pragmaAgindua = konexioa.CreateCommand())
        {
            pragmaAgindua.CommandText = "PRAGMA foreign_keys = ON;";
            pragmaAgindua.ExecuteNonQuery();
        }

        foreach (string sql in HartuSortzeAginduak())
        {
            using SqliteCommand agindua = konexioa.CreateCommand();
            agindua.CommandText = sql;
            agindua.ExecuteNonQuery();
        }

        EguneratuEskemaBeharrezkoa(konexioa);
    }

    private static void EguneratuEskemaBeharrezkoa(SqliteConnection konexioa)
    {
        EguneratuErabiltzaileakTaula(konexioa);
        SortuIndizeak(konexioa);
    }

    private static void EguneratuErabiltzaileakTaula(SqliteConnection konexioa)
    {
        HashSet<string> existitzenDirenZutabeak = IrakurriTaulakoZutabeak(konexioa, "Erabiltzaileak");

        foreach (var (izena, motaSql) in ErabiltzaileakZutabeBerriak)
        {
            if (existitzenDirenZutabeak.Contains(izena)) continue;

            using SqliteCommand agindua = konexioa.CreateCommand();
            agindua.CommandText = $"ALTER TABLE Erabiltzaileak ADD COLUMN {izena} {motaSql};";
            agindua.ExecuteNonQuery();
        }
    }

    private static HashSet<string> IrakurriTaulakoZutabeak(SqliteConnection konexioa, string taulaIzena)
    {
        HashSet<string> emaitza = new(StringComparer.OrdinalIgnoreCase);

        using SqliteCommand agindua = konexioa.CreateCommand();
        agindua.CommandText = $"PRAGMA table_info({taulaIzena});";

        using SqliteDataReader irakurlea = agindua.ExecuteReader();
        while (irakurlea.Read())
        {
            // PRAGMA table_info: cid, name, type, notnull, dflt_value, pk
            if (irakurlea.IsDBNull(1)) continue;
            emaitza.Add(irakurlea.GetString(1));
        }

        return emaitza;
    }

    private static void SortuIndizeak(SqliteConnection konexioa)
    {
        using SqliteCommand agindua = konexioa.CreateCommand();
        agindua.CommandText =
            """
            CREATE UNIQUE INDEX IF NOT EXISTS IX_Erabiltzaileak_HelbideElektronikoa
            ON Erabiltzaileak(HelbideElektronikoa);

            CREATE UNIQUE INDEX IF NOT EXISTS IX_Erabiltzaileak_DNI
            ON Erabiltzaileak(DNI);
            """;
        agindua.ExecuteNonQuery();
    }

    /// <summary>
    /// Taulen eta zutabeen zerrenda inprimatzen du (diagnostikorako).
    /// Zergatik: garapenean DB eskema azkar egiaztatzeko.
    /// </summary>
    public static void ErakutsiTaulakEtaZutabeak()
    {
        string bidea = EskatuDbFitxategiarenBidea();

        using SqliteConnection konexioa = new($"Data Source={bidea}");
        konexioa.Open();

        using SqliteCommand taulakAgindua = konexioa.CreateCommand();
        taulakAgindua.CommandText =
            """
            SELECT name
            FROM sqlite_master
            WHERE type = 'table'
              AND name NOT LIKE 'sqlite_%'
            ORDER BY name;
            """;

        using SqliteDataReader taulakIrakurlea = taulakAgindua.ExecuteReader();

        Inprimatu("=== SQLite: Taulak eta zutabeak ===");
        while (taulakIrakurlea.Read())
        {
            string taulaIzena = taulakIrakurlea.GetString(0);
            Inprimatu($"- {taulaIzena}");

            using SqliteCommand zutabeakAgindua = konexioa.CreateCommand();
            zutabeakAgindua.CommandText = $"PRAGMA table_info({taulaIzena});";

            using SqliteDataReader zutabeakIrakurlea = zutabeakAgindua.ExecuteReader();
            while (zutabeakIrakurlea.Read())
            {
                // PRAGMA table_info: cid, name, type, notnull, dflt_value, pk
                string zutabeIzena = zutabeakIrakurlea.GetString(1);
                string zutabeMota = zutabeakIrakurlea.GetString(2);
                long pkDa = zutabeakIrakurlea.GetInt64(5);
                Inprimatu($"    {zutabeIzena} {zutabeMota}{(pkDa == 1 ? " [PK]" : "")}");
            }
        }
        Inprimatu("=== Amaiera ===");
    }

    /// <summary>
    /// Testua terminalean eta Debug irteeran idazten du.
    /// </summary>
    private static void Inprimatu(string testua)
    {
        Debug.WriteLine(testua);
        try
        {
            Console.WriteLine(testua);
        }
        catch
        {
            // Plataforma batzuetan kontsola ez egotea posible da.
        }
    }

    /// <summary>
    /// Sortze-aginduen ordena: lehenik gurasoak, gero semeak (FK arauak).
    /// </summary>
    private static IReadOnlyList<string> HartuSortzeAginduak()
    {
        return
        [
            ErabiltzaileakSortuSql.Sql,
            GastuKontzeptuakSortuSql.Sql,
            BidaiaTxostenakSortuSql.Sql,
            GastuLerroakSortuSql.Sql,
            AuditoretzaLogaSortuSql.Sql,
            "CREATE INDEX IF NOT EXISTS IX_BidaiaTxostenak_ErabiltzaileId ON BidaiaTxostenak(ErabiltzaileId);",
            "CREATE INDEX IF NOT EXISTS IX_GastuLerroak_TxostenId ON GastuLerroak(TxostenId);",
            "CREATE INDEX IF NOT EXISTS IX_GastuLerroak_KategoriaId ON GastuLerroak(KategoriaId);",
            "CREATE INDEX IF NOT EXISTS IX_AuditoretzaLoga_ErabiltzaileId ON AuditoretzaLoga(ErabiltzaileId);",
            "CREATE INDEX IF NOT EXISTS IX_AuditoretzaLoga_DataOrdua ON AuditoretzaLoga(DataOrdua);"
        ];
    }
}
