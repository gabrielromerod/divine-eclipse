using System;
using System.Linq;
using Divine.Core;

namespace Divine.Persistence
{
    /// <summary>
    /// Fills an empty database with a believable community: twelve named players from several countries,
    /// a month of finished matches and pantheon wins, so rankings and history screens look alive.
    /// Every demo wallet starts with "demo-". It runs only when asked (SeedDemo=true) and only once.
    /// </summary>
    public static class DemoSeed
    {
        static readonly (string Name, string Country)[] People =
        {
            ("Inkarri", "PE"), ("Valkyria", "AR"), ("Quetzal", "MX"), ("SolNegro", "CL"), ("Amaru", "BO"), ("Tsuki", "ES"),
            ("Anubito", "CO"), ("Pachacuti", "PE"), ("Hermes99", "UY"), ("Kitsune", "BR"), ("Nefertari", "EC"), ("Rayo", "VE"),
        };

        public static void Apply(SqliteDatabase db, IProfileStore profiles, IMatchHistory history)
        {
            if (Convert.ToInt32(db.Scalar("SELECT COUNT(*) FROM profile_info WHERE wallet LIKE 'demo-%'") ?? 0) > 0) return;
            string[] wallets = People.Select((p, i) => "demo-" + p.Name.ToLowerInvariant() + "-" + (i + 1000)).ToArray();
            for (int i = 0; i < People.Length; i++) profiles.SetInfo(wallets[i], People[i].Name, People[i].Country);

            var rng = new Random(2026);
            for (int m = 1; m <= 30; m++)
            {
                var order = wallets.OrderBy(_ => rng.Next()).Take(4).ToArray();
                var draws = order.Select((w, k) => (w, ChampionDraw.Starters[(k + m) % ChampionDraw.Starters.Count])).ToArray();
                var prizes = new long[] { 3_400_000, 2_000_000, 1_000_000, 800_000 };
                var seats = draws.Select((d, place) => new SeatRecord(d.w, d.Item2.Champion, d.Item2.Pantheon,
                    place == 0 ? 3_000_000 : place == 1 ? 15_000_000 : 0, place + 1, prizes[place])).ToList();
                history.Record(new MatchRecord("demo-m" + m, "Settled", 8_000_000, 800_000, 1_000_000 + m * 3600, seats));
                profiles.RecordWin(seats[0].Wallet, seats[0].Pantheon);
            }
        }
    }
}
