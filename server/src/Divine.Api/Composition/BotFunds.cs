using Divine.Core;
using Divine.Persistence;

namespace Divine.Api.Composition
{
    // Wallet data expires quickly. Admission never counts another room's custody as free capital.
    public sealed class BotFunds(ProofStore proofs,TimeProvider? clock=null)
    {
        public const long RoomFees=20_000_000; // 12M ER allowance plus rent, delegation and transaction costs.
        public const long NextTickets=MatchDirector.RoomSize*Usdc.Ticket;
        private readonly object _gate=new();
        private readonly TimeProvider _clock=clock??TimeProvider.System;
        private DateTimeOffset _at;
        private long _reserve,_lamports;
        private Dictionary<string,long> _balances=new();
        private bool Fresh=>(_clock.GetUtcNow()-_at).TotalSeconds is >=0 and <30;
        public void Refresh(long units,long lamports,IDictionary<string,long> balances)
        {
            long free=checked(units-proofs.Custody());
            lock(_gate){
                _at=_clock.GetUtcNow();_reserve=Math.Max(0,free);_lamports=lamports;
                _balances=new(balances);
            }
        }
        public void Invalidate()
        {
            lock(_gate){_at=default;_balances.Clear();_reserve=_lamports=0;}
        }
        public long Reserve { get { lock(_gate)return Fresh?_reserve:0; } }
        public long Balance(string wallet){lock(_gate)return Fresh?_balances.GetValueOrDefault(wallet):0;}
        public bool CanStart(string id)
        {
            long needed=checked((proofs.EarlierRooms(id)+2)*RoomFees);
            lock(_gate)return Fresh&&_reserve>=NextTickets&&_lamports>=needed;
        }
        public List<string> Candidates(int count)
        {
            long needed=checked((proofs.EarlierRooms(null)+2)*RoomFees);
            lock(_gate)return !Fresh||_reserve<NextTickets||_lamports<needed?new():
                _balances.Where(p=>p.Value>=Usdc.Ticket).OrderByDescending(p=>p.Value)
                    .ThenBy(p=>p.Key,StringComparer.Ordinal).Select(p=>p.Key).Take(count).ToList();
        }
    }
}
