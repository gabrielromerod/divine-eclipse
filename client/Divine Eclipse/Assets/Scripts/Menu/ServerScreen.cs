using DivineEclipse.Net;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>Choose which computer runs the game server, then check that it answers.</summary>
    public sealed class ServerScreen : MenuScreen
    {
        protected override void Build()
        {
            Card.Add(Ui.Title("Divine Eclipse"));
            Card.Add(Ui.Body("Escribe la dirección del servidor. Para jugar con otras personas, usa la IP de la computadora que lo ejecuta, por ejemplo 192.168.1.20:5199."));
            var address = Ui.Input("Servidor", ServerAddress.Http);
            Card.Add(address);
            var connect = Ui.Action("Conectar");
            connect.clicked += () => Run(async () =>
            {
                ServerAddress.Http = address.value;
                address.value = ServerAddress.Http;
                connect.SetEnabled(false);
                try
                {
                    var rules = await Calls.Config();
                    // The server decides how players sign in: a real Devnet wallet or the simulated test bank.
                    if (rules.walletMode == "solana") Flow.Go(new WalletScreen(rules));
                    else Flow.Go(new LoginScreen(rules));
                }
                finally { connect.SetEnabled(true); }
            });
            Card.Add(connect);
        }
    }
}
