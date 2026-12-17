using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Core;

namespace Divine.Persistence
{
    /// <summary>Rankings read straight from the player totals; players without a nickname are left out.</summary>
    public sealed class SqliteLeaderboard : ILeaderboard
    {
        private readonly SqliteDatabase _db;

        public SqliteLeaderboard(SqliteDatabase db) { _db = db; }

        public IReadOnlyList<Leader> Top(int take) => _db.Query(
            @"SELECT s.wallet, i.name, i.country, s.wins, s.matches, s.total_won FROM player_stats s
              JOIN profile_info i ON i.wallet = s.wallet WHERE s.matches > 0
              ORDER BY s.wins DESC, s.total_won DESC, s.wallet LIMIT $n", ("$n", take))
            .Select(r => new Leader((string)r[0]!, (string)r[1]!, (string)r[2]!, Convert.ToInt32(r[3]), Convert.ToInt32(r[4]), Convert.ToInt64(r[5])))
            .ToList();

        public IReadOnlyList<CountryWins> Countries(int take) => _db.Query(
            @"SELECT i.country, SUM(s.wins), COUNT(*) FROM player_stats s
              JOIN profile_info i ON i.wallet = s.wallet WHERE s.matches > 0
              GROUP BY i.country ORDER BY SUM(s.wins) DESC, i.country LIMIT $n", ("$n", take))
            .Select(r => new CountryWins((string)r[0]!, Convert.ToInt32(r[1]), Convert.ToInt32(r[2])))
            .ToList();
    }
}
