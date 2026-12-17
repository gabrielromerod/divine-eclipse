namespace Divine.Persistence
{
    /// <summary>Catalog tables: what exists in the game. Filled from the code catalogs at every start.</summary>
    internal static class SchemaCatalog
    {
        public const string Tables = @"
CREATE TABLE IF NOT EXISTS catalog_champions (
    name TEXT PRIMARY KEY, pantheon TEXT NOT NULL, starter INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS catalog_armor (
    id TEXT PRIMARY KEY, pantheon TEXT NOT NULL, piece INTEGER NOT NULL, name TEXT NOT NULL, lore TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS catalog_plates (
    id TEXT PRIMARY KEY, pantheon TEXT NOT NULL, tier TEXT NOT NULL, name TEXT NOT NULL, price INTEGER NOT NULL);";
    }
}
