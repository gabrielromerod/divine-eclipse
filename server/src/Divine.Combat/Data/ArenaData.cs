using System;
using System.IO;
using System.Text.Json;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>The arena layout and combat numbers exported from the Unity project.</summary>
    public sealed class ArenaData
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            IncludeFields = true,
            PropertyNameCaseInsensitive = true,
        };

        public NavigationGrid Grid { get; private set; }
        public ArenaMap Map { get; private set; }
        public CombatTuning Tuning { get; private set; }
        public Climate Climate { get; private set; }
        public ProgressionRules Progression { get; private set; }

        public static ArenaData Load(string directory = null)
        {
            string dir = directory ?? Path.Combine(AppContext.BaseDirectory, "data");
            return new ArenaData
            {
                Grid = new NavigationGrid(dir),
                Map = Read<ArenaMap>(dir, "layout"),
                Tuning = Read<CombatTuning>(dir, "combat"),
                Climate = Read<Climate>(dir, "climate"),
                Progression = Read<ProgressionRules>(dir, "progression"),
            };
        }

        private static T Read<T>(string dir, string name) =>
            JsonSerializer.Deserialize<T>(File.ReadAllText(Path.Combine(dir, name + ".json")), Options);
    }
}
