#if UNITY_EDITOR
using NUnit.Framework;
namespace DivineEclipse.Arena.Tests
{
    public sealed class MotionWindowTests
    {
        [Test] public void TurnAt185msKeepsPreviousHeadingAndStop()
        {
            var h=new MotionWindow();
            for(int i=0;i<100;i++)h.Record(new GroundPoint(.05f,0),.01f);
            for(int i=0;i<5;i++)h.Record(new GroundPoint(0,.05f),.01f);
            h.Record(default,.035f);
            var path=h.Recent(.185f);
            Assert.AreEqual(.5f,path.x,.001f);
            Assert.AreEqual(.25f,path.z,.001f);
            h.Clear();Assert.AreEqual(0,h.Recent(.185f).Norm2);
        }
        [Test] public void CorrectionDoesNotAmplifyNoiseOrOvershoot()
        {
            Assert.Zero(MotionWindow.Correction(new GroundPoint(.01f,0),.016f).Norm2);
            var e=new GroundPoint(1,0);
            for(int i=0;i<60;i++)e-=MotionWindow.Correction(e,1f/60);
            Assert.That(e.x,Is.InRange(.024f,.03f));
        }
        [TestCase(60)]
        [TestCase(30)]
        public void GraphicsNeedSustainedSlowFramesAndRecoverGradually(int target)
        {
            var b=new FrameBudget();
            b.Sample(1,target);
            Assert.Zero(b.Tier);
            for(int i=0;i<target*3 && b.Tier<2;i++)b.Sample(2f/target,target);
            Assert.AreEqual(2,b.Tier);
            // Start from a window boundary. A mixed slow/fast window is not a healthy second.
            for(int i=0;i<target*9;i++)b.Sample(1f/target,target);
            Assert.AreEqual(2,b.Tier);
            for(int i=0;i<target*2;i++)b.Sample(1f/target,target);
            Assert.AreEqual(1,b.Tier);
            b.Reset();Assert.Zero(b.Tier);
        }
    }
}
#endif
