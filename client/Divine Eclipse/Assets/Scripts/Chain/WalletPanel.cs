using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        void WalletTools(VisualElement panel)
        {
            string address=App.Account.wallet;
            void Copy()=>GUIUtility.systemCopyBuffer=address;
            void Faucet(string url){Copy();Application.OpenURL(url);}
            LabelAt(panel,T("devnet.balance",App.Account.testSol),"small strong break");
            LabelAt(panel,T("devnet.faucet"),"copy small quiet break");
            Btn(panel,"devnet.copy",Copy,"compact");
            Btn(panel,"devnet.sol",()=>Faucet("https://faucet.solana.com"),"compact");
            Btn(panel,"devnet.usdc",()=>Faucet("https://faucet.circle.com"),"compact");
            Btn(panel,"devnet.refresh",()=>_=App.OpenWallet(),"outline").SetEnabled(!Flow.Busy);
        }
    }
}
