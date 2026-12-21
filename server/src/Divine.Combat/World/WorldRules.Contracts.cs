using System.Collections.Generic;
using System.Linq;
using Divine.Core;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    public sealed partial class WorldRules
    {
        private readonly Dictionary<(string contract, string wallet, string altar), int> _control =
            new Dictionary<(string, string, string), int>();

        public int HeldFrames(string contract, string wallet, string altar) =>
            _control.TryGetValue((contract, wallet, altar), out int frames) ? frames : 0;

        // The server samples every simulation step. A contested ring pauses progress for both players.
        public void Control(int frames = 1)
        {
            Relic(frames);
            foreach (var contract in _match.Objectives.Contracts)
            {
                if (contract.Kind != ContractKind.AltarOfFaith || contract.State != ContractState.Active) continue;
                foreach (var altar in Map.Altars)
                {
                    if (contract.State != ContractState.Active) break;
                    int holder = -1;
                    for (int i = 0; i < _wallets.Count; i++)
                    {
                        Fighter hero = _game.Units[i];
                        if (!hero.Alive || hero.position.Distance(altar.Point) > altar.Radius) continue;
                        if (holder != -1) { holder = -1; break; }
                        holder = i;
                    }
                    if (holder < 0) continue;
                    string wallet = _wallets[holder];
                    if ((contract.Recipient != null && contract.Recipient != wallet) || !_match.Alive.Contains(wallet)) continue;
                    if (!contract.Accepted.Contains(wallet)) _match.Objectives.Accept(contract.Id, wallet);
                    var key = (contract.Id, wallet, altar.Id);
                    int count = HeldFrames(contract.Id, wallet, altar.Id) + frames;
                    int duration = AltarEverySeconds * MatchCombat.StepsPerSecond;
                    _control[key] = count;
                    if (count < duration) continue;
                    _match.Objectives.AltarTick(contract.Id, wallet, contract.TicksPaid + 1);
                    if(contract.TicksPaid==1)_game.CaptureHeal(holder);
                    _control[key] -= duration;
                    if (contract.State == ContractState.Completed)
                        _game.ObjectiveXp(holder,"contract:" + contract.Id,_game.Awards.contract);
                    _announce("AltarTick", holder, ContractRules.AltarTick, altar.Point);
                }
            }
        }

        private void Alliance()
        {
            foreach (var c in Active(ContractKind.DivineAlliance))
            {
                if (c.LockedSplit.Count < 2) continue;
                var participants = Enumerable.Range(0, _wallets.Count).Where(i =>
                    c.LockedSplit.ContainsKey(_wallets[i]) && _match.Alive.Contains(_wallets[i]) && _game.Units[i].Alive).ToArray();
                if (participants.Length != c.LockedSplit.Count) continue;
                if (!Map.Altars.Any(a => participants.All(i => _game.Units[i].position.Distance(a.Point) <= a.Radius))) continue;
                _match.Objectives.Complete(c.Id, _wallets[participants[0]]);
                foreach (int i in participants)
                {
                    _game.ObjectiveXp(i,"contract:" + c.Id,_game.Awards.contract);
                    _announce("AllianceCompleted", i, c.Reward * c.LockedSplit[_wallets[i]] / 100, _game.Units[i].position);
                }
            }
        }

        private void LostRelic(int index, Fighter unit)
        {
            if (Map.LostRelic == null) return;
            string wallet = _wallets[index];
            foreach (Contract c in Active(ContractKind.LostRelic))
            {
                if (c.Carrier == wallet && InSanctuary(unit.position))
                {
                    _match.Objectives.Complete(c.Id, wallet);
                    _game.ObjectiveXp(index,"contract:" + c.Id,_game.Awards.contract);
                    _announce("ContractDone", index, c.Reward, unit.position);
                }
                else if (c.Carrier == null && unit.position.Distance(Map.LostRelic.Point) <= PickupReach &&
                    (c.Recipient == null || c.Recipient == wallet))
                {
                    _match.Objectives.Accept(c.Id, wallet);
                    _match.Objectives.CarryRelic(c.Id, wallet);
                    _announce("LostRelicPicked", index, 0, unit.position);
                }
            }
        }
    }
}
