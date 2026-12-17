using System.Linq;
using DivineEclipse.Net;
using DivineEclipse.Menu;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        void LoadoutPage(ArmorReply armor)
        {
            var body=Sheet(App.CloseEquipment,T("gear.title"));
            var panel=Scroll(body);
            var head=Box(panel,"row between break");
            LabelAt(head,T("common.name",HeroName(armor.champion),Pantheon(armor.pantheon)),"h3 gold");
            FundingClock(head);
            LabelAt(panel,T(armor.slots.Any(s=>s.chosen<0)?"gear.invalid":"gear.before"),"small copy break");
            var row=Box(panel,"row break");
            var columns=new SlotColumn[armor.slots.Length];
            var total=LabelAt(panel,"","h3 strong center space");
            Status(panel);
            var actions=Box(panel,"row middle space");
            bool broken=false;
            var preview=Btn(actions,"gear.preview",()=>{},"compact outline");
            preview.clicked+=()=>{
                broken=!broken;
                foreach(var column in columns)column.ShowBroken(broken);
                preview.text=T(broken?"gear.normal":"gear.preview");
            };
            var apply=Btn(actions,"gear.play",()=>_=App.SetEquipment(columns.Select(c=>c.Value).ToArray()),"primary");
            void Refresh()
            {
                long stake=columns.Sum(c=>c.Value);
                total.text=T("gear.total",Usdc.Show(stake),Usdc.Show(armor.ticket),Usdc.Show(stake+armor.ticket));
                total.EnableInClassList("warning",App.CheckStake(stake)!=null);
            }
            for(int i=0;i<columns.Length;i++)
            {
                columns[i]=new SlotColumn(armor.slots[i],Refresh,armor.paid);
                row.Add(columns[i].View);
            }
            Refresh();
            RegisterTick(_=>apply.SetEnabled(!armor.paid&&App.SecondsLeft>0));
        }
    }
}
