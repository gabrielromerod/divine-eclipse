using Divine.Api.Composition;
using Divine.Api.Endpoints;
using Divine.Api.Http;
using Divine.Api.Infrastructure;
using Divine.Api.Logging;
using Divine.Api.Realtime;

// "new-payout-key <file>" makes the Devnet custody key and prints only its public address.
if (args.Length == 2 && args[0] == "new-payout-key")
{
    Console.WriteLine("Custody address: " + Divine.Solana.PayoutKey.Create(args[1]));
    Console.WriteLine("The key is in " + args[1] + ". Keep that file private and out of git; it is for test coins only.");
    return;
}

DotEnv.Load(Directory.GetCurrentDirectory(), AppContext.BaseDirectory);
var builder = WebApplication.CreateBuilder(args);
builder.UseDivineLogging();

// DIVINE_HOST=0.0.0.0 lets other computers on the network reach this server; DIVINE_PORT picks the port.
string? port = Environment.GetEnvironmentVariable("DIVINE_PORT");
if (port != null) builder.WebHost.UseUrls($"http://{Environment.GetEnvironmentVariable("DIVINE_HOST") ?? "127.0.0.1"}:{port}");
builder.Services.AddDivine();

var app = builder.Build();
app.UseMiddleware<RequestLogMiddleware>();
app.UseMiddleware<ErrorMiddleware>();

app.MapAuth();
app.MapPublic();
app.MapPlayer();
app.MapMatches();
app.MapChampions();
app.MapShop();
app.MapCatalog(); app.MapArmor(); app.MapRankings();
app.MapStats();
app.MapPayments();
app.MapProofs();
app.MapPlay();
app.MapOperatorMoney();
app.MapOperatorMatches();
app.MapOperatorObjectives();
app.MapOperatorLogs();
app.MapRealtime();

app.Run();

/// <summary>Entry point, public so the tests can start the API in memory.</summary>
public partial class Program { }
