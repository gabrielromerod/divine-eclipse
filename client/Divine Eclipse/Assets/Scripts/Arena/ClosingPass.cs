using System;
using System.Collections.Generic;

namespace DivineEclipse.Arena
{
    // Physical dimensions come from the same box used for collision and NavMesh carving.
    // A champion inside a falling rock slides to the nearest free edge, without damage.
    public readonly struct ClosingPass
    {
        readonly GroundPoint center,right,forward;
        readonly float halfWidth,halfDepth,clearance;
        public ClosingPass(GroundPoint origin,GroundPoint xAxis,float x,float z,float radius)
        {
            center=origin;right=xAxis;forward=new GroundPoint(-right.z,right.x);
            halfWidth=x;halfDepth=z;clearance=radius;
        }
        bool Inside(GroundPoint p)
        {
            var d=p-center;
            float dx=Math.Max(0,Math.Abs(d.Dot(right))-halfWidth);
            float dz=Math.Max(0,Math.Abs(d.Dot(forward))-halfDepth);
            return dx*dx+dz*dz<clearance*clearance;
        }
        public void ClearOccupants(PracticeSession game)
        {
            foreach(var unit in game.Units)
            {
                if(!unit.Alive||!Inside(unit.position))continue;
                var before=unit.position;
                var delta=before-center;
                float x=delta.Dot(right),z=delta.Dot(forward);
                // Stay a little beyond contact so the voxelized edge cannot strand a capsule.
                float w=halfWidth+clearance*1.36f,d=halfDepth+clearance*1.36f;
                var candidates=new List<GroundPoint>();
                for(int index=-2;index<=2;index++)
                {
                    float offset=index*game.Combat.formation;
                    candidates.Add(center+right*(x+offset)+forward*d);
                    candidates.Add(center+right*(x+offset)-forward*d);
                    candidates.Add(center+right*w+forward*(z+offset));
                    candidates.Add(center-right*w+forward*(z+offset));
                }
                candidates.Sort((a,b)=>(a-before).Norm2.CompareTo((b-before).Norm2));
                foreach(var candidate in candidates)
                {
                    bool occupied=false;
                    foreach(var other in game.Units)
                        if(other!=unit && other.Alive && candidate.Distance(other.position)<game.Combat.formation)
                        {occupied=true;break;}
                    if(occupied)continue;
                    var after=game.Surface.Move(before,candidate-before);
                    if(Inside(after) || after.Distance(candidate)>.08f)continue;
                    unit.position=after;unit.Brain.repath=0;game.Sample(unit);
                    break;
                }
            }
        }
    }
}
