using Divine.Api.Composition;
using Divine.Api.Endpoints;
using Divine.Api.Http;
using Divine.Api.Realtime;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDivine();

var app = builder.Build();
app.UseMiddleware<ErrorMiddleware>();

app.MapAuth();
app.MapPublic();
app.MapPlayer();
app.MapMatches();
app.MapPayments();
app.MapPlay();
app.MapOperatorMoney();
app.MapOperatorMatches();
app.MapOperatorObjectives();
app.MapRealtime();

app.Run();

/// <summary>Entry point, public so the tests can start the API in memory.</summary>
public partial class Program { }
