namespace Divine.Persistence
{
    /// <summary>
    /// The on-chain payments the server has confirmed. A transaction signature can pay for only one
    /// player in one match, so replaying the same signature never buys a second entry.
    /// </summary>
    public sealed class ChainPaymentLog
    {
        private readonly SqliteDatabase _db;
        public ChainPaymentLog(SqliteDatabase db) { _db = db; }

        /// <summary>Stores the payment. False when this signature already paid for someone else or another match.</summary>
        public bool Record(string signature, string matchId, string wallet, long amount) =>
            _db.InTransaction(() =>
            {
                object? owner = _db.Scalar("SELECT match_id || ':' || wallet FROM chain_payments WHERE signature = $s", ("$s", signature));
                if (owner != null) return owner.ToString() == matchId + ":" + wallet;
                _db.Execute("INSERT INTO chain_payments (signature, match_id, wallet, amount) VALUES ($s, $m, $w, $a)",
                    ("$s", signature), ("$m", matchId), ("$w", wallet), ("$a", amount));
                return true;
            });

        public bool Has(string matchId, string wallet, long amount) =>
            _db.Scalar("SELECT 1 FROM chain_payments WHERE match_id = $m AND wallet = $w AND amount >= $a",
                ("$m", matchId), ("$w", wallet), ("$a", amount)) != null;
    }
}
