using Divine.Combat;
using DivineEclipse.Arena;

namespace Divine.Tests
{
    public sealed class NavigationTests
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void EverySpawnReachesObjectivesWithAndWithoutClosure(bool closed)
        {
            var data = ArenaData.Load();
            var surface = new ServerSurface(data.Grid) { Closed = closed };
            var sites = data.Map.sites;
            Assert.Equal(143, sites.Length);
            Assert.Equal(153, data.Map.roads.Length);
            var route = new List<GroundPoint>();
            var failures = new List<string>();
            foreach (var spawn in sites.Where(s => s.kind == "Spawn" && s.id.EndsWith("_0")))
            {
                Assert.True(surface.Walkable(spawn.point));
                foreach (var end in sites.Where(s => s.kind is "Relic" or "Guardian" or "LostRelic" or "Village"
                    or "StartingCache" or "Minor" or "Buff" or "Boss" or "Sanctuary" or "Altar" or "Gold10G" or "Landmark"))
                {
                    if (!surface.Path(spawn.point,end.point,route))
                    { failures.Add(spawn.id + " to " + end.id + " no path"); continue; }
                    GroundPoint at = spawn.point;
                    foreach (var p in route)
                    {
                        var next = surface.Move(at,p-at);
                        if (next.Distance(p) > .06f) { failures.Add(spawn.id + " to " + end.id + " blocked"); break; }
                        at = p;
                    }
                    if (at.Distance(end.point) > .6f) failures.Add(end.id + " unreachable");
                }
            }
            Assert.True(failures.Count == 0, string.Join(", ",failures));
        }

        [Fact]
        public void IncaTerrainBlocksPassesAndSolidSceneryOnlyWhenAppropriate()
        {
            var data = ArenaData.Load();
            var surface = new ServerSurface(data.Grid);
            Assert.Contains(data.Map.sites, s => s.region == 2 && surface.Height(s.point) >= data.Climate.highElevation);
            foreach (var site in data.Map.sites.Where(s => s.kind == "Pass"))
            {
                surface.Closed = false;
                Assert.True(surface.Walkable(site.point));
                surface.Closed = true;
                Assert.False(surface.Walkable(site.point));
            }
            Assert.False(surface.Walkable(new GroundPoint(82,0)));
            Assert.False(surface.Path(default,new GroundPoint(-90,0),new()));
            int blocked = 0;
            for (int x=-70;x<70;x++)
                for (int z=-70;z<70;z++)
                {
                    var start = new GroundPoint(x,z);
                    var delta = new GroundPoint(2,0);
                    if (!surface.Walkable(start) || surface.Clear(start,start+delta)) continue;
                    Assert.True(surface.Move(start,delta).Distance(start+delta) > .1f);
                    blocked++;
                }
            Assert.True(blocked > 100);
        }
    }
}
