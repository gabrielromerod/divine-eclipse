using Divine.Api.Composition;
using Divine.Api.Endpoints;
using Divine.Api.Http;
using Divine.Api.Infrastructure;
using Divine.Api.Realtime;

DotEnv.Load(Directory.GetCurrentDirectory(), AppContext.BaseDirectory);
var builder = WebApplication.CreateBuilder(args);

// DIVINE_HOST=0.0.0.0 lets other computers on the network reach this server; DIVINE_PORT picks the port.
string? port = Environment.GetEnvironmentVariable("DIVINE_PORT");
if (port != null) builder.WebHost.UseUrls($"http://{Environment.GetEnvironmentVariable("DIVINE_HOST") ?? "0.0.0.0"}:{port}");
builder.Services.AddDivine();

var app = builder.Build();
app.UseMiddleware<ErrorMiddleware>();

app.MapAuth();
app.MapPublic();
app.MapPlayer();
app.MapMatches();
app.MapChampions();
app.MapShop();
app.MapPayments();
app.MapPlay();
app.MapOperatorMoney();
app.MapOperatorMatches();
app.MapOperatorObjectives();
app.MapRealtime();

app.Run();

/// <summary>Entry point, public so the tests can start the API in memory.</summary>
public partial class Program { }
