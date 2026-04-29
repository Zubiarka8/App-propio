using Microsoft.Data.Sqlite;
using Proiektua.DatuBasea;

namespace Proiektua.EskemaIkuspegia;

/// <summary>
/// SQLite-n dauden taulak eta zutabeak irakurtzen ditu.
/// Zergatik: UI-n eskema ikusgai jartzeko.
/// </summary>
public sealed class EskemaZerbitzua
{
    public string EskatuDbBidea() => DatuBaseaEraikitzailea.EskatuDbFitxategiarenBidea();

    public List<TaulaEskema> IrakurriTaulakEtaZutabeak()
    {
        string bidea = EskatuDbBidea();
        List<TaulaEskema> emaitza = new();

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
        while (taulakIrakurlea.Read())
        {
            string taulaIzena = taulakIrakurlea.GetString(0);
            TaulaEskema taula = new() { TaulaIzena = taulaIzena };

            using SqliteCommand zutabeakAgindua = konexioa.CreateCommand();
            zutabeakAgindua.CommandText = $"PRAGMA table_info({taulaIzena});";

            using SqliteDataReader zutabeakIrakurlea = zutabeakAgindua.ExecuteReader();
            while (zutabeakIrakurlea.Read())
            {
                string zutabeIzena = zutabeakIrakurlea.GetString(1);
                string zutabeMota = zutabeakIrakurlea.GetString(2);
                long pkDa = zutabeakIrakurlea.GetInt64(5);

                taula.Zutabeak.Add(new ZutabeEskema
                {
                    ZutabeIzena = zutabeIzena,
                    ZutabeMota = $"{zutabeMota}{(pkDa == 1 ? " [PK]" : "")}",
                    GakoaDa = pkDa == 1
                });
            }

            emaitza.Add(taula);
        }

        return emaitza;
    }
}

