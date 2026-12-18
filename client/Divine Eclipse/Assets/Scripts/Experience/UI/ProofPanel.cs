using System;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;
using static DivineEclipse.Net.Usdc;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        void TransactionButton(VisualElement panel,string label,string signature,bool er=false)
        {
            string url=ReceiptProof.Transaction(signature,er);
            if(url==null)return;
            var row=Box(panel,"row between");
            var button=ButtonAt(row,label,T(label,Ellipsis(signature,5)),()=>Application.OpenURL(url),"compact outline grow");
            button.tooltip=signature;
            Btn(row,"proof.copy",()=>{GUIUtility.systemCopyBuffer=signature;Alert("proof.copied");},"compact flat");
        }
        void Evidence(VisualElement panel,Receipt r)
        {
            if(!App.Live)return;
            var p=r.proof;
            bool funded=r.mode=="solana";
            var er=ReceiptProof.LedgerSignature(p?.ledgerUrl);
            Box(panel,"line");
            if(!funded)LabelAt(panel,T("proof.simulated"),"small quiet copy break");
            if(p?.anchored==true)
                TransactionButton(panel,"proof.rollup",er,true);
            else if(p?.status is "held" or "delayed" or "local" or "unfunded"||!App.Rules.anchors)
                LabelAt(panel,T("proof.local"),"kicker break");
            else LabelAt(panel,T("proof.checking"),"small gold copy break");
            if(funded&&!r.complete)
            {
                LabelAt(panel,T("proof.pending",Show(p?.pendingAmount??r.payout)),"gold strong copy break");
                LabelAt(panel,T(p?.status=="held"?"proof.held":p?.status=="delayed"?"proof.delayed":"proof.wait"),
                    "small quiet copy break");
                string why=p?.reason;
                if(!string.IsNullOrEmpty(why)&&why.Length<=72&&System.Text.RegularExpressions.Regex.IsMatch(why,"^[A-Z_0-9]+$"))
                    LabelAt(panel,T("proof.reason",why),"small quiet copy break");
            }
            if(!funded||p==null)return;
            TransactionButton(panel,"proof.ticket",p.ticket);
            if(p.anchored)
            {
                TransactionButton(panel,"proof.settlement",p.settlement);
                TransactionButton(panel,"proof.payout",p.payout);
                if(!string.IsNullOrEmpty(p.payout))LabelAt(panel,T("proof.atomic"),"small quiet copy break");
            }
        }
    }
}
