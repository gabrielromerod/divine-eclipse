using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    public sealed class Attacker
    {
        public string Player { get; }
        public long Damage { get; }

        public Attacker(string player, long damage)
        {
            Player = player;
            Damage = damage;
        }
    }

    public sealed class Settlement
    {
        public IReadOnlyDictionary<string, long> Payouts { get; }
        public long PlatformReserve { get; }

        public Settlement(IReadOnlyDictionary<string, long> payouts, long platformReserve)
        {
            Payouts = payouts;
            PlatformReserve = platformReserve;
        }
    }

    /// <summary>
    /// The money rules of one match. It speaks only to the ledger port, so the same
    /// rules run on the in-memory fake now and on the MagicBlock ledger later.
    /// Every operation has a deterministic event ID and is safe to retry.
    /// </summary>
    public sealed class MatchEconomy
    {
        private static readonly long[] PotWeights = { 50, 10, 30, 10 };
        private static readonly long[] PrizeWeights = { 70, 20, 10 };

        private readonly string _matchId;
        private readonly ILedgerPort _ledger;
        private readonly List<string> _players = new List<string>();
        private readonly Dictionary<string, long> _stake = new Dictionary<string, long>();
        private readonly Dictionary<string, long[]> _pieces = new Dictionary<string, long[]>();
        private readonly Dictionary<string, int> _breaks = new Dictionary<string, int>();
        private readonly HashSet<string> _abandoned = new HashSet<string>();

        public MatchEconomy(string matchId, ILedgerPort ledger)
        {
            _matchId = matchId;
            _ledger = ledger;
        }

        public IReadOnlyList<string> Players => _players;

        public long ArmorValue(string player) => _pieces[player].Sum();

        public long PieceValue(string player, ArmorPiece piece) => _pieces[player][(int)piece];

        // ---- Entry -----------------------------------------------------------

        public void Join(string player, long stake)
        {
            if (stake < 0 || stake > Usdc.MaxEntryStake)
                throw new ArgumentOutOfRangeException(nameof(stake), "Stake must be 0.00 to 15.00 USDC.");
            if (_players.Contains(player)) return;

            var entries = new List<LedgerEntry> { new LedgerEntry(Accounts.External, Accounts.Pot, Usdc.Ticket) };
            if (stake > 0) entries.Add(new LedgerEntry(Accounts.External, Accounts.Armor(player), stake));

            if (Post(new LedgerEvent($"{_matchId}:join:{player}", "join", entries)))
            {
                _players.Add(player);
                _stake[player] = stake;
                _pieces[player] = ArmorCurve.PieceValues(stake);
            }
        }

        /// <summary>Divide the pot 50/10/30/10 into contracts, loot, Ascension and reserve.</summary>
        public void StartMatch()
        {
            long pot = _ledger.Balance(Accounts.Pot);
            if (pot == 0) return;
            long[] parts = LargestRemainder.Split(pot, PotWeights);
            string[] targets = { Accounts.Contracts, Accounts.Loot, Accounts.Ascension, Accounts.Reserve };
            var entries = new List<LedgerEntry>();
            for (int i = 0; i < targets.Length; i++)
                if (parts[i] > 0) entries.Add(new LedgerEntry(Accounts.Pot, targets[i], parts[i]));
            Post(new LedgerEvent($"{_matchId}:start", "start", entries));
        }

        // ---- Rewards ---------------------------------------------------------

        /// <param name="sourceId">A unique key for the objective, such as the contract or altar tick.</param>
        /// <param name="bucket">Accounts.Contracts or Accounts.Loot.</param>
        public void CreditEarning(string sourceId, string bucket, string player, long amount)
        {
            Post(new LedgerEvent($"{_matchId}:credit:{sourceId}", "credit",
                new[] { new LedgerEntry(bucket, Accounts.Earnings(player), amount) }));
        }

        // ---- Armor -----------------------------------------------------------

        public void BuyArmor(string purchaseId, string player, long amount)
        {
            if (ArmorValue(player) + amount > Usdc.MaxArmor)
                throw new InvalidOperationException("CAP_REACHED");

            var ev = new LedgerEvent($"{_matchId}:buy:{player}:{purchaseId}", "buy_armor",
                new[] { new LedgerEntry(Accounts.Earnings(player), Accounts.Armor(player), amount) });
            if (Post(ev))
            {
                long[] add = LargestRemainder.SplitEqually(amount, 3);
                for (int i = 0; i < 3; i++) _pieces[player][i] += add[i];
            }
        }

        public void BreakPiece(string victim, ArmorPiece piece, IReadOnlyList<Attacker> attackers)
        {
            long value = _pieces[victim][(int)piece];
            if (value == 0) throw new InvalidOperationException("ALREADY_BROKEN");
            if (attackers.Any(a => a.Player == victim)) throw new InvalidOperationException("SELF_ATTACK");

            string key = $"{victim}:{piece}";
            _breaks.TryGetValue(key, out int count);
            BreakSplit split = BreakSplit.Compute(value, attackers.Select(a => a.Damage).ToList());

            var entries = new List<LedgerEntry>();
            for (int i = 0; i < attackers.Count; i++)
                if (split.AttackerShares[i] > 0)
                    entries.Add(new LedgerEntry(Accounts.Armor(victim), Accounts.Earnings(attackers[i].Player), split.AttackerShares[i]));
            if (split.Ascension > 0) entries.Add(new LedgerEntry(Accounts.Armor(victim), Accounts.Ascension, split.Ascension));
            if (split.Reserve > 0) entries.Add(new LedgerEntry(Accounts.Armor(victim), Accounts.Reserve, split.Reserve));

            if (Post(new LedgerEvent($"{_matchId}:break:{key}:{count}", "break_armor", entries)))
            {
                _pieces[victim][(int)piece] = 0;
                _breaks[key] = count + 1;
            }
        }

        /// <summary>All remaining pieces break together and pay the eliminator.</summary>
        public void Eliminate(string victim, string eliminator)
        {
            for (int i = 0; i < 3; i++)
            {
                if (_pieces[victim][i] > 0)
                    BreakPiece(victim, (ArmorPiece)i, new[] { new Attacker(eliminator, 1) });
            }
        }

        // ---- Abandonment -----------------------------------------------------

        /// <summary>
        /// The player keeps intact armor up to the original stake. Earnings and any armor
        /// value above the stake are split equally among players who did not abandon.
        /// </summary>
        public void Forfeit(string player)
        {
            if (_abandoned.Contains(player)) return;

            var recipients = _players.Where(p => p != player && !_abandoned.Contains(p)).ToList();
            if (recipients.Count == 0) throw new InvalidOperationException("NO_ELIGIBLE_RECIPIENTS");

            long armor = _ledger.Balance(Accounts.Armor(player));
            long returned = Math.Min(armor, _stake[player]);
            long excess = armor - returned;
            long earnings = _ledger.Balance(Accounts.Earnings(player));
            long pool = excess + earnings;

            var entries = new List<LedgerEntry>();
            if (returned > 0) entries.Add(new LedgerEntry(Accounts.Armor(player), Accounts.Returned(player), returned));
            if (excess > 0) entries.Add(new LedgerEntry(Accounts.Armor(player), Accounts.Forfeit, excess));
            if (earnings > 0) entries.Add(new LedgerEntry(Accounts.Earnings(player), Accounts.Forfeit, earnings));
            if (pool > 0)
            {
                long[] shares = LargestRemainder.SplitEqually(pool, recipients.Count);
                for (int i = 0; i < recipients.Count; i++)
                    if (shares[i] > 0) entries.Add(new LedgerEntry(Accounts.Forfeit, Accounts.Earnings(recipients[i]), shares[i]));
            }

            if (entries.Count == 0 || Post(new LedgerEvent($"{_matchId}:forfeit:{player}", "forfeit", entries)))
            {
                _abandoned.Add(player);
                _pieces[player] = new long[3];
            }
        }

        // ---- Settlement ------------------------------------------------------

        /// <param name="placements">The top finishers in order, up to three.</param>
        public Settlement Settle(IReadOnlyList<string> placements)
        {
            var eligible = _players.Where(p => !_abandoned.Contains(p)).ToList();
            if (eligible.Count == 0) throw new InvalidOperationException("NO_ELIGIBLE_RECIPIENTS");

            // Prizes and unclaimed funds.
            var entries = new List<LedgerEntry>();
            long fund = _ledger.Balance(Accounts.Ascension);
            if (fund > 0 && placements.Count > 0)
            {
                long[] prizes = LargestRemainder.Split(fund, PrizeWeights.Take(Math.Min(3, placements.Count)).ToArray());
                for (int i = 0; i < prizes.Length; i++)
                    if (prizes[i] > 0) entries.Add(new LedgerEntry(Accounts.Ascension, Accounts.Earnings(placements[i]), prizes[i]));
            }
            foreach (string bucket in new[] { Accounts.Contracts, Accounts.Loot })
            {
                long left = _ledger.Balance(bucket);
                if (left == 0) continue;
                long[] shares = LargestRemainder.SplitEqually(left, eligible.Count);
                for (int i = 0; i < eligible.Count; i++)
                    if (shares[i] > 0) entries.Add(new LedgerEntry(bucket, Accounts.Earnings(eligible[i]), shares[i]));
            }
            if (entries.Count > 0) Post(new LedgerEvent($"{_matchId}:settle:distribute", "settle_distribute", entries));

            // One payout per player, then the platform reserve.
            var payouts = new Dictionary<string, long>();
            var payoutEntries = new List<LedgerEntry>();
            foreach (string p in _players)
            {
                long total = 0;
                foreach (string account in new[] { Accounts.Earnings(p), Accounts.Armor(p), Accounts.Returned(p) })
                {
                    long b = _ledger.Balance(account);
                    if (b > 0) { payoutEntries.Add(new LedgerEntry(account, Accounts.External, b)); total += b; }
                }
                payouts[p] = total;
            }
            long reserve = _ledger.Balance(Accounts.Reserve);
            if (reserve > 0) payoutEntries.Add(new LedgerEntry(Accounts.Reserve, Accounts.External, reserve));
            if (payoutEntries.Count > 0) Post(new LedgerEvent($"{_matchId}:settle:payout", "settle_payout", payoutEntries));

            AssertClosed();
            return new Settlement(payouts, reserve);
        }

        /// <summary>The pot closes at exactly zero: every account except external is empty.</summary>
        public void AssertClosed()
        {
            foreach (var pair in _ledger.Snapshot())
                if (pair.Key != Accounts.External && pair.Value != 0)
                    throw new InvalidOperationException($"POT_NOT_CLOSED: {pair.Key} holds {pair.Value}");
        }

        /// <summary>Posts an event. Returns true only when it newly applied.</summary>
        private bool Post(LedgerEvent ledgerEvent)
        {
            ApplyResult result = _ledger.Apply(ledgerEvent);
            if (result.Status == ApplyStatus.Rejected)
                throw new InvalidOperationException("LEDGER_REJECTED: " + result.Reason);
            return result.Status == ApplyStatus.Applied;
        }
    }
}
