using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace DivineEclipse.Arena
{
    public sealed class UnitySurface : IArenaSurface
    {
        readonly NavMeshPath path=new NavMeshPath();
        readonly Vector3[] corners=new Vector3[160];
        public float Height(GroundPoint p)=>ArenaFooting.At(p,out var floor)?floor.y:0;
        public GroundPoint Move(GroundPoint from,GroundPoint delta)
        {
            if(!ArenaFooting.At(from,out var floor))return from;
            return ArenaFooting.Flat(ArenaFooting.Move(floor,delta));
        }
        public bool Clear(GroundPoint from,GroundPoint to)
        {
            if(!ArenaFooting.At(from,out var origin)||!ArenaFooting.At(to,out var target))return false;
            var lift=Vector3.up*.92f;
            return !Physics.Linecast(origin+lift,target+lift,ArenaFooting.SolidMask,QueryTriggerInteraction.Ignore);
        }
        public bool Path(GroundPoint from,GroundPoint to,List<GroundPoint> route)
        {
            if(!ArenaFooting.At(from,out var origin)||!ArenaFooting.At(to,out var dest) ||
                !NavMesh.SamplePosition(origin,out var start,.72f,NavMesh.AllAreas) ||
                !NavMesh.SamplePosition(dest,out var end,1.2f,NavMesh.AllAreas) ||
                !NavMesh.CalculatePath(start.position,end.position,NavMesh.AllAreas,path) ||
                path.status!=NavMeshPathStatus.PathComplete)return false;
            int count=path.GetCornersNonAlloc(corners);
            for(int i=1;i<count;i++)
            {
                var corner=ArenaFooting.Flat(corners[i]);
                if(i+1<count)
                {
                    // The shortest path grazes carved corners. Aim slightly to the
                    // walkable side of each bend before dropping the waypoint.
                    var incoming=(corner-ArenaFooting.Flat(corners[i-1])).Unit;
                    var outgoing=(ArenaFooting.Flat(corners[i+1])-corner).Unit;
                    var away=incoming-outgoing;
                    if(away.Norm2>.001f)
                    {
                        var offset=away.Unit*(ArenaFooting.Radius*.5f);
                        var aim=corners[i]+ArenaFooting.World(offset);
                        if(NavMesh.SamplePosition(aim,out var h,.16f,NavMesh.AllAreas) &&
                            ArenaFooting.Flat(h.position-aim).Length<.02f)
                            corner=ArenaFooting.Flat(h.position);
                    }
                }
                route.Add(corner);
            }
            return count>0;
        }
    }
}
