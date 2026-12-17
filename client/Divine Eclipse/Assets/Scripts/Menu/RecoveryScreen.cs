using DivineEclipse.Chain;
using UnityEngine;

namespace DivineEclipse.Menu
{
    /// <summary>Shows the new wallet's recovery phrase once, and asks the player to keep it before going on.</summary>
    public sealed class RecoveryScreen : MenuScreen
    {
        readonly string phrase;

        public RecoveryScreen(string phrase) { this.phrase = phrase; }

        protected override void Build()
        {
            Card.Add(Ui.Title("Guarda tu frase de recuperación"));
            Card.Add(Ui.Body("Estas 12 palabras son la única forma de recuperar tu billetera si cambias de computadora o pierdes la contraseña. Quien las tenga controla tus fondos. No las compartas."));
            var words = Ui.Words(phrase, 20, Ui.Gold, 12);
            words.selection.isSelectable = true;
            Card.Add(words);
            var copy = Ui.Action("Copiar la frase", false);
            copy.clicked += () => GUIUtility.systemCopyBuffer = phrase;
            Card.Add(copy);
            Card.Add(Ui.Quiet($"Tu dirección pública (puedes compartirla): {SolanaWallet.Address}"));
            var next = Ui.Action("Ya la guardé, continuar");
            next.clicked += () => Run(() => SolanaEntry.Enter(Flow));
            Card.Add(next);
        }
    }
}
