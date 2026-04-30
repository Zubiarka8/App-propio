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
    /// Lehenetsia: FileSystem.AppDataDirectory barruan (idazgarria eta egonkorra).
    /// Oharra: path hau ez da `Directory.GetCurrentDirectory()`-ren menpekoa, plataformen artean koherentea izateko.
    /// </summary>
    public static string EskatuDbFitxategiarenBidea()
    {
        string fitxategiIzena = "BidaiaGastuak.sqlite3";

        string datuKarpeta = Path.Combine(FileSystem.AppDataDirectory, "Database");
        if (!SaiatuKarpetaIdazgarria(datuKarpeta))
        {
            datuKarpeta = FileSystem.AppDataDirectory;
        }

        return Path.Combine(datuKarpeta, fitxategiIzena);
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

        SaiatuMigratuDbZaharra(bidea);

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
        SeedGastuKontzeptuakBeharrezkoa(konexioa);
    }

    private static void SaiatuMigratuDbZaharra(string dbBideBerria)
    {
        try
        {
            if (File.Exists(dbBideBerria))
            {
                // DB berria badago, ez dugu automatikoki gainidazten.
                // Hala ere, erabiltzaileak hutsik badaude eta DB zaharrean badaude, migrazioa egiten saiatzen gara.
                long kopBerria = SaiatuZenbatuTaula(dbBideBerria, "Erabiltzaileak");
                if (kopBerria > 0) return;

                // 1) Lehenik, AppPackage-ko (Resources/Raw) DBa erabiliz ordezkatzen saiatu (fidagarriena).
                if (SaiatuOrdeztuDbAppPackageTik(dbBideBerria))
                {
                    return;
                }

                // 2) Bestela, garapeneko fitxategi zaharra bilatu eta handik kopiatu.
                string? dbZaharra = BilatuDbZaharraEdoHutsa();
                if (string.IsNullOrWhiteSpace(dbZaharra) || !File.Exists(dbZaharra)) return;

                long kopZaharra = SaiatuZenbatuTaula(dbZaharra, "Erabiltzaileak");
                if (kopZaharra <= 0) return;

                string backup = dbBideBerria + ".bak";
                File.Copy(dbBideBerria, backup, overwrite: true);
                File.Copy(dbZaharra, dbBideBerria, overwrite: true);
                Inprimatu($"DB migratua (users): '{dbZaharra}' -> '{dbBideBerria}'. Backup: '{backup}'.");
                return;
            }

            string? karpeta = Path.GetDirectoryName(dbBideBerria);
            if (!string.IsNullOrWhiteSpace(karpeta))
            {
                Directory.CreateDirectory(karpeta);
            }

            // 1) Lehenik, aplikazioaren pakete barruko Resources/Raw (MauiAsset) fitxategitik kopiatzen saiatu.
            if (SaiatuKopiatuAppPackageDb(dbBideBerria))
            {
                Inprimatu($"DB kopiatu da AppPackage-tik: '{dbBideBerria}'.");
                return;
            }

            // 2) Bestela, garapeneko proiektu-karpetako DB zaharra existitzen bada kopiatu.
            string? bideaZaharraSortua = BilatuDbZaharraEdoHutsa();
            if (string.IsNullOrWhiteSpace(bideaZaharraSortua) || !File.Exists(bideaZaharraSortua)) return;

            File.Copy(bideaZaharraSortua, dbBideBerria, overwrite: false);
            Inprimatu($"DB migratua: '{bideaZaharraSortua}' -> '{dbBideBerria}'.");
        }
        catch (Exception ex)
        {
            Inprimatu($"DB migrazioak huts egin du: {ex.Message}");
        }
    }

    private static bool SaiatuKopiatuAppPackageDb(string dbBideBerria)
    {
        try
        {
            const string fitxategiIzena = "BidaiaGastuak.sqlite3";

            using Stream stream = FileSystem.OpenAppPackageFileAsync(fitxategiIzena).GetAwaiter().GetResult();
            if (stream is null) return false;

            using FileStream fs = File.Open(dbBideBerria, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            stream.CopyTo(fs);
            fs.Flush(true);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static bool SaiatuOrdeztuDbAppPackageTik(string dbBideBerria)
    {
        try
        {
            const string fitxategiIzena = "BidaiaGastuak.sqlite3";

            // AppPackage-tik DBa irakurri eta temp fitxategi batera kopiatu.
            string tempDir = FileSystem.CacheDirectory;
            Directory.CreateDirectory(tempDir);
            string temp = Path.Combine(tempDir, $"BidaiaGastuak.appPackage.{Guid.NewGuid():N}.sqlite3");

            using (Stream stream = FileSystem.OpenAppPackageFileAsync(fitxategiIzena).GetAwaiter().GetResult())
            {
                if (stream is null) return false;
                using FileStream fs = File.Open(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                stream.CopyTo(fs);
                fs.Flush(true);
            }

            long kopZaharra = SaiatuZenbatuTaula(temp, "Erabiltzaileak");
            if (kopZaharra <= 0)
            {
                File.Delete(temp);
                return false;
            }

            string backup = dbBideBerria + ".bak";
            File.Copy(dbBideBerria, backup, overwrite: true);
            File.Copy(temp, dbBideBerria, overwrite: true);
            File.Delete(temp);

            Inprimatu($"DB migratua (AppPackage/users): '{fitxategiIzena}' -> '{dbBideBerria}'. Backup: '{backup}'.");
            return true;
        }
        catch (Exception ex)
        {
            Inprimatu($"DB AppPackage migrazioak huts egin du: {ex.Message}");
            return false;
        }
    }

    private static string BilatuDbZaharraEdoHutsa()
    {
        try
        {
            const string fitxategiIzena = "BidaiaGastuak.sqlite3";

            // Aurreko bertsioan, DBa lan-direktorioaren Resources/Raw barruan sortzen zen.
            string cwd = Directory.GetCurrentDirectory();
            string aukera1 = Path.Combine(cwd, "Resources", "Raw", fitxategiIzena);
            if (File.Exists(aukera1)) return aukera1;

            // Proiektu honen benetako kokapena (zure kasuan): App-propio/.../Proiektua/Resources/Raw/
            string aukera2 = Path.Combine(
                cwd,
                "App-propio",
                "Praktikak",
                "Proyektua",
                "Proiektua",
                "Proiektua",
                "Resources",
                "Raw",
                fitxategiIzena);
            if (File.Exists(aukera2)) return aukera2;

            // Best effort: runtime direktoriotik ere saiatu (Windows/desktop).
            string baseDir = AppContext.BaseDirectory;
            string aukera3 = Path.Combine(baseDir, "Resources", "Raw", fitxategiIzena);
            if (File.Exists(aukera3)) return aukera3;

            return string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    private static long SaiatuZenbatuTaula(string dbBidea, string taulaIzena)
    {
        try
        {
            using SqliteConnection konexioa = new($"Data Source={dbBidea}");
            konexioa.Open();
            using SqliteCommand cmd = konexioa.CreateCommand();
            cmd.CommandText = $"SELECT COUNT(1) FROM {taulaIzena};";
            return Convert.ToInt64(cmd.ExecuteScalar());
        }
        catch
        {
            return -1;
        }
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

    private static void SeedGastuKontzeptuakBeharrezkoa(SqliteConnection konexioa)
    {
        using SqliteCommand zenbatu = konexioa.CreateCommand();
        zenbatu.CommandText = "SELECT COUNT(1) FROM GastuKontzeptuak;";
        long kopurua = Convert.ToInt64(zenbatu.ExecuteScalar());
        if (kopurua > 0) return;

        // Seed default categories for user selection (only when empty).
        (int Id, string Izena, string? Deskribapena, string IbilgailuaBeharDu, string Estatusa)[] lehenetsiak =
        [
            (1, "Ostatua", "Hotel/hostel/apartamentua", "Ez", "Aktibo"),
            (2, "Janaria", "Bazkaria/afaria/diru-laguntza", "Ez", "Aktibo"),
            (3, "Taxi/VTC", "Taxi edo VTC zerbitzua", "Ez", "Aktibo"),
            (4, "Garraio publikoa", "Autobusa/metroa/trena", "Ez", "Aktibo"),
            (5, "Erregaia", "Erregaia (gasolina/diesela)", "Bai", "Aktibo"),
            (6, "Aparkalekua", "Parking-a", "Bai", "Aktibo"),
            (7, "Peajeak", "Autopistako peajeak", "Bai", "Aktibo"),
            (8, "Kilometrajea", "Km bidezko gastua", "Bai", "Aktibo"),
            (9, "Hegaldia", "Hegazkina", "Ez", "Aktibo"),
            (10, "Bestelakoak", "Beste gastu batzuk", "Ez", "Aktibo"),
        ];

        using SqliteTransaction tx = konexioa.BeginTransaction();
        foreach (var k in lehenetsiak)
        {
            using SqliteCommand sartu = konexioa.CreateCommand();
            sartu.Transaction = tx;
            sartu.CommandText =
                """
                INSERT INTO GastuKontzeptuak (KategoriaId, Izena, Deskribapena, IbilgailuaBeharDu, Estatusa)
                VALUES ($KategoriaId, $Izena, $Deskribapena, $IbilgailuaBeharDu, $Estatusa);
                """;
            sartu.Parameters.AddWithValue("$KategoriaId", k.Id);
            sartu.Parameters.AddWithValue("$Izena", k.Izena);
            sartu.Parameters.AddWithValue("$Deskribapena", (object?)k.Deskribapena ?? DBNull.Value);
            sartu.Parameters.AddWithValue("$IbilgailuaBeharDu", k.IbilgailuaBeharDu);
            sartu.Parameters.AddWithValue("$Estatusa", k.Estatusa);
            sartu.ExecuteNonQuery();
        }
        tx.Commit();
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
