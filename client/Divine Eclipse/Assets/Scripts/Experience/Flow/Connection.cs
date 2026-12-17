using System;
using System.Threading.Tasks;

namespace DivineEclipse.Experience
{
    public sealed partial class PlayerJourney
    {
        public bool StreamReady=>Match.Playing&&!Match.Disconnected&&
            (Live?Match.Snapshot?.you!=null:Match.Simulation!=null);
        public async Task Connect()
        {
            if(Flow.Here!=Page.Loading||Match.Terminal||WaitingOnHost||Match.Abandoned||Match.Disconnected)return;
            int gen=Generation,visit=Flow.Visit;
            var service=host;
            try{await service.Resume(Match.Id,Match.Sequence);}
            catch(Exception e)
            {
                if(gen!=Generation||Flow.Visit!=visit||e is OperationCanceledException)return;
                if(Match.Terminal){ToResult();return;}
                Match.Disconnected=true;Alert?.Invoke(Code(e));
            }
        }
        public void ShowArena()
        {
            if(Flow.Here!=Page.Loading)return;
            if(Match.Terminal){ToResult();return;}
            if(Match.Abandoned){ExplainExit();return;}
            if(Match.Disconnected){HandleLoss(0);return;}
            if(StreamReady){FieldReady=true;watching=false;Flow.Go(Page.Match);EndTick(0);}
        }
    }
}
