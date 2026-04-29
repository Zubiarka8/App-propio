using Microsoft.Data.Sqlite;
using Proiektua.DatuBasea;
using System.Globalization;

namespace Proiektua.Zerbitzuak;

/// <summary>
/// AuditoretzaLoga taulan ekintzak gordetzen ditu.
/// Zergatik: aldaketak trazagarriak izateko (adib. pasahitza aldatzea).
/// </summary>
public sealed class AuditoretzaZerbitzua
{
    private readonly string _dbBidea;

    public AuditoretzaZerbitzua()
    {
        _dbBidea = DatuBaseaEraikitzailea.EskatuDbFitxategiarenBidea();
    }

    private SqliteConnection SortuKonexioa() => new($"Data Source={_dbBidea}");

    public async Task GehituEkintzaAsync(
        string? entitateId,
        string? erabiltzaileId,
        string ekintza,
        string? deskribapena)
    {
        if (string.IsNullOrWhiteSpace(ekintza)) throw new ArgumentException("Ekintza beharrezkoa da.", nameof(ekintza));

        string dataOrdua = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        agindua.CommandText =
            """
            INSERT INTO AuditoretzaLoga (
                EntitateId,
                ErabiltzaileId,
                Ekintza,
                DataOrdua,
                Deskribapena,
                IP_Helbidea
            )
            VALUES (
                $EntitateId,
                $ErabiltzaileId,
                $Ekintza,
                $DataOrdua,
                $Deskribapena,
                $IP_Helbidea
            );
            """;

        agindua.Parameters.AddWithValue("$EntitateId", (object?)entitateId ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$ErabiltzaileId", (object?)erabiltzaileId ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$Ekintza", ekintza);
        agindua.Parameters.AddWithValue("$DataOrdua", dataOrdua);
        agindua.Parameters.AddWithValue("$Deskribapena", (object?)deskribapena ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$IP_Helbidea", DBNull.Value);

        await agindua.ExecuteNonQueryAsync();
    }
}

