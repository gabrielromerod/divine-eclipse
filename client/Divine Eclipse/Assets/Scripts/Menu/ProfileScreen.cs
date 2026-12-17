using System.Linq;
using System.Text;
using DivineEclipse.Net;
using UnityEngine;

namespace DivineEclipse.Menu
{
    /// <summary>The player's record: totals, recent matches and which pantheons win the most.</summary>
    public sealed class ProfileScreen : MenuScreen
    {
        CountryRow[] countries = new CountryRow[0];

        protected override void Build()
        {
            Card.Add(Ui.Title("Mi perfil"));
            var totals = Ui.Body("Cargando…");
            Card.Add(totals);
            Card.Add(Ui.Quiet("Últimas partidas"));
            var recent = Ui.Quiet("");
            Card.Add(recent);
            Card.Add(Ui.Quiet("Victorias por panteón (todos los jugadores)"));
            var ranking = Ui.Quiet("");
            Card.Add(ranking);
            Card.Add(Ui.Quiet("Cambiar mis datos"));
            var nick = Ui.Input("Apodo", "");
            Card.Add(nick);
            var country = new UnityEngine.UIElements.DropdownField("País", new System.Collections.Generic.List<string> { "Cargando…" }, 0);
            country.labelElement.style.color = Ui.Muted;
            Card.Add(country);
            var save = Ui.Action("Guardar cambios");
            save.clicked += () => Run(async () =>
            {
                if (nick.value.Trim().Length < 2) throw new System.Exception("El apodo necesita al menos 2 letras.");
                await Calls.SaveProfile(nick.value, countries[country.index].code);
                Flow.Go(new ProfileScreen());
            });
            Card.Add(save);
            Run(async () =>
            {
                countries = await Calls.Countries();
                var me = await Calls.Me();
                if (!Open) return;
                country.choices = countries.Select(c => c.name).ToList();
                country.index = System.Math.Max(0, System.Array.FindIndex(countries, c => c.code == me.country));
                nick.value = me.name ?? "";
            });
            var back = Ui.Action("Volver", false);
            back.clicked += () => Flow.Go(new HomeScreen());
            Card.Add(back);
            Run(() => Load(totals, recent, ranking));
        }

        async Awaitable Load(UnityEngine.UIElements.Label totals, UnityEngine.UIElements.Label recent, UnityEngine.UIElements.Label ranking)
        {
            var me = await Calls.Me();
            var board = await Calls.Rankings();
            if (!Open) return;
            var played = (me.history ?? new HistoryRow[0]).Where(h => h.place > 0).ToList();
            long paid = played.Sum(h => h.payout);
            string who = string.IsNullOrEmpty(me.name) ? me.wallet : $"{me.name} ({me.country})";
            totals.text = $"{who}\nBilletera: {me.wallet}\nSaldo: {Usdc.Show(me.balance)}\nPartidas: {played.Count}   Victorias: {me.wins}\n" +
                          $"Mejor puesto: {(played.Count == 0 ? "—" : played.Min(h => h.place).ToString())}\n" +
                          $"Total cobrado: {Usdc.Show(paid)}\nCobro medio: {Usdc.Show(played.Count == 0 ? 0 : paid / played.Count)}";

            var lines = new StringBuilder();
            foreach (var h in played.Take(8)) lines.AppendLine($"{h.id}: puesto {h.place}, cobraste {Usdc.Show(h.payout)}");
            recent.text = lines.Length > 0 ? lines.ToString() : "Aún no has terminado partidas.";

            lines.Clear();
            foreach (var row in board.OrderByDescending(r => r.wins)) lines.AppendLine($"{row.pantheon}: {row.wins}");
            ranking.text = lines.Length > 0 ? lines.ToString() : "Todavía no hay victorias registradas.";
        }
    }
}
