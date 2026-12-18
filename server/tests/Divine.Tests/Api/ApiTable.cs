using System.Net.Http.Json;
using Divine.Fakes;

namespace Divine.Tests.Api
{
    /// <summary>Four logged-in players seated in one funded match on a running in-memory API.</summary>
    internal sealed class ApiTable : IDisposable
    {
        public static readonly string[] Names = { "zeus", "pacha", "ra", "inti" };
        private static readonly long[] Stakes = { 3_000_000, 15_000_000, 0, 0 };

        private ApiTable(bool mixedHost) => Rig = new ApiRig(mixedHost ? "solana" : null);
        public ApiRig Rig { get; }
        public Dictionary<string, HttpClient> Players { get; } = new Dictionary<string, HttpClient>();
        public string MatchId { get; private set; } = "";

        public static async Task<ApiTable> SeatFour(long wallet = 30_000_000, bool mixedHost = false)
        {
            var table = new ApiTable(mixedHost);
            for (int i = 0; i < 4; i++)
            {
                await table.Rig.Grant(Names[i], wallet);
                table.Players[Names[i]] = await table.Rig.Login(Names[i]);
                var queued = await table.Players[Names[i]].PostAsJsonAsync("/queue", new { stake = Stakes[i] });
                var body = await ApiRig.Json(queued);
                if (i == 3) table.MatchId = body.GetProperty("matchId").GetString()!;
            }
            return table;
        }

        /// <summary>The real two-step payment: ask what to sign, then confirm with the signature.</summary>
        public static async Task<HttpResponseMessage> PayOne(HttpClient client, string matchId)
        {
            var intent = await client.PostAsync($"/matches/{matchId}/payment-intent", null);
            intent.EnsureSuccessStatusCode();
            string reference = (await ApiRig.Json(intent)).GetProperty("reference").GetString()!;
            return await client.PostAsJsonAsync($"/matches/{matchId}/payment-confirm",
                new { signature = SimulatedPayment.Sign(reference) });
        }

        public async Task PayAll(params string[] who)
        {
            foreach (string name in who.Length == 0 ? Names : who)
                (await PayOne(Players[name], MatchId)).EnsureSuccessStatusCode();
        }

        /// <summary>Pay everyone and move the clock to the start of combat.</summary>
        public async Task ToCombat()
        {
            await PayAll();
            await Rig.Advance(Divine.Core.MatchTiming.PreparationSeconds);
        }

        public async Task<string> State() =>
            (await ApiRig.Json(await Players["zeus"].GetAsync($"/matches/{MatchId}"))).GetProperty("state").GetString()!;

        public Task<HttpResponseMessage> Drive(string path, object? body = null) =>
            Rig.Operator.PostAsJsonAsync($"/operator/matches/{MatchId}/{path}", body ?? new { });

        public Task<HttpResponseMessage> Play(string player, string path, object? body = null) =>
            Players[player].PostAsJsonAsync($"/matches/{MatchId}/{path}", body ?? new { });

        /// <summary>Moves a champion into a village so the shop rule lets it buy.</summary>
        public async Task StandAtShop(string player) => await Place(player, null);

        /// <summary>Puts a champion at a point, or in the first village when none is given. Waits for the fight to exist.</summary>
        public async Task Place(string player, DivineEclipse.Arena.GroundPoint? point)
        {
            var hub = (Divine.Combat.CombatHub)Rig.Services.GetService(typeof(Divine.Combat.CombatHub))!;
            Divine.Combat.MatchCombat? fight = null;
            for (int i = 0; i < 60 && (fight = hub.Of(MatchId)) == null; i++) await Task.Delay(50);
            fight!.Game.Units[fight.IndexOf(player)].position = point ?? hub.Layout.Shops[0].Point;
        }

        public void Dispose() => Rig.Dispose();
    }
}
