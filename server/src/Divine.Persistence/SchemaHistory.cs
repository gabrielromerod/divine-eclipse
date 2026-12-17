namespace Divine.Persistence
{
    /// <summary>Tables for finished matches and per-player totals.</summary>
    internal static class SchemaHistory
    {
        public const string Tables = @"
CREATE TABLE IF NOT EXISTS matches (
    id TEXT PRIMARY KEY, state TEXT NOT NULL, pot INTEGER NOT NULL, reserve INTEGER NOT NULL, ended_at INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS match_players (
    match_id TEXT NOT NULL, wallet TEXT NOT NULL, champion TEXT NOT NULL, pantheon TEXT NOT NULL,
    stake INTEGER NOT NULL, place INTEGER NOT NULL, payout INTEGER NOT NULL, PRIMARY KEY (match_id, wallet));
CREATE INDEX IF NOT EXISTS idx_match_players_wallet ON match_players (wallet, match_id);
CREATE TABLE IF NOT EXISTS player_stats (
    wallet TEXT PRIMARY KEY, matches INTEGER NOT NULL DEFAULT 0, wins INTEGER NOT NULL DEFAULT 0,
    podiums INTEGER NOT NULL DEFAULT 0, total_won INTEGER NOT NULL DEFAULT 0, total_staked INTEGER NOT NULL DEFAULT 0,
    best_place INTEGER NOT NULL DEFAULT 0);";
    }
}
