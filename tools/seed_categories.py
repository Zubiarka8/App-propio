import argparse
import sqlite3


DEFAULT_CATEGORIES: list[tuple[int, str, str | None, str, str]] = [
    (1, "Ostatua", "Hotel/hostel/apartamentua", "Ez", "Aktibo"),
    (2, "Janaria", "Bazkaria/afaria/diru-laguntza", "Ez", "Aktibo"),
    (3, "Taxi/VTC", "Taxi edo VTC zerbitzua", "Ez", "Aktibo"),
    (4, "Garraio publikoa", "Autobusa/metroa/trena", "Ez", "Aktibo"),
    (5, "Erregaia", "Erregaia (gasolina/diesela)", "Bai", "Aktibo"),
    (6, "Aparkalekua", "Parking-a", "Bai", "Aktibo"),
    (7, "Peajeak", "Autopistako peajeak", "Bai", "Aktibo"),
    (8, "Hegaldia", "Hegazkina", "Ez", "Aktibo"),
    (9, "Bestelakoak", "Beste gastu batzuk", "Ez", "Aktibo"),
]


def main() -> int:
    parser = argparse.ArgumentParser(description="Seed default expense categories into GastuKontzeptuak.")
    parser.add_argument("--db", required=True, help="Path to BidaiaGastuak.sqlite3")
    args = parser.parse_args()

    con = sqlite3.connect(args.db)
    try:
        con.execute("PRAGMA foreign_keys=ON;")

        table_exists = con.execute(
            "SELECT 1 FROM sqlite_master WHERE type='table' AND name='GastuKontzeptuak' LIMIT 1;"
        ).fetchone()
        if not table_exists:
            raise SystemExit("Table 'GastuKontzeptuak' not found in DB.")

        count = con.execute("SELECT COUNT(1) FROM GastuKontzeptuak;").fetchone()[0]
        if count and int(count) > 0:
            print(f"inserted=0 (already has {count})")
            return 0

        con.execute("BEGIN;")
        for cid, name, desc, vehicle_required, status in DEFAULT_CATEGORIES:
            con.execute(
                """
                INSERT INTO GastuKontzeptuak (KategoriaId, Izena, Deskribapena, IbilgailuaBeharDu, Estatusa)
                VALUES (?, ?, ?, ?, ?);
                """,
                (cid, name, desc, vehicle_required, status),
            )
        con.execute("COMMIT;")

        print(f"inserted={len(DEFAULT_CATEGORIES)}")
        return 0
    except Exception:
        con.execute("ROLLBACK;")
        raise
    finally:
        con.close()


if __name__ == "__main__":
    raise SystemExit(main())

