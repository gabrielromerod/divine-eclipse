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
        static Label Pair(VisualElement parent,string key,string value,string css="small",string id="")
        {
            var row=Box(parent,"row between metric");
            LabelAt(row,T(key),"small quiet");
            return LabelAt(row,value,"strong right "+css,id);
        }
        static string Ellipsis(string address,int keep=12)
            =>string.IsNullOrEmpty(address)?T("money.unknown"):address.Length<=keep*2+2?address:
                T("common.short",address.Substring(0,keep),address.Substring(address.Length-keep));
        static string When(long time)
            =>time<=0?T("record.undated"):DateTimeOffset.FromUnixTimeSeconds(time).ToString(T("record.format"),
                System.Globalization.CultureInfo.InvariantCulture);
        void WalletPage()
        {
            var user=App.Account;
            if(user==null){Basic();return;}
            var body=Sheet(()=>{if(!Flow.Busy)App.Go(Page.Home);});
            var row=Box(body,"row grow wallet-columns");
            var wallet=Box(row,"card half gap");wallet.style.maxHeight=Length.Percent(100);
            var left=Scroll(wallet);
            LabelAt(left,T("wallet.available"),"kicker break");
            if(Flow.Busy)
            {
                var skeleton=Box(left,"tile break");
                Pulse(skeleton);Pulse(skeleton);
            }
            else LabelAt(left,Show(user.balance),"display h2 money break","wallet-total");
            var address=LabelAt(left,T("wallet.address",Ellipsis(user.wallet,16)),"small quiet copy break");
            address.tooltip=user.wallet;
            Status(left);
            if(App.DevnetWallet)WalletTools(left);
            else
            {
                if(App.Scenario==Scenario.NeedsSol)LabelAt(left,T("wallet.sol"),"bad warning small copy");
                if(App.GrantReceived)LabelAt(left,T("wallet.received",Show(App.Rules.faucet)),"small strong money copy break");
                if(!Flow.Busy&&user.balance>=App.Rules.faucet)
                    LabelAt(left,T("wallet.limit",Show(App.Rules.faucet)),"small quiet copy break");
                var grant=ButtonAt(left,"wallet-grant",T("wallet.grant",Show(App.Rules.faucet)) ,()=>_=App.Grant(),"primary");
                grant.SetEnabled(!Flow.Busy&&user.balance<App.Rules.faucet);
                LabelAt(left,T("wallet.risk"),"small quiet copy break space");
            }
            if(Flow.State==PanelState.Error)Btn(left,"go.retry",()=>_=App.OpenWallet(),"compact");
            Btn(left,"wallet.begin",App.OpenStake,"outline").SetEnabled(!Flow.Busy&&!App.InRoom&&!user.queued);
            var right=Box(row,"card half gap");right.style.maxHeight=Length.Percent(100);
            LabelAt(right,T("wallet.recent"),"display h2 gold break");
            var events=Scroll(right,"half");
            if(Flow.Busy)Pulse(events);
            else if(user.activity.Count==0)LabelAt(events,T("wallet.none"),"quiet copy break");
            else foreach(var entry in user.activity.AsEnumerable().Reverse().Take(4))
            {
                var kind=user.DisplayType(entry);
                if(kind!=entry.type)Pair(events,ActivityKey(kind),Show(entry.amount),"small quiet");
                else Pair(events,ActivityKey(kind),Delta(entry.amount),entry.amount<0?"small warning":"small money");
                LabelAt(events,When(entry.time),"micro quiet break");
            }
            Btn(right,"go.activity",()=>App.Go(Page.Activity),"outline space steady").SetEnabled(!Flow.Busy);
        }

        sealed class CurveView:VisualElement
        {
            public long At;
            readonly RuleSet rules;
            public CurveView(RuleSet data)
            {
                rules=data;pickingMode=PickingMode.Ignore;
                style.height=108;style.flexShrink=0;
                generateVisualContent+=Draw;
            }
            void Draw(MeshGenerationContext ctx)
            {
                var p=ctx.painter2D;
                var c=contentRect;
                if(c.width<=0||rules.maxEntryStake<=0)return;
                Vector2 Point(long value)
                {
                    float q=(ArmorPreview.Durability(rules,value)-rules.baseDurability)/(float)Math.Max(1,rules.maxGain);
                    return new Vector2(9+(c.width-18)*((float)value/rules.maxEntryStake),c.height-9-(c.height-18)*q);
                }
                for(int i=0;i<4;i++)
                {
                    float y=9+i*(c.height-18)/3;
                    p.BeginPath();p.MoveTo(new Vector2(8,y));p.LineTo(new Vector2(c.width-8,y));
                    p.strokeColor=new Color(1,1,1,.16f);p.lineWidth=1;p.Stroke();
                }
                p.BeginPath();p.MoveTo(Point(0));
                for(int i=1;i<=80;i++)p.LineTo(Point(rules.maxEntryStake*i/80));
                p.lineWidth=3;p.strokeColor=new Color32(233,189,110,255);p.Stroke();
                var pos=Point(Math.Clamp(At,0,rules.maxEntryStake));
                p.BeginPath();p.MoveTo(new Vector2(pos.x,c.height-9));p.LineTo(pos);
                p.strokeColor=new Color32(156,239,213,234);p.lineWidth=2;p.Stroke();
                p.BeginPath();p.Arc(pos,7,0,360);
                p.fillColor=new Color32(152,251,214,255);p.Fill();
            }
        }
        void StakePage()
        {
            var r=App.Rules;
            if(App.Live){OnlineStake();return;}
            var body=Sheet(()=>{if(!Flow.Busy)App.Go(Page.Home);});
            var row=Box(body,"row grow wallet-columns");
            var left=Box(row,"card gap half");left.style.maxHeight=Length.Percent(100);
            var right=Box(row,"card gap half");right.style.maxHeight=Length.Percent(100);
            var purchase=Scroll(left,"half");
            LabelAt(purchase,T("stake.label",Digits(0),Show(r.maxEntryStake)),"kicker break");
            Pair(purchase,"wallet.available",Show(App.Account.balance),"money small");
            var input=Field(purchase,"stake.amount",Digits(App.Stake),18,_=>{});
            var slider=new SliderInt(0,(int)(r.maxEntryStake/10000)){name="stake-slider",value=(int)(App.Stake/10000)};
            slider.style.minHeight=34;purchase.Add(slider);
            var quick=Box(purchase,"row");
            void Pick(long value)=>input.value=Digits(value);
            foreach(var v in new[]{0L,Math.Min(r.midpoint,r.maxEntryStake),r.maxEntryStake}.Distinct())
                ButtonAt(quick,"stake-"+v,Digits(v),()=>Pick(v),"half compact");
            Pair(purchase,"stake.ticket",Show(r.ticket));
            var total=Pair(purchase,"stake.total","","gold","cost");
            var error=LabelAt(purchase,"","small warning copy bad","stake-warning");
            if(Flow.Busy||Flow.State==PanelState.Error)Status(purchase);
            var buttons=Box(left,"steady");
            var submit=Btn(buttons,"go.match",()=>_=App.Join(false),"primary");
            var now=Btn(buttons,"stake.instant",()=>_=App.Join(true),"outline");
            var faucet=Btn(buttons,"go.wallet",()=>_=App.OpenWallet(),"outline");
            var details=Scroll(right);
            LabelAt(details,T("stake.quote"),"display h3 gold break");
            LabelAt(details,T("stake.diminishing"),"small quiet copy");
            var curve=new CurveView(r);details.Add(curve);
            var quote=Pair(details,"stake.whole","","money");
            Box(details,"line");
            LabelAt(details,T("stake.individual"),"kicker break");
            var pieces=new Label[3];
            for(int i=0;i<3;i++)pieces[i]=Pair(details,"piece."+i,"");
            LabelAt(details,T("stake.zero",Show(r.maxArmor)),"quiet small copy space");
            void Refresh(string text)
            {
                bool legal=Parse(text,out var amount)&&amount<=r.maxEntryStake;
                string issue=legal?App.CheckStake(amount):"STAKE_OUT_OF_RANGE";
                if(legal)App.PreviewStake(amount);
                if(legal)slider.SetValueWithoutNotify((int)(amount/10000));
                curve.At=legal?amount:0;curve.MarkDirtyRepaint();
                var value=ArmorPreview.Preview(r,curve.At);
                string none=T("money.unknown");
                total.text=legal?Show(value.stake+r.ticket):none;
                quote.text=legal?T("stake.durability",value.durability):none;
                for(int i=0;i<3;i++)
                {
                    var part=value.pieceValues[i];
                    pieces[i].text=legal?T("stake.each",Show(part),part==0?0:ArmorPreview.Durability(r,part)):none;
                }
                bool shortage=issue=="BALANCE_SHORT";
                error.style.display=issue==null?DisplayStyle.None:DisplayStyle.Flex;
                error.text=issue==null?"":Describe(issue);
                submit.SetEnabled(!Flow.Busy&&issue==null);
                now.SetEnabled(!Flow.Busy&&issue==null);
                now.style.display=shortage?DisplayStyle.None:DisplayStyle.Flex;
                faucet.style.display=shortage?DisplayStyle.Flex:DisplayStyle.None;
                faucet.SetEnabled(!Flow.Busy);
            }
            slider.RegisterValueChangedCallback(e=>Pick(e.newValue*10000L));
            input.RegisterValueChangedCallback(e=>Refresh(e.newValue));
            purchase.SetEnabled(!Flow.Busy);
            Refresh(input.value);
        }
    }
}
