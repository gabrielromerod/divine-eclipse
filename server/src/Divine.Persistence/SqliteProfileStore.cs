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

        public (string Name, string Country) Info(string wallet)
        {
            var row = _db.Query("SELECT name, country FROM profile_info WHERE wallet = $w", ("$w", wallet)).FirstOrDefault();
            return row == null ? ("", "") : ((string)row[0]!, (string)row[1]!);
        }

        public void SetInfo(string wallet, string name, string country) =>
            _db.Execute(
                "INSERT INTO profile_info (wallet, name, country) VALUES ($w, $n, $c) " +
                "ON CONFLICT (wallet) DO UPDATE SET name = $n, country = $c",
                ("$w", wallet), ("$n", name), ("$c", country));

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
