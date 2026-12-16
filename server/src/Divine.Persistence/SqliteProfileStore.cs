using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Core;

namespace Divine.Persistence
{
    /// <summary>Player wins and the global pantheon score, kept across restarts.</summary>
    public sealed class SqliteProfileStore : IProfileStore
    {
        private readonly SqliteDatabase _db;

        public SqliteProfileStore(SqliteDatabase db) { _db = db; }

        public int Wins(string wallet) =>
            Convert.ToInt32(_db.Scalar("SELECT wins FROM profiles WHERE wallet = $w", ("$w", wallet)) ?? 0);

        public void RecordWin(string wallet, string pantheon) =>
            _db.InTransaction(() =>
            {
                _db.Execute(
                    "INSERT INTO profiles (wallet, wins) VALUES ($w, 1) ON CONFLICT (wallet) DO UPDATE SET wins = wins + 1",
                    ("$w", wallet));
                _db.Execute(
                    "INSERT INTO pantheons (name, wins) VALUES ($p, 1) ON CONFLICT (name) DO UPDATE SET wins = wins + 1",
                    ("$p", pantheon));
                return 0;
            });

        public IReadOnlyDictionary<string, int> PantheonWins() => _db
            .Query("SELECT name, wins FROM pantheons ORDER BY wins DESC, name")
            .ToDictionary(r => (string)r[0]!, r => Convert.ToInt32(r[1]));
    }
}
