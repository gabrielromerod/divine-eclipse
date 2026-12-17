using DivineEclipse.Net;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;
using static DivineEclipse.Net.Usdc;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        void ServerStats(VisualElement panel,StatsReply stats)
        {
            LabelAt(panel,T("profile.server"),"gold strong");
            Pair(panel,"profile.games",T("common.num",stats.matches));
            Pair(panel,"profile.wins",T("common.num",stats.wins));
            Pair(panel,"profile.podiums",T("common.num",stats.podiums));
            if(stats.bestPlace>0)Pair(panel,"profile.best",Rank(stats.bestPlace));
            Pair(panel,"profile.won",Show(stats.totalWon));
            Pair(panel,"profile.staked",Show(stats.totalStaked));
            if(stats.recent!=null)foreach(var match in stats.recent)
            {
                if(match.mine==null)continue;
                LabelAt(panel,T("profile.recent",HeroName(match.mine.champion),Rank(match.mine.place),
                    Show(match.mine.payout),Show(match.pot)),"small quiet copy");
            }
            LabelAt(panel,T("profile.session"),"gold strong space");
        }
    }
}
