using UnityEngine;

namespace DivineEclipse.Arena
{
    // One color per thing, used by the minimap and by the objects in the 3D world so they always match.
    public static class MapPalette
    {
        public static readonly Color Gold = new Color32(255, 214, 64, 255);     // free money or armor: loot and armor caches
        public static readonly Color Green = new Color32(110, 240, 150, 255);   // sanctuary: secure loot, buy armor
        public static readonly Color Pink = new Color32(255, 140, 200, 255);    // village: buy armor
        public static readonly Color Purple = new Color32(190, 120, 255, 255);  // altar: earns while you stand on it
        public static readonly Color Orange = new Color32(255, 160, 60, 255);   // lost relic contract point
        public static readonly Color Red = new Color32(255, 80, 80, 255);       // central relic and rival champions
        public static readonly Color Ally = new Color32(90, 220, 255, 255);     // allied champion
        public static readonly Color Creature = new Color32(185, 195, 205, 255);// camps, buffs and bosses
    }
}
