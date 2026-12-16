using System.Text.Json;
using Divine.Core;

namespace Divine.Api.Realtime
{
    /// <summary>
    /// The client-to-server messages that map onto match rules. Movement, attacks, abilities and
    /// interaction need the combat simulation, so they answer NOT_IMPLEMENTED until it exists.
    /// </summary>
    public static class ClientMessages
    {
        private static readonly string[] NeedsCombat = { "Input", "Attack", "Ability", "Interact" };

        /// <summary>Handles one message from a resumed player and returns the direct reply.</summary>
        public static object Handle(string type, JsonElement message, MatchEntry entry, string wallet)
        {
            Match match = entry.Match;
            switch (type)
            {
                case "Ack": return new { type = "Acked", seq = Int(message, "seq") };
                case "Leave": return Leave(match, wallet);
                case "ForgeStart": return Forge(message, match, wallet);
                case "ForgeCancel": return new { type = "ForgeResult", status = "cancelled" };
                case "ContractAccept":
                    match.Objectives.Accept(Text(message, "contractId"), wallet);
                    return new { type = "Accepted", contractId = Text(message, "contractId") };
                case "CoopPropose": return Propose(message, match, wallet);
                case "CoopRespond":
                    return new { type = "CoopAnswered", outcome = match.Objectives
                        .RespondSplit(Text(message, "contractId"), wallet, message.GetProperty("agree").GetBoolean()).ToString() };
                default:
                    if (Array.IndexOf(NeedsCombat, type) >= 0) throw new InvalidOperationException("NOT_IMPLEMENTED");
                    throw new ArgumentException("type");
            }
        }

        private static object Leave(Match match, string wallet)
        {
            if (match.State == MatchState.Funding) match.Cancel();
            else match.Abandon(wallet);
            return new { type = "Left", state = match.State.ToString() };
        }

        private static object Forge(JsonElement message, Match match, string wallet)
        {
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

        private static int Int(JsonElement message, string name) =>
            message.TryGetProperty(name, out JsonElement value) ? value.GetInt32() : 0;
    }
}
