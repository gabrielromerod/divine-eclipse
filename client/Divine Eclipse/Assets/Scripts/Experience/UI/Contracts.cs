using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;
using static DivineEclipse.Net.Usdc;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        static string ContractArt(string kind)=>kind switch{
            "AltarOfFaith"=>"Altar","LostRelic"=>"Lost","DivineAlliance"=>"Alliance",
            "Guardian"=>"Guardian","ChampionHunt"=>"Hunt",_=>"Village"};
        string ContractText(string kind)
        {
            var rules=App.Rules;
            if(App.Guided&&Has("preview."+kind))return T("preview."+kind,rules.altarSeconds);
            if(kind=="AltarOfFaith")return T("goal."+kind,
                Show(rules.contracts.Single(x=>x.kind==kind).reward/rules.tickCap),rules.altarSeconds,rules.tickCap);
            return T(Has("goal."+kind)?"goal."+kind:"goal.unknown");
        }
        static string ContractName(string kind)=>T(Has("name."+kind)?"name."+kind:"event.contract");
        void Book()=>Book(false);
        void Book(bool personal)
        {
            var box=ModalBox(T("book.title"));
            var tabs=Box(box,"row break");
            Btn(tabs,"book.public",()=>Book(false),"half compact"+(!personal?" picked":""));
            Btn(tabs,"book.private",()=>Book(true),"half compact"+(personal?" picked":""));
            var list=Scroll(box);
            list.style.height=344;
            LabelAt(box,T("hud.unpaused"),"small quiet space");
            var labels=new Dictionary<string,Label>();
            string seen=null;
            float next=0;
            void Paint(float age)
            {
                if(age<next)return;
                next=age+.25f;
                var rows=App.Match.Contracts.Where(c=>!string.IsNullOrEmpty(c.recipient)==personal)
                    .OrderByDescending(c=>App.OpenObjective(c)).ThenByDescending(c=>c.issuedAt).ToArray();
                var stamp=string.Join("|",rows.Select(c=>c.id+c.state+c.paid+c.accepted.Length+c.agreed.Length+
                    c.proposal?.Count+":"+c.lockedSplit?.Count+App.OpenObjective(c)));
                if(stamp!=seen)
                {
                    bool first=seen==null;
                    list.Clear();labels.Clear();seen=stamp;
                    if(rows.Length==0)LabelAt(list,T(personal?"book.noPrivate":"book.none"),"gold body copy space");
                    foreach(var c in rows)
                    {
                        var card=Box(list,"mission row");
                        var art=Picture(card,Art.Image("Guide_"+ContractArt(c.kind)),"mission-art cover");
                        art.style.opacity=App.OpenObjective(c)?1:.5f;
                        var facts=Box(card,"half gap");
                        LabelAt(facts,ContractName(c.kind),"h3 gold strong");
                        LabelAt(facts,ContractText(c.kind),"small copy");
                        labels[c.id]=LabelAt(facts,"","small quiet copy");
                        var side=Box(card,"middle mission-side");
                        LabelAt(side,Show(c.reward),"small money strong");
                        if(!App.CanAct||!App.OpenObjective(c))continue;
                        if(!c.accepted.Contains(App.Account.wallet))
                            Btn(side,"book.accept",()=>App.AcceptObjective(c.id),"compact primary");
                        else if(c.kind=="DivineAlliance")
                            Btn(side,"book.divide",()=>Split(c.id),"compact primary");
                        else LabelAt(side,T("book.joined"),"small gold");
                    }
                    if(!first)Focus(curtain);
                }
                foreach(var c in rows)
                {
                    string state=App.OpenObjective(c)?Timer(c.expiresAt-App.Now):T(c.state=="Completed"?"book.done":"book.expired");
                    labels[c.id].text=c.kind=="AltarOfFaith"?T("book.ticks",state,c.ticksPaid,App.Rules.tickCap,Show(c.paid)):
                        T("book.count",state,c.accepted.Length);
                }
            }
            Paint(0);modalTick=Paint;
        }
        void Split(string id)
        {
            var current=App.Objective(id);
            if(!App.OpenObjective(current)){Book();return;}
            var panel=ModalBox(T("book.divide"),Book);
            var rows=Scroll(panel);
            var clock=LabelAt(rows,"","kicker break");
            var content=Box(rows);
            var mine=App.Account.wallet;
            Dictionary<string,int> split=null;
            string seen=null;
            float next=0;
            void Refresh(float t)
            {
                if(t<next)return;
                next=t+.2f;
                var c=App.Objective(id);
                if(!App.OpenObjective(c)){Book();return;}
                bool locked=c.lockedSplit.Count>0;
                bool waiting=!locked&&App.OfferOpen(c);
                bool expired=!waiting&&c.proposal.Count>0&&!locked;
                clock.text=locked?T("split.locked"):waiting?
                    App.Guided?T("split.clock",Timer(App.OfferRemaining(c))):T("split.pool",Timer(c.expiresAt-App.Now)):
                    T(expired?"split.expired":"split.rule");
                string stamp=clock.text.Length+":"+string.Join(",",c.accepted)+string.Join(",",c.agreed)+
                    string.Join(",",c.proposal.Select(p=>p.Key+p.Value))+waiting+locked+expired;
                if(stamp==seen)return;
                seen=stamp;content.Clear();
                if(c.accepted.Length<2)
                {
                    LabelAt(content,T("split.invite"),"body copy");return;
                }
                var wallets=c.accepted.OrderByDescending(w=>w==mine).ToArray();
                split=new Dictionary<string,int>();
                for(int i=0;i<wallets.Length;i++)
                {
                    string w=wallets[i];
                    var pct=locked?c.lockedSplit:waiting?c.proposal:null;
                    split[w]=pct!=null?(pct.TryGetValue(w,out int n)?n:0):
                        10*(10/wallets.Length+(i<10%wallets.Length?1:0));
                }
                var labels=new Dictionary<string,Label>();
                foreach(var w in wallets)
                {
                    var line=Box(content,"row");
                    LabelAt(line,HeroName(App.HeroFor(w)),"gold grow");
                    var cell=labels[w]=LabelAt(line,"","body right gap");
                    if(waiting||locked)
                        LabelAt(line,T(c.agreed.Contains(w)?"split.yes":split[w]>0?"split.wait":"split.none"),"quiet small gap");
                    else if(w!=mine)
                    {
                        void Move(int diff)
                        {
                            if(split[w]+diff<0||split[mine]-diff<10||split[mine]-diff>100)return;
                            split[w]+=diff;split[mine]-=diff;Values();
                        }
                        Btn(line,"split.less",()=>Move(-10),"compact");Btn(line,"split.more",()=>Move(10),"compact");
                    }
                }
                void Values()
                {
                    foreach(var row in labels)row.Value.text=T("split.part",split[row.Key],Show(c.reward*split[row.Key]/100));
                }
                Values();
                if(!locked&&!waiting)
                    Btn(content,"split.send",()=>App.Propose(id,split.Where(p=>p.Value>0).ToDictionary(p=>p.Key,p=>p.Value)),"primary");
                else if(waiting&&c.proposal.ContainsKey(mine)&&!c.agreed.Contains(mine))
                {
                    var row=Box(content,"row");
                    Btn(row,"split.decline",()=>App.Respond(id,false),"half");
                    Btn(row,"split.agree",()=>App.Respond(id,true),"primary half");
                }
                LabelAt(content,T(App.Guided?"preview.split":"split.finish"),"copy small quiet space");
                Focus(curtain);
            }
            Refresh(0);modalTick=Refresh;
        }
        void Shop()
        {
            var box=ModalBox(T("forge.shop"));
            var body=Scroll(box);
            var money=Pair(body,"hud.unsettled","","money");
            var current=Pair(body,"hud.gear","","gold");
            var note=LabelAt(body,"","small copy break");
            LabelAt(body,App.Rules.forgeSeconds>0&&App.Guided?T("forge.channel",App.Rules.forgeSeconds):
                T("forge.instant"),"small quiet copy break");
            string prior="";
            var buttons=Box(body);
            void Render(float t)
            {
                var m=App.Match;
                money.text=Show(m.Earnings);
                current.text=T("forge.cap",Show(m.Armor),Show(App.Rules.maxArmor));
                string stamp=m.Earnings+"/"+m.Armor+m.World?.atShop+App.Forging;
                if(App.Forging)note.text=T("forge.timing",Math.Max(0,App.ForgeDue-App.Now));
                if(prior==stamp)return;
                prior=stamp;buttons.Clear();
                if(App.Forging)
                {
                    Btn(buttons,"forge.stop",App.Interrupt,"primary");Focus(curtain);return;
                }
                var prices=App.Rules.shop;
                if(prices==null||prices.Length==0){note.text=T("forge.empty");return;}
                string issue=App.ForgeError(prices.Min(p=>p.price));
                note.text=issue!=null?NoticeFor(Page.Match,issue):T("forge.ready");
                note.EnableInClassList("warning",issue!=null);
                foreach(var plate in prices)
                {
                    string key=Has("plate."+plate.id)?"plate."+plate.id:"plate.fallback";
                    string warning=App.ForgeError(plate.price);
                    var row=Box(buttons,"row");
                    LabelAt(row,T(key),"body grow");
                    if(warning!=null&&warning!=issue)LabelAt(row,T(warning=="CAP_REACHED"?"forge.full":"forge.short"),"small quiet gap");
                    ButtonAt(row,"buy-"+plate.id,T("forge.buy",Show(plate.price)),()=>App.Buy(plate.price),
                        "compact"+(warning==null?" primary":"")).SetEnabled(warning==null);
                }
                Focus(curtain);
            }
            Render(0);modalTick=Render;
        }
    }
}
