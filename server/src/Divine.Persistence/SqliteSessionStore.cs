using System;
using Divine.Core;

namespace Divine.Persistence
{
    /// <summary>Login challenges and sessions, kept across restarts.</summary>
    public sealed class SqliteSessionStore : ISessionStore
    {
        private readonly SqliteDatabase _db;

        public SqliteSessionStore(SqliteDatabase db) { _db = db; }

        public void SaveChallenge(string challenge, string wallet, long expiresAt) =>
            _db.Execute("INSERT INTO challenges (text, wallet, expires) VALUES ($t, $w, $e)",
                ("$t", challenge), ("$w", wallet), ("$e", expiresAt));

        public StoredChallenge? TakeChallenge(string challenge) =>
            _db.InTransaction(() =>
            {
                var rows = _db.Query("SELECT wallet, expires FROM challenges WHERE text = $t", ("$t", challenge));
                if (rows.Count == 0) return null;
                _db.Execute("DELETE FROM challenges WHERE text = $t", ("$t", challenge));
                return new StoredChallenge((string)rows[0][0]!, Convert.ToInt64(rows[0][1]));
            });

        public void SaveSession(string token, string wallet, long expiresAt) =>
            _db.Execute("INSERT INTO sessions (token, wallet, expires) VALUES ($t, $w, $e)",
                ("$t", token), ("$w", wallet), ("$e", expiresAt));

        public StoredSession? FindSession(string token)
        {
            var rows = _db.Query("SELECT wallet, expires FROM sessions WHERE token = $t", ("$t", token));
            return rows.Count == 0 ? null : new StoredSession((string)rows[0][0]!, Convert.ToInt64(rows[0][1]));
        }
    }
}
