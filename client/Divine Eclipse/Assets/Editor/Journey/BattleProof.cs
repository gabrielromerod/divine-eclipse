using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Experience;
using DivineEclipse.Arena;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        IEnumerator Frames(int count,int advance=0)
        {
            var wait=new WaitForEndOfFrame();
            for(int i=0;i<count;i++){wall+=advance;frames++;yield return wait;}
        }
        IEnumerator Shot(string name,int count=4,int advance=0)
        {
            yield return Frames(count,advance);
            Picture(name);
        }
        IEnumerator StartField()
        {
            App.OpenWallet().GetAwaiter().GetResult();App.Grant().GetAwaiter().GetResult();
            App.OpenStake();PlayEntry();App.EnterArena();
            for(int i=0;i<2000&&App.Flow.Here==Page.Loading;i++)yield return null;
            Expect(App.Flow.Here==Page.Match&&View&&View.Running,"Arena not attached");
            yield return Frames(6,100);
        }
        IEnumerator BattlePass()
        {
            yield return StartField();
            yield return Shot("Match-ready",7,100);
            var game=View.Session;
            GroundPoint at=game.Player.position;
            View.GuidedDirection=()=>new GroundPoint(.75f,.5f);
            yield return Frames(10,100);View.GuidedDirection=null;
            Expect(game.Player.position.Distance(at)>1,"No steering");
            yield return Frames(3,100);
            Log($"steered {at.Distance(game.Player.position):F2} m, phase {App.Match.Phase}, contracts {App.Match.Contracts.Count}");
            foreach(string name in new[]{"atlas","earnings","forge.shop","hud.options"})
            {
                Submit(name);
                at=game.Player.position;
                View.GuidedDirection=()=>new GroundPoint(.75f,.5f);
                double before=game.Clock.MatchSeconds;
                yield return Shot("Match-"+name,6,100);
                Expect(View.Blocked()&&at.Distance(game.Player.position)<.01f&&game.Clock.MatchSeconds>before,"Modal leaked inputs or froze time");
                View.GuidedDirection=null;
                if(name=="hud.options"){Submit("hud.abandon");yield return Shot("Match-leave");}
                UI.CloseModal();yield return Frames(2,100);
            }
            Submit("book");yield return Shot("Match-public",5,100);
            if(UI.Root.Q<Button>("book.accept")!=null)
            {
                Submit("book.accept");yield return Shot("Match-accepted",6,100);
                Expect(App.Match.Contracts.Any(c=>c.accepted.Contains(App.Account.wallet)),"No acceptance");
            }
            Submit("book.private");yield return Shot("Match-personalEmpty");
            UI.CloseModal();
            wall+=(long)(App.Rules.preparationSeconds-game.Clock.MatchSeconds+1)*1000;
            yield return Shot("Match-combat",4,100);
            Expect(App.Match.Phase==Phase.Combat,"Combat transition missing");
            Submit("book");yield return Shot("Match-secondOffer");
            Expect(UI.Root.Q<Button>("book.accept")!=null,"Missing issued contract");
            Submit("book.accept");yield return Shot("Match-activeContract",5,0);
            Expect(App.Match.Contracts.Any(c=>c.accepted.Contains(App.Account.wallet)),"No acceptance");
            Log("Field controls passed. Four blocking panels allowed simulation time but no player input.");
        }
    }
}
