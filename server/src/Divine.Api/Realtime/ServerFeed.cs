using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Realtime
{
    /// <summary>
    /// Works out what changed in a match since the last look and returns it as server messages for
    /// one player: ledger events, balance changes, phase changes, contract, loot and relic updates.
    /// </summary>
    public sealed class ServerFeed
    {
        private readonly string _wallet;
        private int _seq;
        private MatchState? _state;
        private string _relic = "";
        private bool _ended;
        private readonly Dictionary<string, string> _contracts = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _loot = new Dictionary<string, string>();

        public ServerFeed(string wallet, int lastSeq)
        {
            _wallet = wallet;
            _seq = lastSeq;
        }

        public List<object> Poll(MatchEntry entry)
        {
            var messages = new List<object>();
            Phase(entry, messages);
            Ledger(entry, messages);
            Contracts(entry, messages);
            Loot(entry, messages);
            Relic(entry, messages);
            Ended(entry, messages);
            return messages;
        }

        /// <summary>The first message after Resume: rules, roster and the player's full state.</summary>
        public object Welcome(MatchEntry entry, Divine.Combat.NetcodeOptions? net = null) => new
        {
            type = "Welcome",
            // The latency features this server offers. A client uses one only when its own switch is on too.
            net = net == null ? null : new { ack = net.InputAck, casts = net.CastStatus, buffer = net.CastBufferSteps, target = net.TargetHint, v2 = net.Protocol2 },
            rulesVersion = Endpoints.PublicEndpoints.RulesVersion,
            match = MatchViews.Describe(entry),
            you = _wallet,
            champion = entry.Draws[_wallet].Champion,
            armor = entry.Match.Paid.Contains(_wallet) ? entry.Match.Economy.ArmorValue(_wallet) : 0,
            earnings = entry.Ledger.Balance(Accounts.Earnings(_wallet)),
            lastSeq = _seq,
        };

        private void Phase(MatchEntry entry, List<object> messages)
        {
            if (_state == entry.Match.State) return;
            if (_state != null)
                messages.Add(new { type = "PhaseChanged", state = entry.Match.State.ToString(), endsAt = entry.Match.PhaseEndsAt });
            _state = entry.Match.State;
        }

        private void Ledger(MatchEntry entry, List<object> messages)
        {
            IReadOnlyList<LedgerEvent> events = entry.Ledger.Events;
            bool touched = false;
            for (; _seq < events.Count; _seq++)
            {
                LedgerEvent e = events[_seq];
                messages.Add(new { type = "LedgerEvent", seq = _seq + 1, eventId = e.EventId, kind = e.Type, recordedAt = e.RecordedAt,
                    entries = e.Entries.Select(x => new { x.From, x.To, x.Amount }) });
                touched |= e.Entries.Any(x => x.From.EndsWith(":" + _wallet) || x.To.EndsWith(":" + _wallet));
            }
            if (!touched) return;
            messages.Add(new
            {
                type = "BalanceChanged",
                provisional = true,
                earnings = entry.Ledger.Balance(Accounts.Earnings(_wallet)),
                armor = entry.Match.Economy.ArmorValue(_wallet),
                seq = _seq,
            });
        }

        private void Contracts(MatchEntry entry, List<object> messages)
        {
            foreach (Contract c in entry.Match.Objectives.ContractsFor(_wallet))
            {
                string now = $"{c.State}|{c.Accepted.Count}|{c.Carrier}|{c.ProposalEndsAt}|{c.Proposal.Count}|{c.Agreed.Count}|{c.LockedSplit.Count}|{c.TicksPaid}";
                if (!_contracts.TryGetValue(c.Id, out string? before)) messages.Add(new { type = "ContractOffered", contract = ObjectiveViews.Contract(c) });
                else if (before != now) messages.Add(new { type = ContractEvent(c), contract = ObjectiveViews.Contract(c) });
                _contracts[c.Id] = now;
            }
        }

        private static string ContractEvent(Contract c) =>
            c.State == ContractState.Completed ? "ContractDone"
            : c.State == ContractState.Expired ? "ContractExpired"
            : c.LockedSplit.Count > 0 ? "CoopLocked"
            : c.Proposal.Count > 0 ? "CoopProposed"
            : "ContractProgress";

        private void Loot(MatchEntry entry, List<object> messages)
        {
            foreach (LootDrop d in entry.Match.Objectives.Loot)
            {
                string now = d.State + "|" + d.Carrier;
                if (_loot.TryGetValue(d.Id, out string? before) && before != now)
                    messages.Add(new { type = LootEvent(d), loot = ObjectiveViews.Loot(d) });
                _loot[d.Id] = now;
            }
        }

        private static string LootEvent(LootDrop d) =>
            d.State == LootState.Carried ? "LootCarried" : d.State == LootState.Secured ? "LootSecured"
            : d.State == LootState.Void ? "LootVoid" : "LootDropped";

        private void Relic(MatchEntry entry, List<object> messages)
        {
            Objectives o = entry.Match.Objectives;
            string now = o.RelicState + "|" + o.RelicProgress;
            if (_relic != now && _relic != "")
                messages.Add(new { type = RelicEvent(o, _relic), relic = ObjectiveViews.Relic(o) });
            _relic = now;
        }

        private static string RelicEvent(Objectives o, string before) =>
            o.RelicState == RelicState.Captured ? "RelicCaptured"
            : before.StartsWith("NotFunded", StringComparison.Ordinal) ? "RelicAppeared"
            : "RelicProgress";

        private void Ended(MatchEntry entry, List<object> messages)
        {
            if (_ended || entry.Match.Result == null) return;
            _ended = true;
            messages.Add(new { type = "MatchEnded", result = MatchViews.Outcome(entry) });
        }
    }
}
