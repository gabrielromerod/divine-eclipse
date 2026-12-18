using System;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        // Return the current operation from the transport, or null when
        // no chain step is known. Animation time never advances a payment.
        public Func<string> WalletStage;

        void WalletEclipse(Page key)
        {
            var layer=Box(page,"fill middle wallet-eclipse","wallet-eclipse");
            Picture(layer,Art.Image("Firmament"),"fill cover");
            Box(layer,"fill").style.backgroundColor=new Color(.016f,.024f,.087f,.64f);
            var lens=Box(layer,"wallet-lens");
            var sun=Picture(lens,Art.Image("Umbral"),"fill fit");
            var halo=new Seal(4,new Color32(255,216,138,213));
            halo.AddToClassList("fill");
            lens.Add(halo);
            var sparks=Box(lens,"fill");
            float phase=0;
            sparks.generateVisualContent+=ctx=>{
                var p=ctx.painter2D;
                var center=ctx.visualElement.contentRect.center;
                for(int i=0;i<32;i++)
                {
                    float angle=i*2.4f+.19f*phase;
                    float distance=Mathf.Repeat(i*.684f+.18f*phase,1);
                    float glow=Mathf.Sin(distance*Mathf.PI);
                    var axis=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                    var pos=center+axis*(65+distance*112);
                    p.BeginPath();
                    p.MoveTo(pos);p.LineTo(pos+axis*(1+glow*4));
                    p.lineWidth=1+glow;
                    p.strokeColor=new Color(1,.79f,.36f,glow);
                    p.Stroke();
                }
            };
            var status=LabelAt(layer,"","display h2 center gold","wallet-progress");
            var hint=LabelAt(layer,"","small quiet center space","wallet-guidance");
            LabelAt(layer,T("money.note"),"kicker space");
            string prior=null;
            void Refresh(float time)
            {
                var stage=WalletStage?.Invoke();
                string prompt=stage switch {
                    "connecting" or "signing" or "confirming" or "preparing" or "verifying"=>"eclipse."+stage,
                    _=>Has(Flow.Message??"")?Flow.Message:
                        key==Page.Payment?"pay.pending":key==Page.SignIn?"eclipse.signIn":"wallet.checking"
                };
                if(prompt!=prior)
                {
                    status.text=T(prompt);
                    hint.text=T(stage=="signing"?"eclipse.review":key==Page.Payment?"pay.wait":"eclipse.wait");
                    prior=prompt;
                }
                phase=time;
                halo.style.rotate=new Rotate(Angle.Degrees(time*11));
                sun.style.opacity=.79f+.16f*Mathf.Cos(time*2.3f);
                sparks.MarkDirtyRepaint();
            }
            Refresh(age);
            RegisterTick(Refresh);
        }
    }
}
