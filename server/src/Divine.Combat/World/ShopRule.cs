#nullable enable
using System;
using Divine.Core;

namespace Divine.Combat
{
    /// <summary>Armor is sold at villages and sanctuaries only. One rule for the socket and the HTTP route.</summary>
    public static class ShopRule
    {
        public static bool IsAtShop(CombatHub hub, string matchId, string wallet)
        {
            MatchCombat? fight = hub.Of(matchId);
            int unit = fight?.IndexOf(wallet) ?? -1;
            return fight != null && unit >= 0 && fight.Game.Units[unit].Alive && fight.World.Map.NearShop(fight.Game.Units[unit].position);
        }

        /// <summary>Refuses with NOT_AT_SHOP when the champion is in the arena and away from every shop.</summary>
        public static void Require(CombatHub hub, string matchId, string wallet)
        {
            MatchCombat? fight = hub.Of(matchId);
            if (fight == null || fight.IndexOf(wallet) < 0) return;
            if (!IsAtShop(hub, matchId, wallet)) throw new InvalidOperationException("NOT_AT_SHOP");
        }
    }
}
