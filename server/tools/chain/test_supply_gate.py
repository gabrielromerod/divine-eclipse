"""Synthetic custody fixtures, outside every project wallet and database."""
import sqlite3
from pathlib import Path
from tempfile import TemporaryDirectory
from unittest import TestCase
from supply_gate import allow


class MaintenanceTests(TestCase):
    def test_database_gate(self):
        with TemporaryDirectory() as folder:
            root=Path(folder)/"secrets"
            root.mkdir()
            self.assertTrue(allow(root,"bots-first"))
            with sqlite3.connect(root/"room.db") as db:
                self.assertFalse(allow(root,"A09"))
                db.executescript("""
                    CREATE TABLE schema_versions(version); INSERT INTO schema_versions VALUES(6);
                    CREATE TABLE chain_rooms(id,mode,status); INSERT INTO chain_rooms VALUES(1,'solana','held');
                    CREATE TABLE room_snapshots(id,mode,state); INSERT INTO room_snapshots VALUES(1,'solana','Combat');
                    CREATE TABLE chain_transfers(match_id,status,signature);
                    CREATE TABLE chain_payments(match_id);
                    CREATE TABLE ledger_balances(match_id,balance); INSERT INTO ledger_balances VALUES(1,1);
                """)
                self.assertFalse(allow(root,"A09"))
                for sql in ["UPDATE chain_rooms SET status='confirmed'",
                            "UPDATE room_snapshots SET state='Settled'",
                            "INSERT INTO chain_transfers VALUES(1,'pending','')",
                            "UPDATE ledger_balances SET balance=0"]:
                    db.execute(sql)
                    db.commit()
                    self.assertFalse(allow(root,"A09"))
                db.execute("UPDATE chain_transfers SET status='paid',signature='test'")
                db.commit()
                self.assertTrue(allow(root,"A09"))
                db.execute("UPDATE schema_versions SET version=5")
                db.commit()
                self.assertFalse(allow(root,"A09"))

    def test_cannot_switch_past_a_partial_operation(self):
        with TemporaryDirectory() as folder:
            root=Path(folder)/"secrets"
            first=root/"supply-a09"
            first.mkdir(parents=True)
            (first/"x.signed.json").touch()
            self.assertFalse(allow(root,"A10"))
            self.assertTrue(allow(root,"A09"))
            (first/"verified.json").touch()
            room=root/"lab"/"A09"
            room.mkdir(parents=True)
            (room/"started.json").touch()
            self.assertFalse(allow(root,"A10"))
            (room/"verified.json").touch()
            self.assertTrue(allow(root,"A10"))
