using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        void WalletTools(VisualElement panel)
        {
            string address=App.Account.payWallet;
            if(string.IsNullOrEmpty(address))
            {
                LabelAt(panel,T("devnet.later"),"copy small quiet break");
                return;
            }
            void Copy()=>GUIUtility.systemCopyBuffer=address;
            void Faucet(string url){Copy();Application.OpenURL(url);}
            LabelAt(panel,T("devnet.faucet"),"copy small quiet break");
            Btn(panel,"devnet.copy",Copy,"compact");
            Btn(panel,"devnet.sol",()=>Faucet("https://faucet.solana.com"),"compact");
            Btn(panel,"devnet.refresh",()=>_=App.OpenWallet(),"outline").SetEnabled(!Flow.Busy);
        }
    }
}
