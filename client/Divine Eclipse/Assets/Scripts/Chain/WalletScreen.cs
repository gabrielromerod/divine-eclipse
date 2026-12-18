using DivineEclipse.Chain;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        void WalletSignIn()
        {
            var body=Card("devnet.lead",()=>App.Go(Page.Title));
            LabelAt(body,T("devnet.today"),"copy break");
            LabelAt(body,T("devnet.safe"),"small quiet copy break");
            if(!SolanaWallet.Available)
                LabelAt(body,T(WalletHint(UnityEngine.Application.platform,App.Rules.serverOffersDevnet,false)),"copy warning");
            else
                Btn(body,"devnet.connect",()=>_=App.SignIn(null),"primary").SetEnabled(!Flow.Busy);
        }
    }
}
