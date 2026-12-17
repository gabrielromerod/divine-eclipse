using System;
using static DivineEclipse.Arena.Words;
using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>
    /// The arena practice mode's champion-selection layout, reused for a server match: the same grid of
    /// 16 portraits and the same details panel. Only the buttons change: the AI count is gone, "Enter"
    /// becomes the pick, and a champion another player locked is dimmed.
    /// </summary>
    public sealed class ChampionStage
    {
        static readonly string[] Regions = { "Greek", "Japanese", "Inca", "Egyptian" };

        public readonly VisualElement View;
        public readonly Button Enter, Keep;
        readonly PracticeCatalog catalog;
        readonly Action<string> choose;
        readonly Dictionary<string, Button> cards = new Dictionary<string, Button>();
        readonly Dictionary<string, Label> owners = new Dictionary<string, Label>();
        readonly KitRows rows;

        public ChampionStage(VisualTreeAsset layout, PracticeCatalog catalog, Action<string> choose)
        {
            this.catalog = catalog;
            this.choose = choose;
            View = layout.Instantiate();
            View.style.position = Position.Absolute;
            View.style.left = View.style.top = View.style.right = View.style.bottom = 0;
            var root = View.Q("practice");
            root.RemoveFromClassList("hidden");
            root.style.unityTextGenerator = TextGeneratorType.Standard;
            Hide(View.Q("game")); Hide(View.Q("modal"));
            Hide(View.Q(className: "ai-label")); Hide(View.Q(className: "switch")); Hide(View.Q(className: "touch"));
            Texts(root);
            root.Q("seal").generateVisualContent += Arena.UI.Compass.Emblem;
            var safe = root.Q("safe");
            var selection = root.Q("selection");
            safe.RegisterCallback<GeometryChangedEvent>(e =>
            {
                float k = Mathf.Min(e.newRect.width / 1280, e.newRect.height / 720);
                if (k > 0) selection.style.scale = new Scale(Vector3.one * k);
            });
            Enter = root.Q<Button>("enter");
            Enter.name = "draft-confirm";
            Enter.focusable = true;
            Keep = new Button { name = "draft-skip", text = T("draft.assigned"), focusable = true };
            Keep.style.width = 300; Keep.style.height = 44;
            root.Q(className: "heading").Add(Keep);
            MakeCards(root.Q("grid"));
            rows = new KitRows(root.Q("kit"));
        }

        static void Hide(VisualElement e) { if (e != null) e.style.display = DisplayStyle.None; }

        static void Texts(VisualElement root)
        {
            root.Q<Label>("practice-heading").text = T("draft.heading");
            root.Q<Label>("practice-select").text = T("draft.inspect");
            root.Q<Label>("practice-keyboard").text = T("draft.pantheons");
        }

        void MakeCards(VisualElement grid)
        {
            for (int region = 0; region < 4; region++)
            {
                var column = new VisualElement();
                column.AddToClassList("column");
                grid.Add(column);
                var realm = new Label(T("realm." + Regions[region]).ToUpperInvariant()) { pickingMode = PickingMode.Ignore };
                realm.AddToClassList("realm"); realm.AddToClassList("realm-" + region);
                column.Add(realm);
                foreach (var kit in catalog.settings.combat.roster.Where(c => c.region == region).OrderBy(c => c.role))
                {
                    string id = kit.id;
                    var card = new Button(() => choose(id)) { name = "choose-" + id, focusable = true };
                    card.AddToClassList("card");
                    var face = new VisualElement { pickingMode = PickingMode.Ignore };
                    face.AddToClassList("face");
                    face.style.backgroundImage = catalog.Champion(id).portrait;
                    card.Add(face);
                    var name = new Label(T("hero." + id)) { pickingMode = PickingMode.Ignore };
                    name.AddToClassList("card-name");
                    card.Add(name);
                    var owner = new Label { pickingMode = PickingMode.Ignore };
                    owner.style.position = Position.Absolute; owner.style.left = 4; owner.style.top = 4;
                    owner.style.fontSize = 14; owner.style.paddingLeft = owner.style.paddingRight = 5;
                    owner.style.backgroundColor = new Color(.05f, .08f, .16f, .95f);
                    owner.style.display = DisplayStyle.None;
                    card.Add(owner);
                    cards[id] = card; owners[id] = owner;
                    column.Add(card);
                }
            }
        }

        /// <summary>Marks the selected card and dims every champion whose pantheon another player locked.</summary>
        public void Update(IEnumerable<ChampionRow> champions, string selected)
        {
            foreach (var row in champions)
            {
                if (!cards.TryGetValue(row.champion, out var card)) continue;
                bool taken = !string.IsNullOrEmpty(row.takenBy);
                card.SetEnabled(!taken);
                card.style.opacity = taken ? .4f : 1f;
                card.EnableInClassList("selected", row.champion == selected);
                var owner = owners[row.champion];
                owner.style.display = taken || row.mine ? DisplayStyle.Flex : DisplayStyle.None;
                owner.text = taken ? T("draft.taken", row.takenBy.Length > 9 ? row.takenBy.Substring(0, 7) + "…" : row.takenBy) : T("draft.yours");
                owner.tooltip = row.takenBy ?? "";
                owner.style.color = taken ? new Color(.99f, .47f, .40f) : new Color(1f, .84f, .52f);
            }
        }

        public void Show(string id)
        {
            var tuning = catalog.settings.combat;
            var kit = Array.Find(tuning.roster, c => c.id == id);
            var art = catalog.Champion(id);
            var stats = tuning.Stats(kit.role);
            var root = View.Q("practice");
            root.Q("portrait").style.backgroundImage = art.portrait;
            root.Q<Label>("champion").text = T("hero." + id);
            root.Q<Label>("role").text = T("common.name",T("realm."+Regions[kit.region]),T("role."+kit.role)).ToUpperInvariant();
            root.Q<Label>("stats").text = T("practice.stats",stats.hp,stats.speed);
            root.Q<Label>("range").text = T("practice.range",stats.range);
            rows.Show(art, kit, stats);
            Enter.text = T("draft.confirm",T("hero."+id));
        }
    }
}
