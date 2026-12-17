using System;
using System.Collections.Generic;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>
    /// The server's ground: an open square with no scenery. Walls and rocks the Unity scene adds are
    /// visual only for now, so the server keeps every unit inside the arena edge.
    /// </summary>
    public sealed class FlatSurface : IArenaSurface
    {
        private readonly float _limit;

        public FlatSurface(float halfSize) { _limit = halfSize - 1f; }

        public float Height(GroundPoint p) => 0f;

        public GroundPoint Move(GroundPoint from, GroundPoint delta)
        {
            var to = from + delta;
            return new GroundPoint(Math.Clamp(to.x, -_limit, _limit), Math.Clamp(to.z, -_limit, _limit));
        }

        public bool Clear(GroundPoint from, GroundPoint to) => true;

        public bool Path(GroundPoint from, GroundPoint to, List<GroundPoint> corners) => true;
    }
}
