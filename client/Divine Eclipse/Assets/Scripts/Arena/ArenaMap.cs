using System;

namespace DivineEclipse.Arena
{
    // Server-portable coordinates. Y is sampled separately from the current navigation surface.
    [Serializable] public struct GroundPoint
    {
        public float x, z;
        public GroundPoint(float x, float z) { this.x=x; this.z=z; }
        public static GroundPoint operator +(GroundPoint a, GroundPoint b) => new GroundPoint(a.x+b.x,a.z+b.z);
        public static GroundPoint operator -(GroundPoint a, GroundPoint b) => new GroundPoint(a.x-b.x,a.z-b.z);
        public static GroundPoint operator *(GroundPoint a, float f) => new GroundPoint(a.x*f,a.z*f);
        public float Norm2 => x*x+z*z;
        public float Length => MathF.Sqrt(Norm2);
        public GroundPoint Unit => Norm2 < 0.000001f ? default : this*(1/Length);
        public float Distance(GroundPoint other) => (other-this).Length;
        public float Dot(GroundPoint other) => x*other.x+z*other.z;
        public float SegmentDistance(GroundPoint a, GroundPoint b)
        {
            GroundPoint d=b-a;
            return Distance(a+d*Math.Clamp((this-a).Dot(d)/Math.Max(.00001f,d.Norm2),0,1));
        }
    }

    [Serializable] public sealed class Site
    {
        public string id, kind;
        public int region;
        public GroundPoint point;
        public float y, radius;
    }

    [Serializable] public sealed class Trail
    {
        public int start, end;
        public float width;
    }

    [Serializable] public sealed class ArenaMap
    {
        public Site[] sites;
        public Trail[] roads;
        public float halfSize, center;
        public int Region(GroundPoint p)
        {
            if(MathF.Max(MathF.Abs(p.x),MathF.Abs(p.z))<center)return 4;
            if(MathF.Abs(p.x)>MathF.Abs(p.z))return p.x>0 ? 1 : 3;
            return p.z>0 ? 0 : 2;
        }
        public bool OnTrail(GroundPoint p)
        {
            foreach(var r in roads)
                if(p.SegmentDistance(sites[r.start].point,sites[r.end].point)<=r.width*.5f)return true;
            foreach(var s in sites)
                if((s.kind=="Sanctuary" || s.kind=="Altar" || s.kind=="Boss") && p.Distance(s.point)<=s.radius)return true;
            return false;
        }
    }
}
