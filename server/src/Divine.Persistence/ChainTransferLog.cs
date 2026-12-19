using System.Collections.Generic;

namespace Divine.Persistence
{
    public sealed class Transfer
    {
        public string MatchId = "", TransferId = "", Wallet = "", Status = "", Signature = "", Error = "";
        public long Amount, SentAt, Attempts, RetryAt;
    }

    /// <summary>
    /// The queue of on-chain payouts (winnings and refunds). A transfer is pending, then sending once its
    /// signature is fixed, then paid. The signature is stored before the transfer is sent, so after a crash
    /// the runner asks the chain about that signature and never pays the same match and wallet twice.
    /// </summary>
    public sealed class ChainTransferLog
    {
        private const string Columns = "match_id, wallet, amount, status, COALESCE(signature, ''), sent_at, attempts, retry_at, COALESCE(error, ''),COALESCE(transfer_id,'')";
        private readonly SqliteDatabase _db;
        public ChainTransferLog(SqliteDatabase db) { _db = db; }

        /// <summary>Queues what a match owes a wallet. Repeating the same match and wallet changes nothing.</summary>
        public void Owe(string matchId, string wallet, long amount) =>
            _db.Execute("INSERT OR IGNORE INTO chain_transfers (match_id, wallet, amount,transfer_id) VALUES ($m,$w,$a,$m||':payout:'||$w)",
                ("$m", matchId), ("$w", wallet), ("$a", amount));

        public List<Transfer> Due(long now) => Read("status = 'pending' AND retry_at <= $n", ("$n", now));
        public List<Transfer> Sending() => Read("status = 'sending'");
        public List<Transfer> Room(string id) => Read("match_id=$m",("$m",id));

        public void ConfirmRoom(string id,string signature,long now)=>_db.InTransaction(()=>
        {
            if(string.IsNullOrWhiteSpace(signature)||Room(id).Any(t=>
                t.TransferId!=id+":payout:"+t.Wallet || !(t.Status=="pending" && t.Signature=="" ||
                    t.Status=="paid" && t.Signature==signature)))
                throw new InvalidDataException("TRANSFER_RECEIPT_MISMATCH");
            return _db.Execute(@"UPDATE chain_transfers SET status='paid',signature=$g,sent_at=$t,error=NULL
                WHERE match_id=$i AND status='pending'",("$g",signature),("$t",now),("$i",id));
        });

        public List<Transfer> All() => Read("1 = 1");

        public void MarkSending(Transfer t, string signature, long now) =>
            Set(t, "status = 'sending', signature = $s, sent_at = $n", ("$s", signature), ("$n", now));

        public void MarkPaid(Transfer t) => Set(t, "status = 'paid', error = NULL");

        /// <summary>Back to pending with a pause that grows with each failure, up to five minutes.</summary>
        public void Retry(Transfer t, string error, long now)
        {
            long wait = System.Math.Min(300, 15L << (int)System.Math.Min(t.Attempts, 5));
            Set(t, "status = 'pending', signature = NULL, attempts = attempts + 1, retry_at = $r, error = $e",
                ("$r", now + wait), ("$e", error));
        }

        private void Set(Transfer t, string assignments, params (string, object?)[] args)
        {
            var all = new List<(string, object?)>(args) { ("$m", t.MatchId), ("$w", t.Wallet) };
            _db.Execute($"UPDATE chain_transfers SET {assignments} WHERE match_id = $m AND wallet = $w", all.ToArray());
        }

        private List<Transfer> Read(string where, params (string, object?)[] args)
        {
            var list = new List<Transfer>();
            foreach (object?[] r in _db.Query($"SELECT {Columns} FROM chain_transfers WHERE {where} ORDER BY match_id, wallet", args))
                list.Add(new Transfer
                {
                    TransferId = (string)r[9]!, MatchId = (string)r[0]!, Wallet = (string)r[1]!, Amount = (long)r[2]!, Status = (string)r[3]!,
                    Signature = (string)r[4]!, SentAt = (long)r[5]!, Attempts = (long)r[6]!, RetryAt = (long)r[7]!, Error = (string)r[8]!,
                });
            return list;
        }
    }
}
