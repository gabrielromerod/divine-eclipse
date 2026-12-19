using System.Linq;

namespace Divine.Core
{
    internal sealed class QueueSeat
    {
        public string Wallet {get;}
        public long Stake {get;}
        public long[]? Pieces {get;}

        public QueueSeat(string wallet,long stake,long[]? pieces=null)
        {
            Wallet=wallet;Stake=stake;
            if(pieces==null)return;
            ArmorTiers.Validate(pieces);
            Guard.Require(pieces.Sum()==stake,"BAD_LOADOUT");
            Pieces=(long[])pieces.Clone();
        }
    }
}
