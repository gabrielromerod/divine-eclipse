"""Local fixtures for the evidence collector. These are not device runs."""
import json
import sqlite3
import unittest

from restart_probe import capture


class ProbeTests(unittest.TestCase):
    def setUp(self):
        self.db = sqlite3.connect(":memory:")
        self.addCleanup(self.db.close)
        self.db.executescript("""
        CREATE TABLE room_snapshots(id,state,mode,saved_at,recovery,snapshot);
        CREATE TABLE ledger_events(match_id,seq,event_id,type,entries,recorded_at);
        CREATE TABLE room_actions(match_id,actor,seq,step,time,kind);
        CREATE TABLE chain_rooms(id);
        CREATE TABLE chain_payments(id);
        CREATE TABLE chain_transfers(id);
        """)
        self.snap = dict(Id="m1", Mode="simulated", Steps=3601, Started=100, Now=220,
                         Roster=["phone", "a", "b", "c"], Bots=["a", "b", "c"], Out=[],
                         Paid=["phone", "a", "b", "c"], Remaining={},
                         CheckpointTimes=[30, 60, 90, 120], CheckpointEvents=[5, 5, 5, 5])
        self.db.execute("INSERT INTO room_snapshots VALUES('m1','Combat','simulated',220,NULL,?)",
                        (json.dumps(self.snap),))
        self.db.executemany("INSERT INTO ledger_events VALUES('m1',?,?,?,'[]',100)",
                            [(i, f"e{i}", kind) for i, kind in enumerate(["join"] * 4 + ["start"], 1)])
        self.orders(1)
        self.before = capture(self.db, "m1", "phone", None)
        self.db.execute("INSERT INTO room_actions VALUES('m1','phone',4,3601,220,'Stop')")
        self.snap["Remaining"] = {"phone": 60}
        self.db.execute("UPDATE room_snapshots SET saved_at=310,recovery='restored',snapshot=?",
                        (json.dumps(self.snap),))

    def orders(self, start):
        self.db.executemany("INSERT INTO room_actions VALUES('m1','phone',?,?,?,?)",
                            [(i, 10 if i < 4 else 3620, 101 if i < 4 else 221, action)
                             for i, action in enumerate(["Input", "Attack", "Ability"], start)])

    def read(self):
        return capture(self.db, "m1", "phone", self.before)

    def finish(self):
        self.snap.update(Now=300, Steps=6000, Remaining={})
        self.db.execute("UPDATE room_snapshots SET state='Settled',saved_at=390,snapshot=?", (json.dumps(self.snap),))
        for seq, kind in enumerate(("settle_distribute", "settle_payout"), 6):
            self.db.execute("INSERT INTO ledger_events VALUES('m1',?,?,?,'[]',390)", (seq, f"e{seq}", kind))

    def test_frozen_clock_and_resumed_orders(self):
        self.assertEqual(60, self.read()["reconnectSeconds"])
        self.assertEqual(90, self.read()["frozenSeconds"])
        self.finish()
        with self.assertRaises(AssertionError):
            self.read()  # Client has not sent inputs yet.
        self.orders(5)
        self.assertEqual(90, self.read()["frozenSeconds"])

    def test_integrity(self):
        self.finish()
        self.orders(5)
        for statement in [
            "UPDATE room_actions SET step=3602 WHERE kind='Stop'",
            "UPDATE room_actions SET time=221 WHERE kind='Stop'",
            "UPDATE ledger_events SET entries='changed' WHERE seq=1",
            "UPDATE ledger_events SET type='forfeit' WHERE seq=5",
            "UPDATE room_snapshots SET saved_at=300",
            "UPDATE room_snapshots SET recovery=NULL",
            "UPDATE room_snapshots SET mode='solana'",
            "UPDATE room_snapshots SET snapshot=json_set(snapshot,'$.CheckpointEvents[1]',4)",
            "INSERT INTO ledger_events VALUES('m1',8,'other','settle_payout','[]',390)",
            "INSERT INTO chain_payments VALUES('m1')",
            "INSERT INTO room_snapshots VALUES('m2','Combat','simulated',221,NULL,'{}')",
        ]:
            with self.subTest(statement):
                self.db.execute("SAVEPOINT trial")
                self.db.execute(statement)
                with self.assertRaises(AssertionError):
                    self.read()
                self.db.execute("ROLLBACK TO trial")
                self.db.execute("RELEASE trial")
