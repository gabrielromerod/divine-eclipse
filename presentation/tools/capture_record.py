"""Record only nonidentifying evidence from the isolated simulated player and server.

Run after stopping the recording API. A committed WebGL player, wallet database or
reusable session is never required to screen the film.
"""
from pathlib import Path
import hashlib
import json
import sqlite3
import subprocess
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
SHOOT = ROOT / "output/playwright"
STUDIO = ROOT / ".work/web-screen"
DB = STUDIO / "server/src/Divine.Api/divine.db"
EVIDENCE = ROOT / "video/sources"


def checksum(path):
    with path.open("rb") as source:
        return hashlib.file_digest(source, "sha256").hexdigest()


def rehearsal(database=DB, *, expected_forfeits=1):
    wal = Path(str(database) + "-wal")
    if wal.exists() and wal.stat().st_size:
        raise RuntimeError("Shut down the separate rehearsal server before recording its final balances")
    with sqlite3.connect(database.resolve().as_uri() + "?mode=ro&immutable=1", uri=True) as db:
        db.row_factory = sqlite3.Row
        results = db.execute("""
            SELECT m.id, m.state, s.mode, m.pot, m.reserve
            FROM matches m JOIN room_snapshots s ON s.id=m.id
        """).fetchall()
        assert len(results) == 1
        match = dict(results[0])
        assert match["mode"] == "simulated" and match["id"] == "m1"
        assert match["state"] == "Settled"
        seats = [dict(row) for row in db.execute("""
            SELECT champion, pantheon, p.stake, NULLIF(place, 0) AS place, payout,
                   COALESCE(b.difficulty, 'player') AS control
            FROM match_players p LEFT JOIN bot_seats b
            ON b.match_id = p.match_id AND b.wallet = p.wallet
            ORDER BY place, champion
        """)]
        assert len(seats) == 4 and sum(row["payout"] for row in seats) + match["reserve"] == match["pot"]
        assert set(row["champion"] for row in seats if row["control"] == "player") == {"Amaterasu"}
        events = dict(db.execute("SELECT type, count(*) FROM ledger_events GROUP BY type ORDER BY type"))
        assert events.get("forfeit", 0) == expected_forfeits
        count = db.execute("SELECT count(*) FROM ledger_events").fetchone()[0]
        assert count == db.execute("SELECT count(DISTINCT event_id) FROM ledger_events").fetchone()[0]
        payments = db.execute("SELECT count(*) FROM chain_payments").fetchone()[0]
        transfers = db.execute("SELECT count(*) FROM chain_transfers").fetchone()[0]
        assert not (transfers or payments)
        return {
            "scope": "Local screening only. Independent of the product team's Devnet rooms.",
            "build": "../../locomotion/checks/web-build.json",
            "motionPackageSHA256": checksum(ROOT / "locomotion/divine-eclipse-motion.unitypackage"),
            "sourceRevision": json.loads((ROOT / "locomotion/checks/package.json").read_text())["base"],
            "units": "Millionths of one simulated test USDC. No token transfers.",
            **match, "players": seats, "events": events, "uniqueEventIds": count,
            "paymentsOnChain": payments, "transfersOnChain": transfers,
        }


def main():
    report = rehearsal()
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    stills = {
        "aftertrain": "home", "opponents": "selection", "payview": "simulated-entry",
        "hit2": "preparation", "combatreal": "combat", "battlea": "forfeit",
    }
    report["frames"] = {}
    for name, dest in stills.items():
        src = SHOOT / (name + ".png")
        with Image.open(src) as shot:
            shot.convert("RGB").save(EVIDENCE / (dest + ".webp"), quality=94, method=5)
        report["frames"][dest + ".webp"] = checksum(src)
    report["clips"] = {}
    for take, dest in [("simulatedchoices", "rivals"), ("altar", "altar"), ("alliance", "alliance"),
                       ("final", "eclipse"), ("hunt", "combat"), ("relic", "relic")]:
        src = SHOOT / (take + ".webm")
        clip = ROOT / "site/media" / (dest + ".mp4")
        stream = json.loads(subprocess.check_output([
            "ffprobe", "-v", "error", "-show_streams", "-of", "json", str(clip)
        ]))["streams"]
        assert len(stream) == 1 and stream[0]["r_frame_rate"] == "30/1"
        report["clips"][clip.name] = {
            "type": "Independent simulated room" if dest == "rivals" else "Guided demonstration",
            "capture": src.name, "originalSHA256": checksum(src), "excerptSHA256": checksum(clip),
            "frames": int(stream[0]["nb_frames"]), "fps": 30,
        }
    (EVIDENCE / "webgl.json").write_text(json.dumps(report, indent=2) + "\n")
    print("Recorded six real WebGL excerpts, six full-frame captures and one independent local simulation.")


if __name__ == "__main__":
    main()
