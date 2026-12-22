using System;

namespace DivineEclipse.Net
{
    // The JSON shapes the server returns. Field names match the server exactly.
    [Serializable] public sealed class ErrorReply { public string code, message; }
    [Serializable] public sealed class ChallengeReply { public string challenge; public long expiresAt; }
    [Serializable] public sealed class TokenReply { public string token; }
    [Serializable] public sealed class FaucetReply { public long balance; }
    [Serializable] public sealed class QueueReply { public string status, matchId; }

    [Serializable] public sealed class HistoryRow
    {
        public string id,state,mode,champion,pantheon;
        public int place;
        public long payout,endedAt;
        public bool abandoned;
    }

    [Serializable] public sealed class ChampionRow { public string champion, pantheon, takenBy; public bool mine, pantheonMine; }

    [Serializable] public sealed class MyChampion { public string champion; public bool locked; }

    [Serializable] public sealed class ChampionsReply { public string state; public bool open; public MyChampion mine; public ChampionRow[] champions; }

    [Serializable] public sealed class ArmorPieceRow { public string piece, id, name, lore; public long value; public int durability; }

    [Serializable] public sealed class ItemOption { public string id, name, lore; public int tier; public long value, durability; }

    [Serializable] public sealed class SlotRow { public string piece; public int chosen; public ItemOption[] options; }

    [Serializable] public sealed class ArmorReply
    {
        public string pantheon, champion;
        public long stake, cap, ticket;
        public bool paid;
        public ArmorPieceRow[] pieces;
        public SlotRow[] slots;
    }

    [Serializable] public sealed class ResultRow { public int place; public string wallet, champion, pantheon; public long payout; }

    [Serializable] public sealed class ResultReply { public string id, state; public long platformReserve; public ResultRow[] rows; }

    [Serializable] public sealed class StatSeat { public string wallet, champion; public int place; public long payout; }

    [Serializable] public sealed class StatMatch { public string id; public long pot, endedAt; public StatSeat mine; public StatSeat[] seats; }

    [Serializable] public sealed class StatsReply { public int matches, wins, podiums, bestPlace; public long totalWon, totalStaked; public StatMatch[] recent; }

    [Serializable] public sealed class LeaderRow { public int rank, wins, matches; public string name, country; public long totalWon; }

    [Serializable] public sealed class CountryTop { public int rank, wins, players; public string country; }

    [Serializable] public sealed class LeaderList { public LeaderRow[] rows; }

    [Serializable] public sealed class CountryTopList { public CountryTop[] rows; }

    [Serializable] public sealed class PlateRow { public string id, pantheon, name; public long price; }

    [Serializable] public sealed class PlateList { public PlateRow[] rows; }

    [Serializable] public sealed class CountryRow { public string code, name; }

    [Serializable] public sealed class CountryList { public CountryRow[] rows; }

    [Serializable] public sealed class ProfileReply { public string name, country; }

    [Serializable] public sealed class ShopRow { public string id, name; public long price; }

    [Serializable] public sealed class ShopList { public ShopRow[] rows; }

    [Serializable] public sealed class PantheonRow { public string pantheon; public int wins; }

    [Serializable] public sealed class PantheonList { public PantheonRow[] rows; }

    [Serializable] public sealed class MeReply
    {
        public string wallet, openMatchId, name, country,mode;
        public long balance;
        public int wins;
        public bool queued,openMatchAbandoned;
        public HistoryRow[] history;
    }

    [Serializable] public sealed class CurveReply { public int baseDurability,maxGain; public long midpoint; }

    [Serializable] public sealed class ConfigReply
    {
        public string rulesVersion, walletMode, cluster, treasury, mint, ledger, program;
        public string[] modes,difficulties;
        public long[] armorTiers;
        public int checkpointSeconds,altarSeconds,tickCap,negotiationSeconds,reconnectSeconds,maxLagMs,simulatedPairSeconds,reservedPairSeconds,botFillSeconds;
        public long altarTick;
        public long ticket, maxEntryStake, maxArmor;
        public int roomSize, fundingSeconds, preparationSeconds, combatEndSeconds, suddenDeathSeconds;
        public CurveReply curve;
    }

    [Serializable] public sealed class QuoteReply { public long stake, durability; public long[] pieceValues; }

    [Serializable] public sealed class PlayerRow
    {
        public string wallet, champion, pantheon,stakeReason;
        public bool bot,abandoned;
        public long stake;
        public bool paid, alive;
    }

    [Serializable] public sealed class MatchReply
    {
        public string id, state, mode, difficulty;
        public long now,phaseEndsAt;
        public PlayerRow[] players;
    }

    [Serializable] public sealed class ChainInfo
    {
        public string treasury,mint,cluster,program,room,matchKey,state,wire,signature;
        public int seat;
        public long until;
    }
    [Serializable] public sealed class ProofReply
    {
        public string status,reason,ledgerUrl,ticket,ticketUrl,settlement,settlementUrl,payout,payoutUrl,transferId;
        public bool anchored;
        public long pendingAmount;
    }
    [Serializable] public sealed class IntentReply { public long amount, ticket, stake, deadline; public string reference; public ChainInfo chain; }
    [Serializable] public sealed class PayReply { public string payment, state,signature; }
}
