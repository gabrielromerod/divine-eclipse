using System;
using System.Linq;
using DivineEclipse.Net;
using DivineEclipse.Menu;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;
using static DivineEclipse.Net.Usdc;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        static string HeroName(string value)=>Has("hero."+value)?T("hero."+value):T("draft.assignment");
        static string Pantheon(string value)=>Has("realm."+value)?T("realm."+value):T("realm.Unknown");
        static int Realm(string key)=>key switch{
            "Greek" or "Zeus" or "Poseidon" or "Ares" or "Athena"=>0,
            "Japanese" or "Amaterasu" or "Raijin" or "Tsukuyomi" or "Susanoo"=>1,
            "Inca" or "Inti" or "Viracocha" or "Pachamama" or "Supay"=>2,
            "Egyptian" or "Ra" or "Horus" or "Neith" or "Anubis"=>3,_=>4};
        static string Job(string id)=>T("role."+(id switch{
            "Poseidon" or "Raijin" or "Horus" or "Viracocha"=>"Tank",
            "Ares" or "Susanoo" or "Neith" or "Supay"=>"Assassin",
            "Athena" or "Amaterasu" or "Anubis" or "Pachamama"=>"Support",
            _=>"Mage"}));
        static Color RealmColor(int id)=>id switch{
            0=>new Color32(141,198,252,255),1=>new Color32(255,152,181,255),
            2=>new Color32(142,229,185,255),3=>new Color32(244,186,104,255),
            _=>new Color32(255,217,148,255)};
        static Seal BrandSeal(VisualElement p,int i,float size)
        {
            var mark=new Seal(i,RealmColor(i));
            mark.style.height=mark.style.width=size;mark.style.flexShrink=0;
            p.Add(mark);return mark;
        }
        void QueuePage()
        {
            var found=App.Found;
            var content=Card(found?"queue.found":"queue.wait",null);
            if(Flow.State==PanelState.Error)
            {
                if(App.InRoom||App.Account.queued)Btn(content,"go.resume",()=>_=App.ResumeRoom(),"primary");
                else Btn(content,"queue.again",()=>App.Go(Page.Stake),"primary");
                Btn(content,"go.home",()=>App.Go(Page.Home),"outline");
                return;
            }
            var symbols=Box(content,"row middle break");
            var seals=new Seal[Math.Max(1,App.Rules.roomSize)];
            for(int i=0;i<seals.Length;i++)
            {
                var tile=Box(symbols,"tile gap");
                seals[i]=BrandSeal(tile,i,65);
            }
            var count=LabelAt(content,"","display h2 center");
            var info=LabelAt(content,"","small quiet break center");
            if(found)
            {
                count.text=T("queue.filled",App.Match.Roster.Length,App.Rules.roomSize);
                info.text=T("queue.assigned",HeroName(App.Champion));
                Btn(content,"queue.pick",()=>_=App.OpenDraft(),"primary").SetEnabled(!Flow.Busy);
            }
            else
            {
                count.text=T("queue.fill",App.Rules.roomSize);
                RegisterTick(t=>{
                    for(int i=1;i<seals.Length;i++)seals[i].style.opacity=.34f+.23f*Mathf.Cos(i*1.75f-t*2);
                    info.text=App.Rules.botFillSeconds>0?T("queue.bots",Timer(App.QueueLeft)):T("queue.humans");
                });
                back=()=>_=App.CancelSearch();
                Btn(content,"queue.cancel",back,"outline").SetEnabled(!Flow.Busy);
            }
        }
        void FundingClock(VisualElement p)
        {
            var clock=LabelAt(p,"","strong gold h2","deadline");
            RegisterTick(t=>{
                var left=App.SecondsLeft;
                clock.text=Timer(left);
                clock.EnableInClassList("warning",left<10);
            });
        }
        void OfferCancel()
        {
            if(Flow.Busy||App.Paid)return;
            Ask(T("pay.stop"),T("pay.before"),T("pay.cancel"),()=>_=App.CancelEntry());
        }
        void DraftPage()
        {
            var body=Sheet(OfferCancel);
            var head=Box(body,"row between break");
            LabelAt(head,T("draft.explain"),"small quiet");
            FundingClock(head);
            var options=App.Match.Draft;
            Status(body);
            if(options?.champions==null||options.champions.Length==0)
            {
                if(Flow.Busy)Pulse(body);
                else
                {
                    LabelAt(body,T("draft.empty"),"small copy");
                    Btn(body,"go.retry",()=>_=App.OpenDraft(),"primary");
                }
                return;
            }
            if(options.champions.Length==16)
            {
                // Use the server team's practice catalog for the expanded roster.
                // The four-card layout below still serves small rooms and previews.
                var link=CatalogLink.Load();
                var frame=Box(body,"grow");
                var selected=options.mine.champion;
                ChampionStage stage=null;
                void Inspect(string hero)
                {
                    selected=hero;
                    stage.Show(hero);
                    stage.Update(options.champions,hero);
                }
                stage=new ChampionStage(link.selectionLayout,link.catalog,Inspect);
                frame.Add(stage.View);
                Inspect(selected);
                stage.Enter.clicked+=()=>_=App.Choose(selected);
                stage.Keep.clicked+=()=>_=App.Choose(null);
                stage.Enter.SetEnabled(!options.mine.locked&&options.open);
                stage.Keep.text=options.mine.locked?T("go.next"):T("draft.keep",HeroName(options.mine.champion));
                stage.View.SetEnabled(!Flow.Busy);
                return;
            }
            var picks=Box(body,"row grow");
            foreach(var hero in options.champions)
            {
                string id=hero.champion;
                bool reserved=!string.IsNullOrEmpty(hero.takenBy)&&hero.takenBy!=App.Account.wallet;
                bool locked=options.mine?.locked==true;
                bool mine=hero.mine||options.mine?.champion==id;
                var choice=ButtonAt(picks,"choose-"+id,"",()=>_=App.Choose(id),"half draft"+(mine?" picked":""));
                choice.SetEnabled(!Flow.Busy&&!reserved&&!locked&&options.open);
                int realm=Realm(id);
                choice.style.borderTopColor=RealmColor(realm);
                var mark=BrandSeal(choice,realm,48);
                LabelAt(choice,Pantheon(hero.pantheon),"strong small break").style.color=RealmColor(realm);
                var art=Picture(choice,Art.Image("Invocation_"+id),"draft-god fit");
                if(reserved)art.style.unityBackgroundImageTintColor=new Color(.43f,.45f,.53f);
                LabelAt(choice,HeroName(id),"display h3");
                LabelAt(choice,Job(id),"quiet small break");
                LabelAt(choice,reserved?T("draft.taken",Ellipsis(hero.takenBy,6)):
                    mine?T(locked?"draft.locked":"draft.mine"):T("draft.pick"),"small gold strong");
            }
            var foot=Box(body,"row between space");
            LabelAt(foot,T("draft.shared",App.Rules.fundingSeconds),"small");
            ButtonAt(foot,"draft-skip",T(options.mine.locked?"go.next":"draft.keep",HeroName(options.mine.champion)),
                ()=>_=App.Choose(null),"primary compact").SetEnabled(!Flow.Busy);
        }
        void PaymentPage()
        {
            bool paid=App.Paid;
            if(!paid&&!Flow.Busy&&App.Equipment!=null){LoadoutPage(App.Equipment);return;}
            var body=Sheet(paid?null:OfferCancel);
            var row=Box(body,"row grow");
            var champion=Box(row,"half middle");
            var face=Picture(champion,Art.Image("Invocation_"+App.Champion)??Art.Portrait(App.Champion),"fit");
            face.style.width=Length.Percent(100);face.style.height=370;
            LabelAt(champion,HeroName(App.Champion),"display h2 gold");
            LabelAt(champion,Pantheon(App.Mine?.pantheon),"small");
            var panel=Box(row,"card");
            panel.style.width=Length.Percent(57);panel.style.maxHeight=Length.Percent(100);
            var quote=Scroll(panel);
            var top=Box(quote,"row between break");
            LabelAt(top,T(paid?"pay.confirmed":"pay.heading"),"kicker");
            if(!paid&&App.Match.Phase==Phase.Funding)FundingClock(top);
            Pair(quote,"stake.ticket",Show(App.Rules.ticket));
            Pair(quote,"train.stake",Show(App.Mine?.stake??App.Stake));
            Box(quote,"line");
            Pair(quote,"stake.total",Show(App.Due),"money");
            LabelAt(quote,T("pay.wallet",Ellipsis(App.Account.wallet)),"small quiet copy space break");
            Status(quote);
            if(Flow.Busy)
            {
                Pulse(quote);
                LabelAt(quote,T("pay.wait"),"small quiet copy space");
            }
            else if(paid)
            {
                if(App.Match.Playing)
                    Btn(quote,"pay.enter",App.EnterArena,"primary");
                else
                {
                    LabelAt(quote,T(App.Match.Phase==Phase.Delegating?"pay.delegating":"pay.others"),"small copy quiet");
                    Pulse(quote);
                    Btn(quote,"go.home",()=>App.Go(Page.Home),"outline space");
                }
            }
            else
            {
                if(!App.Guided)Btn(quote,"gear.equip",()=>_=App.OpenEquipment(),"compact outline");
                LabelAt(quote,T("pay.risk"),"small copy quiet break");
                var pay=ButtonAt(quote,"pay-authorize",T("pay.simulate",Show(App.Due)),()=>_=App.Pay(),"primary");
                Btn(quote,"pay.cancel",OfferCancel,"outline");
                RegisterTick(t=>pay.SetEnabled(App.SecondsLeft>0));
            }
        }
    }
}
