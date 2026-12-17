using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Combat;
using Divine.Core;

namespace DivineEclipse.Experience
{
    public sealed partial class MockBackend
    {
        Chapter? scenarioChapter;
        internal PreviewStage Stage {get;private set;}
        internal static MockBackend Isolated(Func<long> time,Chapter? chapter)
        {
            var backend=new MockBackend(new ScratchAccount(),time,0);
            backend.scenarioChapter=chapter;
            backend.Guided=chapter!=null;
            if(backend.Guided)
            {
                backend.Rules.forgeSeconds=backend.Rules.designForgeSeconds;
                backend.Rules.altarSeconds=backend.Rules.designAltarSeconds;
            }
            return backend;
        }
        internal void BeginChapter()
        {
            if(scenarioChapter.HasValue&&store is ScratchAccount)
                Stage=new PreviewStage(run,scenarioChapter.Value,Rules);
        }
        void PrepareFrame(int target)
        {
            if(Stage==null){run.AdvanceTo(Now,target);return;}
            Stage.Advance(target);
            var proposal=Stage.offer;
            if(proposal!=null&&proposal.State==ContractState.Active&&proposal.Proposal.Count>0&&
                proposal.LockedSplit.Count==0&&proposed.TryGetValue(proposal.Id,out long stamp)&&
                Now>=stamp+Rules.negotiationSeconds)
            {
                Stage.ExpireProposal();proposed.Remove(proposal.Id);
            }
        }
        Phase EffectivePhase(Phase reported)
        {
            if(Stage==null)return reported;
            if(reported==Phase.Preparation&&Stage.Chapter==Chapter.Wallet&&Stage.Seconds<1.5f)
                return Phase.Delegating;
            if(reported==Phase.Ending&&Stage.Settling)return Phase.Settling;
            return reported;
        }
        void ExtendWorld(MatchModel model)
        {
            if(Stage==null)return;
            if(Stage.job!=null)model.Contracts.Add(Stage.job);
            if(Stage.Chapter==Chapter.Delivery&&model.World.lostRelic!=null)
                model.World.lostRelic.active=!Stage.PickedUp;
        }
        internal void OfferFromPartner()
        {
            var c=Stage?.offer;
            if(c==null||c.Kind!=ContractKind.DivineAlliance||!c.Accepted.Contains(Stage.Hero)||
                c.LockedSplit.Count>0||c.State!=ContractState.Active||c.Proposal.Count>0)return;
            run.Game.Objectives.ProposeSplit(c.Id,Stage.Partner,new Dictionary<string,int>{
                {Stage.Hero,60},{Stage.Partner,40}});
            proposed[c.Id]=Now;Sync();
        }
        internal void ConfirmPartner()
        {
            var c=Stage?.offer;
            if(c==null||c.Proposal.Count==0||c.LockedSplit.Count!=0||
                c.Agreed.Contains(Stage.Partner)||c.State!=ContractState.Active)return;
            run.Game.Objectives.RespondSplit(c.Id,Stage.Partner,true);Sync();
        }
    }
}
