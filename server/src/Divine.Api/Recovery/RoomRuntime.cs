using Divine.Combat;
using Divine.Core;
using Divine.Api.Composition;
using Divine.Persistence;

namespace Divine.Api.Recovery
{
    public sealed class RoomRuntime(MatchStore store, CombatHub hub, IClock clock, IConfiguration config, ProofStore? proofs = null, ChainJobs? jobs = null, BotSeats? seats = null) : IMatchStore
    {
        private readonly Dictionary<string,int> _cursor = new();
        private readonly Dictionary<string,int> _checkpoint = new();
        private readonly HashSet<string> _closed = new();
        private readonly HashSet<string> _armed = new();

        public T Execute<T>(Func<T> action, IEnumerable<MatchEntry> rooms)
        {
            return store.Atomic(() =>
            {
                var result = action();
                foreach (var room in rooms)
                {
                    if (_closed.Contains(room.Id)) continue;
                    var m = room.Match;
                    if (m.Live && _armed.Add(room.Id) && !(clock is Divine.Fakes.ManualClock && config.GetValue<bool>("OperatorFixtures")))
                        room.Connections.AwaitFirstConnection(m.Alive.Except(room.Bots), m.Now);
                    var fight = hub.Of(room.Id);
                    if (fight != null)
                    {
                        int position = _cursor.GetValueOrDefault(room.Id);
                        for (;position<fight.Decisions.Count;position++)
                        {
                            var d = fight.Decisions[position];
                            store.LogDecision(room.Id,d.Step,d.Seat,d.Difficulty,d.Role,d.Intent,d.Target,d.Slot,d.X,d.Z,d.HpFraction);
                        }
                        _cursor[room.Id] = position;
                    }
                    if (proofs != null && config["Ledger"]=="magicblock")
                    {
                        var points=m.Checkpoints.All;
                        int offset=_checkpoint.GetValueOrDefault(room.Id);
                        for(;offset<points.Count;offset++)proofs.Checkpoint(room.Id,points[offset]);
                        _checkpoint[room.Id]=offset;
                    }
                    long actual = clock.NowSeconds;
                    room.MarkEnded(actual);
                    store.Save(RoomSnapshot.From(room, fight?.Steps ?? 0), actual);
                    if (m.Result != null) _closed.Add(room.Id);
                }
                return result;
            });
        }

        public void Attach(MatchEntry e)
        {
            if(e.Match.State==MatchState.Funding)e.Match.FundingWindow(config.Sign());
            store.Bind(e);
            if(config["Ledger"]=="magicblock" && e.Match.Result==null)proofs?.Track(e.Id,e.Mode);
            foreach (var bot in e.StakeReasons.Keys) store.SaveBot(e, bot);
            if (e.Match.Result != null) { e.MarkEnded(store.EndedAt(e.Id)); _closed.Add(e.Id); return; }
            e.Journal = (wallet, kind, args) =>
                store.Append(e.Id, hub.Of(e.Id)?.Steps ?? 0, e.Match.Now, wallet, kind, args);
        }

        public void Advance(MatchEntry e, long actual)
        {
            var m = e.Match;
            if (m.Result != null) return;
            long previous = m.Now;
            m.Timeline!.Observe(actual);
            // The operator clock can advance by several minutes in one call. A late timer can also
            // cross an objective deadline. Apply each elapsed room second in its original order.
            // Resume has already removed server downtime from the logical time.
            long until = m.Now;
            while (m.Live && until - previous > 1)
            {
                m.Timeline.Replay(previous + 1);
                Tick(e, previous);
                previous = m.Now;
            }
            if (m.Result != null) return;
            m.Timeline.Replay(until);
            Tick(e, previous);
        }

        private void Tick(MatchEntry e, long previous)
        {
            var m = e.Match;
            if (m.Live)
            {
                var expired = e.Connections.Due(m.Now).Intersect(m.Alive).ToArray();
                if (expired.Length > 0)
                {
                    e.Record("", "Expired", System.Text.Json.JsonSerializer.Serialize(expired));
                    m.ExpireTogether(expired);
                    foreach (var w in expired) hub.Of(e.Id)?.Remove(w);
                }
            }
            if (m.Live && m.Now != previous) e.Record("", "Tick", "");
            if (m.State==MatchState.Funding && m.Now>=m.PhaseEndsAt && e.Mode=="simulated" &&
                seats!=null && m.Paid.Except(e.Bots).Any())
            {
                e.FillUnpaid();
                seats.OnHumanPayments(e);
            }
            if (m.State == MatchState.Funding && e.Mode == "solana" && jobs != null &&
                m.Now >= m.PhaseEndsAt && config["Ledger"] == "magicblock")
            {
                var signed = jobs.All(e.Id).Where(j => j.Kind == "deposit" && (j.InFlight || j.State == "complete"))
                    .Select(j => j.Id).ToHashSet();
                if (m.Roster.Select((w,i) => e.Bots.Contains(w) || m.Paid.Contains(w) ||
                    signed.Contains(Chain.SeatFunding.Ticket(i))).All(ready => ready))
                    m.FundingWindow(config.Sign()+config.Grace());
            }
            m.Tick();
        }
    }
}
