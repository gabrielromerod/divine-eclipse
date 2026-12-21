using Divine.Api.Composition;
using Divine.Api.Endpoints;
using Divine.Api.Http;
using Divine.Api.Realtime;
using Divine.Core;
using Divine.Fakes;
using Divine.MatchLab;

// Disposable process, compiled separately. No .env discovery, operator routes or environment-based service overrides.
if(args.Length==1 && args[0]=="sanity"){Sanity.Run();return;}
var lab=FundedLab.Parse(args);
if (!int.TryParse(args[1],out int port) || port < 1024 || port > 65535 ||
    !Path.IsPathRooted(args[2])) throw new ArgumentException("Expected local <port> <absolute database path>.");
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName="MatchLab", Args=[] });
builder.Configuration.Sources.Clear();
builder.Configuration.AddInMemoryCollection(new Dictionary<string,string?>
{
    ["Database"]=new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder { DataSource=args[2] }.ToString(),
    ["Ledger"]=lab==null?"local":"magicblock", ["Wallet"]=lab==null?"simulated":"solana", ["BotFillSeconds"]=lab==null?"6":"0", ["ZeroBotStakes"]="true",
    ["SeedDemo"]="false", ["Clock"]=lab==null?"manual":"system", ["OperatorFixtures"]="false"
});
builder.WebHost.UseUrls("http://127.0.0.1:"+port);
builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.Services.AddDivine();
if (lab == null)
{
    // Accelerate only unanchored local simulations. The network lab uses the actual server loops.
    foreach (var s in builder.Services.Where(s => s.ServiceType == typeof(IHostedService) &&
        (s.ImplementationType == typeof(TickService) || s.ImplementationType == typeof(CombatLoop))).ToList())
        builder.Services.Remove(s);
    builder.Services.AddSingleton<IClock>(new ManualClock(DateTimeOffset.UtcNow.ToUnixTimeSeconds()));
    builder.Services.AddHostedService<FastClock>();
}
else
{
    builder.Services.AddSingleton(lab);
    builder.Services.AddHostedService<LabEvidence>();
}
var app = builder.Build();
if (lab != null && app.Services.GetRequiredService<IClock>() is not Divine.Api.Infrastructure.SystemClock)
    throw new InvalidOperationException("SYSTEM_CLOCK_REQUIRED");
app.UseMiddleware<ErrorMiddleware>();
if (lab?.Bots != true)
{
    app.MapAuth();
    app.MapPublic();
    app.MapPlayer();
    app.MapMatches();
    app.MapChampions();
    app.MapArmor();
    app.MapCatalog();
    app.MapRankings();
    app.MapShop();
    app.MapStats();
    app.MapPayments();
    app.MapProofs();
    app.MapPlay();
    app.MapRealtime();
}
await app.RunAsync();
