using System;
using UnityEngine;

namespace DivineEclipse.Experience
{
    public enum Adapter { Mock, Live }
    public enum Scenario
    {
        Normal, Unreachable, UpdateRequired, Maintenance, BadSignature, ExpiredChallenge,
        FaucetFailure, NeedsSol, QueueTimeout, ChampionTaken, PaymentRejected, PaymentExpired,
        Disconnect, Reconnected, ResumeExpired, Abandonment, Cancelled, Duplicate,
        SettlementDelayed, SettlementFailed
    }
    [CreateAssetMenu(menuName="Divine Eclipse/Game settings")]
    public sealed class GameSettings : ScriptableObject
    {
        public Adapter backend;
        public string address="http://localhost:5199";
        [Min(0)] public int delayMilliseconds=325;
        // Latency features. Each works alone and only when the server offers its side of it.
        public bool predictMovement=true,predictAbilities=true,adaptiveInterpolation=true,protocol2=true;
        public static GameSettings Load()
        {
            var asset=Resources.Load<GameSettings>("Journey/GameSettings");
            return asset ? Instantiate(asset) : CreateInstance<GameSettings>();
        }
    }

    [Serializable] public sealed class RuleSet
    {
        public string rulesVersion;
        [NonSerialized] public bool devnetWallet,devnetAvailable,serverOffersDevnet,anchors;
        [NonSerialized] public string difficulty="normal";
        [NonSerialized] public long[] armorTiers;
        public long ticket, maxEntryStake, maxArmor, faucet, drop, cache;
        public int roomSize, fundingSeconds, preparationSeconds, combatEndSeconds, suddenDeathSeconds;
        public int simulatedPairSeconds,reservedPairSeconds,botFillSeconds, reconnectSeconds, warningSeconds, relicAt, captureSeconds;
        public int altarSeconds, tickCap, negotiationSeconds, forgeSeconds, queueTimeout, issueSeconds, lifetimeSeconds;
        public int baseDurability,maxGain;
        public int waveSize,lootWaves,waveSeconds,designForgeSeconds,designAltarSeconds;
        [NonSerialized]public Arena.ProgressionRules encounters;
        [NonSerialized]public Arena.Climate terrain;
        [Serializable] sealed class EnvironmentRules
        {
            public Arena.Climate climate=new Arena.Climate();
            public Arena.ProgressionRules progression=new Arena.ProgressionRules();
        }
        public long midpoint;
        public string[] countries;
        public Net.ShopRow[] shop;
        [NonSerialized] public Net.PlateRow[] plates;
        public ObjectiveRule[] contracts;
        public int[] prizeWeights, armorWeights, potWeights;
        public long[] prizes;
        public static RuleSet Read()
        {
            var rules=JsonUtility.FromJson<RuleSet>(Resources.Load<TextAsset>("Journey/Rules").text);
            var environment=JsonUtility.FromJson<EnvironmentRules>(Resources.Load<TextAsset>("Journey/Simulation").text);
            rules.terrain=environment.climate;rules.encounters=environment.progression;
            return rules;
        }
    }
    [Serializable] public sealed class ObjectiveRule
    {
        public string kind;
        public long reward;
        public bool automatic;
    }
}
