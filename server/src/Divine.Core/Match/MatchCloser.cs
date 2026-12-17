using System;
using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>What a match produced when it closed: the settlement and the order of finish.</summary>
    internal sealed class MatchOutcome
    {
        public Settlement Settlement { get; }
        public IReadOnlyList<string> Standings { get; }

        public MatchOutcome(Settlement settlement, IReadOnlyList<string> standings)
        {
            Settlement = settlement;
            Standings = standings;
        }
    }

    /// <summary>Closes a match: settles or cancels the ledger once, then pays the wallets.</summary>
    internal sealed class MatchCloser
    {
        private readonly string _matchId;
        private readonly ICustodyPort _custody;
        private readonly MatchEconomy _economy;
        private readonly MatchStandings _standings;
        private readonly Objectives _objectives;

        public MatchCloser(string matchId, ICustodyPort custody, MatchEconomy economy, MatchStandings standings, Objectives objectives)
        {
            _matchId = matchId;
            _custody = custody;
            _economy = economy;
            _standings = standings;
            _objectives = objectives;
        }

        /// <summary>The outcome of the last close, or null while the match is still open.</summary>
        public MatchOutcome? Last { get; private set; }

        public void Restore(Settlement result, IReadOnlyList<string> order) => Last = new MatchOutcome(result, order);

        public MatchOutcome Settle()
        {
            List<string> standings = _standings.Build();
            _objectives.CloseOut();
            Settlement result = _economy.Settle(standings, w => _standings.Place(w, standings));
            PayWallets(result);
            return Last = new MatchOutcome(result, standings);
        }

        public MatchOutcome Cancel()
        {
            Settlement result = _economy.Cancel();
            PayWallets(result);
            return Last = new MatchOutcome(result, new List<string>());
        }

        private void PayWallets(Settlement result)
        {
            foreach (var pair in result.Payouts)
                if (pair.Value > 0) _custody.Pay(_matchId, pair.Key, pair.Value);
        }
    }
}
