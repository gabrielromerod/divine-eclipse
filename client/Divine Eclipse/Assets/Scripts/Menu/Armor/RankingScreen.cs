using UnityEngine;
using DivineEclipse.Menu;
using static DivineEclipse.Arena.Words;
using static DivineEclipse.Net.Usdc;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        void ServerRankings()
        {
            var list=Scroll(ModalBox(T("ranking.world")));
            LabelAt(list,T("ranking.players"),"gold strong");
            var account=App.Account;
            if(account.leaders.Length==0)LabelAt(list,T("ranking.none"),"quiet");
            foreach(var player in account.leaders)
            {
                bool mine=player.name==account.name && player.country==account.country;
                var row=Rows.Line(mine?new Color(1f,.84f,.52f,.18f):new Color(1,1,1,.05f));
                row.Add(Rows.Cell(Rank(player.rank),15,ArmorTheme.Gold,.4f,true));
                row.Add(Rows.Cell(player.name,16,ArmorTheme.Ivory,1.5f,true));
                row.Add(Rows.Cell(player.country,15,ArmorTheme.Muted,.5f));
                row.Add(Rows.Cell(T("ranking.ratio",player.wins,player.matches),15,ArmorTheme.Ivory));
                row.Add(Rows.Cell(Show(player.totalWon),15,ArmorTheme.Gold,1.5f));
                list.Add(row);
            }
            LabelAt(list,T("ranking.countries"),"gold strong space");
            foreach(var country in account.countries)
            {
                string key="country."+country.country;
                var row=Rows.Line(new Color(1,1,1,.05f));
                row.Add(Rows.Cell(Rank(country.rank),15,ArmorTheme.Gold,.4f,true));
                row.Add(Rows.Cell(Has(key)?T(key):country.country,16,ArmorTheme.Ivory,1.5f,true));
                row.Add(Rows.Cell(T("ranking.members",country.players),15,ArmorTheme.Muted));
                row.Add(Rows.Cell(T("ranking.score",country.wins),15,ArmorTheme.Gold));
                list.Add(row);
            }
        }
    }
}
