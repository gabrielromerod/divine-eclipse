using DivineEclipse.Arena;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Menu
{
    public static class KitText
    {
        public static string Action(ActionSpec a,int slot,ClassStats stats)
        {
            string target=a.self?"Self":a.shape==Shape.Aid?(a.group?"Allies":"Ally"):a.shape.ToString();
            float hit=slot==0?stats.damage:a.damage;
            string effect=hit>0?T("skill.damage",hit):a.heal>0?T("skill.heal",a.heal):
                a.shield>0?T("skill.shield",a.shield):T("skill.guard");
            string side=a.chains>0?"chain":a.slow>0?"slow":a.root>0?"root":a.blind>0?"blind":
                a.selfHeal>0?"selfHeal":a.drain>0?"drain":a.haste>0?"haste":a.vulnerable>0?"expose":null;
            if(side!=null)effect=T("skill."+side,effect);
            string duration=slot==0?T("skill.rate",stats.frequency):T("skill.recast",a.cooldown);
            return T("skill.summary",T("shape."+target),effect,duration);
        }
    }
}
