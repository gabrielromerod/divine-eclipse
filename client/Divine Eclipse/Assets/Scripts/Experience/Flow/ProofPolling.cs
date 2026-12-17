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
                await host.Proof(row);
                if(gen!=Generation||visit!=Flow.Visit||row!=Selected)return;
                if(row.proof?.status!=previous?.status||row.proof?.reason!=previous?.reason||
                   row.proof?.ticket!=previous?.ticket||row.proof?.payout!=previous?.payout)
                    Flow.Show();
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
