"""Collect and compare sanitized combat checkpoints in a supplemental phone rehearsal."""
from collections import Counter
from contextlib import closing
from hashlib import sha256
import json
from pathlib import Path
import sqlite3
import sys


def fingerprint(events):
    payload = json.dumps(events, ensure_ascii=False, separators=(",", ":"))
    return sha256(payload.encode()).hexdigest()


def check(path, room, player, before=None):
    with closing(sqlite3.connect(Path(path).resolve().as_uri() + "?mode=ro", uri=True)) as db:
        db.execute("BEGIN")
        return capture(db, room, player, before)


def capture(db, room, player, before):
    assert list(db.execute("SELECT id FROM room_snapshots WHERE state NOT IN ('Settled','Cancelled')")) in (
        [], [(room,)])
    assert all(not db.execute("SELECT 1 FROM " + name + " LIMIT 1").fetchone()
               for name in ("chain_rooms", "chain_payments", "chain_transfers"))
    state, mode, saved, recovery, raw = db.execute(
        "SELECT state,mode,saved_at,recovery,snapshot FROM room_snapshots WHERE id=?", (room,)).fetchone()
    data = json.loads(raw)
    assert data["Mode"] == mode == "simulated" and data["Id"] == room
    assert set(data["Roster"]) - set(data["Bots"]) == {player}
    assert len(data["Roster"]) == len(data["Paid"]) == 4 and not data["Out"]
    assert state in ("Combat", "SuddenDeath", "Settled")
    events = list(db.execute("""SELECT seq,event_id,type,entries,recorded_at FROM ledger_events
        WHERE match_id=? ORDER BY seq""", (room,)))
    counts = Counter(e[2] for e in events)
    assert counts["join"] == 4 and counts["start"] == 1 and counts["forfeit"] == 0
    assert len({e[1] for e in events}) == len(events) and len(events) == events[-1][0]
    actions = list(db.execute("""SELECT seq,step,time,kind FROM room_actions
        WHERE match_id=? AND actor=? ORDER BY seq""", (room, player)))
    assert {"Ability", "Attack", "Input"} <= {a[3] for a in actions}
    assert all(a[3] != "Leave" for a in actions)
    record = dict(room=room, mode=mode, phase=state, savedUtc=saved, recovery=recovery, step=data["Steps"],
                  elapsed=data["Now"]-data["Started"], reconnectSeconds=data["Remaining"].get(player),
                  checkpoints=data["CheckpointTimes"], checkpointEvents=data["CheckpointEvents"],
                  eventCount=len(events), eventSha256=fingerprint(events), inputEnd=actions[-1][0],
                  phoneCommands=len(actions), playerAbandoned=False)
    if before is None:
        assert state == "Combat" and recovery is None and not data["Remaining"]
        return record
    assert recovery == "restored" and before["room"] == room and before["mode"] == mode
    assert fingerprint(events[:before["eventCount"]]) == before["eventSha256"]
    for field in ("checkpoints", "checkpointEvents"):
        assert record[field][:len(before[field])] == before[field]
    changes = [a for a in actions if a[0] > before["inputEnd"]]
    first = changes[0]
    assert first[1:] == (before["step"], data["Started"] + before["elapsed"], "Stop")
    delay = (saved-before["savedUtc"]) - (record["elapsed"]-before["elapsed"])
    observed = Counter(a[3] for a in changes[1:])
    record.update(ledgerPrefixMatches=True, checkpointsMatch=True, restoredAtStep=first[1],
                  frozenSeconds=delay, phoneCommandsAfterRestore=observed)
    if state == "Settled":
        assert counts["settle_distribute"] == counts["settle_payout"] == 1
        assert observed["Input"] > 0 and observed["Attack"] > 0 and observed["Ability"] > 0
        assert 0 < delay <= 600
    return record


if __name__ == "__main__":
    if not __debug__:
        raise SystemExit("Do not disable assertions")
    prior = json.loads(Path(sys.argv[4]).read_text()) if len(sys.argv) == 5 else None
    print(json.dumps(check(*sys.argv[1:4], prior), indent=2))
