using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace DivineEclipse.Experience.Tests
{
    public class FlowTests
    {
        [Test] public void AdaptersHaveTheSameSurface()
        {
            Assert.That(typeof(IGameBackend).IsAssignableFrom(typeof(LiveBackend)),Is.True);
            Assert.That(typeof(IGameBackend).IsAssignableFrom(typeof(MockBackend)),Is.True);
        }
        [Test] public void EveryMatchTransition()
        {
            string[] edges={"01","12","13","23","34","45","46","56","67","68","78"};
            foreach(Phase a in Enum.GetValues(typeof(Phase)))
            foreach(Phase b in Enum.GetValues(typeof(Phase)))
            {
                var state=new MatchModel();state.Transition(a,true);
                bool valid=a==b||edges.Contains(((int)a).ToString()+(int)b)||(b==Phase.Cancelled&&a<Phase.Settled);
                if(valid){state.Transition(b);Assert.That(state.Phase,Is.EqualTo(b));}
                else Assert.Throws<InvalidOperationException>(()=>state.Transition(b),a+" to "+b);
            }
        }
        [Test] public void AllPagesAreReachableAndRejectionsAreAtomic()
        {
            // BFS discovers a real path from boot to every screen, then exercises
            // every directed pair. Rejected actions cannot invalidate a callback.
            var paths=new Dictionary<Page,List<Page>>{[Page.Boot]=new List<Page>()};
            var todo=new Queue<Page>();todo.Enqueue(Page.Boot);
            while(todo.Count>0)
            {
                var source=todo.Dequeue();
                foreach(Page target in Enum.GetValues(typeof(Page)))
                {
                    var flow=new AppFlow();
                    foreach(var through in paths[source])flow.Go(through);
                    int visit=flow.Visit,events=0;
                    flow.Changed+=()=>events++;
                    if(flow.Allows(target))
                    {
                        flow.Go(target);Assert.That(flow.Here,Is.EqualTo(target));
                        Assert.That(events,Is.EqualTo(1));Assert.That(flow.Visit,Is.EqualTo(visit+1));
                        if(!paths.ContainsKey(target))
                        {
                            paths.Add(target,new List<Page>(paths[source]){target});todo.Enqueue(target);
                        }
                    }
                    else
                    {
                        Assert.Throws<InvalidOperationException>(()=>flow.Go(target));
                        Assert.That(flow.Visit,Is.EqualTo(visit));Assert.That(events,Is.Zero);
                    }
                }
            }
            CollectionAssert.AreEquivalent(Enum.GetValues(typeof(Page)),paths.Keys);
            var first=new AppFlow();first.Go(Page.Title);
            Assert.Throws<InvalidOperationException>(()=>first.Go(Page.Settlement));
        }
    }
}
