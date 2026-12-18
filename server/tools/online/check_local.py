"""Replay one completed local simulated match, without reading any key or session table."""
from collections import Counter, defaultdict
from contextlib import closing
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


def single_exit(room, android, snap, moves, players, cash, totals):
    """Project a local four-seat rehearsal into the independent chain verifier's input."""
    others = [w for w in snap["Roster"] if w != android]
    assert len(others) == 3 and set(others) == set(snap["Standings"]) == set(snap["Places"])
    assert totals["forfeit"] == 1
    by_id = {w: (stake, place, payout) for w, _, stake, place, payout in players}
    people = [dict(wallet=w, stake=by_id[w][0], paid=True, abandoned=w == android, bot=w in snap["Bots"])
              for w in snap["Roster"]]
    ledger = []
    before = Counter()
    shares = []
    for seq, identity, kind, raw, _ in moves:
        entries = [dict(amount=e["Amount"], to=e["To"], **{"from": e["From"]}) for e in json.loads(raw)]
        if kind == "forfeit":
            assert identity == room + ":forfeit:" + android
            stake, place, payout = by_id[android]
            earned, armor = before["earnings:" + android], before["armor:" + android]
            protected = min(stake, armor)
            assert earned > 0 and protected == payout > 0 and place == 0
            per_person, extra = divmod(earned + armor - protected, len(others))
            shares = [per_person + int(i < extra) for i in range(len(others))]
            expected = [("armor:" + android, "returned:" + android, protected),
                        ("armor:" + android, "forfeit", armor - protected),
                        ("earnings:" + android, "forfeit", earned)]
            expected.extend(("forfeit", "earnings:" + w, share) for w, share in zip(others, shares))
            assert [(e["from"], e["to"], e["amount"]) for e in entries] == [e for e in expected if e[2] > 0]
        for e in entries:
            before[e["from"]] -= e["amount"]
            before[e["to"]] += e["amount"]
        ledger.append(dict(seq=seq, eventId=identity, type=kind, entries=entries))
    assert shares
    rows = [dict(wallet=w, place=by_id[w][1], payout=by_id[w][2]) for w in snap["Standings"]]
    base = dict(id=room, mode="simulated", state="Settled")
    return dict(mode="simulated", modeKey=sha256(room.encode()).hexdigest(), room=dict(**base, players=people),
                ledger=ledger, balances=dict(cash), receipt=dict(**base, standings=snap["Standings"],
                    platformReserve=snap["Reserve"], payouts=snap["Payouts"], rows=rows))


def audit(path, room, android=None, trial=None):
    assert trial is None or (trial in {"reconnect", "phone", "cross-phone", "exit-phone"} and android)
    android_role = "Android phone" if trial in {"phone", "cross-phone", "exit-phone"} else "Android emulator"
    with closing(sqlite3.connect(Path(path).resolve().as_uri() + "?mode=ro", uri=True)) as db:
        db.execute("BEGIN")
        return replay(db, room, android, trial, android_role)


def replay(db, room, android, trial, android_role):

    def rows(query):
        return db.execute(query, (room,)).fetchall()

    (mode, difficulty), = rows("SELECT mode,difficulty FROM room_modes WHERE id=?")
    assert mode == "simulated" and not rows("SELECT 1 FROM chain_rooms WHERE id=?")
    (state, pot, reserve), = rows("SELECT state,pot,reserve FROM matches WHERE id=?")
    assert state == "Settled"
    (snapshot,), = rows("SELECT snapshot FROM room_snapshots WHERE id=?")
    snap = json.loads(snapshot)
    leaving = trial == "exit-phone"
    assert snap["Out"] == ([android] if leaving else [])
    players = rows("""SELECT wallet,champion,stake,place,payout
        FROM match_players WHERE match_id=? ORDER BY place""")
    assert [p[3] for p in players] == ([0, 1, 2, 3] if leaving else [1, 2, 3, 4])
    assert {p[0] for p in players} == set(snap["Paid"]) == set(snap["Roster"])
    assert len(set(snap["Bots"])) == (3 if trial in {"reconnect", "phone", "exit-phone"} else 1 if android else 2)
    if android:
        assert android in snap["Roster"] and android not in snap["Bots"]
        assert all(name not in snap["Bots"] for name in snap["Roster"] if name.startswith(("qa-mac-", "qa-web-")))
    cash = defaultdict(int)
    totals = Counter()
    seen = set()
    ticks = Counter()
    received = Counter()
    allocations = []
    moves = rows("""SELECT e.seq,e.event_id,e.type,e.entries,w.digest FROM ledger_events e
        LEFT JOIN ledger_witness w USING(match_id,seq,event_id)
        WHERE e.match_id=? ORDER BY seq""")
    for index, (seq, identity, kind, raw, expected) in enumerate(moves, 1):
        entries = json.loads(raw)
        assert seq == index and identity not in seen and identity.startswith(room + ":")
        assert digest(kind, entries) == expected
        seen.add(identity)
        totals[kind] += 1
        if kind == "credit_contract" and len(entries) > 1:
            assert all(e["From"] == "contract-reserve" for e in entries)
            assert len({e["To"] for e in entries}) == len(entries)
            assert sum(e["Amount"] for e in entries) == 800_000
            allocations.append(dict(seq=seq, id=identity, shares=[e["Amount"] for e in entries], digest=expected))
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
        # SettlementService sweeps earnings, remaining armor and protected refunds separately.
        parts = {a: received[a + ":" + who] for a in ("earnings", "armor", "returned")}
        assert sum(parts.values()) == snap["Payouts"][who] == payout
        assert (0 if who in snap["Out"] else snap["Places"][who]) == place
        for kind in ("collect", "pay"):
            key = f"{kind}:{room}:{who}"
            count, = db.execute("SELECT count(*) FROM custody_ops WHERE op_key=?", (key,)).fetchone()
            assert count == int(kind == "collect" or payout > 0)
        role = "bot" if who in snap["Bots"] else "client"
        if who.startswith("qa-mac-"):
            role = "macOS QA peer"
        if who.startswith("qa-web-"):
            role = "WebGL"
        if android and who == android:
            role = android_role
        inputs = dict(db.execute("""SELECT kind,count(*) FROM room_actions
            WHERE match_id=? AND actor=? GROUP BY kind""", (room, who)))
        if role != "bot":
            assert inputs.get("Input", 0) > 0 and inputs.get("Attack", 0) > 0
        seats.append(dict(champion=champion, role=role, place=place, stake=stake, payout=payout,
                          altarTicks=ticks["earnings:" + who], actions=inputs))
        if android:
            seats[-1]["payoutComponents"] = parts
    assert sum(received.values()) == pot
    if android:
        roles = {"bot", android_role}
        if not trial or trial == "cross-phone":
            roles.update({"macOS QA peer", "WebGL"})
        assert {p["role"] for p in seats} == roles
        assert all(p["actions"].get("Ability", 0) > 0 for p in seats if p["role"] != "bot")
    result = dict(room=room, mode=mode, difficulty=difficulty, state=state, anchored=False,
                scope="Supplemental simulated rehearsal on one Mac. Excluded from phone acceptance.",
                seconds=snap["Now"]-snap["Started"], pot=pot, reserve=reserve,
                eventIds=len(seen), eventDigestsVerified=len(moves), events=totals,
                accountsAtZero=len(cash), residue=sum(map(abs, cash.values())), seats=seats)
    if trial:
        if leaving:
            assert next(s for s in seats if s["role"] == android_role)["actions"].get("Leave") == 1
            result["exitJournal"] = single_exit(room, android, snap, moves, players, cash, totals)
        if trial in {"phone", "cross-phone", "exit-phone"}:
            result["scope"] = "Supplemental physical rehearsal. Local ledger only. Excluded from MagicBlock acceptance."
        times = rows("SELECT recorded_at FROM ledger_events WHERE match_id=? ORDER BY seq")
        assert times == sorted(times) and times[0][0] > 0
        ended, = rows("SELECT ended_at FROM matches WHERE id=?")[0]
        assert ended >= times[-1][0]
        result.update(firstEventUtc=times[0][0], lastEventUtc=times[-1][0], endedAtUtc=ended)
    if allocations:
        result["alliances"] = allocations
    return result


if __name__ == "__main__":
    if not __debug__:
        raise SystemExit("Do not disable assertions")
    print(json.dumps(audit(*sys.argv[1:]), indent=2))
