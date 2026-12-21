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
        void Boot()
        {
            Sky();
            var stack=Box(page,"fill middle");
            var seal=new Seal(4);seal.style.width=seal.style.height=130;stack.Add(seal);
            LabelAt(stack,T("game"),"display h1 center gold");
            LabelAt(stack,T("screen.Boot"),"small quiet center space");
            var bar=Box(stack);bar.style.width=300;Pulse(bar);
            Box(page,"grow");Footer(page);
        }
        void Title()
        {
            Sky(true);
            var row=Box(page,"topbar between");ModeTag(row);
            LabelAt(row,T("title.footer"),"kicker pill");
            var group=Box(page,"title-group");
            LabelAt(group,T("game"),"display title-logo center");
            LabelAt(group,T("subtitle"),"banner center");
            Btn(group,App.Live?"online.play":"title.action",App.Play,"primary title-play");
            if(!App.Guided)Btn(group,App.Live?"server.switch":"online.join",Servers,"compact outline");
            var lower=Box(group,"row space");
            Btn(lower,"go.settings",()=>App.Go(Page.Settings),"flat");
            Btn(lower,"go.credits",()=>App.Go(Page.Credits),"flat");
        }
        void Notice()
        {
            var box=Card("notice.kicker",()=>App.Go(Page.Title));
            if(App.Live)Modes(box);
            LabelAt(box,T(App.DevnetWallet?"devnet.lead":"notice.lead"),"h2 copy strong break");
            LabelAt(box,T(App.DevnetWallet?"devnet.today":"notice.today"),"copy quiet break");
            Box(box,"line");
            LabelAt(box,T("notice.future"),"kicker break");
            LabelAt(box,T("notice.risk"),"copy break");
            Btn(box,"notice.action",App.Accept,"primary space");
        }
        void SignIn()
        {
            if(App.DevnetWallet){WalletSignIn();return;}
            var body=Card("signin.kicker",()=>App.Go(Page.Title));
            LabelAt(body,T(App.Live?"signin.server":"signin.hint"),"copy break");
            var field=Field(body,"signin.wallet",Wallet,64,s=>Wallet=s);
            field.textEdition.placeholder=T("signin.prompt");
            bool Valid()=>!string.IsNullOrWhiteSpace(Wallet)&&Wallet.Trim().Length>=3&&
                Wallet.Trim().Length<=64&&Wallet.All(c=>char.IsLetterOrDigit(c)||c=='-'||c=='_'||c=='.');
            LabelAt(body,T("signin.safe"),"small quiet copy break");
            var enter=Btn(body,"signin.go",()=>_ = App.SignIn(Wallet),"primary");
            void Update()=>enter.SetEnabled(Valid()&&!Flow.Busy);
            field.RegisterValueChangedCallback(_=>Update());Update();
            field.RegisterCallback<KeyDownEvent>(e=>{
                if(e.keyCode==KeyCode.Return&&enter.enabledSelf)_=App.SignIn(Wallet);
            });
            if(App.Live)return;
            // Phantom needs a Devnet server. This opens the server and backend chooser, so the wallet
            // login is reachable without knowing the hidden developer taps.
            Btn(body,"signin.phantom",()=>DebugRequested?.Invoke(),"outline").SetEnabled(!Flow.Busy);
            Btn(body,"signin.sdk",()=>{
                var dialog=ModalBox(T("signin.sdk"));
                LabelAt(dialog,T("signin.future"),"body copy break");
                LabelAt(dialog,T("notice.risk"),"small copy quiet break");
                LabelAt(dialog,T("money.note"),"small gold strong break");
                Btn(dialog,"go.ok",()=>CloseModal(),"primary");
            },"outline").SetEnabled(!Flow.Busy);
        }
        void Setup()
        {
            bool edit=!string.IsNullOrEmpty(App.Account?.name);
            if(string.IsNullOrEmpty(Nickname)&&!string.IsNullOrEmpty(App.Account?.name))
            {
                Nickname=App.Account.name;Country=App.Account.country;Avatar=App.Account.avatar;
            }
            Avatar=string.IsNullOrEmpty(Avatar)?"Zeus":Avatar;
            var panel=Sheet(()=>{if(edit)App.Go(Page.Profile);else LogOut();});
            var pair=Box(panel,"row grow");
            var hero=Box(pair,"half middle");
            var portrait=Picture(hero,Art.Portrait(Avatar),"cover avatar");
            portrait.style.width=portrait.style.height=234;
            portrait.style.borderTopLeftRadius=portrait.style.borderTopRightRadius=117;
            portrait.style.borderBottomLeftRadius=portrait.style.borderBottomRightRadius=117;
            var caption=LabelAt(hero,T("hero."+Avatar),"display h2 center space gold");
            var form=Box(pair,"card");form.style.width=Length.Percent(64);form.style.maxHeight=Length.Percent(100);
            var fields=Scroll(form);Status(fields);
            var name=Field(fields,"setup.name",Nickname,20,x=>Nickname=x);
            name.textEdition.placeholder=T("setup.prompt");
            LabelAt(fields,T("setup.country"),"small strong gold");
            var countries=App.Rules.countries;
            var labels=countries.Select(c=>Has("country."+c)?T("country."+c):c).ToList();
            int initial=Math.Max(0,Array.IndexOf(countries,Country));Country=countries[initial];
            var field=new DropdownField(labels,initial){name="country"};field.AddToClassList("field");
            field.RegisterValueChangedCallback(e=>Country=countries[labels.IndexOf(e.newValue)]);
            fields.Add(field);
            LabelAt(fields,T("setup.avatar"),"small strong gold");
            var grid=Box(fields,"row wrap space");
            foreach(string id in new[]{"Zeus","Poseidon","Ares","Athena","Ra","Horus","Neith","Anubis",
                "Amaterasu","Raijin","Susanoo","Tsukuyomi","Inti","Viracocha","Supay","Pachamama"})
            {
                var b=ButtonAt(grid,"portrait-"+id,"",()=>{
                    Avatar=id;portrait.style.backgroundImage=Art.Portrait(id);caption.text=T("hero."+id);
                    foreach(var el in grid.Children())el.EnableInClassList("picked",el.name=="portrait-"+id);
                },"art portrait");
                b.style.backgroundImage=Art.Portrait(id);b.tooltip=T("hero."+id);
                b.EnableInClassList("picked",Avatar==id);
            }
            var save=Btn(form,edit?"setup.save":"setup.start",()=>_ = App.Profile(Nickname,Country,Avatar),"primary space");
            save.SetEnabled(!Flow.Busy);
        }
        void Home()
        {
            var user=App.Account;
            if(user==null){Basic();return;}
            string id=user.avatar;
            if(string.IsNullOrEmpty(id))id="Zeus";
            Sky(false,true,id);
            var top=Box(page,"topbar");
            var profile=ButtonAt(top,"home-profile","",()=>App.Go(Page.Profile),"avatar art");
            profile.style.backgroundImage=Art.Portrait(user.avatar);
            var name=Box(top,"grow gap");
            LabelAt(name,user.name,"strong h3");
            LabelAt(name,T("home.wins",user.wins),"small quiet");
            Btn(top,"go.history",()=>App.Go(Page.History),"compact outline");
            ButtonAt(top,"balance",Show(user.balance),()=>App.Go(Page.Wallet),"compact picked");
            Btn(top,"go.settings",()=>App.Go(Page.Settings),"compact");
            var content=Box(page,"main");
            var row=Box(content,"row group grow");
            var intro=Box(row,"col");intro.style.width=Length.Percent(53);intro.style.maxHeight=Length.Percent(100);
            var list=Scroll(intro);
            Status(list);
            LabelAt(list,T("home.kicker"),"kicker break");
            LabelAt(list,T("screen.Home"),"display h1 break");
            LabelAt(list,T("home.tag"),"h3 copy break");
            LabelAt(list,T("home.risk",Show(App.Rules.ticket)),"small quiet copy break");
            var main=Box(list);main.style.maxWidth=438;
            if(App.CheckingExit)
            {
                LabelAt(main,T("home.left",user.openMatchId),"gold strong space break");
                Btn(main,"ending.settle",()=>_=App.ResumeRoom(),"primary");
            }
            else if(App.InRoom||user.queued)
            {
                LabelAt(main,user.queued?T("home.queue"):T("home.active",user.openMatchId),"gold strong space");
                Btn(main,"go.resume",()=>_=App.ResumeRoom(),"primary");
            }
            else if(!string.IsNullOrEmpty(user.pendingResult))
            {
                LabelAt(main,T("home.result",user.pendingResult),"strong space");
                Btn(main,"home.view",()=>_=App.ResumeRoom(),"primary");
            }
            else Btn(main,"go.play",()=>App.Go(Page.Stake),"primary space");
            var secondary=Box(main,"row");
            Btn(secondary,"go.tutorial",App.Tutorial,"half").SetEnabled(!App.InRoom&&!user.queued);
            Btn(secondary,"go.practice",()=>App.Go(Page.Practice),"half").SetEnabled(!App.InRoom&&!user.queued);
            var more=Box(row,"col");more.style.marginLeft=StyleKeyword.Auto;
            void Link(string key,Page p)=>Btn(more,key,()=>App.Go(p),"tile-link outline");
            Link("go.wallet",Page.Wallet);Link("go.profile",Page.Profile);
            Link("go.rankings",Page.Rankings);Link("go.codex",Page.Codex);
            Footer(page);
        }
    }
}
