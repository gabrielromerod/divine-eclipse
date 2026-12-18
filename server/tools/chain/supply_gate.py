"""Deny test wallet rebalancing while a previous trial has unresolved custody."""
import sqlite3
from contextlib import closing
from pathlib import Path


def settled(path):
    if path.is_symlink() or not path.is_file():
        return False
    with closing(sqlite3.connect(path.resolve().as_uri()+"?mode=ro", uri=True)) as db:
        db.execute("PRAGMA query_only=ON")
        db.execute("PRAGMA trusted_schema=OFF")
        if db.execute("PRAGMA quick_check").fetchone() != ("ok",):
            return False
        if db.execute("SELECT MAX(version) FROM schema_versions").fetchone() != (6,):
            return False
        for query in [
            "SELECT id FROM chain_rooms WHERE status NOT IN ('confirmed','unfunded')",
            """SELECT s.id FROM room_snapshots s LEFT JOIN chain_rooms r ON s.id=r.id
               WHERE s.mode='solana' AND (r.id IS NULL OR r.mode<>s.mode OR s.state NOT IN ('Settled','Cancelled'))""",
            """SELECT t.match_id FROM chain_transfers t LEFT JOIN chain_rooms r ON t.match_id=r.id
               WHERE r.id IS NULL OR r.status<>'confirmed' OR t.status<>'paid' OR COALESCE(t.signature,'')=''""",
            """SELECT p.match_id FROM chain_payments p LEFT JOIN chain_rooms r ON p.match_id=r.id
               WHERE r.id IS NULL OR r.status<>'confirmed'""",
            """SELECT b.match_id FROM ledger_balances b JOIN chain_rooms r ON b.match_id=r.id
               WHERE b.balance<>0""",
        ]:
            if db.execute(query+" LIMIT 1").fetchone():
                return False
    return True


def allow(directory: Path, batch):
    # One deployment, one private lab. Include the API default databases if present.
    for p in directory.iterdir():
        if p.is_symlink():
            return False
        if p.name.startswith(("supply-", "deploy-")) and p.name != "supply-"+batch.lower():
            if p.is_dir() and any(p.glob("*.signed.json")) and not (p/"verified.json").is_file():
                return False
    for p in directory.glob("lab/*"):
        if p.is_symlink() or (p/"started.json").exists() and not (p/"verified.json").is_file():
            return False
    server = directory.parent
    databases = set(directory.rglob("*.db"))
    for p in [server/"divine.db", server/"src"/"Divine.Api"/"divine.db"]:
        if p.exists():
            databases.add(p)
    try:
        return all(settled(p) for p in databases)
    except sqlite3.Error:
        return False
