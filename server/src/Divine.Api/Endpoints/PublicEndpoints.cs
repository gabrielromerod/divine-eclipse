using Divine.Core;
using Divine.Api.Composition;

namespace Divine.Api.Endpoints
{
    /// <summary>Rules and rankings anyone may read.</summary>
    public static class PublicEndpoints
    {
        public const string RulesVersion = "2026-12-17-online";

        public static void MapPublic(this IEndpointRouteBuilder app)
        {
            app.MapGet("/config", (Divine.Api.Composition.ChainGate gate, IConfiguration config, MatchDirector director) => Results.Ok(new
            {
                // "solana" means players sign in and pay with a real Devnet wallet; "simulated" is the test bank.
                walletMode = "simulated",
                modes = gate.Chain == null ? new[] { "simulated" } : new[] { "simulated", "solana" },
                treasury = gate.Chain?.Treasury, mint = gate.Chain?.Mint,
                cluster = gate.Chain?.Cluster,
                ledger=config["Ledger"]=="magicblock"?"magicblock":"local",
                program=gate.Receipts?Chain.DevnetBridge.ProgramId:"",
                checkpointSeconds=CheckpointLog.EverySeconds,
                rulesVersion = RulesVersion,
                ticket = Usdc.Ticket,
                altarSeconds = ContractRules.AltarSeconds,
                altarTick = ContractRules.AltarTick,
                tickCap = ContractRules.AltarMaxTicks,
                negotiationSeconds = ContractRules.SplitSeconds,
                reconnectSeconds = SeatConnections.Grace,
                maxLagMs = Divine.Combat.AimHistory.LimitMs,
                difficulties = new[] { "easy", "normal", "hard" },
                armorTiers = ArmorTiers.Values,
                maxEntryStake = Usdc.MaxEntryStake,
                maxArmor = Usdc.MaxArmor,
                curve = new { baseDurability = ArmorCurve.BaseDurability, maxGain = ArmorCurve.MaxGain, midpoint = ArmorCurve.Midpoint },
                roomSize = MatchDirector.RoomSize,
                simulatedPairSeconds = director.SimulatedPair ? director.PairWaitSeconds : 0,
                reservedPairSeconds = director.RepeatDevPair ? director.PairWaitSeconds : 0,
                botFillSeconds = config.GetValue<int>("BotFillSeconds"),
                fundingSeconds = config.Sign(),
                receiptGraceSeconds = config.Grace(),
                preparationSeconds = MatchTiming.PreparationSeconds,
                combatEndSeconds = MatchTiming.CombatEndSeconds,
                suddenDeathSeconds = MatchTiming.SuddenDeathSeconds,
            }));

            app.MapGet("/stake-quote", (long amount) =>
            {
                if (amount < 0 || amount > Usdc.MaxEntryStake) throw new ArgumentOutOfRangeException(nameof(amount));
                return Results.Ok(new
                {
                    stake = amount,
                    durability = ArmorCurve.Durability(amount),
                    pieceValues = ArmorCurve.PieceValues(amount),
                    maxEntryStake = Usdc.MaxEntryStake,
                    maxArmor = Usdc.MaxArmor,
                });
            });

            app.MapGet("/countries", () => Results.Ok(Countries.All.Select(c => new { code = c.Key, name = c.Value })));

            // What can be bought at a shop. Prices are integer USDC base units.
            app.MapGet("/shop", () => Results.Ok(Shop.Items.Select(i => new { id = i.Id, name = i.Name, price = i.Price })));

            app.MapGet("/rankings/pantheons", (IProfileStore profiles) =>
                Results.Ok(profiles.PantheonWins().Select(p => new { pantheon = p.Key, wins = p.Value })));
        }
    }
}
