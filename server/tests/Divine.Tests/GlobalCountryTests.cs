using Divine.Core;
namespace Divine.Tests;
public class GlobalCountryTests
{
    [Fact]
    public void GlobalListPreservesExistingOtherAndHasUniqueNamesForUnity()
    {
        Assert.Equal(250, Countries.All.Count);
        Assert.Equal(250, Countries.All.Select(c => c.Key).Distinct().Count());
        Assert.Equal(250, Countries.All.Select(c => c.Value).Distinct().Count());
        foreach (string code in new[] {"OT","JP","PE","CA","IN","EG","ZA","NZ","ZW","AX","PS","UA"})
            Assert.True(Countries.Exists(code));
        Assert.False(Countries.Exists("XX"));
    }
}
