import argparse
import base64
import datetime as dt
import hashlib
import os
import sqlite3
import uuid


ITERATIONS_DEFAULT = 120_000
SALT_LEN = 16
HASH_LEN = 32


def pbkdf2_hash_base64(password: str, iterations: int = ITERATIONS_DEFAULT) -> tuple[str, str, int]:
    salt = os.urandom(SALT_LEN)
    digest = hashlib.pbkdf2_hmac(
        "sha256",
        password.encode("utf-8"),
        salt,
        iterations,
        dklen=HASH_LEN,
    )
    return (
        base64.b64encode(digest).decode("ascii"),
        base64.b64encode(salt).decode("ascii"),
        iterations,
    )


def utc_now_iso() -> str:
    return dt.datetime.now(dt.UTC).replace(microsecond=0).isoformat().replace("+00:00", "Z")


def main() -> int:
    parser = argparse.ArgumentParser(description="Seed sample users into Erabiltzaileak table.")
    parser.add_argument("--db", required=True, help="Path to BidaiaGastuak.sqlite3")
    args = parser.parse_args()

    db_path = args.db
    if not os.path.exists(db_path):
        raise SystemExit(f"DB file not found: {db_path}")

    users = [
        {
            "id": str(uuid.uuid4()),
            "firstName": "Alice",
            "lastName": "Green",
            "secondLastName": None,
            "dni": "12345678A",
            "email": "alice.green@example.com",
            "title": "Manager",
            "role": "Admin",
            "password": "TestPass1",
        },
        {
            "id": str(uuid.uuid4()),
            "firstName": "Bruno",
            "lastName": "Santos",
            "secondLastName": "Lopez",
            "dni": "87654321B",
            "email": "bruno.santos@example.com",
            "title": "Sales",
            "role": "User",
            "password": "TestPass2",
        },
        {
            "id": str(uuid.uuid4()),
            "firstName": "Chloe",
            "lastName": "Ivanova",
            "secondLastName": None,
            "dni": "11223344C",
            "email": "chloe.ivanova@example.com",
            "title": "Accounting",
            "role": "User",
            "password": "TestPass3",
        },
    ]

    now = utc_now_iso()

    con = sqlite3.connect(db_path)
    try:
        con.execute("PRAGMA foreign_keys=ON;")

        table_exists = con.execute(
            "SELECT 1 FROM sqlite_master WHERE type='table' AND name='Erabiltzaileak' LIMIT 1;"
        ).fetchone()
        if not table_exists:
            raise SystemExit("Table 'Erabiltzaileak' not found in DB.")

        existing_emails = {
            row[0]
            for row in con.execute(
                "SELECT HelbideElektronikoa FROM Erabiltzaileak WHERE HelbideElektronikoa IS NOT NULL;"
            ).fetchall()
        }
        existing_dnis = {
            row[0]
            for row in con.execute("SELECT DNI FROM Erabiltzaileak WHERE DNI IS NOT NULL;").fetchall()
        }

        inserted: list[dict] = []
        for u in users:
            if u["email"] in existing_emails or u["dni"] in existing_dnis:
                continue

            hash_b64, salt_b64, iters = pbkdf2_hash_base64(u["password"])

            con.execute(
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
                ) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?);
                """,
                (
                    u["id"],
                    u["firstName"],
                    u["lastName"],
                    u["secondLastName"],
                    u["dni"],
                    u["email"],
                    u["title"],
                    u["role"],
                    now,
                    hash_b64,
                    salt_b64,
                    iters,
                    now,
                ),
            )
            inserted.append(u)

        con.commit()
        total_users = con.execute("SELECT COUNT(*) FROM Erabiltzaileak;").fetchone()[0]

        print(f"inserted={len(inserted)} total_users={total_users}")
        for u in inserted:
            print(f"{u['email']} | password={u['password']} | dni={u['dni']} | role={u['role']}")

        return 0
    finally:
        con.close()


if __name__ == "__main__":
    raise SystemExit(main())

