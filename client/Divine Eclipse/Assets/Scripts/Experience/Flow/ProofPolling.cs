using System;
using System.Threading.Tasks;

namespace DivineEclipse.Experience
{
    public sealed partial class PlayerJourney
    {
        bool pollingProof;
        float proofIn;
        void ProofTick(float dt)
        {
            if(!Live||Selected==null||processing||pollingProof||Flow.Busy||
               Flow.Here is not (Page.Results or Page.Settlement or Page.Cancelled or Page.Detail))return;
            var row=Selected;
            if(row.proof?.anchored==true||row.proof?.status is "local" or "unfunded")return;
            proofIn-=dt;
            if(proofIn<=0)_=ReadProof(row);
        }
        async Task ReadProof(Receipt row)
        {
            pollingProof=true;
            int gen=Generation,visit=Flow.Visit;
            var previous=row.proof;
            try
            {
                var latest=await host.Proof(row);
                if(gen!=Generation||visit!=Flow.Visit||row!=Selected||processing)return;
                bool cancelled=latest.state=="Cancelled"&&row.state!="Cancelled";
                bool changed=latest!=row||latest.proof?.status!=previous?.status||latest.proof?.reason!=previous?.reason||
                    latest.proof?.ticket!=previous?.ticket||latest.proof?.payout!=previous?.payout;
                Selected=row=latest;
                if(cancelled&&Flow.Here is Page.Results or Page.Settlement)
                    Flow.Go(Page.Cancelled);
                else if(changed)
                {
                    if(!row.complete&&Flow.Here==Page.Settlement)Flow.Show(PanelState.Error,"NOT_SETTLED");
                    else Flow.Show();
                }
                if(row.complete&&Flow.Here==Page.Settlement)host.Acknowledge(row.id);
            }
            catch(Exception e)
            {
                if(gen==Generation&&visit==Flow.Visit&&e is not OperationCanceledException&&Code(e)!="NO_CONNECTION")
                    Alert?.Invoke(Code(e));
            }
            finally{pollingProof=false;proofIn=row.proof?.status=="held"?15:3;}
        }
    }
}
