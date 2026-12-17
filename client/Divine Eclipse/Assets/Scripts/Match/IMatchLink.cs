using DivineEclipse.Arena;

namespace DivineEclipse.Visuals
{
    /// <summary>
    /// What the arena view needs from a networked match: it never simulates, it only reports what the
    /// player asks for and shows what the server decided.
    /// </summary>
    public interface IMatchLink
    {
        /// <summary>Advance the mirror toward the latest server state.</summary>
        void Advance(float dt);
        void Steer(GroundPoint direction);
        void Attack(GroundPoint aim);
        void Ability(int slot, GroundPoint aim, bool assist);
        /// <summary>Leave the match for good and return to the menu.</summary>
        void Quit();
    }
}
