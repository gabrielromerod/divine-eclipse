using DivineEclipse.Net;
using UnityEngine;

namespace DivineEclipse.Menu
{
    /// <summary>The last step of every real-wallet path: sign in to the server, then pick a nickname the first time.</summary>
    public static class SolanaEntry
    {
        public static async Awaitable Enter(Flow flow)
        {
            await Session.LoginWithSolana();
            var me = await Calls.Me();
            if (string.IsNullOrEmpty(me.name)) flow.Go(new NicknameScreen());
            else flow.Go(new HomeScreen());
        }
    }
}
