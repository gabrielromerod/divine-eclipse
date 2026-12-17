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

        public static void Run(SqliteDatabase db)
        {
            db.Execute("PRAGMA busy_timeout=5000; PRAGMA foreign_keys=ON; PRAGMA journal_mode=WAL; PRAGMA synchronous=FULL;");
            db.InTransaction(() =>
            {
                db.Execute("CREATE TABLE IF NOT EXISTS schema_versions(version INTEGER PRIMARY KEY, applied_at INTEGER NOT NULL)");
                string[] migrations = { Schema.CreateAll, Replay };
                int current = Convert.ToInt32(db.Scalar("SELECT COALESCE(MAX(version),0) FROM schema_versions"));
                if (current > migrations.Length) throw new InvalidOperationException("DATABASE_NEWER_THAN_SERVER");
                for (int i = current; i < migrations.Length; i++)
                {
                    db.Execute(migrations[i]);
                    db.Execute("INSERT INTO schema_versions VALUES($n,unixepoch())", ("$n", i + 1));
                }
                return 0;
            });
        }
    }
}
