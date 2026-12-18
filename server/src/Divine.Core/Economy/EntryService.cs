using System;
using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>Takes tickets and stakes into the pot and divides the pot when play starts.</summary>
    internal sealed class EntryService
    {
        private static readonly long[] PotWeights = { 50, 10, 30, 10 };
        private static readonly string[] PotTargets =
            { Accounts.Contracts, Accounts.Loot, Accounts.Ascension, Accounts.Reserve };

        private readonly EconomyState _state;

        public EntryService(EconomyState state) { _state = state; }

        public void Join(string player, long stake, long[]? pieces = null)
        {
            if (stake < 0 || stake > Usdc.MaxEntryStake)
                throw new ArgumentOutOfRangeException(nameof(stake), "Stake must be 0.00 to 15.00 USDC.");
            if (_state.Players.Contains(player)) return;

            var entries = new List<LedgerEntry> { new LedgerEntry(Accounts.External, Accounts.Pot, Usdc.Ticket) };
            if (stake > 0) entries.Add(new LedgerEntry(Accounts.External, Accounts.Armor(player), stake));

            if (!_state.Post($"join:{player}", "join", entries)) return;
            _state.Players.Add(player);
            _state.Stake[player] = stake;
            _state.Pieces[player] = pieces == null ? ArmorCurve.PieceValues(stake) : (long[])pieces.Clone();
        }

        /// <summary>Divide the pot 50/10/30/10 into contracts, loot, Ascension and reserve.</summary>
        public void StartMatch()
        {
            long pot = _state.Ledger.Balance(Accounts.Pot);
            if (pot == 0) return;

            long[] parts = LargestRemainder.Split(pot, PotWeights);
            var entries = new List<LedgerEntry>();
            for (int i = 0; i < PotTargets.Length; i++)
                if (parts[i] > 0) entries.Add(new LedgerEntry(Accounts.Pot, PotTargets[i], parts[i]));
            _state.Post("start", "start", entries);
        }
    }
}
