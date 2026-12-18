using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Divine.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;

namespace Divine.Tests.Api
{
    /// <summary>Starts the real API in memory with a manual clock and a private SQLite database.</summary>
    internal sealed class ApiRig : IDisposable
    {
        public const string OperatorKey = "test-key";

        private readonly WebApplicationFactory<Program> _factory;

        public ApiRig(string? wallet = null, Action<Microsoft.Extensions.DependencyInjection.IServiceCollection>? services = null)
        {
            _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("Clock", "manual");
                builder.UseSetting("ZeroBotStakes", "true");
                builder.UseSetting("Ledger", wallet=="solana"?"magicblock":"local");
                builder.UseSetting("PayoutKeyFile", "");
                builder.UseSetting("OperatorFixtures", "true"); // existing tests move a lobby without four sockets
                builder.UseSetting("Database", "Data Source=:memory:");
                builder.UseSetting("OperatorKey", OperatorKey);
                // Tests never inherit the developer's .env: the wallet is simulated unless a test asks otherwise.
                builder.UseSetting("Wallet", wallet ?? "simulated");
                builder.UseSetting("SeedDemo", "false"); // the developer's .env must not fill the test database
                if (wallet=="solana"){
                    builder.UseSetting("Treasury",Divine.Api.Chain.DevnetBridge.Authority);
                    builder.ConfigureServices(s=>{
                        s.AddSingleton<Divine.Api.Chain.IRollup>(new Divine.Tests.Chain.MemoryRollup());
                        foreach(var worker in s.Where(x=>x.ImplementationType==typeof(Divine.Api.Composition.PayoutWorker)).ToArray())
                            s.Remove(worker);
                    });
                }
                if (services != null) builder.ConfigureServices(services);
            });
            Operator = _factory.CreateClient();
            Operator.DefaultRequestHeaders.Add("X-Operator-Key", OperatorKey);
        }

        public IServiceProvider Services => _factory.Services;

        public HttpClient Operator { get; }

        public HttpClient Anonymous() => _factory.CreateClient();

        public WebSocketClient Sockets() => _factory.Server.CreateWebSocketClient();

        public static string TokenOf(HttpClient client) => client.DefaultRequestHeaders.Authorization!.Parameter!;

        /// <summary>Log a wallet in through the real challenge and signature flow.</summary>
        public async Task<HttpClient> Login(string wallet)
        {
            HttpClient client = _factory.CreateClient();
            string challenge = await Challenge(client, wallet);
            var response = await client.PostAsJsonAsync("/auth/verify",
                new { wallet, challenge, signature = DevSignatureVerifier.Sign(wallet, challenge) });
            response.EnsureSuccessStatusCode();
            string token = (await Json(response)).GetProperty("token").GetString()!;
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public static async Task<string> Challenge(HttpClient client, string wallet)
        {
            var response = await client.PostAsJsonAsync("/auth/challenge", new { wallet });
            response.EnsureSuccessStatusCode();
            return (await Json(response)).GetProperty("challenge").GetString()!;
        }

        public static async Task<JsonElement> Json(HttpResponseMessage response) =>
            await response.Content.ReadFromJsonAsync<JsonElement>();

        public async Task Grant(string wallet, long amount) =>
            (await Operator.PostAsJsonAsync("/operator/grant", new { wallet, amount })).EnsureSuccessStatusCode();

        public async Task Advance(long seconds) =>
            (await Operator.PostAsJsonAsync("/operator/clock/advance", new { seconds })).EnsureSuccessStatusCode();

        public void Dispose()
        {
            Operator.Dispose();
            _factory.Dispose();
        }
    }
}
