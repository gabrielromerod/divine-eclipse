using System;
using Divine.Core;

namespace Divine.Persistence
{
    /// <summary>
    /// The simulated wallet bank, the one deliberately fake part of the system. Wallets and the
    /// vault live in SQLite. Collecting and paying are idempotent per match and player, a wallet
    /// cannot pay more than it holds, and every grant is recorded. The Anchor program on Devnet
    /// replaces this class later behind the same ports.
    /// </summary>
    public sealed class SqliteCustody : ICustodyPort, IFaucet
    {
        private readonly SqliteDatabase _db;

        public SqliteCustody(SqliteDatabase db) { _db = db; }

        public long WalletBalance(string player) =>
            Convert.ToInt64(_db.Scalar("SELECT balance FROM wallets WHERE wallet = $w", ("$w", player)) ?? 0L);

        public long TotalInWallets() =>
            Convert.ToInt64(_db.Scalar("SELECT COALESCE(SUM(balance), 0) FROM wallets") ?? 0L);

        public long Grant(string wallet, long amount, string note)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            return _db.InTransaction(() =>
            {
                Credit(wallet, amount);
                _db.Execute("INSERT INTO grants (wallet, amount, note) VALUES ($w, $a, $n)",
                    ("$w", wallet), ("$a", amount), ("$n", note));
                return WalletBalance(wallet);
            });
        }

        public CollectStatus Collect(string matchId, string player, long amount) =>
            _db.InTransaction(() =>
            {
                if (_db.Scalar("SELECT 1 FROM wallets WHERE wallet = $w", ("$w", player)) == null)
                    return CollectStatus.UnknownWallet;
                if (Seen("collect:" + matchId + ":" + player)) return CollectStatus.AlreadyCollected;
                if (WalletBalance(player) < amount) return CollectStatus.InsufficientFunds;

                _db.Execute("UPDATE wallets SET balance = balance - $a WHERE wallet = $w", ("$a", amount), ("$w", player));
                Remember("collect:" + matchId + ":" + player);
                return CollectStatus.Collected;
            });

        public void Pay(string matchId, string player, long amount) =>
            _db.InTransaction(() =>
            {
                if (Seen("pay:" + matchId + ":" + player)) return 0;
                Credit(player, amount);
                Remember("pay:" + matchId + ":" + player);
                return 0;
            });

        private void Credit(string wallet, long amount) =>
            _db.Execute(
                "INSERT INTO wallets (wallet, balance) VALUES ($w, $a) " +
                "ON CONFLICT (wallet) DO UPDATE SET balance = balance + $a",
                ("$w", wallet), ("$a", amount));

        private bool Seen(string key) =>
            _db.Scalar("SELECT 1 FROM custody_ops WHERE op_key = $k", ("$k", key)) != null;

        private void Remember(string key) =>
            _db.Execute("INSERT INTO custody_ops (op_key) VALUES ($k)", ("$k", key));
    }
}
