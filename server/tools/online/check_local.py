"""Replay one completed local simulated match, without reading any key or session table."""
from collections import Counter, defaultdict
from hashlib import sha256
import json
from pathlib import Path
import sqlite3
import sys


def digest(kind, entries):
    h = sha256()

    def put(s):
        b = s.encode("utf-8")
        h.update(len(b).to_bytes(4, "little") + b)
    put("divine:event:v1")
    put(kind)
    h.update(len(entries).to_bytes(4, "little"))
    for entry in entries:
        put(entry["From"])
        put(entry["To"])
        h.update(entry["Amount"].to_bytes(8, "little"))
    return h.hexdigest()


def audit(path, room):
    db = sqlite3.connect(Path(path).resolve().as_uri() + "?mode=ro", uri=True)
    db.execute("BEGIN")

    def rows(query):
        return db.execute(query, (room,)).fetchall()

    (mode, difficulty), = rows("SELECT mode,difficulty FROM room_modes WHERE id=?")
    assert mode == "simulated" and not rows("SELECT 1 FROM chain_rooms WHERE id=?")
    (state, pot, reserve), = rows("SELECT state,pot,reserve FROM matches WHERE id=?")
    assert state == "Settled"
    (snapshot,), = rows("SELECT snapshot FROM room_snapshots WHERE id=?")
    snap = json.loads(snapshot)
    assert not snap["Out"]
    players = rows("""SELECT wallet,champion,stake,place,payout
        FROM match_players WHERE match_id=? ORDER BY place""")
    assert [p[3] for p in players] == [1, 2, 3, 4]
    assert {p[0] for p in players} == set(snap["Paid"]) == set(snap["Roster"])
    assert len(set(snap["Bots"])) == 2
    cash = defaultdict(int)
    totals = Counter()
    seen = set()
    ticks = Counter()
    received = Counter()
    moves = rows("""SELECT e.seq,e.event_id,e.type,e.entries,w.digest FROM ledger_events e
        LEFT JOIN ledger_witness w USING(match_id,seq,event_id)
        WHERE e.match_id=? ORDER BY seq""")
    for index, (seq, identity, kind, raw, expected) in enumerate(moves, 1):
        entries = json.loads(raw)
        assert seq == index and identity not in seen and identity.startswith(room + ":")
        assert digest(kind, entries) == expected
        seen.add(identity)
        totals[kind] += 1
        for entry in entries:
            amount, src, dst = entry["Amount"], entry["From"], entry["To"]
            assert type(amount) is int and amount > 0 and src != dst
            cash[src] -= amount
            cash[dst] += amount
            if kind == "credit_altar_tick":
                assert amount == 50_000
                ticks[dst] += 1
            if kind == "settle_payout":
                assert dst == "external"
                received[src] += amount
        assert all(n >= 0 or a == "external" for a, n in cash.items())
    assert totals["settle_payout"] == totals["start"] == 1 and totals["join"] == 4
    assert not any(cash.values())
    assert dict(cash) == dict(rows("SELECT account,balance FROM ledger_balances WHERE match_id=?"))
    assert pot == sum(2_000_000 + p[2] for p in players) == reserve + sum(p[4] for p in players)
    assert received["reserve"] == snap["Reserve"] == reserve
    assert not rows("SELECT 1 FROM chain_payments WHERE match_id=?")
    assert not rows("SELECT 1 FROM chain_transfers WHERE match_id=?")
    seats = []
    for who, champion, stake, place, payout in players:
        assert received["earnings:" + who] == snap["Payouts"][who] == payout
        assert snap["Places"][who] == place
        for kind in ("collect", "pay"):
            key = f"{kind}:{room}:{who}"
            count, = db.execute("SELECT count(*) FROM custody_ops WHERE op_key=?", (key,)).fetchone()
            assert count == int(kind == "collect" or payout > 0)
        role = "bot" if who in snap["Bots"] else "client"
        if who.startswith("qa-mac-"):
            role = "macOS QA peer"
        if who.startswith("qa-web-"):
            role = "WebGL"
        inputs = dict(db.execute("""SELECT kind,count(*) FROM room_actions
            WHERE match_id=? AND actor=? GROUP BY kind""", (room, who)))
        if role != "bot":
            assert inputs.get("Input", 0) > 0 and inputs.get("Attack", 0) > 0
        seats.append(dict(champion=champion, role=role, place=place, stake=stake, payout=payout,
                          altarTicks=ticks["earnings:" + who], actions=inputs))
    db.close()
    return dict(room=room, mode=mode, difficulty=difficulty, state=state, anchored=False,
                scope="Supplemental simulated rehearsal on one Mac. Excluded from phone acceptance.",
                seconds=snap["Now"]-snap["Started"], pot=pot, reserve=reserve,
                eventIds=len(seen), eventDigestsVerified=len(moves), events=totals,
                accountsAtZero=len(cash), residue=sum(map(abs, cash.values())), seats=seats)


if __name__ == "__main__":
    if not __debug__:
        raise SystemExit("Do not disable assertions")
    print(json.dumps(audit(*sys.argv[1:]), indent=2))
