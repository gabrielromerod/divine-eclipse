using System.Text.Json;
using Divine.Combat;
using Divine.Core;

namespace Divine.Api.Realtime
{
    /// <summary>Persist normalized actions only. Never journal session tokens or client-supplied extra fields.</summary>
    public static class RoomCommand
    {
        public static object? Apply(string kind, JsonElement raw, MatchEntry e, string w, CombatHub hub)
        {
            if (kind == "Ack" || kind == "ForgeCancel") return ClientMessages.Handle(kind, raw, e, w, hub);
            JsonElement data = Filter(kind, raw);
            if (kind is "Input" or "Attack" or "Ability" && e.Match.Live) hub.Ensure(e);
            object? reply = ClientMessages.Handle(kind, data, e, w, hub);
            if (e.Match.Result == null) e.Record(w, kind, data.GetRawText());
            return reply;
        }

        public static void Save(MatchEntry e, string wallet, string kind, object args) =>
            e.Record(wallet, kind, JsonSerializer.Serialize(args));

        private static JsonElement Filter(string type, JsonElement raw)
        {
            string[] allowed = type switch
            {
                "Input" => ["mx", "mz", "tick", "seq"],
                "Ability" or "Attack" => ["x", "z", "slot", "assist", "tick", "tf", "target", "c"],
                "ContractAccept" => ["contractId"], "CoopPropose" => ["contractId", "shares"],
                "CoopRespond" => ["contractId", "agree"], "ForgeStart" => ["purchaseId", "amount"],
                _ => []
            };
            var fields = new Dictionary<string, JsonElement>();
            foreach (string key in allowed)
                if (raw.TryGetProperty(key, out JsonElement v)) fields[key] = v;
            return JsonSerializer.SerializeToElement(fields);
        }
    }
}
