using DivineEclipse.Arena;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>
    /// Lets the menu reach what the arena already has, without moving it: the champion catalog
    /// (portraits, icons, combat numbers) and the arena's champion-selection layout. The asset is
    /// Resources/CatalogLink and points at those same files, so the menu and the practice mode look alike.
    /// </summary>
    public sealed class CatalogLink : ScriptableObject
    {
        public PracticeCatalog catalog;
        public VisualTreeAsset selectionLayout;

        public static CatalogLink Load() => Resources.Load<CatalogLink>("CatalogLink");
    }
}
