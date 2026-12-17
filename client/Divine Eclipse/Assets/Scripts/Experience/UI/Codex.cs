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
        // Chapters use the active adapter's rules. Planned rules appear only
        // on pages explicitly marked as a future design.
        readonly struct Leaf
        {
            public readonly string title,image,body;
            public readonly int tip;
            public readonly bool future;
            public Leaf(string key,string image,string body,int tip=-1,bool future=false)
            {title=key;this.image=image;this.body=body;this.tip=tip;this.future=future;}
        }
        List<Leaf>[] Guidebook()
        {
            var r=App.Rules;
            var p=r.encounters;
            var region=r.terrain;
            string Cash(long n)=>Show(n);
            long pot=r.ticket*r.roomSize;
            var chapters=Enumerable.Range(0,8).Select(i=>new List<Leaf>()).ToArray();
            void Add(int tab,string key,string image,int tip,params object[] args)=>
                chapters[tab].Add(new Leaf(T("topic."+key),image,T("codex."+key,args),tip));
            void Planned(int tab,string key,string image,params object[] args)=>
                chapters[tab].Add(new Leaf(T("topic."+key),image,T("codex."+key,args),-1,true));
            Add(0,"wallet","Horizon",4,Cash(r.ticket),r.roomSize,Cash(pot));
            Add(0,"pot","Sanctuary",-1,Cash(pot*r.potWeights[0]/100),Cash(pot*r.potWeights[1]/100),
                Cash(pot*r.potWeights[2]/100),Cash(pot*r.potWeights[3]/100));
            Add(0,"credits","Altar",0);
            Add(0,"prizes","Refuge",-1,r.prizeWeights[0],r.prizeWeights[1],r.prizeWeights[2]);
            Planned(0,"mainnet","Armor",Cash(r.ticket),Cash(r.maxEntryStake),Cash(r.maxEntryStake+r.ticket));
            Add(1,"contracts","Alliance",-1,r.issueSeconds,r.lifetimeSeconds,Timer(r.relicAt));
            foreach(var rule in r.contracts)
            {
                bool planned=rule.kind=="Explorer"||rule.kind=="Guardian"||rule.kind=="ChampionHunt";
                string extra=rule.kind switch{
                    "DivineAlliance"=>T("split.finish"),
                    "AltarOfFaith"=>T("codex.ticks"),
                    "LostRelic"=>T("codex.orange"),_=>T("codex.futurecontract")};
                var text=T("codex.contract",Cash(rule.reward),ContractText(rule.kind),extra);
                chapters[1].Add(new Leaf(ContractName(rule.kind),ContractArt(rule.kind),text,
                    rule.kind=="AltarOfFaith"?1:-1,planned));
            }
            Planned(1,"contractDesign","Lost",r.designAltarSeconds,r.negotiationSeconds);
            Add(2,"altars","Altar",1);
            Add(2,"loot","Loot",0,r.lootWaves*r.waveSize,Cash(r.drop),r.waveSize,r.waveSeconds);
            Add(2,"sanctuary","Sanctuary",-1);
            Add(2,"relic","Relic",5,Timer(r.relicAt),r.captureSeconds);
            Add(2,"caches","Cache",-1,Cash(r.cache));
            Add(3,"prepare","Field",2,Timer(r.preparationSeconds),p.thresholds[1],p.thresholds[3]);
            Add(3,"combat","Hunt",-1,Timer(r.combatEndSeconds),r.warningSeconds);
            Add(3,"final","Eclipse",5,Timer(r.relicAt),region.radius.Last());
            Add(3,"sudden","Horizon",-1,r.suddenDeathSeconds,T("ending.tie"));
            Add(4,"north","Greek",-1,region.stormDamage,region.lightningDamage);
            Add(4,"east","Japanese",-1,region.coverReveal,region.fog);
            Add(4,"south","Inca",-1,region.highSightBonus,region.closure);
            Add(4,"west","Egyptian",-1,1-region.sandSpeed,region.sandstorm);
            Add(4,"heart","Sanctuary",-1);
            Add(5,"minor","Minor",3,p.minor,p.discovery,p.elimination);
            Add(5,"buff","Buff",-1,p.buffReduction,p.buffSeconds,p.firstBuff,p.respawn);
            var bonuses=new[]{p.strength,p.healing,p.vitality,p.resistance};
            for(int i=0;i<4;i++)
            {
                string key="boss"+i;
                Add(5,key,"Boss"+i,3,p.boss,bonuses[i],p.blessingSeconds);
            }
            Add(6,"stake","Armor",-1,Cash(r.maxEntryStake),Cash(r.maxArmor));
            Add(6,"break","Hunt",-1,r.armorWeights[0],r.armorWeights[1],r.armorWeights[2]);
            Add(6,"forge","Village",-1,string.Join(T("codex.join")+" ",r.shop.Select(row=>Cash(row.price))));
            PlateCatalog(chapters[6],r);
            Planned(6,"forgeDesign","Guardian",r.designForgeSeconds);
            Add(7,"leave","Refuge",4);
            Add(7,"fall","Hunt",-1);
            Add(7,"refund","Sanctuary",-1);
            Planned(7,"window","Eclipse",r.reconnectSeconds);
            return chapters;
        }
        void Codex()
        {
            var c=Sheet(()=>App.Go(Page.Home));
            if(Flow.Busy){Pulse(c);return;}
            if(Flow.State==PanelState.Error){Status(c);Btn(c,"go.retry",()=>App.Go(Page.Codex),"primary");return;}
            if(Flow.State==PanelState.Empty||App.Rules==null)
            {EmptyStory(c,"Refuge","guide.missing","guide.retry");return;}
            var chapters=Guidebook();
            var row=Box(c,"row grow book-layout");
            var shelf=Scroll(row,"chapter-tabs");
            var paper=Box(row,"card half book-leaf");
            var keys=new Button[chapters.Length];
            int active=0,index=0;
            void Choose(int topic,int ordinal)
            {
                active=topic;index=ordinal;
                for(int i=0;i<keys.Length;i++)keys[i].EnableInClassList("picked",active==i);
                var pages=chapters[active];
                Leaf leaf=pages[index];
                paper.Clear();
                var headline=Box(paper,"row between break");
                LabelAt(headline,T(leaf.future?"common.future":"common.today"),"kicker");
                LabelAt(headline,T("common.progress",index+1,pages.Count),"gold strong small");
                var content=Scroll(paper);
                var panel=Box(content,"guide-art row middle");
                var sides=new[]{Box(panel,"half middle"),Picture(panel,Art.Image("Guide_"+leaf.image),"guide-photo fit"),Box(panel,"half middle")};
                int realm=leaf.image.StartsWith("Boss")?leaf.image[4]-'0':Realm(leaf.image);
                BrandSeal(sides[0],realm,62).style.opacity=.68f;
                BrandSeal(sides[2],realm,62).style.opacity=.68f;
                LabelAt(content,leaf.title,"h2 display gold space break copy");
                LabelAt(content,leaf.body,"body copy");
                if(leaf.tip>=0)LabelAt(content,Guide.Tip(leaf.tip,App.Rules),"copy small money space");
                var nav=Box(paper,"row space");
                void Move(int delta)
                {
                    int at=active,to=index+delta;
                    if(to>=pages.Count){at++;to=0;}
                    if(to<0){at--;to=chapters[at].Count-1;}
                    Choose(at,to);
                    Focus(paper,delta>0?"guide.next":"go.prev");
                }
                Btn(nav,"go.prev",()=>Move(-1),"outline compact half").SetEnabled(index>0||active>0);
                if(active==chapters.Length-1&&index==pages.Count-1)
                    Btn(nav,"go.home",()=>App.Go(Page.Home),"compact primary half");
                else Btn(nav,"guide.next",()=>Move(1),"compact primary half");
            }
            for(int i=0;i<keys.Length;i++)
            {
                int tab=i;
                keys[i]=Btn(shelf,"bookpage."+tab,()=>Choose(tab,0),"compact left");
            }
            Choose(active,index);
        }
    }
}
