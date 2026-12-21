using System;
using System.IO;
using System.Linq;
using System.Text;
using DivineEclipse.Net;
using NUnit.Framework;
using UnityEngine;

namespace DivineEclipse.Experience.Tests
{
    /// <summary>
    /// The server writes ninety protocol 2 frames of a duel and, beside each, what a whole frame of the
    /// first protocol said at that moment (server test NetcodeStreamTests). Merging the frames with the
    /// client's own code must give exactly that picture every time.
    /// </summary>
    public sealed class StreamFixtureTests
    {
        static long H(float value)=>(long)Math.Round((double)value*100);
        static int B(bool value)=>value?1:0;

        static string Picture(SnapshotMessage frame)
        {
            var text=new StringBuilder();
            foreach(var u in frame.units)
            {
                text.Append(u.id).Append(':');
                if(u.masked){text.Append("m,").Append(B(u.hero)).Append(',').Append(B(u.alive)).Append(';');continue;}
                text.Append(u.name).Append(',').Append(B(u.hero)).Append(',').Append(u.team).Append(',').Append(B(u.alive))
                    .Append(',').Append(B(u.hidden)).Append(',').Append(B(u.moving));
                foreach(float value in new[]{u.x,u.z,u.dx,u.dz,u.hp,u.max,u.shield})text.Append(',').Append(H(value));
                text.Append(',').Append(u.slot).Append(',').Append(u.level).Append(',').Append(u.durability).Append(';');
            }
            text.Append("zone:").Append(H(frame.zone.radius)).Append(',').Append(frame.zone.tier).Append(',').Append(H(frame.zone.rate));
            text.Append(";armor:").Append(string.Join(",",frame.armor));
            text.Append(";left:").Append(string.Join(",",frame.you.armorLeft));
            return text.ToString();
        }

        [Test] public void MergingProtocolTwoFramesRebuildsTheWholePictureEveryTime()
        {
            string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../server/tests/Divine.Tests/Fixtures/net2-stream.txt"));
            string[] lines=File.ReadAllLines(path);
            Assert.That(lines.Length,Is.EqualTo(180));
            SnapshotMessage old=null;
            int partial=0,concealed=0,whole=0,quiet=0;
            for(int i=0;i<lines.Length;i+=2)
            {
                var frame=JsonUtility.FromJson<SnapshotMessage>(lines[i]);
                Assert.That(frame.v,Is.EqualTo(2));
                foreach(var row in frame.units)
                {
                    if(row.f==64)concealed++;
                    else if(row.f!=63)partial++;
                }
                if(!frame.delta)whole++;
                // Cooldowns are left out until one changes, and then the mirror must not be told zero.
                if(frame.delta&&!lines[i].Contains("\"cooldowns\""))quiet++;
                LiveBackend.Complete(frame,old);
                if(!lines[i].Contains("\"cooldowns\""))Assert.That(frame.you.cooldowns,Is.Null,"frame "+i/2);
                Assert.That(Picture(frame),Is.EqualTo(lines[i+1]),"frame "+i/2);
                old=frame;
            }
            Assert.That(whole,Is.EqualTo(3));
            Assert.That(partial,Is.GreaterThan(60));
            Assert.That(concealed,Is.GreaterThan(0));
            Assert.That(quiet,Is.GreaterThan(40));
        }

        [Test] public void ARowThatCannotBeCompletedEndsTheStream()
        {
            var first=JsonUtility.FromJson<SnapshotMessage>("{\"v\":2,\"delta\":false,\"units\":[{\"id\":0,\"f\":63,\"name\":\"Zeus\",\"alive\":true},{\"id\":1,\"f\":64,\"alive\":true}]}");
            LiveBackend.Complete(first,null);
            Assert.That(first.units[1].masked,Is.True);
            // A partial row for a unit the client only knows as concealed has nothing to build on.
            var broken=JsonUtility.FromJson<SnapshotMessage>("{\"v\":2,\"delta\":true,\"units\":[{\"id\":1,\"f\":1,\"x\":3,\"z\":4}]}");
            Assert.Throws<InvalidOperationException>(()=>LiveBackend.Complete(broken,first));
            var beyond=JsonUtility.FromJson<SnapshotMessage>("{\"v\":2,\"delta\":true,\"units\":[{\"id\":9,\"f\":1,\"x\":3,\"z\":4}]}");
            Assert.Throws<InvalidOperationException>(()=>LiveBackend.Complete(beyond,first));
        }
    }
}
