using System;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;
using static DivineEclipse.Net.Usdc;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        public Action<string,bool> SwitchServer;
        public string ServerAddress;
        void Servers()
        {
            var dialog=ModalBox(T("online.heading"));
            var panel=Scroll(dialog);
            LabelAt(panel,T("online.connectInfo"),"copy small break");
            string address=ServerAddress;
            Field(panel,"online.address",address,256,s=>address=s);
            LabelAt(panel,T("online.secure"),"quiet small copy space break");
            if(!App.CanSwitch)LabelAt(panel,T("debug.noSwitch"),"warning copy small break");
            Btn(panel,"online.connect",()=>SwitchServer?.Invoke(address,true),"primary").SetEnabled(App.CanSwitch);
            if(App.Live)Btn(panel,"online.offline",()=>SwitchServer?.Invoke(ServerAddress,false),"outline").SetEnabled(App.CanSwitch);
            Btn(panel,"go.back",()=>CloseModal(),"flat");
        }
        public static string WalletHint(RuntimePlatform platform,bool offered,bool provider)
        {
            if(platform!=RuntimePlatform.Android&&platform!=RuntimePlatform.IPhonePlayer&&
                platform!=RuntimePlatform.WebGLPlayer)return "online.desktop";
            if(!offered)return "online.disabled";
            if(platform==RuntimePlatform.WebGLPlayer&&!provider)return "online.browser";
            return "online.unverified";
        }
        void Modes(VisualElement parent)
        {
            LabelAt(parent,T("online.mode"),"kicker break");
            var choices=Box(parent,"row break");
            Btn(choices,"online.simulated",()=>App.SelectMode(false),"half compact"+(!App.DevnetWallet?" picked":""));
            Btn(choices,"online.solana",()=>App.SelectMode(true),"half compact"+(App.DevnetWallet?" picked":""))
                .SetEnabled(App.Rules.devnetAvailable);
            if(!App.Rules.devnetAvailable)
                LabelAt(parent,T(WalletHint(Application.platform,App.Rules.serverOffersDevnet,Chain.SolanaWallet.Available)),"small copy quiet break");
        }
        void OnlineStake()
        {
            var rules=App.Rules;
            var body=Sheet(()=>App.Go(Page.Home));
            var columns=Box(body,"row grow wallet-columns");
            var gear=Box(columns,"half card gap");
            var info=Box(columns,"half card gap");
            gear.style.maxHeight=info.style.maxHeight=Length.Percent(100);
            var left=Scroll(gear);
            LabelAt(left,T("online.loadout"),"kicker break");
            LabelAt(left,T("online.armorInfo"),"small quiet copy break");
            for(int i=0;i<3;i++)
            {
                int slot=i;
                long selected=App.QueueLoadout[i];
                Pair(left,"piece."+i,T("stake.each",Show(selected),selected==0?0:ArmorPreview.Durability(rules,selected)),"small money");
                var line=Box(left,"row break");
                foreach(long v in rules.armorTiers)
                    ButtonAt(line,"tier-"+i+"-"+v,Digits(v),()=>App.SelectTier(slot,v),
                        "half compact"+(v==selected?" picked":"")).SetEnabled(!Flow.Busy);
            }
            var right=Scroll(info);
            LabelAt(right,T(App.DevnetWallet?"online.solana":"online.simulated"),"gold display h2 break");
            Pair(right,"wallet.available",Show(App.Account.balance));
            Pair(right,"stake.ticket",Show(rules.ticket));
            Pair(right,"train.stake",Show(App.Stake));
            Pair(right,"stake.total",Show(rules.ticket+App.Stake),"gold strong");
            Box(right,"line");
            LabelAt(right,T("online.bots"),"kicker break");
            var options=Box(right,"row break");
            foreach(var level in new[]{"easy","normal","hard"})
                Btn(options,"online."+level,()=>App.SelectDifficulty(level),
                    "half compact"+(rules.difficulty==level?" picked":"")).SetEnabled(!Flow.Busy);
            LabelAt(right,T("online.botRule"),"quiet small copy break");
            Status(right);
            string issue=App.CheckStake(App.Stake);
            if(issue!=null)
            {
                LabelAt(right,Describe(issue),"warning small copy break");
                Btn(info,"go.wallet",()=>_=App.OpenWallet(),"outline").SetEnabled(!Flow.Busy);
            }
            else
            {
                Btn(info,"go.match",()=>_=App.Join(false),"primary").SetEnabled(!Flow.Busy);
                Btn(info,"stake.instant",()=>_=App.Join(true),"outline").SetEnabled(!Flow.Busy);
            }
        }
    }
}
