using System.Security.Cryptography;
using System.Text;
using Divine.Core;

namespace Divine.Persistence
{
    public sealed class SqliteSessionStore(SqliteDatabase db) : ISessionStore
    {
        public void SaveChallenge(string challenge, string wallet, long expiresAt, string mode) =>
            db.Execute("INSERT INTO challenges(text,wallet,expires,mode) VALUES($t,$w,$e,$m)",
                ("$t", challenge), ("$w", wallet), ("$e", expiresAt), ("$m", mode));

        public StoredChallenge? TakeChallenge(string challenge) =>
            db.InTransaction(() =>
            {
                var rows = db.Query("SELECT wallet,expires,mode FROM challenges WHERE text=$t", ("$t", challenge));
                if (rows.Count == 0) return null;
                db.Execute("DELETE FROM challenges WHERE text=$t", ("$t", challenge));
                return new StoredChallenge((string)rows[0][0]!, (long)rows[0][1]!, (string)rows[0][2]!);
            });

        private static string Digest(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        public void SaveSession(string token, string wallet, long expiresAt, string mode) => db.InTransaction(() =>
        {
            db.Execute("INSERT OR IGNORE INTO identity_modes(wallet,mode) VALUES($w,$m)", ("$w", wallet), ("$m", mode));
            if (IsSolana(wallet) != (mode == "solana")) throw new InvalidOperationException("MODE_MISMATCH");
            return db.Execute("INSERT INTO sessions(token,wallet,expires,mode) VALUES($t,$w,$e,$m)",
                ("$t", Digest(token)), ("$w", wallet), ("$e", expiresAt), ("$m", mode));
        });

        public bool IsSolana(string wallet) =>
            db.Scalar("SELECT mode FROM identity_modes WHERE wallet=$w", ("$w", wallet)) as string == "solana";

        public StoredSession? FindSession(string token)
        {
            if (string.IsNullOrEmpty(token) || token.Length > 128) return null;
            var rows = db.Query("SELECT wallet,expires,mode FROM sessions WHERE token=$t", ("$t", Digest(token)));
            return rows.Count == 0 ? null : new StoredSession((string)rows[0][0]!, (long)rows[0][1]!, (string)rows[0][2]!);
        }
    }
}
