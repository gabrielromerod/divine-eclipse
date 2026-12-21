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
        /// <summary>A basic attack with the unit the player picked, so the server can confirm that choice.</summary>
        void Attack(GroundPoint aim, int target) => Attack(aim);
        /// <summary>What to show for the local champion's casts before the server answers. Null when nothing is predicted.</summary>
        CastPrediction Casts => null;
        /// <summary>Leave the match for good and return to the menu.</summary>
        void Quit();
    }
}
