using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Core;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    internal sealed partial class MatchBot
    {
        private long spend, nextPurchase;
        private int purchases;
        private long Available => room.Match.Economy.Balance(Accounts.Earnings(wallet));
        private long Armor => room.Match.Economy.ArmorValue(wallet);
        private bool Safe(GroundPoint p) => !Combat || p.Length < Radius-Math.Min(4,Radius*.25f);

        private string Negotiate(Contract[] jobs)
        {
            foreach (var c in jobs)
            {
                if (!c.Accepted.Contains(wallet)) Tasks.Accept(c.Id,wallet);
                if (c.Kind != ContractKind.DivineAlliance) continue;
                if (c.LockedSplit.ContainsKey(wallet))
                    return c.LockedSplit.Keys.FirstOrDefault(p => p != wallet);
                if (c.LockedSplit.Count > 0) continue;
                if (c.Proposal.TryGetValue(wallet,out int share) && !c.Agreed.Contains(wallet) && c.ProposalEndsAt > room.Match.Now)
                    Tasks.RespondSplit(c.Id,wallet,share >= 100 / c.Proposal.Count - 10);
                else if (c.Proposal.Count == 0 && c.Accepted.Count >= 2 && c.Accepted.Contains(wallet))
                {
                    string second = c.Accepted.FirstOrDefault(p => p != wallet && room.Match.Alive.Contains(p));
                    if (second != null)
                        Tasks.ProposeSplit(c.Id,wallet,new Dictionary<string,int> { [wallet]=50, [second]=50 });
                }
            }
            return null;
        }

        private (string kind,GroundPoint point) Objective(Contract[] jobs)
        {
            if (Tasks.Loot.Any(d => d.Carrier == wallet && d.State == LootState.Carried) ||
                jobs.Any(j => j.Carrier == wallet))
            {
                var home = Map.Sanctuaries.Where(s => Safe(s.Point)).OrderBy(s => Here.Distance(s.Point)).FirstOrDefault();
                if (home != null) return ("deliver",home.Point);
            }
            if (Tasks.RelicState == RelicState.Funded) return ("relic",Map.Relic.Point);
            var partner = jobs.FirstOrDefault(c => c.LockedSplit.ContainsKey(wallet));
            if (partner != null && partner.LockedSplit.Keys.All(p => room.Match.Alive.Contains(p)))
            {
                var altar = Map.Altars.Where(a => Safe(a.Point)).OrderBy(a => a.Point.Length).FirstOrDefault();
                if (altar != null) return ("alliance",altar.Point);
            }

            float best = float.NegativeInfinity;
            string kind = "patrol";
            GroundPoint goal = default;
            void Offer(string task,GroundPoint point,float value)
            {
                if (!Safe(point)) return;
                float score = value - Here.Distance(point) + (task == previous && destination.Distance(point) < 1 ? 3 : 0);
                if (score <= best) return;
                best = score; kind = task; goal = point;
            }
            long armor = Armor;
            for (int i=0;i<Math.Min(Tasks.Caches.Count,Map.Caches.Count);i++)
                if (Tasks.Caches[i].TakenBy == null && armor+Tasks.Caches[i].Value <= Usdc.MaxArmor &&
                    room.Match.Economy.Balance(Accounts.Contracts) >= Tasks.Caches[i].Value)
                    Offer("cache",Map.Caches[i].Point, Tick < 600 ? 63 : 28);
            foreach (var drop in Tasks.Loot)
                if (drop.State == LootState.OnMap && fight.World.IsVisible(drop) && Map.LootAt(drop.Id) is GroundPoint spot)
                    Offer("loot",spot,45);
            foreach (var c in jobs)
            {
                if (c.Kind == ContractKind.LostRelic && c.Carrier == null && Map.LostRelic != null)
                    Offer("lost-relic",Map.LostRelic.Point,65);
                if (c.Kind == ContractKind.AltarOfFaith)
                    foreach (var altar in Map.Altars)
                        Offer("altar",altar.Point,44 + fight.World.HeldFrames(c.Id,wallet,altar.Id)/45f);
            }
            if (Tick >= nextPurchase)
            {
                spend = Shop.Items.Where(s => s.Price <= Available && armor+s.Price <= Usdc.MaxArmor)
                    .Select(s => s.Price).DefaultIfEmpty(0).Max();
                if (spend > 0) foreach (var shop in Map.Shops) Offer("shop",shop.Point,38);
            }
            foreach (var s in Game.Map.sites)
            {
                if (s.kind is not ("Minor" or "Buff" or "Boss" or "Junction" or "Cover")) continue;
                if (s.kind == "Boss" && Health < .6f || cleared.Contains(s.id)) continue;
                if (Here.Distance(s.point) < 1.8f)
                {
                    if (s.kind is "Minor" or "Boss") cleared.Add(s.id);
                    revisit[s.id] = Tick + (s.kind == "Buff" ? (long)(Game.Awards.respawn * 30) : 690);
                    continue;
                }
                if (revisit.GetValueOrDefault(s.id) > Tick) continue;
                if (s.kind is "Junction" or "Cover") Offer("patrol",s.point,Game.Map.Region(s.point) == hero.Team ? 0 : 3);
                else Offer("camp",s.point,s.kind == "Buff" ? 33 : s.kind == "Boss" ? 24 : 29);
            }
            return (kind,goal);
        }

        private void Purchase()
        {
            if (Tick < nextPurchase || spend == 0 || Available < spend || Armor+spend > Usdc.MaxArmor) return;
            room.Match.BuyArmor("ai-" + hero.Id + "-" + (++purchases),wallet,spend);
            nextPurchase = Tick + 30 * 4;
            spend = 0;
        }
    }
}
