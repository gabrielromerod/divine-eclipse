using System.Linq;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>
    /// Sign in with the simulated wallet and complete the player's profile: a nickname and a country.
    /// The wallet name is the player's identity for now; the Solana wallet replaces it later.
    /// </summary>
    public sealed class LoginScreen : MenuScreen
    {
        readonly ConfigReply rules;
        DropdownField country;
        CountryRow[] countries = new CountryRow[0];

        public LoginScreen(ConfigReply rules) { this.rules = rules; }

        protected override void Build()
        {
            Card.Add(Ui.Title("Entrar"));
            Card.Add(Ui.Quiet($"Servidor conectado · reglas {rules.rulesVersion} · partidas de {rules.roomSize} jugadores"));
            Card.Add(Ui.Body("Billetera de prueba (tu identidad). Más adelante aquí se conectará tu billetera de Solana."));
            string saved = Session.LastWallet;
            var wallet = Ui.Input("Billetera", saved.Length > 0 ? saved : "jugador1");
            Card.Add(wallet);
            Card.Add(Ui.Quiet("Apodo que verán los demás (2 a 20 letras). Si ya tienes uno, déjalo vacío."));
            var nick = Ui.Input("Apodo", "");
            Card.Add(nick);
            country = new DropdownField("País", new System.Collections.Generic.List<string> { "Cargando…" }, 0);
            Card.Add(country);

            var enter = Ui.Action("Entrar");
            enter.clicked += () => Run(async () =>
            {
                await Session.Login(wallet.value);
                var me = await Calls.Me();
                bool firstTime = string.IsNullOrEmpty(me.name);
                string name = nick.value.Trim();
                if (firstTime && name.Length < 2) throw new System.Exception("Escribe un apodo de al menos 2 letras.");
                if (name.Length >= 2 || firstTime)
                {
                    var chosen = countries.Length > 0 && country.index >= 0 ? countries[country.index].code : me.country;
                    await Calls.SaveProfile(name.Length >= 2 ? name : me.name, chosen);
                }
                Flow.Go(new HomeScreen());
            });
            Card.Add(enter);
            var back = Ui.Action("Cambiar servidor", false);
            back.clicked += () => Flow.Go(new ServerScreen());
            Card.Add(back);
            Run(LoadCountries);
        }

        async Awaitable LoadCountries()
        {
            countries = await Calls.Countries();
            if (!Open) return;
            country.choices = countries.Select(c => c.name).ToList();
            country.index = 0;
        }
    }
}
