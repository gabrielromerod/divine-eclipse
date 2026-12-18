using System;

namespace Divine.Persistence
{
    internal static class SchemaMigrations
    {
        private const string Replay = @"
CREATE TABLE room_snapshots (
    id TEXT PRIMARY KEY, state TEXT NOT NULL, mode TEXT NOT NULL, snapshot TEXT NOT NULL,
    saved_at INTEGER NOT NULL, recovery TEXT);
CREATE TABLE room_actions (
    seq INTEGER PRIMARY KEY AUTOINCREMENT, match_id TEXT NOT NULL, step INTEGER NOT NULL,
    time INTEGER NOT NULL, actor TEXT NOT NULL, kind TEXT NOT NULL, payload TEXT NOT NULL);
CREATE INDEX actions_in_order ON room_actions(match_id,seq);
CREATE UNIQUE INDEX event_position ON ledger_events(match_id,seq);";

        private const string FundingModes = @"
ALTER TABLE sessions ADD COLUMN mode TEXT NOT NULL DEFAULT 'legacy';
ALTER TABLE challenges ADD COLUMN mode TEXT NOT NULL DEFAULT 'legacy';
CREATE TABLE identity_modes(wallet TEXT PRIMARY KEY, mode TEXT NOT NULL CHECK (mode IN ('solana','simulated')));
CREATE TABLE bot_seats(match_id TEXT NOT NULL,wallet TEXT NOT NULL,difficulty TEXT NOT NULL,stake INTEGER NOT NULL,
    reason TEXT NOT NULL,PRIMARY KEY(match_id,wallet));
CREATE TABLE room_modes(id TEXT PRIMARY KEY, mode TEXT NOT NULL CHECK(mode IN ('solana','simulated')), difficulty TEXT NOT NULL);
INSERT INTO room_modes SELECT id, mode, 'normal' FROM room_snapshots;";

        private const string Decisions = @"
CREATE TABLE bot_decisions(match_id TEXT NOT NULL,step INTEGER NOT NULL,seat INTEGER NOT NULL,
  difficulty TEXT NOT NULL,role TEXT NOT NULL,intent TEXT NOT NULL,target INTEGER NOT NULL,slot INTEGER NOT NULL,
  x REAL NOT NULL,z REAL NOT NULL,health REAL NOT NULL,PRIMARY KEY(match_id,step,seat));";

        // Old events have no trusted wall-clock time. Zero means unavailable.
        private const string EventTime =
            "ALTER TABLE ledger_events ADD COLUMN recorded_at INTEGER NOT NULL DEFAULT 0 CHECK(recorded_at >= 0);";

        public static void Run(SqliteDatabase db)
        {
            db.Execute("PRAGMA busy_timeout=5000; PRAGMA foreign_keys=ON; PRAGMA journal_mode=WAL; PRAGMA synchronous=FULL;");
            db.InTransaction(() =>
            {
                db.Execute("CREATE TABLE IF NOT EXISTS schema_versions(version INTEGER PRIMARY KEY, applied_at INTEGER NOT NULL)");
                string[] migrations = { Schema.CreateAll, Replay, FundingModes, Decisions, ProofSchema.Create, EventTime };
                int current = Convert.ToInt32(db.Scalar("SELECT COALESCE(MAX(version),0) FROM schema_versions"));
                if (current > migrations.Length) throw new InvalidOperationException("DATABASE_NEWER_THAN_SERVER");
                for (int i = current; i < migrations.Length; i++)
                {
                    db.Execute(migrations[i]);
                    if(i==4)ProofBackfill.Run(db);
                    db.Execute("INSERT INTO schema_versions VALUES($n,unixepoch())", ("$n", i + 1));
                }
                return 0;
            });
        }
    }
}
