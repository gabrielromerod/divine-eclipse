namespace Divine.Core
{
    /// <summary>A player who damaged a piece of armor, with the damage dealt.</summary>
    public sealed class Attacker
    {
        public string Player { get; }
        public long Damage { get; }

        public Attacker(string player, long damage)
        {
            Player = player;
            Damage = damage;
        }
    }
}
