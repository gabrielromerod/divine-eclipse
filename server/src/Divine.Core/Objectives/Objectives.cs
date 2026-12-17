using System;
using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>What <see cref="Objectives"/> needs to know about the match around it.</summary>
    public sealed class ObjectiveContext
    {
        public Func<long> Now { get; set; } = () => 0;
        public Func<long> Elapsed { get; set; } = () => 0;
        public Func<bool> IsPlaying { get; set; } = () => false;
        public Func<string, bool> CanAct { get; set; } = p => false;
        public Func<IReadOnlyList<string>> RosterOrder { get; set; } = () => new List<string>();
    }

    /// <summary>
    /// Contracts, altar ticks, cooperative splits, loot and the relic of one match. Each operation
    /// is idempotent and moves money only through the match economy.
    /// </summary>
    public sealed class Objectives
    {
        private static readonly ContractKind[] Cycle =
            { ContractKind.AltarOfFaith, ContractKind.LostRelic, ContractKind.DivineAlliance };

        private readonly ObjectiveContext _match;
        private readonly ContractBook _book;
        private readonly ContractPayouts _payouts;
        private readonly CoopNegotiation _coop;
        private readonly LootBook _loot;
        private readonly RelicBook _relic;
        private readonly CacheBook _caches;
        private long _nextSlot = ContractRules.IssueEverySeconds;

        internal Objectives(MatchEconomy economy, ObjectiveContext match)
        {
            _match = match;
            _book = new ContractBook(economy);
            _payouts = new ContractPayouts(economy, _book, match.RosterOrder);
            _coop = new CoopNegotiation(_book, match.Now);
            _loot = new LootBook(economy);
            _caches = new CacheBook(economy);
            _relic = new RelicBook(economy, _loot);
        }

        public IReadOnlyList<Contract> Contracts => _book.All;
        public IReadOnlyList<Contract> ContractsFor(string player) => _book.VisibleTo(player);
        public IReadOnlyList<LootDrop> Loot => _loot.All;
        public IReadOnlyList<ArmorCache> Caches => _caches.All;
        public RelicState RelicState => _relic.State;
        public long RelicFund => _relic.Fund;
        public long RelicProgress => _relic.Progress;
        public string? RelicWinner => _relic.Winner;

        public Contract Issue(ContractKind kind, string? recipient = null)
        {
            Playing();
            return _book.Issue(kind, recipient, _match.Now(), _match.Elapsed());
        }

        public void Accept(string id, string player) { Playing(); Acting(player); _book.Accept(id, player); }

        public void AltarTick(string id, string player, int tick) { Playing(); _payouts.AltarTick(id, player, tick, _match.Now()); }

        public void Complete(string id, string player) { Playing(); _payouts.Complete(id, player, _match.Now()); }

        public void CarryRelic(string id, string player)
        {
            Playing();
            Acting(player);
            var c = _book.Get(id);
            Guard.Require(c.State == ContractState.Active && c.Kind == ContractKind.LostRelic &&
                c.Carrier == null && c.Accepted.Contains(player) && c.ExpiresAt > _match.Now(), "WRONG_STATE");
            c.Carrier = player;
        }

        public void ProposeSplit(string id, string proposer, IReadOnlyDictionary<string, int> shares)
        {
            Playing();
            Acting(proposer);
            _coop.Propose(id, proposer, shares);
        }

        public CoopOutcome RespondSplit(string id, string player, bool agree)
        {
            Playing();
            Acting(player);
            return _coop.Respond(id, player, agree);
        }

        public void Pickup(string lootId, string player) { Playing(); Acting(player); _loot.Pickup(lootId, player); }

        public void TakeCache(string cacheId, string player) { Playing(); Acting(player); _caches.Take(cacheId, player); }

        public void Secure(string lootId, string player) { Playing(); _loot.Secure(lootId, player); }

        public void FundRelic() { Playing(); _relic.FundFrom(_match.Elapsed()); }

        public void CaptureRelic(string player, long seconds) { Playing(); Acting(player); _relic.Capture(player, seconds); }

        public void InterruptRelic() => _relic.Interrupt();

        /// <summary>The player was eliminated or abandoned: unsecured loot returns to the map.</summary>
        public void PlayerOut(string player)
        {
            foreach (var c in _book.All) if (c.Carrier == player) c.Carrier = null;
            _loot.DropCarriedBy(player);
            if (_relic.State == RelicState.Funded) _relic.Interrupt();
        }

        /// <summary>Issues a contract every 90 s until minute 12, expires old ones and funds the relic.</summary>
        public void Tick()
        {
            _coop.Expire();
            long elapsed = _match.Elapsed();
            long start = _match.Now() - elapsed;
            for (; _nextSlot <= elapsed && _nextSlot < ContractRules.IssueUntilSeconds; _nextSlot += ContractRules.IssueEverySeconds)
            {
                _book.Expire(start + _nextSlot);
                ContractKind kind = Cycle[(int)(_nextSlot / ContractRules.IssueEverySeconds - 1) % Cycle.Length];
                if (_book.Blocked(kind, _nextSlot) == null) _book.Issue(kind, null, start + _nextSlot, _nextSlot);
            }
            _book.Expire(_match.Now());
            if (elapsed >= RelicRules.FundAtSeconds && _relic.State == RelicState.NotFunded)
                try { _relic.FundFrom(elapsed); } catch (InvalidOperationException e) when (e.Message == "NOTHING_TO_FUND") { }
        }

        /// <summary>Before settlement: every reserve and any uncaptured relic fund return to the budget.</summary>
        internal void CloseOut()
        {
            _book.ReleaseAll();
            _relic.ReleaseUncaptured();
        }

        private void Playing() => Guard.Require(_match.IsPlaying(), "WRONG_STATE");

        private void Acting(string player) => Guard.Require(_match.CanAct(player), "FORBIDDEN");
    }
}
