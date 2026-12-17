using DivineEclipse.Chain;
using DivineEclipse.Net;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>
    /// The way in when the server runs on real wallets. A computer with a saved wallet unlocks it;
    /// a new one creates a wallet or restores one from its recovery phrase.
    /// </summary>
    public sealed class WalletScreen : MenuScreen
    {
        readonly ConfigReply rules;
        bool confirmForget;

        public WalletScreen(ConfigReply rules) { this.rules = rules; }

        protected override void Build()
        {
            Card.Add(Ui.Title("Tu billetera de Solana"));
            Card.Add(Ui.Quiet($"Servidor conectado · red {rules.cluster} (monedas de prueba) · reglas {rules.rulesVersion}"));
            BuildPhoneApp();
            Card.Add(Ui.Quiet(SolanaWallet.PhoneAppsAvailable ? "O usa una billetera de prueba guardada en este equipo:" : "En la computadora, usa la billetera de pruebas:"));
            if (SolanaWallet.HasSavedWallet) BuildUnlock(); else BuildCreate();
            var back = Ui.Action("Cambiar servidor", false);
            back.clicked += () => Flow.Go(new ServerScreen());
            Card.Add(back);
        }

        void BuildPhoneApp()
        {
            Card.Add(Ui.Body("Conecta tu billetera Phantom: la clave se queda en tu app y tú apruebas cada pago."));
            var connect = Ui.Action("Conectar con Phantom");
            connect.clicked += () => Run(async () =>
            {
                await SolanaWallet.ConnectPhoneApp();
                await SolanaEntry.Enter(Flow);
            });
            Card.Add(connect);
        }

        void BuildUnlock()
        {
            Card.Add(Ui.Body("Hay una billetera guardada en este equipo. Escribe su contraseña para entrar."));
            var password = Secret("Contraseña local");
            var unlock = Ui.Action("Desbloquear y entrar");
            unlock.clicked += () => Run(async () =>
            {
                await SolanaWallet.Unlock(password.value);
                await SolanaEntry.Enter(Flow);
            });
            Card.Add(unlock);
            var other = Ui.Action("Usar otra billetera", false);
            other.clicked += () =>
            {
                if (!confirmForget)
                {
                    confirmForget = true;
                    other.text = "Confirmar: se borra de este equipo (solo vuelve con su frase)";
                    return;
                }
                SolanaWallet.Forget();
                Flow.Go(new WalletScreen(rules));
            };
            Card.Add(other);
        }

        void BuildCreate()
        {
            Card.Add(Ui.Body("Primera vez en este equipo. Crea tu billetera: se guarda aquí, cifrada con una contraseña que solo tú sabes. La clave nunca sale de este equipo."));
            var password = Secret("Contraseña local (mínimo 6)");
            var again = Secret("Repite la contraseña");
            var create = Ui.Action("Crear mi billetera");
            create.clicked += () => Run(async () =>
            {
                if (password.value != again.value) throw new System.Exception("Las contraseñas no coinciden.");
                string phrase = await SolanaWallet.Create(password.value);
                Flow.Go(new RecoveryScreen(phrase));
            });
            Card.Add(create);

            Card.Add(Ui.Quiet("¿Ya tienes una billetera de este juego? Restáurala con su frase de 12 palabras y la contraseña de arriba."));
            var phrase12 = Ui.Input("Frase de recuperación", "");
            Card.Add(phrase12);
            var import = Ui.Action("Restaurar mi billetera", false);
            import.clicked += () => Run(async () =>
            {
                if (password.value != again.value) throw new System.Exception("Las contraseñas no coinciden.");
                await SolanaWallet.Import(phrase12.value, password.value);
                await SolanaEntry.Enter(Flow);
            });
            Card.Add(import);
        }

        TextField Secret(string label)
        {
            var field = Ui.Input(label, "");
            field.isPasswordField = true;
            Card.Add(field);
            return field;
        }
    }
}
