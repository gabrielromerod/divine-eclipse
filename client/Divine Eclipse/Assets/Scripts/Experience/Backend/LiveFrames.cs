using System;
using DivineEclipse.Net;
using UnityEngine;

namespace DivineEclipse.Experience
{
    // Turns each frame from the server into the whole picture the rest of the client reads.
    public sealed partial class LiveBackend
    {
        // The field groups of a protocol 2 row. They match UnitState on the server.
        const int Position=1,Facing=2,Vitals=4,Status=8,Stats=16,Identity=32,Masked=64,Everything=63;

        void Frame(string raw)
        {
            var frame=JsonUtility.FromJson<SnapshotMessage>(raw);
            if(snapshotAt>0)
            {
                double interval=lastFrameAt-snapshotAt;
                if(lastInterval>0)JitterMs=Mathf.Lerp(JitterMs,(float)Math.Abs(interval-lastInterval)*1000,.1f);
                lastInterval=interval;
            }
            snapshotAt=lastFrameAt;
            var old=Current.Snapshot;
            if(frame.v>=2)Complete(frame,old);
            else if(frame.delta)
            {
                var rows=(UnitRow[])old.units.Clone();
                foreach(var row in frame.units)rows[row.id]=row;
                frame.units=rows;
            }
            if(frame.reuseWorld)frame.world=Current.World;
            Current.Snapshot=frame;Current.World=frame.world;
            Current.Frames.Enqueue(frame);
            while(Current.Frames.Count>16)Current.Frames.Dequeue();
            if(frame.you!=null&&frame.you.armorLeft!=null)Current.Pieces=frame.you.armorLeft;
            if(frame.events!=null)foreach(var item in frame.events)
                if(item.n>lastEvent){Current.Notice(item);lastEvent=item.n;}
            int mine=frame.you==null?-1:frame.you.unit;
            var me=mine>=0&&mine<frame.units.Length?frame.units[mine]:null;
            if(me!=null&&!me.alive&&!Current.Eliminated){Current.Eliminated=true;Changed?.Invoke();}
        }

        /// <summary>
        /// Protocol 2 sends only what changed. Everything a frame leaves out is carried over from the
        /// picture before it, so the mirror and the screens always read a whole frame.
        /// </summary>
        public static void Complete(SnapshotMessage frame,SnapshotMessage old)
        {
            var changed=frame.units??Array.Empty<UnitRow>();
            UnitRow[] rows;
            if(frame.delta&&old!=null)rows=(UnitRow[])old.units.Clone();
            else
            {
                int count=0;
                foreach(var row in changed)count=Math.Max(count,row.id+1);
                rows=new UnitRow[count];
            }
            foreach(var row in changed)
            {
                if(row.id<0||row.id>=rows.Length)throw new InvalidOperationException("BAD_RESPONSE");
                rows[row.id]=Fill(row,rows[row.id]);
            }
            frame.units=rows;
            if(old==null)return;
            if(frame.zone==null||frame.zone.radius==0&&frame.zone.tier==0&&frame.zone.rate==0)frame.zone=old.zone;
            if(frame.armor==null||frame.armor.Length==0)frame.armor=old.armor;
            if(frame.you==null)return;
            // An absent cooldown list means the cooldowns still end when the client was last told.
            if(frame.you.cooldowns!=null&&frame.you.cooldowns.Length==0)frame.you.cooldowns=null;
            if(frame.you.armorLeft==null||frame.you.armorLeft.Length==0)frame.you.armorLeft=old.you?.armorLeft;
        }

        // The parsed row is completed in place from the row before it, so merging allocates nothing.
        static UnitRow Fill(UnitRow row,UnitRow prior)
        {
            int f=row.f;
            if((f&Masked)!=0){row.masked=true;return row;}
            if(f==Everything||prior==null)return row;
            if(prior.masked)throw new InvalidOperationException("BAD_RESPONSE");
            if((f&Position)==0){row.x=prior.x;row.z=prior.z;}
            if((f&Facing)==0){row.dx=prior.dx;row.dz=prior.dz;}
            if((f&Vitals)==0){row.hp=prior.hp;row.shield=prior.shield;}
            if((f&Status)==0){row.slot=prior.slot;row.moving=prior.moving;row.hidden=prior.hidden;row.alive=prior.alive;}
            if((f&Stats)==0){row.max=prior.max;row.level=prior.level;row.durability=prior.durability;}
            if((f&Identity)==0){row.name=prior.name;row.hero=prior.hero;row.team=prior.team;}
            return row;
        }
    }
}
