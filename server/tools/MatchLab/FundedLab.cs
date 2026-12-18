using Divine.Api.Chain;
using Divine.Api.Composition;
using Divine.Core;
using Divine.Persistence;

namespace Divine.MatchLab
{
    // This assembly has no reference from the demo API. A clean DB and explicit loopback test invocation are required.
    internal sealed record FundedLab(bool Bots,string Difficulty,string Output)
    {
        public static FundedLab? Parse(string[] args)
        {
            if(args.Length==3&&args[0]=="local")return null;
            if(args.Length!=6||args[0]!="isolated-devnet"||args[3] is not ("bots" or "players")
                || args[4] is not ("easy" or "normal" or "hard")||!Path.IsPathRooted(args[5])
                ||File.Exists(args[2])||File.Exists(args[5])||Environment.GetEnvironmentVariable("DIVINE_LAB")!="devnet-only")
                throw new ArgumentException("Invalid disposable run. Use a fresh database and report path.");
            return new FundedLab(args[3]=="bots",args[4],args[5]);
        }

        public static void Seed(MatchDirector director,IClock clock,SqliteDatabase db,ICustodyPort custody,
            ProofStore proofs,BotFunds funds,FundedLab lab)
        {
            var seats=funds.Candidates(4);
            if(seats.Count!=4||seats.Distinct().Count()!=4)throw new InvalidOperationException("BOTS_UNAVAILABLE");
            director.Run(()=>
            {
                if(director.Matches.Count!=0)throw new InvalidOperationException("NON_EMPTY_TEST");
                var id="m1";
                var ledger=new SqliteLedger(db,id);
                var match=new Match(id,4,new MatchTime(clock.NowSeconds),custody,ledger);
                foreach(var w in seats)match.Join(w,0);
                var entry=new MatchEntry(id,match,ledger,ChampionDraw.For(seats,7919),"solana",seats,lab.Difficulty);
                director.Restore(entry);
                director.Seats!.OnHumanPayments(entry);
                for(int i=0;i<4;i++){
                    if(match.StakeOf(seats[i])!=0)throw new InvalidOperationException("NON_ZERO_STAKE");
                    proofs.Quote(id,i,seats[i],Usdc.Ticket);
                }
                return 0;
            });
        }
    }
}
