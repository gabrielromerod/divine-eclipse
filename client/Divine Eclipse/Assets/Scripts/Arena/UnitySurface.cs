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
            for(int i=1;i<count;i++)route.Add(ArenaFooting.Flat(corners[i]));
            return count>0;
        }
    }
}
