using DivineEclipse.Arena;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>
    /// Pick one of the 16 champions before paying, on the same screen practice mode uses. A pantheon
    /// another player locked is unavailable. Anyone who skips keeps the champion the server assigned.
    /// </summary>
    public sealed class ChampionScreen : MenuScreen
    {
        readonly string matchId;
        ChampionStage stage;
        ChampionsReply view;
        string selected;

        public ChampionScreen(string matchId) { this.matchId = matchId; }

        protected override void Build()
        {
            // This screen takes the whole window, so the usual card becomes an invisible full-size frame.
            var s = Card.style;
            s.position = Position.Absolute; s.left = s.top = s.right = s.bottom = 0;
            s.width = Length.Percent(100); s.maxWidth = Length.Percent(100);
            s.backgroundColor = Color.clear;
            s.paddingTop = s.paddingBottom = s.paddingLeft = s.paddingRight = 0;
            s.borderTopWidth = s.borderBottomWidth = s.borderLeftWidth = s.borderRightWidth = 0;
            Message.style.position = Position.Absolute;
            Message.style.bottom = 6; Message.style.left = 0; Message.style.right = 0;
            Message.style.unityTextAlign = TextAnchor.MiddleCenter;

            var link = CatalogLink.Load();
            stage = new ChampionStage(link.selectionLayout, link.catalog, Choose);
            Card.Add(stage.View);
            stage.Enter.SetEnabled(false);
            stage.Enter.clicked += () => Run(async () =>
            {
                await Calls.Pick(matchId, selected);
                Flow.Go(new PaymentScreen(matchId));
            });
            stage.Keep.clicked += () => Flow.Go(new PaymentScreen(matchId));
            Run(Follow);
        }

        void Choose(string id)
        {
            selected = id;
            stage.Show(id);
            stage.Enter.SetEnabled(true);
            stage.Update(view.champions, selected);
        }

        async Awaitable Follow()
        {
            while (Open)
            {
                view = await Calls.Champions(matchId);
                if (!Open) return;
                if (!view.open || view.mine.locked) { Flow.Go(new PaymentScreen(matchId)); return; }
                if (selected == null) { selected = view.mine.champion; stage.Show(selected); }
                stage.Update(view.champions, selected);
                await Awaitable.WaitForSecondsAsync(1f);
            }
        }
    }
}
