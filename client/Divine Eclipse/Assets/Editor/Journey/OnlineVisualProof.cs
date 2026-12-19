using System.Collections;
using System.Linq;
using DivineEclipse.Experience;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        // Offline presentation fixture. Only the view receives stage names.
        // No signing, custom RPC, wallet transport or transactions.
        IEnumerator OnlineVisualPass()
        {
            App.OpenWallet().GetAwaiter().GetResult();
            App.Grant().GetAwaiter().GetResult();
            App.OpenStake();
            App.Join(true).GetAwaiter().GetResult();
            App.OpenDraft().GetAwaiter().GetResult();
            ExpectPage(Page.Draft);
            var choices=App.Match.Draft.champions;
            Expect(choices.Length==16,"Expected full catalog");
            int tested=0;
            foreach(var row in choices)
            {
                if(!string.IsNullOrEmpty(row.takenBy))continue;
                Submit("choose-"+row.champion);
                yield return Frames(3);
                Expect(UI.Root.Q<Button>("draft-confirm").text==T("draft.confirm",T("hero."+row.champion)),"preview changed");
                for(int i=0;i<4;i++)
                    Expect(UI.Root.Query<Label>().ToList().Any(l=>l.text==T("ability."+row.champion+"."+i)),"kit");
                if(row.champion=="Horus"||row.champion=="Raijin"||row.champion=="Pachamama"||row.champion=="Poseidon")
                    yield return Shot("Draft-"+row.champion);
                tested++;
            }
            Log($"Inspected {tested} champion previews.");
            Submit("go.back");yield return Shot("Draft-back");Submit("decline");
            Submit("draft-skip");
            yield return WaitFor(()=>App.Flow.Here==Page.Payment&&!App.Locked,"payment view");
            string stage=null;
            UI.WalletStage=()=>stage;
            App.Flow.Show(PanelState.Loading,"pay.pending");
            foreach(var next in new[]{"connecting","signing","confirming"})
            {
                stage=next;
                yield return Shot("Stage-"+next);
                Expect(UI.Root.Q<Label>("wallet-progress").text==T("eclipse."+next),"operation text");
            }
            stage=null;
            yield return Frames(4);
            Expect(UI.Root.Q<Label>("wallet-progress").text==T("pay.pending"),"invented stage");
            App.Flow.Show(PanelState.Error,"PAYMENT_REJECTED");
            yield return Frames(4);
            Expect(UI.Root.Q("wallet-eclipse")==null,"eclipse stuck on failure");
        }
    }
}
