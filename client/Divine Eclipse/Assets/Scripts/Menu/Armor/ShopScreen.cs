using System.Collections.Generic;
using System.Linq;
using static DivineEclipse.Arena.Words;
using static DivineEclipse.Net.Usdc;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        static void PlateCatalog(List<Leaf> armor,RuleSet rules)
        {
            if(rules.plates==null)return;
            foreach(var group in rules.plates.GroupBy(p=>p.pantheon))
            {
                var lines=group.Select(p=>T("common.pair",Has("plate."+p.id)?T("plate."+p.id):T("plate.fallback"),Show(p.price)));
                armor.Add(new Leaf(T("gear.catalog",Pantheon(group.Key)),group.Key,string.Join("\n",lines)));
            }
        }
    }
}
