using System.Linq;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>First time with this wallet: the name other players see and the player's country.</summary>
    public sealed class NicknameScreen : MenuScreen
    {
        DropdownField country;
        CountryRow[] countries = new CountryRow[0];

        protected override void Build()
        {
            Card.Add(Ui.Title("Elige tu nombre"));
            Card.Add(Ui.Body("Es el apodo que verán los demás jugadores (2 a 20 letras). Podrás cambiarlo después en tu perfil."));
            var nick = Ui.Input("Apodo", "");
            Card.Add(nick);
            country = new DropdownField("País", new System.Collections.Generic.List<string> { "Cargando…" }, 0);
            country.labelElement.style.color = Ui.Muted;
            Card.Add(country);
            var save = Ui.Action("Guardar y entrar");
            save.clicked += () => Run(async () =>
            {
                string name = nick.value.Trim();
                if (name.Length < 2) throw new System.Exception("Escribe un apodo de al menos 2 letras.");
                if (countries.Length == 0 || country.index < 0) throw new System.Exception("Espera a que cargue la lista de países.");
                await Calls.SaveProfile(name, countries[country.index].code);
                Flow.Go(new HomeScreen());
            });
            Card.Add(save);
            Run(Load);
        }

        async Awaitable Load()
        {
            countries = await Calls.Countries();
            if (!Open) return;
            country.choices = countries.Select(c => c.name).ToList();
            country.index = 0;
        }
    }
}
