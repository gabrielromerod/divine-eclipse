using System.Text.Json;
using Divine.Api.Realtime;
using Divine.Combat;
using Divine.Core;
using Divine.Persistence;

namespace Divine.Api.Recovery
{
    /// <summary>Reconstruct each fight without side effects. Activate custody only after comparing every event.</summary>
    public sealed class RoomRestore(MatchStore store, SqliteDatabase db, ICustodyPort custody, CombatHub hub,
        IClock clock, IMatchHistory history, ILogger<RoomRestore> logger)
    {
        public void Load(MatchDirector director)
        {
            long current = clock.NowSeconds;
            foreach (var (saved, heartbeat) in store.All())
                store.Atomic(() =>
                {
                    var port = new ReplayPort(new SqliteLedger(db, saved.Id), custody);
                    var entry = Open(saved, port);
                    var match = entry.Match;
                    if (saved.Payouts != null)
                    {
                        match.RestoreClosed(saved.State, new Settlement(saved.Payouts, saved.Reserve),
                            saved.Standings, saved.Places, saved.Out);
                        port.Activate();
                    }
                    else
                    {
                        string outcome;
                        try
                        {
                            if (heartbeat<0)throw new InvalidOperationException("MISSING_SNAPSHOT");
                            if (current - heartbeat > 600) throw new InvalidOperationException("DOWNTIME_LIMIT");
                            if (match.Live) Replay(entry, saved);
                            if (match.State != saved.State) throw new InvalidOperationException("REPLAY_PHASE_MISMATCH");
                            port.Verify();
                            match.Timeline!.Resume(saved.Now, current);
                            if (match.Live)
                            {
                                var humans = match.Alive.Except(entry.Bots).ToArray();
                                entry.Connections.Restart(humans, saved.Remaining, saved.Now);
                                foreach (var h in humans)
                                {
                                    var fight = hub.Of(entry.Id)!;
                                    fight.Steer(h, default);
                                    store.Append(entry.Id, fight.Steps, saved.Now, h, "Stop", "");
                                }
                            }
                            port.Activate();
                            outcome = "restored";
                        }
                        catch (Exception ex) when (ex is InvalidOperationException or JsonException or ArgumentException or OverflowException)
                        {
                            hub.Forget(entry.Id);
                            outcome = ex is InvalidOperationException && ex.Message.StartsWith("REPLAY_") ? ex.Message :
                                ex.Message == "DOWNTIME_LIMIT" ? ex.Message : "UNSAFE_RESTORE";
                            logger.LogWarning("Cancelling room {Id} under verified failure policy {Reason}", saved.Id, outcome);
                            port.Activate();
                            match.Cancel();
                            history.Record(MatchRecorder.Build(entry, current));
                        }
                        var restored=RoomSnapshot.From(entry,hub.Of(saved.Id)?.Steps??0);
                        // A verified failure can cancel before the action stream is replayed.
                        if(match.State==MatchState.Cancelled)
                            restored=restored with {CheckpointTimes=saved.CheckpointTimes,CheckpointEvents=saved.CheckpointEvents};
                        store.Save(restored,current,outcome);
                    }
                    director.Restore(entry);
                    return true;
                });
        }

        private MatchEntry Open(RoomSnapshot saved, ReplayPort port)
        {
            var time = new MatchTime(saved.Created);
            var game = new Match(saved.Id, saved.Roster.Length, time, port, port);
            var draws = new Dictionary<string, Draw>();
            for (int i = 0; i < saved.Roster.Length; i++)
            {
                var w = saved.Roster[i];
                game.Join(w, saved.Pieces[i].Sum());
                draws.Add(w, ChampionDraw.Roster.Single(c => c.Champion == saved.Champions[i]));
            }
            var entry = new MatchEntry(saved.Id, game, port, draws, saved.Mode, saved.Bots, store.Difficulty(saved.Id));
            foreach (var p in store.Stakes(saved.Id)) entry.StakeReasons[p.Key] = p.Value;
            foreach (string w in saved.Locked) entry.Picks.Pick(w, draws[w].Champion);
            for (int i = 0; i < saved.Roster.Length; i++)
                if (!game.PiecesOf(saved.Roster[i]).SequenceEqual(saved.Pieces[i]))
                    game.SetLoadout(saved.Roster[i], saved.Pieces[i]);
            time.Replay(saved.Started);
            foreach (string wallet in saved.Paid) game.Pay(wallet);
            time.Replay(game.Live ? saved.Started : saved.Now);
            return entry;
        }

        private void Replay(MatchEntry entry, RoomSnapshot saved)
        {
            var game = entry.Match;
            var engine = hub.Ensure(entry, replay: true);
            var fight = engine.Fight;
            void Reach(long step)
            {
                if (step < fight.Steps || step > 30 * 60 * 20) throw new InvalidOperationException("REPLAY_STEP_RANGE");
                while (fight.Steps < step)
                {
                    if (!game.Live) throw new InvalidOperationException("REPLAY_EARLY_END");
                    long previous = fight.Steps;
                    engine.AdvanceStep();
                    if (previous == fight.Steps) throw new InvalidOperationException("REPLAY_STALLED");
                }
            }

            foreach (var input in store.Actions(saved.Id))
            {
                Reach(input.Step);
                game.Timeline!.Replay(input.Time);
                switch (input.Kind)
                {
                    case "Tick": game.Tick(); break;
                    case "Expired":
                        var expired = JsonSerializer.Deserialize<string[]>(input.Args)!;
                        game.ExpireTogether(expired);
                        foreach (string wallet in expired) fight.Remove(wallet);
                        break;
                    case "Stop": fight.Steer(input.Wallet, default); break;
                    case "Netcode":
                        using (var rules = JsonDocument.Parse(input.Args))
                            fight.Net = hub.Net.For(rules.RootElement.GetProperty("buffer").GetInt32(), rules.RootElement.GetProperty("target").GetBoolean());
                        break;
                    default:
                        using (var doc = JsonDocument.Parse(input.Args))
                            ClientMessages.Handle(input.Kind, doc.RootElement, entry, input.Wallet, hub);
                        break;
                }
            }
            Reach(saved.Steps);
            fight.ResumeClock();
        }
    }
}
