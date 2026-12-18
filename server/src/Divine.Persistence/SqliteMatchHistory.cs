using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Core;

namespace Divine.Persistence
{
    /// <summary>Finished matches and player totals in SQLite. Recording the same match twice counts once.</summary>
    public sealed class SqliteMatchHistory : IMatchHistory
    {
        private readonly SqliteDatabase _db;

        public SqliteMatchHistory(SqliteDatabase db) { _db = db; }

        public void Record(MatchRecord record) => _db.InTransaction(() =>
        {
            int added = _db.Execute("INSERT OR IGNORE INTO matches (id, state, pot, reserve, ended_at) VALUES ($i, $s, $p, $r, $e)",
                ("$i", record.Id), ("$s", record.State), ("$p", record.Pot), ("$r", record.Reserve), ("$e", record.EndedAt));
            if (added == 0) return 0;
            foreach (SeatRecord seat in record.Seats)
            {
                _db.Execute("INSERT INTO match_players (match_id, wallet, champion, pantheon, stake, place, payout) VALUES ($m, $w, $c, $p, $s, $l, $y)",
                    ("$m", record.Id), ("$w", seat.Wallet), ("$c", seat.Champion), ("$p", seat.Pantheon), ("$s", seat.Stake), ("$l", seat.Place), ("$y", seat.Payout));
                if (record.State == "Settled") AddToTotals(seat);
            }
            return 0;
        });

        private void AddToTotals(SeatRecord seat) => _db.Execute(
            "INSERT INTO player_stats (wallet, matches, wins, podiums, total_won, total_staked, best_place) VALUES ($w, 1, $win, $pod, $won, $stk, $pl) " +
            "ON CONFLICT (wallet) DO UPDATE SET matches = matches + 1, wins = wins + $win, podiums = podiums + $pod, " +
            "total_won = total_won + $won, total_staked = total_staked + $stk, " +
            "best_place = CASE WHEN best_place = 0 OR $pl < best_place THEN $pl ELSE best_place END",
            ("$w", seat.Wallet), ("$win", seat.Place == 1 ? 1 : 0), ("$pod", seat.Place <= 3 ? 1 : 0),
            ("$won", seat.Payout), ("$stk", seat.Stake), ("$pl", seat.Place));

        public PlayerStats Stats(string wallet)
        {
            var row = _db.Query("SELECT matches, wins, podiums, total_won, total_staked, best_place FROM player_stats WHERE wallet = $w", ("$w", wallet)).FirstOrDefault();
            return row == null ? PlayerStats.None
                : new PlayerStats(Convert.ToInt32(row[0]), Convert.ToInt32(row[1]), Convert.ToInt32(row[2]), Convert.ToInt64(row[3]), Convert.ToInt64(row[4]), Convert.ToInt32(row[5]));
        }

        public IReadOnlyList<MatchRecord> Recent(string wallet, int take)
        {
            var ids = _db.Query("SELECT m.id FROM matches m JOIN match_players p ON p.match_id = m.id WHERE p.wallet = $w ORDER BY m.ended_at DESC, m.id DESC LIMIT $n",
                ("$w", wallet), ("$n", Math.Clamp(take, 1, 100))).Select(r => (string)r[0]!).ToList();
            return ids.Select(Load).ToList();
        }

        private MatchRecord Load(string id)
        {
            var m = _db.Query("SELECT state, pot, reserve, ended_at FROM matches WHERE id = $i", ("$i", id)).First();
            var seats = _db.Query("SELECT wallet, champion, pantheon, stake, place, payout FROM match_players WHERE match_id = $i ORDER BY place", ("$i", id))
                .Select(r => new SeatRecord((string)r[0]!, (string)r[1]!, (string)r[2]!, Convert.ToInt64(r[3]), Convert.ToInt32(r[4]), Convert.ToInt64(r[5]))).ToList();
            return new MatchRecord(id, (string)m[0]!, Convert.ToInt64(m[1]), Convert.ToInt64(m[2]), Convert.ToInt64(m[3]), seats);
        }
    }
}
