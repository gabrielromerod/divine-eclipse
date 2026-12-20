using Divine.Persistence;

namespace Divine.Tests.Api
{
    // Read the same two endpoints before confirmation and again after a late settlement.
    internal static class ReceiptChecks
    {
        public static async Task Compare(HttpClient player, string prefix, List<Transfer> transfers)
        {
            var paid = transfers.Where(t => t.Status == "paid").ToDictionary(t => t.Wallet, t => t.Signature);
            foreach (var route in new[] { "result", "settlement" })
            {
                var response = await player.GetAsync(prefix + route);
                var outcome = await ApiRig.Json(response.EnsureSuccessStatusCode());
                var actual = outcome.GetProperty("transactions");
                Assert.Equal(paid.Count, actual.EnumerateObject().Count());
                foreach (var pair in paid)
                {
                    Assert.False(string.IsNullOrWhiteSpace(pair.Value));
                    Assert.Equal(pair.Value, actual.GetProperty(pair.Key).GetString());
                }
            }
        }
    }
}
