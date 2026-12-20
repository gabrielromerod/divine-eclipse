using Divine.Api.Chain;
using Divine.Api.Recovery;
using Divine.Core;
using Divine.Combat;
using Divine.Fakes;
using Divine.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace Divine.Tests.Chain
{
    internal sealed class ProofRig : IDisposable
    {
        public readonly SqliteDatabase Db=TestKit.Database();
        public readonly MemoryRollup Er=new();
        public readonly ChainJobs Jobs;
        public readonly ProofStore Store;
        public readonly ProofPolicy Policy;
        public readonly MatchDirector Rooms;
        public readonly ManualClock Time=new(1000);
        public readonly ChainTransferLog Transfers;
        public readonly RoomSnapshot Seat;
        private readonly RollupRunner _runner;
        private readonly string[] _players=["north","east","south","west"];
        public ProofRecord Status=>Store.Get("m1")!;
        public long Now=1200;

        public ProofRig(string mode="solana",bool finish=true,bool late=false,bool waiting=false)
        {
            Jobs=new(Db); Store=new(Db);
            Policy=new(Store,Jobs,NullLogger<ProofPolicy>.Instance);
            var bank=new SqliteCustody(Db);
            var log=new ChainPaymentLog(Db);
            var ms=new MatchStore(Db);
            var stats=new SqliteMatchHistory(Db);
            var profile=new SqliteProfileStore(Db);
            Transfers=new(Db);
            var custody=new ChainCustody(bank,log,Transfers,null,_=>mode=="solana",_=>mode=="solana");
            Rooms=new MatchDirector(Time,custody,id=>new SqliteLedger(Db,id),profile,bank,0,0,stats);
            var config=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{{"Ledger","magicblock"}}).Build();
            Rooms.UseStore(new RoomRuntime(ms,new CombatHub(ArenaData.Load()),Time,config,Store));
            Rooms.Run(()=>
            {
                foreach(var p in _players){
                    bank.Grant(p,5_000_000,"fixture");
                    Rooms.Enqueue(p,0,false,mode);
                }
                var e=Rooms.Get("m1");var m=e.Match;
                if(waiting)return 0;
                foreach(var w in _players){
                    if(late&&w=="west")continue;
                    if(mode=="solana")log.Record("entry-"+w,e.Id,w,Usdc.Ticket);
                    m.Pay(w);e.Connections.Attach(w,m.Now);
                }
                if(late)m.Cancel();
                else if(finish){
                    for(int n=0;n<4;n++){Time.Advance(30);Rooms.Tick();}
                    foreach(string victim in _players.Skip(1))m.Eliminate(victim,"north");
                    if(m.Result==null)Rooms.Complete(e);
                }
                return 0;
            });
            Seat=ms.All().Single().Snapshot;
            var pump=new JobPump(Jobs,Er);
            var review=new RefundReview(Db,ms,Transfers,Rooms);
            var funds=new Divine.Api.Composition.BotFunds(Store);
            if(waiting){
                funds.Refresh(12_000_000,100_000_000,new Dictionary<string,long>());
                Er.Received=new long[4];
            }
            var funding=new SeatFunding(Rooms,log,Jobs,Store,pump,Er,review,funds);
            _runner=new RollupRunner(Db,Store,Jobs,Er,pump,funding,Policy,review,Transfers,stats,profile,Rooms,funds);
        }

        public async Task Step(){
            var proof=Status;
            Now=Math.Max(Now,proof.RetryAt);
            await _runner.Step(proof,Now,CancellationToken.None);
        }
        public async Task Drain(){
            for(int n=0;n<180&&!Status.Terminal;n++)await Step();
            Assert.True(Status.Terminal,$"{Status.Status} {Status.Reason} after {Er.Sent} broadcasts");
        }
        public void Dispose()=>Db.Dispose();
    }
}
