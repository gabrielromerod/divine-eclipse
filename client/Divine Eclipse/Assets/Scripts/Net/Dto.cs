using System;

namespace DivineEclipse.Net
{
    // The JSON shapes the server returns. Field names match the server exactly.
    [Serializable] public sealed class ErrorReply { public string code, message; }
    [Serializable] public sealed class ChallengeReply { public string challenge; public long expiresAt; }
    [Serializable] public sealed class TokenReply { public string token; }
    [Serializable] public sealed class FaucetReply { public long balance; }
    [Serializable] public sealed class QueueReply { public string status, matchId; }

    [Serializable] public sealed class HistoryRow { public string id, state; public int place; public long payout; }

    [Serializable] public sealed class ChampionRow { public string champion, pantheon, takenBy; public bool mine; }

    [Serializable] public sealed class MyChampion { public string champion; public bool locked; }

    [Serializable] public sealed class ChampionsReply { public string state; public bool open; public MyChampion mine; public ChampionRow[] champions; }

    [Serializable] public sealed class CountryRow { public string code, name; }

    [Serializable] public sealed class CountryList { public CountryRow[] rows; }

    [Serializable] public sealed class ProfileReply { public string name, country; }

    [Serializable] public sealed class ShopRow { public string id, name; public long price; }

    [Serializable] public sealed class ShopList { public ShopRow[] rows; }

    [Serializable] public sealed class PantheonRow { public string pantheon; public int wins; }

    [Serializable] public sealed class PantheonList { public PantheonRow[] rows; }

    [Serializable] public sealed class MeReply
    {
        public string wallet, openMatchId, name, country;
        public long balance;
        public int wins;
        public bool queued;
        public HistoryRow[] history;
    }

    [Serializable] public sealed class CurveReply { public int baseDurability,maxGain; public long midpoint; }

    [Serializable] public sealed class ConfigReply
    {
        public string rulesVersion;
        public long ticket, maxEntryStake, maxArmor;
        public int roomSize, fundingSeconds, preparationSeconds, combatEndSeconds, suddenDeathSeconds;
        public CurveReply curve;
    }

    [Serializable] public sealed class QuoteReply { public long stake, durability; public long[] pieceValues; }

    [Serializable] public sealed class PlayerRow
    {
        public string wallet, champion, pantheon;
        public long stake;
        public bool paid, alive;
    }

    [Serializable] public sealed class MatchReply
    {
        public string id, state;
        public long phaseEndsAt;
        public PlayerRow[] players;
    }

    [Serializable] public sealed class IntentReply { public long amount, ticket, stake, deadline; public string reference; }
    [Serializable] public sealed class PayReply { public string payment, state; }
}
