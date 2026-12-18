using Divine.Combat;
using Divine.Core;

namespace Divine.Api.Realtime
{
    public static class RealtimeEndpoint
    {
        /// <summary>The realtime channel: <c>/ws/matches/{id}</c>, one connection per player per match.</summary>
        public static void MapRealtime(this WebApplication app)
        {
            app.UseWebSockets(new WebSocketOptions
            {
                KeepAliveInterval = TimeSpan.FromSeconds(5),
                KeepAliveTimeout = TimeSpan.FromSeconds(8)
            });
            app.Map("/ws/matches/{id}", async (string id, HttpContext http, AuthService auth, MatchDirector director, CombatHub hub) =>
            {
                if (!http.WebSockets.IsWebSocketRequest)
                {
                    http.Response.StatusCode = StatusCodes.Status400BadRequest;
                    return;
                }
                using var socket = await http.WebSockets.AcceptWebSocketAsync();
                await new MatchSession(socket, director, auth, hub, id).Run(http.RequestAborted);
            });
        }
    }
}
