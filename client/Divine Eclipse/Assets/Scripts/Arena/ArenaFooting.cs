using UnityEngine;
using UnityEngine.AI;

namespace DivineEclipse.Arena
{
    // Only the navigation adapter depends on Unity. Floors use Ignore Raycast so aim can
    // explicitly select them without confusing a roof, a trigger or an actor with the ground.
    public static class ArenaFooting
    {
        public const int FloorLayer=2, SolidMask=1, FloorMask=1<<FloorLayer;
        public const float Radius=.46f, Height=2;
        const float Skin=.015f;
        public static GroundPoint Flat(Vector3 p) => new GroundPoint(p.x,p.z);
        public static Vector3 World(GroundPoint p,float y=0) => new Vector3(p.x,y,p.z);
        public static Vector3 Floor(Vector3 p)
        {
            if(Physics.Raycast(p+Vector3.up*1.2f,Vector3.down,out var floor,3,FloorMask,QueryTriggerInteraction.Ignore))
                p.y=floor.point.y;
            return p;
        }
        public static bool At(GroundPoint p, out Vector3 point)
        {
            point=World(p);
            if(!Physics.Raycast(point+Vector3.up*32,Vector3.down,out var floor,45,FloorMask,QueryTriggerInteraction.Ignore))return false;
            point=floor.point;
            return true;
        }
        public static bool Sweep(Vector3 p,Vector3 direction,float distance,out RaycastHit hit) =>
            Physics.CapsuleCast(p+Vector3.up*(Radius+.04f),p+Vector3.up*(Height-Radius),
                Radius,direction,out hit,distance,SolidMask,QueryTriggerInteraction.Ignore);
        public static Vector3 Move(Vector3 feet,GroundPoint step)
        {
            Vector3 delta=World(step);
            if(delta.sqrMagnitude<.00000001f || !NavMesh.SamplePosition(feet,out var from,.7f,NavMesh.AllAreas))return feet;
            Vector3 pos=from.position;
            // Slide along walls, but never snap across a narrow barrier or down a drop.
            for(int pass=0;pass<3 && delta.sqrMagnitude>.0000001f;pass++)
            {
                Vector3 dir=delta.normalized;
                float distance=delta.magnitude;
                Vector3 normal=Vector3.zero;
                // A ray through the exact intersection of four tiles can report a vertex
                // with no normal, even on an open deck. Ignore it only if the entire
                // step lies inside the nearest true edge. The physics sweep still runs.
                if(NavMesh.Raycast(pos,pos+delta,out var edge,NavMesh.AllAreas) &&
                    (edge.normal.sqrMagnitude>.0001f ||
                     !NavMesh.FindClosestEdge(pos,out var border,NavMesh.AllAreas) ||
                     border.distance<=distance+Skin))
                {
                    distance=Mathf.Clamp(Vector3.Dot(edge.position-pos,dir)-Skin,0,distance);
                    normal=edge.normal;
                }
                if(Sweep(Floor(pos),dir,distance+Skin,out var block))
                {
                    distance=Mathf.Max(0,block.distance-Skin);
                    normal=block.normal;
                }
                var next=pos+dir*distance;
                if(!NavMesh.SamplePosition(next,out var h,.65f,NavMesh.AllAreas)
                    || Flat(h.position-next).Length>.055f || Mathf.Abs(h.position.y-pos.y)>.62f)break;
                pos=h.position;
                normal.y=0;
                if(normal.sqrMagnitude<.0001f)break;
                normal.Normalize();
                float remaining=delta.magnitude-distance;
                delta=Vector3.ProjectOnPlane(delta-dir*distance,normal);
                if(pass==0 && delta.magnitude<remaining*.15f)
                {
                    Vector3 side=new Vector3(-dir.z,0,dir.x);
                    if(NavMesh.Raycast(pos,pos+side*Radius,out _,NavMesh.AllAreas) ||
                        Sweep(Floor(pos),side,Radius,out _))side=-side;
                    delta=side*remaining;
                }
                // Leave a small margin on the walkable side. A precisely tangential
                // second ray can otherwise hit the same edge at distance zero.
                float slide=delta.magnitude;
                if(slide>.0005f)
                    delta=(delta+normal*Mathf.Min(Skin,slide*.12f)).normalized*slide;
            }
            return Floor(pos);
        }
    }
}
