using Microsoft.Data.Sqlite;
using Proiektua.DatuBasea;
using Proiektua.DatuBasea.Ereduak;

namespace Proiektua.Zerbitzuak;

/// <summary>
/// GastuLerroak taulako datuak irakurri/gehitzeko zerbitzua (DB eskema aldatu gabe).
/// Zergatik: ViewModel-ek SQL xehetasunak ez ezagutzeko.
/// </summary>
public sealed class GastuakZerbitzua
{
    private readonly string _dbBidea;

    public GastuakZerbitzua()
    {
        _dbBidea = DatuBaseaEraikitzailea.EskatuDbFitxategiarenBidea();
    }

    private SqliteConnection SortuKonexioa()
    {
        return new SqliteConnection($"Data Source={_dbBidea}");
    }

    public async Task<List<GastuKontzeptua>> IrakurriKontzeptuakAsync()
    {
        List<GastuKontzeptua> emaitza = new();

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        agindua.CommandText =
            """
            SELECT KategoriaId, Izena, Deskribapena, IbilgailuaBeharDu, Estatusa
            FROM GastuKontzeptuak
            ORDER BY Izena;
            """;

        await using SqliteDataReader irakurlea = await agindua.ExecuteReaderAsync();
        while (await irakurlea.ReadAsync())
        {
            GastuKontzeptua kontzeptua = new()
            {
                KategoriaId = irakurlea.GetInt32(0),
                Izena = irakurlea.IsDBNull(1) ? string.Empty : irakurlea.GetString(1),
                Deskribapena = irakurlea.IsDBNull(2) ? null : irakurlea.GetString(2),
                IbilgailuaBeharDu = irakurlea.IsDBNull(3) ? "Ez" : irakurlea.GetString(3),
                Estatusa = irakurlea.IsDBNull(4) ? "Aktibo" : irakurlea.GetString(4),
            };

            emaitza.Add(kontzeptua);
        }

        return emaitza;
    }

    public async Task<List<BidaiaTxostena>> IrakurriTxostenakAsync(string? erabiltzaileId = null)
    {
        List<BidaiaTxostena> emaitza = new();

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        if (string.IsNullOrWhiteSpace(erabiltzaileId))
        {
            agindua.CommandText =
                """
                SELECT
                    TxostenId,
                    ErabiltzaileId,
                    LangileDNI,
                    Saila,
                    Helmuga,
                    BidaiaHelburua,
                    HasieraData,
                    AmaieraData,
                    PertsonaKopurua,
                    JasoAurrerakina,
                    Egoera,
                    MonetaKodea,
                    SorkuntzaData,
                    AzkenEguneraketa,
                    DataAprobazioa
                FROM BidaiaTxostenak
                ORDER BY SorkuntzaData DESC;
                """;
        }
        else
        {
            agindua.CommandText =
                """
                SELECT
                    TxostenId,
                    ErabiltzaileId,
                    LangileDNI,
                    Saila,
                    Helmuga,
                    BidaiaHelburua,
                    HasieraData,
                    AmaieraData,
                    PertsonaKopurua,
                    JasoAurrerakina,
                    Egoera,
                    MonetaKodea,
                    SorkuntzaData,
                    AzkenEguneraketa,
                    DataAprobazioa
                FROM BidaiaTxostenak
                WHERE ErabiltzaileId = $ErabiltzaileId
                ORDER BY SorkuntzaData DESC;
                """;
            agindua.Parameters.AddWithValue("$ErabiltzaileId", erabiltzaileId);
        }

        await using SqliteDataReader irakurlea = await agindua.ExecuteReaderAsync();
        while (await irakurlea.ReadAsync())
        {
            BidaiaTxostena txostena = new()
            {
                TxostenId = irakurlea.IsDBNull(0) ? string.Empty : irakurlea.GetString(0),
                ErabiltzaileId = irakurlea.IsDBNull(1) ? string.Empty : irakurlea.GetString(1),
                LangileDNI = irakurlea.IsDBNull(2) ? null : irakurlea.GetString(2),
                Saila = irakurlea.IsDBNull(3) ? null : irakurlea.GetString(3),
                Helmuga = irakurlea.IsDBNull(4) ? null : irakurlea.GetString(4),
                BidaiaHelburua = irakurlea.IsDBNull(5) ? null : irakurlea.GetString(5),
                HasieraData = irakurlea.IsDBNull(6) ? string.Empty : irakurlea.GetString(6),
                AmaieraData = irakurlea.IsDBNull(7) ? string.Empty : irakurlea.GetString(7),
                PertsonaKopurua = irakurlea.IsDBNull(8) ? 1 : irakurlea.GetInt32(8),
                JasoAurrerakina = irakurlea.IsDBNull(9) ? 0 : irakurlea.GetDouble(9),
                Egoera = irakurlea.IsDBNull(10) ? "Zirriborroa" : irakurlea.GetString(10),
                MonetaKodea = irakurlea.IsDBNull(11) ? "EUR" : irakurlea.GetString(11),
                SorkuntzaData = irakurlea.IsDBNull(12) ? string.Empty : irakurlea.GetString(12),
                AzkenEguneraketa = irakurlea.IsDBNull(13) ? null : irakurlea.GetString(13),
                DataAprobazioa = irakurlea.IsDBNull(14) ? null : irakurlea.GetString(14),
            };

            emaitza.Add(txostena);
        }

        return emaitza;
    }

    public async Task<List<GastuLerroa>> IrakurriGastuLerroakErabiltzailearentzatAsync(string erabiltzaileId)
    {
        if (string.IsNullOrWhiteSpace(erabiltzaileId)) return new List<GastuLerroa>();

        List<GastuLerroa> emaitza = new();

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        agindua.CommandText =
            """
            SELECT
                gl.GastuId,
                gl.TxostenId,
                gl.KategoriaId,
                gl.GastuData,
                gl.GarraioBidea,
                gl.Zenbatekoa_Guztira,
                gl.Kilometroak,
                gl.TicketArgazkiBidea,
                gl.Oharrak,
                gl.KontzeptuId
            FROM GastuLerroak gl
            INNER JOIN BidaiaTxostenak bt ON bt.TxostenId = gl.TxostenId
            WHERE bt.ErabiltzaileId = $ErabiltzaileId
            ORDER BY gl.GastuData DESC;
            """;
        agindua.Parameters.AddWithValue("$ErabiltzaileId", erabiltzaileId);

        await using SqliteDataReader irakurlea = await agindua.ExecuteReaderAsync();
        while (await irakurlea.ReadAsync())
        {
            GastuLerroa gastua = new()
            {
                GastuId = irakurlea.IsDBNull(0) ? string.Empty : irakurlea.GetString(0),
                TxostenId = irakurlea.IsDBNull(1) ? string.Empty : irakurlea.GetString(1),
                KategoriaId = irakurlea.IsDBNull(2) ? 0 : irakurlea.GetInt32(2),
                GastuData = irakurlea.IsDBNull(3) ? string.Empty : irakurlea.GetString(3),
                GarraioBidea = irakurlea.IsDBNull(4) ? null : irakurlea.GetString(4),
                Zenbatekoa_Guztira = irakurlea.IsDBNull(5) ? 0 : irakurlea.GetDouble(5),
                Kilometroak = irakurlea.IsDBNull(6) ? 0 : irakurlea.GetInt32(6),
                TicketArgazkiBidea = irakurlea.IsDBNull(7) ? null : irakurlea.GetString(7),
                Oharrak = irakurlea.IsDBNull(8) ? null : irakurlea.GetString(8),
                KontzeptuId = irakurlea.IsDBNull(9) ? null : irakurlea.GetInt32(9)
            };

            emaitza.Add(gastua);
        }

        return emaitza;
    }

    public async Task<List<GastuLerroa>> IrakurriGastuLerroakAsync(string? txostenId = null)
    {
        List<GastuLerroa> emaitza = new();

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        if (string.IsNullOrWhiteSpace(txostenId))
        {
            agindua.CommandText =
                """
                SELECT
                    GastuId,
                    TxostenId,
                    KategoriaId,
                    GastuData,
                    GarraioBidea,
                    Zenbatekoa_Guztira,
                    Kilometroak,
                    TicketArgazkiBidea,
                    Oharrak,
                    KontzeptuId
                FROM GastuLerroak
                ORDER BY GastuData DESC;
                """;
        }
        else
        {
            agindua.CommandText =
                """
                SELECT
                    GastuId,
                    TxostenId,
                    KategoriaId,
                    GastuData,
                    GarraioBidea,
                    Zenbatekoa_Guztira,
                    Kilometroak,
                    TicketArgazkiBidea,
                    Oharrak,
                    KontzeptuId
                FROM GastuLerroak
                WHERE TxostenId = $TxostenId
                ORDER BY GastuData DESC;
                """;
            agindua.Parameters.AddWithValue("$TxostenId", txostenId);
        }

        await using SqliteDataReader irakurlea = await agindua.ExecuteReaderAsync();
        while (await irakurlea.ReadAsync())
        {
            GastuLerroa gastua = new()
            {
                GastuId = irakurlea.IsDBNull(0) ? string.Empty : irakurlea.GetString(0),
                TxostenId = irakurlea.IsDBNull(1) ? string.Empty : irakurlea.GetString(1),
                KategoriaId = irakurlea.IsDBNull(2) ? 0 : irakurlea.GetInt32(2),
                GastuData = irakurlea.IsDBNull(3) ? string.Empty : irakurlea.GetString(3),
                GarraioBidea = irakurlea.IsDBNull(4) ? null : irakurlea.GetString(4),
                Zenbatekoa_Guztira = irakurlea.IsDBNull(5) ? 0 : irakurlea.GetDouble(5),
                Kilometroak = irakurlea.IsDBNull(6) ? 0 : irakurlea.GetInt32(6),
                TicketArgazkiBidea = irakurlea.IsDBNull(7) ? null : irakurlea.GetString(7),
                Oharrak = irakurlea.IsDBNull(8) ? null : irakurlea.GetString(8),
                KontzeptuId = irakurlea.IsDBNull(9) ? null : irakurlea.GetInt32(9)
            };

            emaitza.Add(gastua);
        }

        return emaitza;
    }

    public async Task GehituGastuLerroaAsync(GastuLerroa gastua)
    {
        if (gastua is null) throw new ArgumentNullException(nameof(gastua));
        if (string.IsNullOrWhiteSpace(gastua.GastuId)) throw new ArgumentException("GastuId beharrezkoa da.", nameof(gastua));
        if (string.IsNullOrWhiteSpace(gastua.TxostenId)) throw new ArgumentException("TxostenId beharrezkoa da.", nameof(gastua));
        if (string.IsNullOrWhiteSpace(gastua.GastuData)) throw new ArgumentException("GastuData beharrezkoa da.", nameof(gastua));

        await using SqliteConnection konexioa = SortuKonexioa();
        await konexioa.OpenAsync();

        await using SqliteCommand agindua = konexioa.CreateCommand();
        agindua.CommandText =
            """
            INSERT INTO GastuLerroak (
                GastuId,
                TxostenId,
                KategoriaId,
                GastuData,
                GarraioBidea,
                Zenbatekoa_Guztira,
                Kilometroak,
                TicketArgazkiBidea,
                Oharrak,
                KontzeptuId
            )
            VALUES (
                $GastuId,
                $TxostenId,
                $KategoriaId,
                $GastuData,
                $GarraioBidea,
                $Zenbatekoa_Guztira,
                $Kilometroak,
                $TicketArgazkiBidea,
                $Oharrak,
                $KontzeptuId
            );
            """;

        agindua.Parameters.AddWithValue("$GastuId", gastua.GastuId);
        agindua.Parameters.AddWithValue("$TxostenId", gastua.TxostenId);
        agindua.Parameters.AddWithValue("$KategoriaId", gastua.KategoriaId);
        agindua.Parameters.AddWithValue("$GastuData", gastua.GastuData);
        agindua.Parameters.AddWithValue("$GarraioBidea", (object?)gastua.GarraioBidea ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$Zenbatekoa_Guztira", gastua.Zenbatekoa_Guztira);
        agindua.Parameters.AddWithValue("$Kilometroak", gastua.Kilometroak);
        agindua.Parameters.AddWithValue("$TicketArgazkiBidea", (object?)gastua.TicketArgazkiBidea ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$Oharrak", (object?)gastua.Oharrak ?? DBNull.Value);
        agindua.Parameters.AddWithValue("$KontzeptuId", (object?)gastua.KontzeptuId ?? DBNull.Value);

        await agindua.ExecuteNonQueryAsync();
    }
}

