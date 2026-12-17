using System.Security.Cryptography;
using System.Text;
using Divine.Core;
using Divine.Persistence;

namespace Divine.Api.Composition
{
    public sealed class BotSeats(IFaucet faucet, MatchStore store, IConfiguration config, BotFunds funds) : IBotSeats
    {
        private readonly long[] _tiers = ReadTiers(config);
        private static long[] ReadTiers(IConfiguration config)
        {
            long[] tiers = (config["BotStakes"] ?? "0,1000000,3000000").Split(',').Select(long.Parse).Distinct().ToArray();
            foreach (long t in tiers) ArmorTiers.Validate(BotStake.Pieces(t));
            return tiers;
        }

        public List<string> Available(int count) => funds.Candidates(count);

        public void OnHumanPayments(MatchEntry room)
        {
            var match = room.Match;
            if (room.Bots.Count == 0 || match.State != MatchState.Funding) return;
            var humans = match.Roster.Except(room.Bots).ToArray();
            if (humans.Except(match.Paid).Any()) return;
            long max = humans.Select(match.StakeOf).DefaultIfEmpty(0).Max();
            bool test = config.GetValue<bool>("ZeroBotStakes");
            long budget = room.Mode == "simulated" ? long.MaxValue : funds.Reserve;
            foreach (string bot in room.Bots.Except(match.Paid).ToArray())
            {
                if (room.StakeReasons.ContainsKey(bot)) continue;
                int draw = BitConverter.ToInt32(SHA256.HashData(Encoding.UTF8.GetBytes(room.Id + "/" + bot)), 0);
                long balance = room.Mode == "simulated" ? long.MaxValue : funds.Balance(bot);
                if (!room.Picks.IsLocked(bot))
                {
                    var options = ChampionDraw.Roster.Where(c => c.Pantheon == room.Draws[bot].Pantheon).ToArray();
                    room.Picks.Pick(bot,options[(draw & int.MaxValue) / 17 % options.Length].Champion);
                }
                var decision = BotStake.Choose(_tiers, room.Difficulty, max, test, draw, balance, budget, Usdc.Ticket * MatchDirector.RoomSize);
                budget -= decision.amount;
                room.StakeReasons[bot] = decision.reason;
                match.SetLoadout(bot, BotStake.Pieces(decision.amount));
                store.SaveBot(room, bot);
                // Only the Devnet worker may pay on behalf of a funded seat.
                if (room.Mode != "simulated") continue;
                faucet.Grant(bot, Usdc.Ticket + decision.amount, "simulated bot entry");
                if (match.Pay(bot) != CollectStatus.Collected) throw new InvalidOperationException("BOT_FUNDING_FAILED");
            }
        }
    }
}
