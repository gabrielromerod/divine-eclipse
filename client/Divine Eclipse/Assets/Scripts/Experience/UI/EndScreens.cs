using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;
using static DivineEclipse.Net.Usdc;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        void RegisterEndings()
        {
            Register(Page.Reconnecting,Reconnect);
            Register(Page.Eliminated,Eliminated);
            Register(Page.SuddenDeath,Sudden);
            Register(Page.Abandoned,Abandoned);
            Register(Page.Victory,Outcome);
            Register(Page.Defeat,Outcome);
            Register(Page.Cancelled,Cancelled);
            Register(Page.Results,Results);
            Register(Page.Settlement,Settlement);
        }
        VisualElement InField(string label)
        {
            var curtain=Box(page,"fill veil middle");
            curtain.pickingMode=PickingMode.Position;
            var box=Box(curtain,"card tray");
            LabelAt(box,T(label),"kicker");
            LabelAt(box,T("screen."+Flow.Here),"h1 display break");
            return box;
        }
        void Reconnect()
        {
            var c=InField("rejoin.kicker");
            var clock=LabelAt(c,"","gold strong h2","reconnect-clock");
            var progress=Bar(c,1);
            var note=LabelAt(c,"","small space break copy");
            var retry=Btn(c,"rejoin.try",()=>_=App.RetryConnection(),"primary");
            var away=Btn(c,"rejoin.home",()=>App.Go(Page.Home),"outline");
            RegisterTick(_=>{
                long seconds=App.ResumeLeft;
                clock.text=T(App.Rejoining||Flow.Busy?"rejoin.wait":"rejoin.left",Timer(seconds));
                note.text=App.Live&&seconds==0?T("online.rejoinWait"):
                    Flow.State==PanelState.Error&&Flow.Message!="RESUME_EXPIRED"?Describe(Flow.Message):
                    T(App.Live?"online.rejoin":App.ForcedExpiry?"rejoin.risk":seconds==0?"rejoin.expired":"rejoin.safe");
                Meter(progress,(float)seconds/Math.Max(1,App.Rules.reconnectSeconds));
                retry.SetEnabled(!Flow.Busy&&!App.Rejoining&&!App.ForcedExpiry);
                away.SetEnabled(!Flow.Busy&&!App.Rejoining);
            });
            LabelAt(c,T("money.note"),"micro quiet space");
        }
        void Sudden()
        {
            var panel=Box(page,"sudden card middle");
            LabelAt(panel,T("screen.SuddenDeath"),"h2 display gold");
            LabelAt(panel,T("ending.tie"),"small copy center");
            Btn(panel,"ending.continue",()=>App.Go(Page.Match),"compact outline");
        }
        void Eliminated()
        {
            var c=InField("fallen.kicker");
            LabelAt(c,App.FallPlace>0?T("ending.rank",App.FallPlace,App.Rules.roomSize):T("fallen.pending"),"gold strong h3");
            LabelAt(c,T("fallen.safe",Show(App.AtFall)),"body copy space break");
            if(App.Dropped)LabelAt(c,T("hud.dropped"),"warning small copy break");
            LabelAt(c,T("fallen.spectate"),"small copy break");
            var line=Box(c,"row");
            Btn(line,"go.watch",App.Watch,"half primary");
            Btn(line,"fallen.exit",()=>App.Go(Page.Home),"half outline");
        }
        void Abandoned()
        {
            void ReturnHome(){if(App.Live)_=App.Home();else App.Go(Page.Home);}
            var c=Card("abandon.kicker",ReturnHome);
            LabelAt(c,T(App.TimeoutExit?"abandon.timeout":"abandon.exit"),"body copy break");
            LabelAt(c,T("abandon.rules"),"small copy break quiet");
            Pair(c,"event.forfeit",Show(App.Forfeit),"warning");
            Pair(c,"abandon.protected",Show(App.ArmorAtExit),"money");
            if(App.Dropped)LabelAt(c,T("hud.dropped"),"gold copy small");
            LabelAt(c,T("abandon.wait"),"small copy space break");
            Btn(c,"go.home",ReturnHome,"primary");
        }
        void Outcome()
        {
            var r=App.Selected;
            if(r==null){Basic();return;}
            bool won=Flow.Here==Page.Victory;
            Sky(false,true,r.champion);
            if(!won)Box(sky,"fill").style.backgroundColor=new Color(.15f,.02f,.12f,.39f);
            var area=Box(page,"main grow");
            var group=Box(area,"group grow");
            var stack=Box(group,"verdict");
            LabelAt(stack,T(won?"ending.ascend":"ending.return"),"kicker");
            var name=LabelAt(stack,T("screen."+Flow.Here),"display ending-title");
            if(!won)name.style.color=(Color)new Color32(255,170,161,255);
            LabelAt(stack,T("ending.rank",r.place,App.Rules.roomSize),"strong h2 break");
            LabelAt(stack,T(won?"ending.crown":"ending.loss",HeroName(r.champion)),"body copy break");
            LabelAt(stack,T("ending.paid",Show(r.payout)),"money h3 strong copy space break");
            Btn(stack,"ending.places",App.Results,"primary");
            Footer(page);
            RegisterTick(age=>{
                float ease=1-Mathf.Exp(-4*age);
                name.style.opacity=.3f+.7f*ease;
                name.style.translate=new Translate(0,(won?20:-16)*(1-ease));
            });
        }
        static string Rank(int place)=>place>0?T("ending.number",place):T("ending.noPlace");
        static string MoneyIf(bool known,long amount)=>known?Show(amount):T("money.unknown");
        void SummaryMoney(VisualElement column,Receipt r)
        {
            bool waiting=r.mode=="solana"&&!r.complete;
            if(r.state=="Cancelled")
            {
                Pair(column,waiting?"event.pendingRefund":"event.refund",Show(r.refund),waiting?"gold":"money");
                return;
            }
            Pair(column,"ending.prize",MoneyIf(r.breakdown,r.prize));
            Pair(column,"ending.gear",MoneyIf(r.breakdown,r.returned));
            Pair(column,"event.forfeitShare",MoneyIf(r.breakdown,r.share));
            if(r.refund>0)Pair(column,"event.refund",Show(r.refund));
            if(r.forfeit>0)Pair(column,"event.forfeit",Delta(-r.forfeit),"warning small");
            Pair(column,r.OtherActivity<0?"ending.spent":"ending.other",MoneyIf(r.breakdown,r.OtherActivity));
            Box(column,"line");
            Pair(column,waiting?"event.provisional":"ending.credit",Show(r.payout),waiting?"gold small":"money small");
            Pair(column,"ending.debit",MoneyIf(r.breakdown,r.price+r.stake));
            Pair(column,waiting?"ending.expected":"ending.net",r.breakdown?Delta(r.Net):T("money.unknown"),r.Net<0?"warning small":"gold small");
        }
        // The server's settlement names the winner and the exact amount owed to each seat. The
        // client only displays it: totals are the sum of whole USDC base units, never recomputed.
        static bool HasPayouts(Receipt r)=>r.breakdown&&r.standings.Length>0&&r.payouts.Length==r.standings.Length;
        void WinnerBanner(VisualElement parent,Receipt r)
        {
            if(r.state=="Cancelled"||r.standings.Length==0)return;
            string wallet=r.standings[0],hero=r.heroes?.ElementAtOrDefault(0);
            var banner=Box(parent,"row card break");
            if(hero!=null)Picture(banner,Art.Portrait(hero),"fit result-icon");
            var who=Box(banner,"grow gap");
            LabelAt(who,T("ending.winner"),"kicker");
            string name=hero!=null?HeroName(hero):Ellipsis(wallet,5);
            LabelAt(who,wallet==App.Account.wallet?name+"  ·  "+T("ending.self"):name,"display h2");
            LabelAt(banner,HasPayouts(r)?Show(r.payouts[0]):T("money.unknown"),"h2 money gap");
        }
        void Places(VisualElement p,Receipt r)
        {
            if(r.standings==null||r.standings.Length==0){LabelAt(p,T("ending.none"),"small copy quiet");return;}
            for(int i=0;i<r.standings.Length;i++)
            {
                string wallet=r.standings[i];
                bool me=wallet==App.Account.wallet;
                string hero=r.heroes?.ElementAtOrDefault(i);
                var row=Box(p,"row place-row"+(me?" local-rank":""));
                LabelAt(row,Rank(r.RankAt(i)),"small gold gap");
                if(hero!=null)Picture(row,Art.Portrait(hero),"fit result-icon");
                var who=Box(row,"half gap");
                LabelAt(who,hero!=null?HeroName(hero):Ellipsis(wallet,5),"strong small");
                LabelAt(who,me?T("ending.self"):Ellipsis(wallet,5),"micro quiet");
                LabelAt(row,MoneyIf(r.breakdown,HasPayouts(r)?r.payouts[i]:r.prizes.ElementAtOrDefault(i)),"small money gap");
            }
            if(HasPayouts(r))
            {
                long total=0;foreach(long n in r.payouts)total+=n;
                Box(p,"line");
                Pair(p,"ending.payTotal",Show(total),"money small");
            }
        }
        void Results()
        {
            var c=Sheet(App.FinishView);
            var r=App.Selected;
            if(r==null||Flow.State!=PanelState.Ready)
            {
                Status(c);
                if(Flow.Busy)Pulse(c);
                if(Flow.State==PanelState.Empty||Flow.State==PanelState.Ready&&r==null)LabelAt(c,T("ending.none"),"copy quiet");
                Btn(c,"go.home",App.FinishView);return;
            }
            WinnerBanner(c,r);
            var row=Box(c,"row grow break result-panels");
            var place=Box(row,"half card");
            LabelAt(place,T("ending.order"),"kicker break");
            Places(Scroll(place),r);
            if(!r.complete)LabelAt(place,T("ending.provisional"),"small copy quiet space");
            var balance=Box(row,"half card");
            LabelAt(balance,T(r.complete?"history.summary":"ending.account"),"kicker break");
            var totals=Scroll(balance);
            SummaryMoney(totals,r);
            Evidence(totals,r);
            var buttons=Box(c,"row");
            Btn(buttons,"go.activity",()=>App.Go(Page.Activity),"half outline");
            Btn(buttons,"ending.settle",()=>_=App.Settle(),"half primary");
        }
        void Cancelled()
        {
            var r=App.Selected;
            var body=Card("cancel.kicker",App.FinishView);
            if(r==null){LabelAt(body,T("cancel.wait"),"body copy");Btn(body,"go.home",App.FinishView);return;}
            string note=r.reason=="SERVER_FAILURE"?"cancel.failure":r.reason=="PAYMENT_EXPIRED"?"cancel.expired":
                r.reason=="CANCELLED"?"cancel.early":"cancel.host";
            LabelAt(body,T(note),"body copy break");
            Pair(body,"stake.ticket",MoneyIf(r.breakdown,r.price));
            Pair(body,"event.stake",MoneyIf(r.breakdown,r.stake));
            Pair(body,r.complete?"event.refund":"event.pendingRefund",Show(r.refund),r.complete?"money":"gold");
            if(r.complete)LabelAt(body,T(r.refund>0?"cancel.paid":"cancel.free"),"copy small quiet space break");
            Evidence(body,r);
            Btn(body,"ending.settle",()=>_=App.Settle(),"primary");
            Btn(body,"go.home",App.FinishView,"outline");
        }
        void Settlement()
        {
            var c=Card("settle.kicker",App.FinishView);
            if(Flow.Busy){Pulse(c);return;}
            if(Flow.State==PanelState.Error)
            {
                LabelAt(c,T(Flow.Message=="NOT_SETTLED"?"settle.delayed":"settle.failed"),"h2 gold break");
                if(App.Selected!=null)Evidence(c,App.Selected);
                LabelAt(c,T("settle.retry"),"copy small break");
                Btn(c,"go.retry",()=>_=App.Settle(),"primary");
            }
            else if(App.Selected?.complete==true&&Flow.State!=PanelState.Empty)
            {
                var receipt=App.Selected;
                LabelAt(c,T("settle.complete"),"h2 money");
                LabelAt(c,T("settle.amount",Show(receipt.payout)),"copy strong space break");
                if(receipt.breakdown)Pair(c,"ending.net",Delta(receipt.Net));
                if(!App.Live||App.DevnetWallet)
                    LabelAt(c,T(App.DevnetWallet?"devnet.settlement":"settle.bank"),"small copy quiet space break");
                if(App.Live)Evidence(c,receipt);
                else Btn(c,"settle.link",()=>{},"compact flat").SetEnabled(false);
                Btn(c,"go.activity",()=>App.Go(Page.Activity),"outline");
            }
            else LabelAt(c,T("settle.empty"),"small copy");
            Btn(c,"go.home",App.FinishView,"primary");
        }
    }
}
