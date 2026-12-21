using System.Text.Json;
using Divine.Combat;
using Divine.Core;
using DivineEclipse.Arena;

namespace Divine.Api.Realtime
{
    /// <summary>
    /// The client-to-server messages. Money rules go to the match, movement and attacks to the fight.
    /// Interact (altars, loot, relic, forge) still answers NOT_IMPLEMENTED until the world objects exist.
    /// </summary>
    public static class ClientMessages
    {
        private static readonly string[] NeedsWorld = { "Interact" };

        /// <summary>Handles one message from a resumed player and returns the direct reply.</summary>
        public static object? Handle(string type, JsonElement message, MatchEntry entry, string wallet, CombatHub hub)
        {
            Match match = entry.Match;
            switch (type)
            {
                case "Ack": return new { type = "Acked", seq = Int(message, "seq") };
                case "Leave": return Leave(match, wallet, hub.Of(entry.Id));
                case "Input": Fight(hub, entry)?.Steer(wallet, Point(message, "mx", "mz"), Int(message, "seq")); return null;
                case "Attack":
                    Fight(hub, entry)?.Submit(wallet, 0, Point(message, "x", "z"), true, Tick(message), Target(message), Int(message, "c"), Int(message, "tf"));
                    return null;
                case "Ability":
                    int slot = Int(message, "slot");
                    if (slot < 1 || slot > 3) throw new ArgumentException("slot");
                    bool assist = message.TryGetProperty("assist", out JsonElement a) && a.GetBoolean();
                    Fight(hub, entry)?.Submit(wallet, slot, Point(message, "x", "z"), assist, Tick(message), Target(message), Int(message, "c"), Int(message, "tf"));
                    return null;
                case "ForgeStart": return Forge(message, match, wallet, Fight(hub, entry));
                case "ForgeCancel": return new { type = "ForgeResult", status = "cancelled" };
                case "ContractAccept":
                    match.Objectives.Accept(Text(message, "contractId"), wallet);
                    return new { type = "Accepted", contractId = Text(message, "contractId") };
                case "CoopPropose": return Propose(message, match, wallet);
                case "CoopRespond":
                    return new { type = "CoopAnswered", outcome = match.Objectives
                        .RespondSplit(Text(message, "contractId"), wallet, message.GetProperty("agree").GetBoolean()).ToString() };
                default:
                    if (Array.IndexOf(NeedsWorld, type) >= 0) throw new InvalidOperationException("NOT_IMPLEMENTED");
                    throw new ArgumentException("type");
            }
        }

        private static MatchCombat? Fight(CombatHub hub, MatchEntry entry) => hub.Of(entry.Id);

        private static GroundPoint Point(JsonElement message, string x, string z) =>
            new GroundPoint(Float(message, x), Float(message, z));

        private static float Float(JsonElement message, string name)
        {
            float f = message.TryGetProperty(name, out JsonElement value) ? value.GetSingle() : 0;
            if (!float.IsFinite(f) || Math.Abs(f) > 1000) throw new ArgumentException("coordinate");
            return f;
        }

        private static object Leave(Match match, string wallet, MatchCombat? fight)
        {
            if (match.State == MatchState.Funding) match.Cancel();
            else { match.Abandon(wallet); fight?.Remove(wallet); }
            return new { type = "Left", state = match.State.ToString() };
        }

        private static object Forge(JsonElement message, Match match, string wallet, MatchCombat? fight)
        {
            // Armor is bought at a village or a sanctuary, so the champion has to be standing at one.
            int unit = fight?.IndexOf(wallet) ?? -1;
            if (fight != null && unit >= 0 && !fight.World.Map.NearShop(fight.Game.Units[unit].position))
                throw new InvalidOperationException("NOT_AT_SHOP");
            match.BuyArmor(Text(message, "purchaseId"), wallet, message.GetProperty("amount").GetInt64());
            return new { type = "ForgeResult", status = "bought", armor = match.Economy.ArmorValue(wallet) };
        }

        private static object Propose(JsonElement message, Match match, string wallet)
        {
            var shares = message.GetProperty("shares").EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetInt32());
            match.Objectives.ProposeSplit(Text(message, "contractId"), wallet, shares);
            return new { type = "CoopProposedAck" };
        }

        private static string Text(JsonElement message, string name) => message.GetProperty(name).GetString() ?? "";

        private static long Tick(JsonElement m) => m.TryGetProperty("tick", out var t) ? t.GetInt64() : -1;

        private static int Target(JsonElement m) => m.TryGetProperty("target", out var t) ? t.GetInt32() : -1;

        private static int Int(JsonElement message, string name) =>
            message.TryGetProperty(name, out JsonElement value) ? value.GetInt32() : 0;
    }
}
