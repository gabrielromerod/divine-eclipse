using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;
using static DivineEclipse.Net.Usdc;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        void RegisterRecords()
        {
            Register(Page.History,HistoryPage);Register(Page.Detail,DetailPage);
            Register(Page.Activity,TransactionsPage);Register(Page.Profile,StatsPage);
            Register(Page.Rankings,RankingsPage);
        }
        static string Moment(long seconds)
        {
            if(seconds<=0)return T("log.unknown");
            var time=DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime;
            return T("log.time",time);
        }
        static string ActivityKey(string type)=>Has("event."+type)?"event."+type:"event.other";
        bool Waiting(VisualElement c)
        {
            if(Flow.Busy){LabelAt(c,T("state.loading"),"gold");Pulse(c);return true;}
            if(Flow.State!=PanelState.Error)return false;
            Status(c);
            Btn(c,"go.retry",()=>_=App.RecordPage(Flow.Here),"primary");
            return true;
        }
        void EmptyStory(VisualElement c,string art,string title,string copy)
        {
            var row=Box(c,"card row space");
            Picture(row,Art.Image("Guide_"+art),"fit empty-icon");
            var words=Box(row,"half gap");
            LabelAt(words,T(title),"display h2 break gold");
            LabelAt(words,T(copy),"body quiet copy");
        }
        void HistoryPage()
        {
            var c=Sheet(()=>App.Go(Page.Home));
            if(Waiting(c))return;
            var row=Box(c,"row between break");
            LabelAt(row,T("history.recent"),"kicker");
            Btn(row,"go.activity",()=>App.Go(Page.Activity),"compact outline");
            if(Flow.State==PanelState.Empty||App.Account.history.Count==0)
            {
                EmptyStory(c,"Field","history.none","history.start");return;
            }
            var list=Scroll(c);
            foreach(var r in App.Account.history)
            {
                var b=ButtonAt(list,"open-"+r.id,"",()=>_=App.RecordPage(Page.Detail,r.id),"record-item outline");
                string hero=r.champion;
                Picture(b,hero==null?Art.Image("Umbral"):Art.Portrait(hero),"fit record-face");
                var title=Box(b,"half gap");
                LabelAt(title,hero==null?T("common.match",r.id):T("common.pair",HeroName(hero),T("common.match",r.id)),"body strong");
                LabelAt(title,Moment(r.time),"small quiet");
                var result=Box(b,"gap");
                LabelAt(result,r.state=="Cancelled"?T("history.cancelled"):r.reason=="ABANDONED"?T("history.abandon"):
                    r.place==0?Rank(0):T("ending.rank",r.place,App.Rules.roomSize),"small right");
                if(r.mode=="solana"&&!r.complete)
                {
                    LabelAt(result,Show(r.payout),"gold strong body right");
                    LabelAt(result,T(r.proof==null?"ending.settle":r.state=="Cancelled"?
                        "event.pendingRefund":"event.provisional"),"small right quiet");
                }
                else LabelAt(result,Show(r.payout),"money strong body right");
                LabelAt(b,T("common.arrow"),"gap h2 gold");
            }
        }
        void DetailPage()
        {
            var c=Sheet(()=>App.Go(Page.History));
            if(Waiting(c))return;
            var r=App.Selected;
            if(r==null||Flow.State==PanelState.Empty)
            {
                EmptyStory(c,"Field","history.unavailable","ending.none");return;
            }
            var headline=Box(c,"row between break");
            LabelAt(headline,T("common.match",r.id),"kicker");
            LabelAt(headline,Moment(r.time),"small quiet");
            var pair=Box(c,"row grow break result-panels");
            var left=Box(pair,"card half");var right=Box(pair,"card half");
            LabelAt(left,T(r.state=="Cancelled"?"history.cancelled":"ending.order"),"kicker break");
            if(r.state=="Cancelled")Picture(left,Art.Image("Guide_Sanctuary"),"grow cover");
            else Places(Scroll(left),r);
            LabelAt(right,T(r.reason=="ABANDONED"?"history.abandon":"history.summary"),"kicker break");
            var body=Scroll(right);
            if(r.state=="Cancelled")
            {
                Pair(body,"stake.ticket",MoneyIf(r.breakdown,r.price));
                Pair(body,"event.stake",MoneyIf(r.breakdown,r.stake));
            }
            SummaryMoney(body,r);
            Evidence(body,r);
            var buttons=Box(c,"row");
            Btn(buttons,"go.activity",()=>App.Go(Page.Activity),"outline half");
            Btn(buttons,"ending.settle",()=>_=App.Settle(),"primary half");
        }
        static int Category(string key)=>key switch{
            "ticket" or "stake" or "faucet" or "refund" or "settlement"=>1,
            "armorBuy" or "armorBreak" or "armorLost" or "cache"=>2,
            "forfeit" or "forfeitShare"=>3,_=>4};
        void TransactionsPage()
        {
            var c=Sheet(App.LeaveLog);
            if(Waiting(c))return;
            var heading=Box(c,"row between steady");
            LabelAt(heading,App.LogMatch==null?T("log.all"):T("common.match",App.LogMatch),"kicker");
            LabelAt(heading,T("log.hint"),"small quiet");
            var filters=Box(c,"row space break steady");
            var list=Scroll(c);
            var buttons=new Button[5];
            var items=App.Transactions.ToArray();
            void Paint(int group)
            {
                list.Clear();list.scrollOffset=Vector2.zero;
                for(int i=0;i<buttons.Length;i++)buttons[i].EnableInClassList("picked",group==i);
                foreach(var item in items)
                {
                    if(group!=0&&Category(item.type)!=group)continue;
                    var row=Box(list,"row receipt-row");
                    var detail=Box(row,"half");
                    var line=Box(detail,"row");
                    var kind=App.Account.DisplayType(item);
                    LabelAt(line,T(ActivityKey(kind)),"body strong");
                    if(!string.IsNullOrEmpty(item.matchId))LabelAt(line,T("common.match",item.matchId),"small gold gap");
                    LabelAt(detail,T("log.entry",item.eventId),"micro quiet copy");
                    var state=Box(row,"gap");
                    if(kind!=item.type)LabelAt(state,Show(item.amount),"quiet right body");
                    else LabelAt(state,Delta(item.amount),item.amount>=0?"money right body strong":"warning right body strong");
                    LabelAt(state,Moment(item.time),"quiet micro right");
                }
                if(list.childCount==0)
                    EmptyStory(list,"Cache","log.empty",items.Length==0?"log.begin":"log.filter");
            }
            for(int i=0;i<buttons.Length;i++)
            {
                int index=i;
                buttons[i]=Btn(filters,"log.tab"+index,()=>Paint(index),"compact half");
            }
            Paint(0);
        }
        void StatsPage()
        {
            var c=Sheet(()=>App.Go(Page.Home));
            if(Waiting(c))return;
            var user=App.Account;
            var stats=App.Stats;
            var row=Box(c,"row grow break result-panels");
            var id=Box(row,"half card middle");
            string avatar=string.IsNullOrEmpty(user.avatar)?"Zeus":user.avatar;
            Picture(id,Art.Portrait(avatar),"fit profile-face");
            LabelAt(id,user.name,"display h2 gold center space");
            LabelAt(id,Has("country."+user.country)?T("country."+user.country):T("money.unknown"),"small quiet center");
            Btn(id,"go.edit",()=>{
                Nickname=user.name;Country=user.country;Avatar=avatar;App.EditProfile();
            },"compact outline space");
            var right=Box(row,"half card");
            LabelAt(right,T("profile.record"),"kicker break");
            var bio=Scroll(right);
            if(user.totals!=null)ServerStats(bio,user.totals);
            if(user.history.Any(r=>r.mode=="solana"&&!r.complete))
                LabelAt(bio,T("profile.unconfirmed"),"small gold copy break");
            if(stats==null||stats.matches==0||Flow.State==PanelState.Empty)
            {
                LabelAt(bio,T("profile.first"),"body copy break");
                LabelAt(bio,T("profile.empty"),"small quiet copy");
            }
            else
            {
                Pair(bio,"profile.games",T("common.num",stats.matches));
                Pair(bio,"profile.wins",T("common.num",stats.wins));
                Pair(bio,"profile.favorite",stats.champion!=null?HeroName(stats.champion):T("money.unknown"));
                Pair(bio,"profile.faith",stats.pantheon!=null?Pantheon(stats.pantheon):T("money.unknown"));
                Pair(bio,"profile.earned",MoneyIf(stats.earnings.HasValue,stats.earnings??0),"money small");
                Pair(bio,"ending.net",stats.net.HasValue?Delta(stats.net.Value):T("money.unknown"),"gold small");
                LabelAt(bio,T("profile.placements"),"small quiet space");
                var chart=Box(bio,"row");
                for(int i=0;i<stats.places.Length;i++)
                {
                    var group=Box(chart,"half gap");
                    Bar(group,(float)stats.places[i]/stats.matches);
                    LabelAt(group,T("common.pair",Rank(i+1),stats.places[i]),"small gold center");
                }
            }
            Btn(right,"go.history",()=>App.Go(Page.History),"compact outline space");
        }
        void RankingsPage()
        {
            var c=Sheet(()=>App.Go(Page.Home));
            if(Waiting(c))return;
            LabelAt(c,T(App.Live?"ranking.global":App.Guided?"ranking.guide":"ranking.local"),"kicker");
            if(App.Account?.leaders!=null)Btn(c,"ranking.world",ServerRankings,"compact outline");
            LabelAt(c,T("ranking.note"),"small quiet break copy");
            if(Flow.State==PanelState.Empty||App.Leaders.Length==0)
            {
                EmptyStory(c,"Refuge","ranking.none","ranking.start");return;
            }
            int top=Math.Max(1,App.Leaders.Max(r=>r.wins));
            var list=Scroll(c);
            int rank=0,place=0,previous=-1;
            foreach(var row in App.Leaders)
            {
                rank++;
                if(row.wins!=previous){place=rank;previous=row.wins;}
                var panel=Box(list,"row card break");
                LabelAt(panel,Rank(place),"body strong gold gap");
                int realm=Realm(row.pantheon);
                BrandSeal(panel,realm,58);
                var body=Box(panel,"half gap");
                LabelAt(body,Pantheon(row.pantheon),"h3 display");
                Bar(body,(float)row.wins/top).style.backgroundColor=RealmColor(realm);
                LabelAt(panel,T("ranking.score",row.wins),"h3 gold strong gap");
            }
        }
    }
}
