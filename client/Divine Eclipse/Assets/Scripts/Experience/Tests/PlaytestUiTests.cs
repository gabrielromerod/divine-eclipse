using NUnit.Framework;
using UnityEngine;
namespace DivineEclipse.Experience.Tests
{
    public class PlaytestUiTests
    {
        [TestCase(844,390)]
        [TestCase(1024,768)]
        [TestCase(1920,1080)]
        public void PointersStayInsideViewport(float w,float h)
        {
            var size=new Vector2(w,h);
            Assert.IsFalse(FieldArrows.Project(new Vector3(.4f,.9f,1),size,out _));
            foreach(float x in new[]{-1f,2f})
            foreach(float y in new[]{-1f,2f})
            {
                Assert.IsTrue(FieldArrows.Project(new Vector3(x,y,1),size,out var edge));
                Assert.That(edge.x,Is.InRange(30f,w-30));
                Assert.That(edge.y,Is.InRange(16f,h-16));
                Assert.AreEqual(x>1,edge.x>w/2);
                Assert.AreEqual(y<0,edge.y>h/2);
            }
        }
        [Test] public void ExpiredFundingReturnsToQueueWithoutAnotherPayment()
        {
            var flow=new AppFlow();
            flow.Go(Page.Home);flow.Go(Page.Stake);flow.Go(Page.Queue);flow.Go(Page.Draft);
            flow.Go(Page.Payment);flow.Go(Page.Queue,PanelState.Error,"FUNDING_CLOSED");
            Assert.IsTrue(flow.Allows(Page.Stake));
            Assert.IsTrue(Arena.Words.Has("error.FUNDING_CLOSED"));
        }
    }
}
