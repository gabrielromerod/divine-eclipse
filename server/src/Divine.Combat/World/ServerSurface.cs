using System;
using System.Collections.Generic;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>The server samples a capsule-cleared NavMesh and a separate eye-height obstruction mask.</summary>
    public sealed class ServerSurface(NavigationGrid grid) : IArenaSurface
    {
        private readonly SurfaceRoutes _routes = new(grid);
        public bool Closed { get; set; }

        public float Height(GroundPoint p)
        {
            int cell = grid.Cell(p);
            return cell < 0 ? 0 : grid.Millimeters[cell] * .001f;
        }

        public bool Walkable(GroundPoint p) => CanStand(grid.Cell(p));
        private bool CanStand(int i) => i >= 0 && i < grid.Flags.Length && (grid.Flags[i] & (Closed ? 5 : 1)) == 1;
        private bool Transparent(int i) => i >= 0 && (grid.Flags[i] & (Closed ? 6 : 2)) == 0;

        public bool Clear(GroundPoint a, GroundPoint b) => Along(a, b, false);
        private bool Along(GroundPoint a, GroundPoint b, bool walk)
        {
            // Traverse every crossed cell. A sampled ray can skip the corner of an obstacle.
            int first = grid.Cell(a), end = grid.Cell(b), w = grid.Width;
            if (first < 0 || end < 0 || (walk ? !CanStand(end) : !Transparent(end))) return false;
            int x = first % w, z = first / w, tx = end % w, tz = end / w;
            int sx = Math.Sign(tx-x), sz = Math.Sign(tz-z);
            double ax = a.x * grid.Scale + w/2, az = a.z * grid.Scale + w/2;
            double dx = (b.x-a.x)*grid.Scale, dz = (b.z-a.z)*grid.Scale;
            while (x != tx || z != tz)
            {
                double nx = x == tx ? double.PositiveInfinity : (x + .5*sx - ax) / dx;
                double nz = z == tz ? double.PositiveInfinity : (z + .5*sz - az) / dz;
                int last = z*w+x;
                if (nx <= nz + 1e-7) x += sx;
                if (nz <= nx + 1e-7) z += sz;
                int at = z*w+x;
                if (walk ? !Step(last,at) : !Transparent(at)) return false;
            }
            return true;
        }

        private bool Step(int from,int to)
        {
            if (!CanStand(to)) return false;
            if (from < 0 || from == to) return true;
            if (Math.Abs(grid.Millimeters[from] - grid.Millimeters[to]) > 620) return false;
            int w = grid.Width, dx = to % w - from % w;
            return dx == 0 || to / w == from / w || (CanStand(from + dx) && CanStand(to - dx));
        }

        public GroundPoint Move(GroundPoint from,GroundPoint delta)
        {
            if (Along(from,from+delta,true)) return from+delta;
            int n = Math.Max(1, (int)Math.Ceiling(delta.Length * grid.Scale * 1.5f));
            var d = delta * (1f/n);
            for (int j = 0; j < n; j++)
            {
                var candidate = from + d;
                int start = grid.Cell(from);
                if (Step(start,grid.Cell(candidate))) { from = candidate; continue; }
                var slideX = new GroundPoint(candidate.x,from.z);
                var slideZ = new GroundPoint(from.x,candidate.z);
                if (d.x != 0 && Step(start,grid.Cell(slideX)) && Math.Abs(d.x)>=Math.Abs(d.z)*.15f) from = slideX;
                else if (d.z != 0 && Step(start,grid.Cell(slideZ)) && Math.Abs(d.z)>=Math.Abs(d.x)*.15f) from = slideZ;
                else if (Tangent(from,d,out var next)) from=next;
                else break;
            }
            return from;
        }

        // On a head-on collision the projected step is zero. Probe one whole cell
        // to either side so a short stride cannot oscillate within a blocked cell.
        private bool Tangent(GroundPoint from,GroundPoint d,out GroundPoint next)
        {
            var side = new GroundPoint(-d.z,d.x).Unit;
            foreach (int sign in new[]{1,-1})
            {
                var dir=side*sign;
                if (!Along(from,from+dir*Math.Max(d.Length,1f/grid.Scale),true)) continue;
                next=from+dir*d.Length;
                return true;
            }
            next=from;
            return false;
        }

        public bool Path(GroundPoint from,GroundPoint to,List<GroundPoint> corners)
        {
            corners.Clear();
            if (Along(from,to,true)) { corners.Add(to); return true; }
            return _routes.Find(from,to,CanStand,Step,(a,b) => Along(a,b,true),corners);
        }
    }
}
