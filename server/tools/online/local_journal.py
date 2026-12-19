"""Verify simulated economic transfers and project a single voluntary exit."""
from collections import Counter
from hashlib import sha256
import json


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


def single_exit(room, android, snap, moves, players, cash, totals, broken):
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
            assert earned > 0 and stake > 0 and protected == payout and place == 0
            if broken:
                breaks = [r for r in ledger if r["type"] == "break_armor"
                          and all(e["from"] == "armor:" + android for e in r["entries"])]
                assert len(breaks) == 3 and armor == 0
                assert sum(e["amount"] for r in breaks for e in r["entries"]) >= stake
                assert all(any(e["to"] in {"earnings:" + w for w in others}
                               for e in r["entries"]) for r in breaks)
            else:
                assert protected > 0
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
