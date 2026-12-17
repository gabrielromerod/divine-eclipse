using System;
using DivineEclipse.Arena;
using UnityEngine;

namespace DivineEclipse.Visuals
{
    // The presentation pass runs after the Animator. The navigation capsule, input
    // point, aiming plane and simulation elevation all stay on the original floor.
    [DisallowMultipleComponent]
    public sealed class PoseFooting : MonoBehaviour
    {
        // Only thin, visible, walkable overlays (stone treads, crops and fords).
        public const int ReliefLayer=28;
        public const int Mask=ArenaFooting.FloorMask|(1<<ReliefLayer);

        [Serializable] public sealed class Support
        {
            public Transform bone;
            public Vector3[] perimeter,outline=Array.Empty<Vector3>();
            public Transform upper,lower,end;
            [NonSerialized] public Vector3 contact,normal;
            [NonSerialized] public float lift;
        }
        [Serializable] public struct Stride
        {
            public Vector3 hips,left,right;
            public Quaternion leftRotation,rightRotation;
        }

        // One byte per square metre. Cells touched by different triangles
        // only provide a conservative ceiling. Those always use the real mesh.
        [Serializable] public sealed class SurfaceTiles
        {
            public int width;
            public byte[] codes;
            public float[] heights;
            public const int FirstCeiling=128;
            public bool TryHeight(Vector3 v,float best,out float y)
            {
                int x=Mathf.FloorToInt(v.x)+width/2;
                int z=Mathf.FloorToInt(v.z)+width/2;
                y=float.NegativeInfinity;
                if((uint)x>=width || (uint)z>=width)return false;
                int code=codes[z*width+x];
                if(code==0)return false;
                if(code>=FirstCeiling)
                    return v.y-((code-FirstCeiling)*.1f)>=best;
                y=heights[code-1];return true;
            }
        }
        [NonSerialized] public SurfaceTiles tiles;
        public int Rays { get; private set; }
        public Transform rootJoint,spine;
        public Support[] pads,staffs;
        public Stride[] cycle;
        public float metresPerCycle;
        public bool Humanoid=>spine!=null;
        public int ActivePads { get; private set; }
        public float ArmResidual { get; private set; }
        public float Phase { get; private set; }
        public Vector3 Heading { get; private set; }
        Vector3 previous;
        float runBlend;
        bool moving,casting,fallen;
        // Snapshot only the joints we actually write. Restore before Unity
        // evaluates the next clip so paused frames and blends cannot accumulate IK.
        struct Saved { public Transform bone;public Vector3 p;public Quaternion q; }
        readonly Saved[] saved=new Saved[16];
        readonly float[] padOffsets=new float[8];
        int count;

        void Remember(Transform t)
        {
            saved[count++]=new Saved {bone=t,p=t.localPosition,q=t.localRotation};
        }
        public void Restore()
        {
            while(count!=0)
            {
                var prior=saved[--count];
                prior.bone.SetLocalPositionAndRotation(prior.p,prior.q);
            }
        }
        public void Advance(bool travelling,bool attack,bool down,bool snap,float dt)
        {
            Restore();
            var delta=transform.position-previous;
            previous=transform.position;
            delta.y=0;
            if(snap)
            {
                Phase=0;
                runBlend=travelling?1:0;
                Heading=transform.forward;
            }
            else if(travelling && Humanoid)
            {
                Phase=Mathf.Repeat(Phase+delta.magnitude/metresPerCycle,1);
                if(delta.sqrMagnitude>.000001f)
                    Heading=Vector3.Slerp(Heading,delta.normalized,1-Mathf.Exp(-34*dt));
            }
            moving=travelling;
            casting=attack;
            fallen=down;
            runBlend=down?0:Mathf.MoveTowards(runBlend,moving?1:0,dt*14);
        }

        public static bool Surface(Vector3 vertex,out RaycastHit hit)
        {
            return Physics.Raycast(vertex+Vector3.up*.69f,Vector3.down,out hit,1.89f,Mask,QueryTriggerInteraction.Ignore);
        }

        // Read the actual support polygon, including the projecting front edge
        // of a tread. An ankle-centre ray alone misses that edge on ascent.
        float StepOffset(Support pad,bool retainLift) =>
            StepOffset(pad,retainLift,Vector3.up,transform.position.y);

        float StepOffset(Support pad,bool retainLift,Vector3 liftAxis,float zero)
        {
            float low=float.MaxValue,gap=float.MaxValue;
            var m=pad.bone.localToWorldMatrix;
            foreach(var v in pad.perimeter)
            {
                var heel=m.MultiplyPoint3x4(v);
                if(retainLift)low=Mathf.Min(low,Vector3.Dot(heel,liftAxis));
                if(tiles!=null && tiles.TryHeight(heel,gap,out var y))
                {
                    float h=heel.y-y;
                    if(h>=gap)continue;
                    gap=h;pad.contact=new Vector3(heel.x,y,heel.z);pad.normal=Vector3.up;
                }
                else
                {
                    Rays++;
                    if(!Surface(heel,out var hit))continue;
                    float h=heel.y-hit.point.y;
                    if(h>=gap)continue;
                    gap=h;pad.contact=hit.point;pad.normal=hit.normal;
                }
            }
            pad.lift=retainLift?Mathf.Max(0,low-zero):0;
            if(gap==float.MaxValue){pad.lift=2;return 0;}
            return Mathf.Clamp(pad.lift-gap,-.48f,.52f);
        }
        static void Solve(Support pad,Vector3 goal,Quaternion rotation)
            =>Solve(pad.upper,pad.lower,pad.end,goal,rotation);
        static void Solve(Transform a,Transform b,Transform c,Vector3 goal,Quaternion rotation)
        {
            Vector3 ab=b.position-a.position,bc=c.position-b.position,ac=goal-a.position;
            var axis=ac.normalized;
            if(axis.sqrMagnitude<.5f)return;
            float upper=ab.magnitude,lower=bc.magnitude;
            float length=Mathf.Clamp(ac.magnitude,Mathf.Abs(upper-lower)+.00001f,upper+lower-.00001f);
            var pole=Vector3.ProjectOnPlane(ab,axis);
            if(pole.sqrMagnitude<.0000001f)pole=Vector3.ProjectOnPlane(a.forward,axis);
            float d=(upper*upper-lower*lower+length*length)/(2*length);
            var elbow=axis*d+pole.normalized*Mathf.Sqrt(Mathf.Max(0,upper*upper-d*d));
            a.rotation=Quaternion.FromToRotation(ab,elbow)*a.rotation;
            b.rotation=Quaternion.FromToRotation(c.position-b.position,axis*length-elbow)*b.rotation;
            c.rotation=rotation;
        }
        static float ReachDrop(Support s,Vector3 goal)
        {
            // Lower the pelvis a little when a foot lands on the lower step.
            float limit=(s.upper.position-s.lower.position).magnitude+(s.lower.position-s.end.position).magnitude-.00012f;
            var reach=s.upper.position-goal;
            return Mathf.Min(0,Mathf.Sqrt(Mathf.Max(0,limit*limit-reach.x*reach.x-reach.z*reach.z))-reach.y);
        }
        void SaveChain(Support s)
        {
            Remember(s.upper);Remember(s.lower);Remember(s.end);
        }
        void Walk(Support l,Support r)
        {
            // Sample the same imported 30 Hz leg poses used by the full-body
            // run, by distance. A running cast keeps its own upper-body clip.
            float pos=Phase*(cycle.Length-1);
            int j=Mathf.Min((int)pos,cycle.Length-2);
            var a=cycle[j];var b=cycle[j+1];float t=pos-j;
            var orientation=transform.rotation;
            if(Heading.sqrMagnitude>.1f)
            {
                float yaw=Vector3.SignedAngle(transform.forward,Heading,Vector3.up);
                if(Mathf.Abs(yaw)>92)yaw-=Mathf.Sign(yaw)*180;
                orientation=Quaternion.AngleAxis(Mathf.Clamp(yaw,-65,65),Vector3.up)*orientation;
            }
            Vector3 Foot(Vector3 x,Vector3 y)=>transform.position+orientation*Vector3.Lerp(x,y,t);
            var left=Vector3.Lerp(l.end.position,Foot(a.left,b.left),runBlend);
            var right=Vector3.Lerp(r.end.position,Foot(a.right,b.right),runBlend);
            var lr=Quaternion.Slerp(l.end.rotation,orientation*Quaternion.Slerp(a.leftRotation,b.leftRotation,t),runBlend);
            var rr=Quaternion.Slerp(r.end.rotation,orientation*Quaternion.Slerp(a.rightRotation,b.rightRotation,t),runBlend);
            rootJoint.position=Vector3.Lerp(rootJoint.position,Foot(a.hips,b.hips),runBlend);
            Solve(l,left,lr);Solve(r,right,rr);
        }
        static float Height(Vector3 p)=>Surface(p,out var hit)?hit.point.y:p.y;
        void Settle()
        {
            // Rock the body with the terrain. Paws and talons are rigid
            // one-bone supports, with small independent vertical travel.
            var p=transform.position;
            var x=Vector3.right*.72f;var z=Vector3.forward*.72f;
            var normal=new Vector3(Height(p-x)-Height(p+x),1.44f,Height(p-z)-Height(p+z));
            float level=0;
            // Measure the authored stride in its own up direction. After the body
            // tilts about the root, an uphill foot can be well above the pivot
            // plane even when the animation has it flat on the ground.
            var axis=Vector3.up;
            if(normal.x*normal.x+normal.z*normal.z>.000001f)
            {
                axis=normal.normalized;
                rootJoint.rotation=Quaternion.FromToRotation(Vector3.up,axis)*rootJoint.rotation;
            }
            float zero=p.y+Vector3.Dot(rootJoint.position,axis-Vector3.up);
            float clearance=float.MaxValue;
            for(int i=0;i<pads.Length;i++)
            {
                var pad=pads[i];
                float dy=StepOffset(pad,moving||casting,axis,zero);
                clearance=Mathf.Min(clearance,pad.lift);
                padOffsets[i]=dy;
                level+=dy;
            }
            level/=pads.Length;
            // A run always has a stance limb. Retain the relative lift of the
            // other limbs and leave authored airborne boss attacks intact.
            float settle=moving && !casting && clearance<2?clearance:0;
            rootJoint.position+=Vector3.up*(level-settle);
            for(int i=0;i<pads.Length;i++)
            {
                var pad=pads[i];
                if(pad.lift<2)pad.lift-=settle;
                if(pad.bone==rootJoint)continue;
                Remember(pad.bone);
                pad.bone.position+=Vector3.up*(padOffsets[i]-level);
            }
            ActivePads=pads.Length;
        }
        void Brace(Support staff,float dy)
        {
            var goal=staff.end.position+Vector3.up*dy;
            var rotation=staff.end.rotation;
            var shoulder=staff.upper.parent;
            Remember(shoulder);SaveChain(staff);
            float length=(staff.upper.position-staff.lower.position).magnitude+
                         (staff.lower.position-staff.end.position).magnitude;
            // On stairs the ferrule may already be on a different tread.
            // Carry the height difference through the clavicle before
            // solving the elbow, preserving the authored forearm plane.
            if(moving && Mathf.Abs(dy)>.001f)
            {
                var elbow=staff.lower.position+Vector3.up*dy;
                var prior=shoulder.rotation;
                Solve(shoulder,staff.upper,staff.lower,elbow,staff.lower.rotation);
                // At a high riser let the arm take over before the clavicle
                // would roll the pauldron into the chest.
                shoulder.rotation=Quaternion.RotateTowards(prior,shoulder.rotation,42);
                var arm=staff.lower.position-staff.upper.position;
                var reach=elbow-staff.upper.position;
                staff.upper.rotation=Quaternion.FromToRotation(arm,reach)*staff.upper.rotation;
            }
            if((goal-staff.upper.position).magnitude>length-.002f)
            {
                var delta=Quaternion.FromToRotation(staff.upper.position-shoulder.position,goal-shoulder.position);
                shoulder.rotation=Quaternion.Slerp(Quaternion.identity,delta,.29f)*shoulder.rotation;
            }
            Solve(staff,goal,rotation);
            ArmResidual=Mathf.Max(ArmResidual,Vector3.Distance(goal,staff.end.position));
        }
        public void Fit()
        {
            ActivePads=0;Rays=0;
            ArmResidual=0;
            if(fallen || !rootJoint || pads.Length==0)return;
            Remember(rootJoint);
            if(!Humanoid){Settle();return;}
            var left=pads[0];var right=pads[1];
            SaveChain(left);SaveChain(right);
            if(runBlend>0)Walk(left,right);
            float a=StepOffset(left,runBlend>0),b=StepOffset(right,runBlend>0);
            Vector3 l=left.end.position+Vector3.up*a,r=right.end.position+Vector3.up*b;
            var lr=left.end.rotation;var rr=right.end.rotation;
            rootJoint.position+=Vector3.up*((a+b)*.5f);
            rootJoint.position+=Vector3.up*Mathf.Max(-.29f,Mathf.Min(ReachDrop(left,l),ReachDrop(right,r)));
            Solve(left,l,lr);Solve(right,r,rr);
            ActivePads=2;
            if(casting)return;
            foreach(var staff in staffs)
            {
                float dy=StepOffset(staff,false);
                if(staff.lift>1)continue;
                Brace(staff,dy);
            }
        }
    }
}
