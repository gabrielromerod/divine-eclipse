using UnityEngine;

namespace DivineEclipse.Menu
{
    /// <summary>The navy and gold palette the practice screens use, so the armor screen looks like the rest of the game.</summary>
    public static class ArmorTheme
    {
        public static readonly Color Ink = new Color32(0x11, 0x17, 0x2A, 255);
        public static readonly Color Edge = new Color32(0x59, 0x67, 0x88, 255);
        public static readonly Color Ivory = new Color32(0xF8, 0xF5, 0xED, 255);
        public static readonly Color Muted = new Color32(0xD2, 0xDC, 0xF2, 255);
        public static readonly Color Gold = new Color32(0xFF, 0xD6, 0x84, 255);
        public static readonly Color Danger = new Color32(0xFC, 0x79, 0x66, 255);
        public static readonly Color Good = new Color32(0x13, 0x70, 0x5F, 255);

        /// <summary>The stripe color of each pantheon on its armor cards.</summary>
        public static Color Stripe(string pantheon) => pantheon switch
        {
            "Greek" => new Color32(0x6F, 0xA8, 0xFF, 255),
            "Egyptian" => new Color32(0xFF, 0xD6, 0x84, 255),
            "Japanese" => new Color32(0xFC, 0x79, 0x66, 255),
            "Inca" => new Color32(0x5F, 0xD0, 0xA0, 255),
            _ => new Color32(0x59, 0x67, 0x88, 255),
        };

        public static string PantheonName(string pantheon) => pantheon switch
        {
            "Greek" => "Panteón griego", "Egyptian" => "Panteón egipcio", "Japanese" => "Panteón japonés", "Inca" => "Panteón inca", _ => pantheon,
        };

        public static string PieceName(string piece) => piece switch { "Head" => "Cabeza", "Torso" => "Torso", "Legs" => "Piernas", _ => piece };
    }
}
