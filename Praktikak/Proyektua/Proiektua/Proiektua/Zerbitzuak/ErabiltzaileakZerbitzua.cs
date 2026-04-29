using Microsoft.Data.Sqlite;
using Proiektua.DatuBasea;
using Proiektua.DatuBasea.Ereduak;

namespace Proiektua.Zerbitzuak;

/// <summary>
/// Erabiltzaileak taularekin lan egiteko zerbitzua.
/// Zergatik: login/erregistroa egin ahal izateko, taula/kolumnak sortu gabe.
/// </summary>
public sealed class ErabiltzaileakZerbitzua
{
    private readonly string _dbBidea;

    public ErabiltzaileakZerbitzua()
    {
        _dbBidea = DatuBaseaEraikitzailea.EskatuDbFitxategiarenBidea();
    }

    private SqliteConnection SortuKonexioa() => new($"Data Source={_dbBidea}");

    public async Task<bool> BadagoEmailaAsync(string helbideElektronikoa, string? salbuetsiErabiltzaileId = null)
    {
        if (string.IsNullOrWhiteSpace(helbideElektronikoa)) return false;

        string normalizatua = helbideElektronikoa.Trim();

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        if (string.IsNullOrWhiteSpace(salbuetsiErabiltzaileId))
        {
            agindua.CommandText =
                """
                SELECT 1
                FROM Erabiltzaileak
                WHERE HelbideElektronikoa = $HelbideElektronikoa
                LIMIT 1;
                """;
        }
        else
        {
            agindua.CommandText =
                """
                SELECT 1
                FROM Erabiltzaileak
                WHERE HelbideElektronikoa = $HelbideElektronikoa
                  AND ErabiltzaileId <> $SalbuetsiErabiltzaileId
                LIMIT 1;
                """;
            agindua.Parameters.AddWithValue("$SalbuetsiErabiltzaileId", salbuetsiErabiltzaileId);
        }

        agindua.Parameters.AddWithValue("$HelbideElektronikoa", normalizatua);
        object? emaitza = await agindua.ExecuteScalarAsync();
        return emaitza is not null && emaitza is not DBNull;
    }

    public async Task<bool> BadagoDniAsync(string dni, string? salbuetsiErabiltzaileId = null)
    {
        if (string.IsNullOrWhiteSpace(dni)) return false;

        string normalizatua = dni.Trim();

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        if (string.IsNullOrWhiteSpace(salbuetsiErabiltzaileId))
        {
            agindua.CommandText =
                """
                SELECT 1
                FROM Erabiltzaileak
                WHERE DNI = $DNI
                LIMIT 1;
                """;
        }
        else
        {
            agindua.CommandText =
                """
                SELECT 1
                FROM Erabiltzaileak
                WHERE DNI = $DNI
                  AND ErabiltzaileId <> $SalbuetsiErabiltzaileId
                LIMIT 1;
                """;
            agindua.Parameters.AddWithValue("$SalbuetsiErabiltzaileId", salbuetsiErabiltzaileId);
        }

        agindua.Parameters.AddWithValue("$DNI", normalizatua);
        object? emaitza = await agindua.ExecuteScalarAsync();
        return emaitza is not null && emaitza is not DBNull;
    }

    public async Task<List<Erabiltzailea>> IrakurriErabiltzaileakAsync()
    {
        List<Erabiltzailea> emaitza = new();

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        agindua.CommandText =
            """
            SELECT
                ErabiltzaileId,
                Izena,
                Abizena,
                Abizena2,
                DNI,
                HelbideElektronikoa,
                Kargoa,
                Rola,
                SorkuntzaData,
                PasahitzHash,
                PasahitzGatza,
                PasahitzIterazioak,
                PasahitzaAldatuAzkena
            FROM Erabiltzaileak
            ORDER BY Izena, Abizena;
            """;

        await using SqliteDataReader irakurlea = await agindua.ExecuteReaderAsync();
        while (await irakurlea.ReadAsync())
        {
            Erabiltzailea erabiltzailea = new()
            {
                ErabiltzaileId = irakurlea.IsDBNull(0) ? string.Empty : irakurlea.GetString(0),
                Izena = irakurlea.IsDBNull(1) ? string.Empty : irakurlea.GetString(1),
                Abizena = irakurlea.IsDBNull(2) ? null : irakurlea.GetString(2),
                Abizena2 = irakurlea.IsDBNull(3) ? null : irakurlea.GetString(3),
                DNI = irakurlea.IsDBNull(4) ? null : irakurlea.GetString(4),
                HelbideElektronikoa = irakurlea.IsDBNull(5) ? null : irakurlea.GetString(5),
                Kargoa = irakurlea.IsDBNull(6) ? null : irakurlea.GetString(6),
                Rola = irakurlea.IsDBNull(7) ? null : irakurlea.GetString(7),
                SorkuntzaData = irakurlea.IsDBNull(8) ? string.Empty : irakurlea.GetString(8),
                PasahitzHash = irakurlea.IsDBNull(9) ? null : irakurlea.GetString(9),
                PasahitzGatza = irakurlea.IsDBNull(10) ? null : irakurlea.GetString(10),
                PasahitzIterazioak = irakurlea.IsDBNull(11) ? null : irakurlea.GetInt32(11),
                PasahitzaAldatuAzkena = irakurlea.IsDBNull(12) ? null : irakurlea.GetString(12),
            };

            emaitza.Add(erabiltzailea);
        }

        return emaitza;
    }

    public async Task<Erabiltzailea?> IrakurriErabiltzaileaAsync(string erabiltzaileId)
    {
        if (string.IsNullOrWhiteSpace(erabiltzaileId)) return null;

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        agindua.CommandText =
            """
            SELECT
                ErabiltzaileId,
                Izena,
                Abizena,
                Abizena2,
                DNI,
                HelbideElektronikoa,
                Kargoa,
                Rola,
                SorkuntzaData,
                PasahitzHash,
                PasahitzGatza,
                PasahitzIterazioak,
                PasahitzaAldatuAzkena
            FROM Erabiltzaileak
            WHERE ErabiltzaileId = $ErabiltzaileId
            LIMIT 1;
            """;
        agindua.Parameters.AddWithValue("$ErabiltzaileId", erabiltzaileId);

        await using SqliteDataReader irakurlea = await agindua.ExecuteReaderAsync();
        if (!await irakurlea.ReadAsync()) return null;

        return new Erabiltzailea
        {
            ErabiltzaileId = irakurlea.IsDBNull(0) ? string.Empty : irakurlea.GetString(0),
            Izena = irakurlea.IsDBNull(1) ? string.Empty : irakurlea.GetString(1),
            Abizena = irakurlea.IsDBNull(2) ? null : irakurlea.GetString(2),
            Abizena2 = irakurlea.IsDBNull(3) ? null : irakurlea.GetString(3),
            DNI = irakurlea.IsDBNull(4) ? null : irakurlea.GetString(4),
            HelbideElektronikoa = irakurlea.IsDBNull(5) ? null : irakurlea.GetString(5),
            Kargoa = irakurlea.IsDBNull(6) ? null : irakurlea.GetString(6),
            Rola = irakurlea.IsDBNull(7) ? null : irakurlea.GetString(7),
            SorkuntzaData = irakurlea.IsDBNull(8) ? string.Empty : irakurlea.GetString(8),
            PasahitzHash = irakurlea.IsDBNull(9) ? null : irakurlea.GetString(9),
            PasahitzGatza = irakurlea.IsDBNull(10) ? null : irakurlea.GetString(10),
            PasahitzIterazioak = irakurlea.IsDBNull(11) ? null : irakurlea.GetInt32(11),
            PasahitzaAldatuAzkena = irakurlea.IsDBNull(12) ? null : irakurlea.GetString(12),
        };
    }

    public async Task<Erabiltzailea?> IrakurriErabiltzaileaEmailazAsync(string helbideElektronikoa)
    {
        if (string.IsNullOrWhiteSpace(helbideElektronikoa)) return null;

        string normalizatua = helbideElektronikoa.Trim();

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        agindua.CommandText =
            """
            SELECT
                ErabiltzaileId,
                Izena,
                Abizena,
                Abizena2,
                DNI,
                HelbideElektronikoa,
                Kargoa,
                Rola,
                SorkuntzaData,
                PasahitzHash,
                PasahitzGatza,
                PasahitzIterazioak,
                PasahitzaAldatuAzkena
            FROM Erabiltzaileak
            WHERE HelbideElektronikoa = $HelbideElektronikoa
            LIMIT 1;
            """;
        agindua.Parameters.AddWithValue("$HelbideElektronikoa", normalizatua);

        await using SqliteDataReader irakurlea = await agindua.ExecuteReaderAsync();
        if (!await irakurlea.ReadAsync()) return null;

        return new Erabiltzailea
        {
            ErabiltzaileId = irakurlea.IsDBNull(0) ? string.Empty : irakurlea.GetString(0),
            Izena = irakurlea.IsDBNull(1) ? string.Empty : irakurlea.GetString(1),
            Abizena = irakurlea.IsDBNull(2) ? null : irakurlea.GetString(2),
            Abizena2 = irakurlea.IsDBNull(3) ? null : irakurlea.GetString(3),
            DNI = irakurlea.IsDBNull(4) ? null : irakurlea.GetString(4),
            HelbideElektronikoa = irakurlea.IsDBNull(5) ? null : irakurlea.GetString(5),
            Kargoa = irakurlea.IsDBNull(6) ? null : irakurlea.GetString(6),
            Rola = irakurlea.IsDBNull(7) ? null : irakurlea.GetString(7),
            SorkuntzaData = irakurlea.IsDBNull(8) ? string.Empty : irakurlea.GetString(8),
            PasahitzHash = irakurlea.IsDBNull(9) ? null : irakurlea.GetString(9),
            PasahitzGatza = irakurlea.IsDBNull(10) ? null : irakurlea.GetString(10),
            PasahitzIterazioak = irakurlea.IsDBNull(11) ? null : irakurlea.GetInt32(11),
            PasahitzaAldatuAzkena = irakurlea.IsDBNull(12) ? null : irakurlea.GetString(12),
        };
    }

    public async Task GehituErabiltzaileaAsync(Erabiltzailea erabiltzailea)
    {
        if (erabiltzailea is null) throw new ArgumentNullException(nameof(erabiltzailea));
        if (string.IsNullOrWhiteSpace(erabiltzailea.ErabiltzaileId)) throw new ArgumentException("ErabiltzaileId beharrezkoa da.", nameof(erabiltzailea));
        if (string.IsNullOrWhiteSpace(erabiltzailea.Izena)) throw new ArgumentException("Izena beharrezkoa da.", nameof(erabiltzailea));
        if (string.IsNullOrWhiteSpace(erabiltzailea.SorkuntzaData)) throw new ArgumentException("SorkuntzaData beharrezkoa da.", nameof(erabiltzailea));

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        agindua.CommandText =
            """
            INSERT INTO Erabiltzaileak (
                ErabiltzaileId,
                Izena,
                Abizena,
                Abizena2,
                DNI,
                HelbideElektronikoa,
                Kargoa,
                Rola,
                SorkuntzaData,
                PasahitzHash,
                PasahitzGatza,
                PasahitzIterazioak,
                PasahitzaAldatuAzkena
            )
            VALUES (
                $ErabiltzaileId,
                $Izena,
                $Abizena,
                $Abizena2,
                $DNI,
                $HelbideElektronikoa,
                $Kargoa,
                $Rola,
                $SorkuntzaData,
                $PasahitzHash,
                $PasahitzGatza,
                $PasahitzIterazioak,
                $PasahitzaAldatuAzkena
            );
            """;

        agindua.Parameters.AddWithValue("$ErabiltzaileId", erabiltzailea.ErabiltzaileId);
        agindua.Parameters.AddWithValue("$Izena", erabiltzailea.Izena);
        agindua.Parameters.AddWithValue("$Abizena", (object?)erabiltzailea.Abizena ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$Abizena2", (object?)erabiltzailea.Abizena2 ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$DNI", (object?)erabiltzailea.DNI ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$HelbideElektronikoa", (object?)erabiltzailea.HelbideElektronikoa ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$Kargoa", (object?)erabiltzailea.Kargoa ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$Rola", (object?)erabiltzailea.Rola ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$SorkuntzaData", erabiltzailea.SorkuntzaData);
        agindua.Parameters.AddWithValue("$PasahitzHash", (object?)erabiltzailea.PasahitzHash ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$PasahitzGatza", (object?)erabiltzailea.PasahitzGatza ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$PasahitzIterazioak", (object?)erabiltzailea.PasahitzIterazioak ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$PasahitzaAldatuAzkena", (object?)erabiltzailea.PasahitzaAldatuAzkena ?? DBNull.Value);

        await agindua.ExecuteNonQueryAsync();
    }

    public async Task EguneratuPasahitzaAsync(
        string erabiltzaileId,
        string pasahitzHash,
        string pasahitzGatza,
        int pasahitzIterazioak,
        string pasahitzaAldatuAzkena)
    {
        if (string.IsNullOrWhiteSpace(erabiltzaileId)) throw new ArgumentException("ErabiltzaileId beharrezkoa da.", nameof(erabiltzaileId));
        if (string.IsNullOrWhiteSpace(pasahitzHash)) throw new ArgumentException("PasahitzHash beharrezkoa da.", nameof(pasahitzHash));
        if (string.IsNullOrWhiteSpace(pasahitzGatza)) throw new ArgumentException("PasahitzGatza beharrezkoa da.", nameof(pasahitzGatza));
        if (pasahitzIterazioak <= 0) throw new ArgumentOutOfRangeException(nameof(pasahitzIterazioak));
        if (string.IsNullOrWhiteSpace(pasahitzaAldatuAzkena)) throw new ArgumentException("PasahitzaAldatuAzkena beharrezkoa da.", nameof(pasahitzaAldatuAzkena));

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        agindua.CommandText =
            """
            UPDATE Erabiltzaileak
            SET
                PasahitzHash = $PasahitzHash,
                PasahitzGatza = $PasahitzGatza,
                PasahitzIterazioak = $PasahitzIterazioak,
                PasahitzaAldatuAzkena = $PasahitzaAldatuAzkena
            WHERE ErabiltzaileId = $ErabiltzaileId;
            """;
        agindua.Parameters.AddWithValue("$PasahitzHash", pasahitzHash);
        agindua.Parameters.AddWithValue("$PasahitzGatza", pasahitzGatza);
        agindua.Parameters.AddWithValue("$PasahitzIterazioak", pasahitzIterazioak);
        agindua.Parameters.AddWithValue("$PasahitzaAldatuAzkena", pasahitzaAldatuAzkena);
        agindua.Parameters.AddWithValue("$ErabiltzaileId", erabiltzaileId);

        await agindua.ExecuteNonQueryAsync();
    }

    public async Task EguneratuProfilaAsync(
        string erabiltzaileId,
        string izena,
        string? abizena,
        string? abizena2,
        string? dni,
        string helbideElektronikoa,
        string? kargoa,
        string? rola)
    {
        if (string.IsNullOrWhiteSpace(erabiltzaileId)) throw new ArgumentException("ErabiltzaileId beharrezkoa da.", nameof(erabiltzaileId));
        if (string.IsNullOrWhiteSpace(izena)) throw new ArgumentException("Izena beharrezkoa da.", nameof(izena));
        if (string.IsNullOrWhiteSpace(helbideElektronikoa)) throw new ArgumentException("HelbideElektronikoa beharrezkoa da.", nameof(helbideElektronikoa));

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        agindua.CommandText =
            """
            UPDATE Erabiltzaileak
            SET
                Izena = $Izena,
                Abizena = $Abizena,
                Abizena2 = $Abizena2,
                DNI = $DNI,
                HelbideElektronikoa = $HelbideElektronikoa,
                Kargoa = $Kargoa,
                Rola = $Rola
            WHERE ErabiltzaileId = $ErabiltzaileId;
            """;

        agindua.Parameters.AddWithValue("$Izena", izena.Trim());
        agindua.Parameters.AddWithValue("$Abizena", string.IsNullOrWhiteSpace(abizena) ? DBNull.Value : abizena.Trim());
        agindua.Parameters.AddWithValue("$Abizena2", string.IsNullOrWhiteSpace(abizena2) ? DBNull.Value : abizena2.Trim());
        agindua.Parameters.AddWithValue("$DNI", string.IsNullOrWhiteSpace(dni) ? DBNull.Value : dni.Trim());
        agindua.Parameters.AddWithValue("$HelbideElektronikoa", helbideElektronikoa.Trim());
        agindua.Parameters.AddWithValue("$Kargoa", string.IsNullOrWhiteSpace(kargoa) ? DBNull.Value : kargoa.Trim());
        agindua.Parameters.AddWithValue("$Rola", string.IsNullOrWhiteSpace(rola) ? DBNull.Value : rola.Trim());
        agindua.Parameters.AddWithValue("$ErabiltzaileId", erabiltzaileId);

        await agindua.ExecuteNonQueryAsync();
    }
}

