using System;
using System.Collections.Generic;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>Eight-way A* with a stable tie order and walkable string pulling. No corner cuts.</summary>
    internal sealed class SurfaceRoutes(NavigationGrid grid)
    {
        private readonly Dictionary<int,(int from,int cost)> _seen = new();
        private readonly PriorityQueue<int,(int score,int estimate,int cell)> _open = new();
        private readonly List<int> _back = new();

        private int Estimate(int a,int b)
        {
            int x = Math.Abs(a % grid.Width - b % grid.Width), z = Math.Abs(a / grid.Width - b / grid.Width);
            return 10 * Math.Max(x,z) + 4 * Math.Min(x,z);
        }

        private int Near(GroundPoint p, Predicate<int> valid)
        {
            int target = grid.Cell(p);
            if (target < 0 || valid(target)) return target;
            int best = -1, reach = grid.Scale * 2;
            float min = 1.44f;
            for (int z = -reach; z <= reach; z++)
                for (int x = -reach; x <= reach; x++)
                {
                    int i = target + x + z * grid.Width;
                    if (!valid(i)) continue;
                    float score = (grid.Position(i) - p).Norm2;
                    if (score < min) { min = score; best = i; }
                }
            return best;
        }

        public bool Find(GroundPoint a,GroundPoint b,Predicate<int> valid,Func<int,int,bool> step,
            Func<GroundPoint,GroundPoint,bool> direct,List<GroundPoint> route)
        {
            int start = Near(a,valid), goal = Near(b,valid), w = grid.Width;
            if (start < 0 || goal < 0) return false;
            _seen.Clear();
            _open.Clear();
            _seen[start] = (-1,0);
            _open.Enqueue(start,(0,0,start));
            while (_open.TryDequeue(out int cell,out var rank))
            {
                if (cell == goal) break;
                int cost = _seen[cell].cost;
                if (rank.score - rank.estimate != cost) continue;
                for (int z=-1;z<=1;z++)
                    for (int x=-1;x<=1;x++)
                    {
                        int next = cell + z*w + x;
                        if (cell % w + x < 0 || cell % w + x >= w || next == cell) continue;
                        int score = cost + (x*z == 0 ? 10 : 14);
                        if (_seen.TryGetValue(next,out var old) && score >= old.cost || !step(cell,next)) continue;
                        _seen[next] = (cell,score);
                        int h = Estimate(next,goal);
                        _open.Enqueue(next,(score+h,h,next));
                    }
            }
            if (!_seen.ContainsKey(goal)) return false;
            _back.Clear();
            for (int v=goal;v!=start;v=_seen[v].from) _back.Add(v);
            if (_back.Count == 0) _back.Add(goal);
            for (int k=_back.Count-1;k>=0;)
            {
                int j = k;
                while (j > 0 && direct(a,grid.Position(_back[j-1]))) j--;
                var next = j == 0 && goal == grid.Cell(b) && direct(a,b) ? b : grid.Position(_back[j]);
                if (!direct(a,next)) { route.Clear(); return false; }
                route.Add(next);
                a = next;
                k = j - 1;
            }
            return true;
        }
    }
}
