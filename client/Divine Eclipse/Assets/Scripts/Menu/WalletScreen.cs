using DivineEclipse.Chain;
using DivineEclipse.Net;

namespace DivineEclipse.Menu
{
    /// <summary>
    /// The way in when the server runs on real wallets. The player's own wallet app (Phantom or any
    /// Solana wallet) holds the key and approves every signature; the game never creates or keeps a wallet.
    /// </summary>
    public sealed class WalletScreen : MenuScreen
    {
        readonly ConfigReply rules;

        public WalletScreen(ConfigReply rules) { this.rules = rules; }

        protected override void Build()
        {
            Card.Add(Ui.Title("Conecta tu billetera"));
            Card.Add(Ui.Quiet($"Servidor conectado · red {rules.cluster} (monedas de prueba) · reglas {rules.rulesVersion}"));
            Card.Add(Ui.Body("Entras con tu billetera Phantom (o cualquier billetera de Solana). La clave se queda en esa app: este juego solo recibe tu dirección y tú apruebas cada pago."));
            if (SolanaWallet.PhoneAppsAvailable) BuildConnect(); else Card.Add(Ui.Quiet("Phantom se conecta desde el celular. En la computadora prueba con un servidor en modo simulado."));
            var back = Ui.Action("Cambiar servidor", false);
            back.clicked += () => Flow.Go(new ServerScreen());
            Card.Add(back);
        }

        void BuildConnect()
        {
            Card.Add(Ui.Quiet("Antes: abre Phantom, activa el modo de pruebas y elige Solana Devnet."));
            var connect = Ui.Action("Conectar con Phantom");
            connect.clicked += () => Run(async () =>
            {
                Message.text = "Abriendo tu billetera… aprueba la conexión en Phantom.";
                await SolanaWallet.ConnectPhoneApp();
                await SolanaEntry.Enter(Flow);
            });
            Card.Add(connect);
        }
    }
}
