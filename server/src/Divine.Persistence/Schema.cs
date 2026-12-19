namespace Divine.Persistence
{
    /// <summary>The tables of the SQLite database, in modules: money and login here, history and catalog beside it. Created on first use.</summary>
    internal static class Schema
    {
        public const string Money = @"
CREATE TABLE IF NOT EXISTS ledger_events (
    match_id TEXT NOT NULL, event_id TEXT NOT NULL, seq INTEGER NOT NULL,
    type TEXT NOT NULL, entries TEXT NOT NULL, PRIMARY KEY (match_id, event_id));
CREATE TABLE IF NOT EXISTS ledger_balances (
    match_id TEXT NOT NULL, account TEXT NOT NULL, balance INTEGER NOT NULL,
    PRIMARY KEY (match_id, account));
CREATE TABLE IF NOT EXISTS wallets (wallet TEXT PRIMARY KEY, balance INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS custody_ops (op_key TEXT PRIMARY KEY);
CREATE TABLE IF NOT EXISTS chain_payments (
    signature TEXT PRIMARY KEY, match_id TEXT NOT NULL, wallet TEXT NOT NULL, amount INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS linked_wallets (account TEXT PRIMARY KEY, address TEXT NOT NULL UNIQUE);
CREATE TABLE IF NOT EXISTS chain_transfers (
    match_id TEXT NOT NULL, wallet TEXT NOT NULL, amount INTEGER NOT NULL,
    status TEXT NOT NULL DEFAULT 'pending', signature TEXT, sent_at INTEGER NOT NULL DEFAULT 0,
    attempts INTEGER NOT NULL DEFAULT 0, retry_at INTEGER NOT NULL DEFAULT 0, error TEXT,
    PRIMARY KEY (match_id, wallet));
CREATE TABLE IF NOT EXISTS grants (
    id INTEGER PRIMARY KEY AUTOINCREMENT, wallet TEXT NOT NULL, amount INTEGER NOT NULL, note TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS profiles (wallet TEXT PRIMARY KEY, wins INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS profile_info (wallet TEXT PRIMARY KEY, name TEXT NOT NULL, country TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS pantheons (name TEXT PRIMARY KEY, wins INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS challenges (text TEXT PRIMARY KEY, wallet TEXT NOT NULL, expires INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS sessions (token TEXT PRIMARY KEY, wallet TEXT NOT NULL, expires INTEGER NOT NULL);";

        /// <summary>Every table, in the order they are created.</summary>
        public const string CreateAll = Money + "\n" + SchemaHistory.Tables + "\n" + SchemaCatalog.Tables;
    }
}
