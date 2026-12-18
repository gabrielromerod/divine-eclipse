using System;
using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Experience;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;
using static DivineEclipse.Experience.JourneySurface;

namespace DivineEclipse.Menu
{
    /// <summary>A lobby stage built from the same practice roster and kit data.</summary>
    public sealed class ChampionStage
    {
        static readonly string[] Regions = { "Greek", "Japanese", "Inca", "Egyptian" };
        // Seal indexes follow the graphic atlas, not the world compass.
        static readonly int[] Glyph = { 0, 2, 3, 1 };
        public readonly VisualElement View, Header;
        public readonly Button Enter, Keep;
        readonly PracticeCatalog catalog;
        readonly JourneySurface screen;
        readonly Dictionary<string, Button> cards = new Dictionary<string, Button>();
        readonly Dictionary<string, Label> owners = new Dictionary<string, Label>();
        readonly KitRows rows;
        readonly Label role, name, stats, range;
        readonly VisualElement portrait, emblem, sunrise;
        string selected;

        public ChampionStage(JourneySurface ui, VisualElement parent, ChampionRow[] choices,
                             Action cancel, Action<string> choose, Action<string> confirm)
        {
            screen = ui;
            catalog = CatalogLink.Load().catalog;
            View = Box(parent, "fill draft-hall");
            var light = Box(View, "draft-shrine");
            sunrise = Picture(light, ui.Art.Image("Umbral"), "draft-sun fit");
            var orbit = new Seal(4, new Color32(244, 206, 128, 180));
            orbit.AddToClassList("draft-orbit");
            light.Add(orbit);
            portrait = Box(light, "draft-figure fit");
            ui.RegisterTick(time => {
                orbit.style.rotate = new Rotate(Angle.Degrees(time * 2.7f));
                sunrise.style.opacity = .72f + .14f * Mathf.Sin(time * 1.3f);
            });

            var lineup = Box(View, "draft-roll");
            var heading = Box(lineup, "row");
            ui.ButtonAt(heading, "go.back", T("go.back"), cancel, "compact outline");
            LabelAt(heading, T("screen.Draft"), "display gap grow");
            var grid = Box(lineup, "row draft-grid grow");
            MakeCards(grid, choices, choose);
            LabelAt(lineup, T("draft.pantheons"), "small copy quiet");
            Keep = ui.ButtonAt(lineup, "draft-skip", T("draft.assigned"), () => confirm(null), "outline space");

            var details = Box(View, "draft-details");
            Header = Box(details, "row between");
            emblem = Box(Header, "draft-emblem");
            role = LabelAt(Header, "", "strong grow gap");
            name = LabelAt(details, "", "display draft-name");
            stats = LabelAt(details, "", "small quiet");
            range = LabelAt(details, "", "small quiet");
            var kit = Box(details, "grow draft-kit");
            rows = new KitRows(kit);
            Enter = ui.ButtonAt(details, "draft-confirm", "", () => confirm(selected), "primary");
        }

        void MakeCards(VisualElement grid, ChampionRow[] choices, Action<string> choose)
        {
            var offered = new HashSet<string>(choices.Select(row => row.champion));
            for (int region = 0; region < Regions.Length; region++)
            {
                var kits = catalog.settings.combat.roster
                    .Where(c => c.region == region && offered.Contains(c.id)).OrderBy(c => c.role).ToList();
                if (kits.Count == 0) continue;
                var column = Box(grid, "draft-column half");
                var tint = RealmColor(region);
                LabelAt(column, T("realm." + Regions[region]), "draft-heading strong center").style.color = tint;
                foreach (var kit in kits)
                {
                    string id = kit.id;
                    var card = screen.ButtonAt(column, "choose-" + id, "", () => choose(id), "draft-card half");
                    Picture(card, catalog.Champion(id).portrait, "fill cover");
                    LabelAt(card, T("hero." + id), "draft-label strong");
                    var owner = LabelAt(card, "", "draft-owner");
                    cards[id] = card;
                    owners[id] = owner;
                }
            }
        }

        public void Update(IEnumerable<ChampionRow> champions, string hero)
        {
            foreach (var row in champions)
            {
                if (!cards.TryGetValue(row.champion, out var card)) continue;
                bool taken = !string.IsNullOrEmpty(row.takenBy) && row.takenBy != screen.App.Account.wallet;
                card.SetEnabled(!taken);
                card.EnableInClassList("picked", row.champion == hero);
                var owner = owners[row.champion];
                owner.style.display = taken || row.mine ? DisplayStyle.Flex : DisplayStyle.None;
                owner.text = taken ? T("draft.taken", row.takenBy.Length > 7 ? row.takenBy.Substring(0, 6) + "…" : row.takenBy) : T("draft.yours");
                owner.tooltip = row.takenBy ?? "";
                owner.style.color = taken ? new Color(1f, .61f, .54f) : new Color(1f, .84f, .52f);
            }
        }

        public void Show(string id)
        {
            var tuning = catalog.settings.combat;
            var kit = Array.Find(tuning.roster, c => c.id == id);
            var art = catalog.Champion(id);
            var values = tuning.Stats(kit.role);
            selected = id;
            string key = "Invocation_" + id;
            portrait.style.backgroundImage = screen.Art.Image(key) ?? Resources.Load<Texture2D>("Journey/Champions/" + key) ?? art.portrait;
            var tint = RealmColor(kit.region);
            sunrise.style.unityBackgroundImageTintColor = tint;
            role.text = T("common.name", T("realm." + Regions[kit.region]), T("role." + kit.role));
            role.style.color = tint;
            emblem.Clear();
            var seal = new Seal(Glyph[kit.region], tint);
            seal.AddToClassList("fill");
            emblem.Add(seal);
            name.text = T("hero." + id);
            stats.text = T("practice.stats", values.hp, values.speed);
            range.text = T("practice.range", values.range);
            rows.Show(art, kit, values);
            Enter.text = T("draft.confirm", T("hero." + id));
        }
    }
}
