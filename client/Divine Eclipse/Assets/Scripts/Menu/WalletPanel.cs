using System;
using DivineEclipse.Chain;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>The connected Solana wallet on the home screen: address, Devnet balances and the way to get test funds.</summary>
    public static class WalletPanel
    {
        public static void AddTo(VisualElement card, Action<Func<Awaitable>> run)
        {
            card.Add(Ui.Body("Billetera de Solana (Devnet)"));
            var address = Ui.Quiet(SolanaWallet.Address);
            address.selection.isSelectable = true;
            card.Add(address);
            var balances = Ui.Quiet("Saldos: consultando…");
            card.Add(balances);
            card.Add(Ui.Quiet("Para jugar necesitas SOL de prueba (comisiones) y USDC de prueba. Los botones copian tu dirección y abren el grifo en el navegador: pégala allí, elige Devnet y pide las monedas. Luego pulsa Actualizar saldos."));

            var copy = Ui.Action("Copiar mi dirección", false);
            copy.clicked += () => GUIUtility.systemCopyBuffer = SolanaWallet.Address;
            var sol = Ui.Action("Conseguir SOL de prueba (abre el navegador)", false);
            sol.clicked += () => Faucet("https://faucet.solana.com");
            var usdc = Ui.Action("Conseguir USDC de prueba (abre el navegador)", false);
            usdc.clicked += () => Faucet("https://faucet.circle.com");
            var refresh = Ui.Action("Actualizar saldos", false);
            refresh.clicked += () => run(() => Show(balances));
            var phrase = Ui.Quiet("");
            var backup = Ui.Action("Mostrar frase de recuperación", false);
            backup.clicked += () => phrase.text = phrase.text.Length == 0
                ? "Guárdala en un lugar seguro y no la compartas:\n" + SolanaWallet.RecoveryPhrase : "";
            card.Add(copy); card.Add(sol); card.Add(usdc); card.Add(refresh);
            // A phone app keeps its own recovery phrase; the game never has it.
            if (!SolanaWallet.External) { card.Add(backup); card.Add(phrase); }
            run(() => Show(balances));
        }

        /// <summary>Devnet closed its in-game faucet, so test coins come from a website. The address is copied first.</summary>
        static void Faucet(string url)
        {
            GUIUtility.systemCopyBuffer = SolanaWallet.Address;
            Application.OpenURL(url);
        }

        static async Awaitable Show(Label balances)
        {
            double sol = await ChainBalances.Sol();
            long usdc = await ChainBalances.Usdc();
            balances.text = $"Saldos en Devnet: {sol:0.####} SOL · {Usdc.Show(usdc)}";
        }
    }
}
