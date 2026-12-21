using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Divine.Combat;
using DivineEclipse.Arena;
using NUnit.Framework;
using UnityEngine;

namespace DivineEclipse.Experience.Tests
{
    public sealed class LatencyTests
    {
        static ArenaData data;
        static ArenaData Data=>data??=JsonUtility.FromJson<ArenaData>(Resources.Load<TextAsset>("Journey/Simulation").text);
        static readonly (string name,float jitter,float loss)[] Conditions={("steady",0,0),("jitter",.15f,0),("jitter+loss",.15f,.02f)};

        static LinkSimulator.Result Run(int rtt,float jitter,float loss,bool on,System.Action<LinkSimulator.Options> change=null)
        {
            var options=new LinkSimulator.Options{rtt=rtt,jitter=jitter,loss=loss,movement=on,abilities=on,interpolation=on};
            change?.Invoke(options);
            return new LinkSimulator(Data,options).Run();
        }

        // The mean over three seeds, so a single stall does not decide a row.
        static LinkSimulator.Result Mean(int rtt,float jitter,float loss,bool on,System.Action<LinkSimulator.Options> change=null)
        {
            var runs=new[]{7,8,9}.Select(seed=>Run(rtt,jitter,loss,on,o=>{o.seed=seed;change?.Invoke(o);})).ToArray();
            var mean=new LinkSimulator.Result();
            foreach(var field in typeof(LinkSimulator.Result).GetFields())
            {
                if(field.FieldType==typeof(float))field.SetValue(mean,runs.Average(r=>(float)field.GetValue(r)));
                else field.SetValue(mean,runs.Sum(r=>(int)field.GetValue(r)));
            }
            return mean;
        }

        [TestCase(50,false)][TestCase(100,false)][TestCase(150,false)][TestCase(200,false)]
        [TestCase(50,true)][TestCase(100,true)][TestCase(150,true)][TestCase(200,true)]
        public void AJitteryLinkStillFeelsImmediate(int rtt,bool aligned)
        {
            var r=Run(rtt,.15f,0,true,o=>o.aligned=aligned);
            Assert.That(r.moveResponseMaxMs,Is.LessThanOrEqualTo(33.4f),"movement response");
            Assert.That(r.castResponseMs,Is.LessThanOrEqualTo(33.4f),"ability animation response");
            Assert.That(r.correctionP95Cm,Is.LessThan(20f),"own position correction p95");
            Assert.That(r.duplicates,Is.Zero,"duplicate ability effects");
            Assert.That(r.missing,Is.Zero,"casts shown without an animation");
            // The 33 ms loop timer of the earlier server makes each step up to 33 ms late, and frames with it.
            // Extrapolation covers those. Only steps that run on time meet the one percent target.
            Assert.That(r.underrunPercent,Is.LessThan(aligned?1f:8f),"interpolation underruns");
            Assert.That(r.delayMs,Is.InRange(66f,100.5f),"interpolation delay");
        }

        [Test] public void EachFlagOffReturnsItsFeatureToTheEarlierBehavior()
        {
            var before=Run(150,.15f,0,false);
            Assert.That(before.predicted,Is.Zero);
            Assert.That(before.delayMs,Is.Zero);
            Assert.That(before.castResponseMs,Is.GreaterThan(150f));
            var onlyMovement=Run(150,.15f,0,false,o=>o.movement=true);
            Assert.That(onlyMovement.predicted,Is.Zero);
            var onlyCasts=Run(150,.15f,0,false,o=>o.abilities=true);
            Assert.That(onlyCasts.predicted,Is.GreaterThan(5));
            Assert.That(onlyCasts.delayMs,Is.Zero);
            var onlyView=Run(150,.15f,0,false,o=>o.interpolation=true);
            Assert.That(onlyView.predicted,Is.Zero);
            Assert.That(onlyView.delayMs,Is.GreaterThan(60f));
        }

        // Writes one table for the report. Run on request: dotnet-style filters or the Test Runner.
        [Test,Explicit] public void WriteLatencyReport()
        {
            const string label="simulated";
            var text=new StringBuilder("label,mode,rttSet,condition,rttMeasured,moveResponseMs,moveResponseMaxMs,castResponseMs,startConfirmMs,correctionP95Cm,"+
                "correctionMaxCm,remoteSpeedCv,viewAgeMs,interpDelayMs,underrunPercent,attacksIn36s,upPerSecond,predicted,rejected,expired,duplicates,missing,stalls\n");
            // before: the client and pump before this work. stage1: prediction and interpolation on the
            // 50 ms timer pump. stage2: the same client behind the step-aligned pump.
            foreach(string mode in new[]{"before","stage1","stage2"})
            foreach(int rtt in new[]{50,100,150,200,250})
            foreach(var c in Conditions)
                Row(text,label,mode,rtt,c.name,Mean(rtt,c.jitter,c.loss,mode!="before",o=>o.aligned=mode=="stage2"));
            // What a longer movement replay and a lower interpolation ceiling would give. Neither is shipped.
            foreach(int rtt in new[]{200,250})
                Row(text,label,"stage2-replay300",rtt,"jitter",Mean(rtt,.15f,0,true,o=>{o.aligned=true;o.replayLimit=.3f;}));
            foreach(int rtt in new[]{150,200})
                Row(text,label,"stage2-ceiling85",rtt,"jitter",Mean(rtt,.15f,0,true,o=>{o.aligned=true;o.ceiling=.085f;}));
            string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../docs/playtest/latency/unity-simulated.csv"));
            File.WriteAllText(path,text.ToString());
            Debug.Log("Latency report "+path);
        }
        static void Row(StringBuilder text,string label,string mode,int rtt,string condition,LinkSimulator.Result r)
        {
                text.AppendLine(string.Join(",",new object[]{label,mode,rtt,condition,F(r.rttMs),F(r.moveResponseMs),F(r.moveResponseMaxMs),F(r.castResponseMs),
                    F(r.startConfirmMs),F(r.correctionP95Cm),F(r.correctionMaxCm),r.remoteSpeedCv.ToString("0.000",CultureInfo.InvariantCulture),
                    F(r.viewAgeMs),F(r.delayMs),F(r.underrunPercent),r.attacks,F(r.upPerSecond),r.predicted,r.rejected,r.expired,r.duplicates,r.missing,r.stalls}));
        }
        static string F(float value)=>value.ToString("0.0",CultureInfo.InvariantCulture);
    }
}
