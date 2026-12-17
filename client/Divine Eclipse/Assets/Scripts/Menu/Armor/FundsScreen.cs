using DivineEclipse.Chain;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>Where your money is: balances, your address, and how to get Devnet test coins.</summary>
    public sealed class FundsScreen : MenuScreen
    {
        protected override void Build()
        {
            Card.style.width = 640; Card.style.backgroundColor = ArmorTheme.Ink;
            Card.Add(Ui.Words("Mis fondos", 28, ArmorTheme.Gold, 6, FontStyle.Bold));
            Card.Add(Ui.Words("Cargando…", 15, ArmorTheme.Muted, 0));
            Run(Load);
        }

        async Awaitable Load()
        {
            MeReply me = await Calls.Me();
            ConfigReply config = await Calls.Config();
            bool real = Session.RealWallet;
            double sol = real ? await ChainBalances.Sol() : 0;
            long usdc = real ? await ChainBalances.Usdc() : me.balance;
            if (!Open) return;
            Card.Clear();
            Card.Add(Ui.Words("Mis fondos", 28, ArmorTheme.Gold, 6, FontStyle.Bold));
            Card.Add(Ui.Words(real ? "Tu billetera Phantom en Solana Devnet" : "Billetera simulada del servidor", 15, ArmorTheme.Muted, 12));

            var tiles = new VisualElement(); tiles.style.flexDirection = FlexDirection.Row; tiles.style.marginBottom = 12;
            tiles.Add(Rows.Tile(Usdc.Show(usdc), "USDC de prueba"));
            if (real) tiles.Add(Rows.Tile(sol.ToString("0.###"), "SOL (comisiones)"));
            Card.Add(tiles);
            Card.Add(Ui.Words($"Una partida cuesta {Usdc.Show(config.ticket)} de entrada más tu apuesta de armadura (hasta {Usdc.Show(config.maxEntryStake)}).", 15, ArmorTheme.Ivory, 12));

            if (real) AddRealTools();
            else Card.Add(Faucet());
            var back = Ui.Action("Volver", false);
            back.clicked += () => Flow.Go(new HomeScreen());
            Card.Add(back); Card.Add(Message);
        }

        void AddRealTools()
        {
            var address = Ui.Words(SolanaWallet.Address, 13, ArmorTheme.Muted, 8);
            address.selection.isSelectable = true;
            Card.Add(address);
            Card.Add(Tool("Copiar mi dirección", () => GUIUtility.systemCopyBuffer = SolanaWallet.Address));
            Card.Add(Tool("Conseguir SOL de prueba", () => Browse("https://faucet.solana.com")));
            Card.Add(Tool("Conseguir USDC de prueba", () => Browse("https://faucet.circle.com")));
            Card.Add(Tool("Actualizar saldos", () => Flow.Go(new FundsScreen())));
        }

        Button Faucet()
        {
            var b = Tool("Pedir 20 USDC de prueba", () => Run(async () => { await Calls.Faucet(); Flow.Go(new FundsScreen()); }));
            b.style.backgroundColor = ArmorTheme.Gold; b.style.color = ArmorTheme.Ink;
            return b;
        }

        static Button Tool(string text, System.Action click)
        {
            var b = Ui.Action(text, false);
            b.clicked += click;
            return b;
        }

        static void Browse(string url)
        {
            GUIUtility.systemCopyBuffer = SolanaWallet.Address;
            Application.OpenURL(url);
        }
    }
}
