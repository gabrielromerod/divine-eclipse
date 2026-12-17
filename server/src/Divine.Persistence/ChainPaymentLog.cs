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
                if(amount<=0||string.IsNullOrWhiteSpace(signature))return false;
                var existing=_db.Query(@"SELECT signature,match_id,wallet,amount FROM chain_payments
                    WHERE signature=$s OR (match_id=$m AND wallet=$w)",("$s",signature),("$m",matchId),("$w",wallet));
                if(existing.Count>0)return existing.Count==1 && Equals(existing[0][0],signature)
                    && Equals(existing[0][1],matchId) && Equals(existing[0][2],wallet) && Equals(existing[0][3],amount);
                _db.Execute("INSERT INTO chain_payments (signature, match_id, wallet, amount) VALUES ($s, $m, $w, $a)",
                    ("$s", signature), ("$m", matchId), ("$w", wallet), ("$a", amount));
                return true;
            });

        public bool Has(string matchId, string wallet, long amount) =>
            _db.Scalar("SELECT 1 FROM chain_payments WHERE match_id = $m AND wallet = $w AND amount = $a",
                ("$m", matchId), ("$w", wallet), ("$a", amount)) != null;
    }
}
