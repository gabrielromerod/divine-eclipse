namespace Divine.Api.Infrastructure
{
    /// <summary>
    /// Loads KEY=VALUE lines from a .env file into environment variables, so host, port and options
    /// can change per computer without editing code. Variables already set are never overwritten.
    /// </summary>
    public static class DotEnv
    {
        /// <summary>Looks for .env in each folder and its parents, nearest first, and loads the first one found.</summary>
        public static void Load(params string[] folders)
        {
            foreach (string start in folders)
            {
                for (var dir = new DirectoryInfo(start); dir != null; dir = dir.Parent)
                {
                    string path = Path.Combine(dir.FullName, ".env");
                    if (!File.Exists(path)) continue;
                    foreach (string raw in File.ReadAllLines(path)) Apply(raw);
                    return;
                }
            }
        }

        private static void Apply(string raw)
        {
            string line = raw.Trim();
            int equals = line.IndexOf('=');
            if (line.Length == 0 || line[0] == '#' || equals <= 0) return;
            string key = line[..equals].Trim();
            string value = line[(equals + 1)..].Trim().Trim('"');
            if (Environment.GetEnvironmentVariable(key) == null) Environment.SetEnvironmentVariable(key, value);
        }
    }
}
