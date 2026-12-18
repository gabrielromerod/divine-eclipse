using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>
    /// The money rules of one match. It speaks only to the ledger port, so the same rules run on the
    /// SQLite simulation now and on the MagicBlock ledger later. Every operation has a deterministic
    /// event ID and is safe to retry.
    /// </summary>
    public sealed class MatchEconomy
    {
        private readonly EconomyState _state;
        private readonly EntryService _entry;
        private readonly RewardService _rewards;
        private readonly ArmorService _armor;
        private readonly ForfeitService _forfeit;
        private readonly SettlementService _settlement;
        private readonly CancellationService _cancellation;

        public MatchEconomy(string matchId, ILedgerPort ledger)
        {
            _state = new EconomyState(matchId, ledger);
            _entry = new EntryService(_state);
            _rewards = new RewardService(_state);
            _armor = new ArmorService(_state);
            _forfeit = new ForfeitService(_state);
            _settlement = new SettlementService(_state);
            _cancellation = new CancellationService(_state);
        }

        public IReadOnlyList<string> Players => _state.Players;

        public long ArmorValue(string player) => _armor.Value(player);

        public long PieceValue(string player, ArmorPiece piece) => _state.Pieces[player][(int)piece];

        public long Balance(string account) => _state.Ledger.Balance(account);

        public void Join(string player, long stake, long[]? pieces = null) => _entry.Join(player, stake, pieces);

        public void StartMatch(IReadOnlyList<string>? roster = null)
        {
            // Funding order varies with network latency. All remainder ties use seat order.
            if (roster != null) _state.Players.Sort((a, b) => Index(roster, a).CompareTo(Index(roster, b)));
            _entry.StartMatch();
        }

        private static int Index(IReadOnlyList<string> order, string wallet)
        {
            for (int i = 0; i < order.Count; i++) if (order[i] == wallet) return i;
            throw new System.InvalidOperationException("NOT_IN_ROSTER");
        }

        public void CreditEarning(string sourceId, string bucket, string player, long amount) =>
            _rewards.Credit(sourceId, bucket, player, amount);

        /// <summary>Posts one idempotent ledger event for the objective systems. True when newly applied.</summary>
        public bool Record(string eventKey, string type, IReadOnlyList<LedgerEntry> entries) =>
            _state.Post(eventKey, type, entries);

        public void BuyArmor(string purchaseId, string player, long amount) =>
            _armor.Buy(purchaseId, player, amount);

        public bool GrantArmor(string eventKey, string fromAccount, string player, long amount) =>
            _armor.Grant(eventKey, fromAccount, player, amount);

        public void BreakPiece(string victim, ArmorPiece piece, IReadOnlyList<Attacker> attackers) =>
            _armor.Break(victim, piece, attackers);

        public void Eliminate(string victim, string? eliminator) => _armor.Eliminate(victim, eliminator);

        public void Forfeit(string player) => _forfeit.Forfeit(player);

        public Settlement Settle(IReadOnlyList<string> placements, System.Func<string, int>? place = null) =>
            _settlement.Settle(placements, place);

        public Settlement Cancel() => _cancellation.Cancel();

        public void AssertClosed() => _state.AssertClosed();
    }
}
