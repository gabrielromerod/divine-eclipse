using DivineEclipse.Arena;

namespace DivineEclipse.Menu
{
    /// <summary>Plain-language descriptions of a champion and its four actions, read from the combat numbers.</summary>
    public static class KitText
    {
        static readonly string[] Pantheons = { "Griego", "Japonés", "Inca", "Egipcio" };

        public static string RoleName(Role role) =>
            role == Role.Tank ? "Tanque" : role == Role.Assassin ? "Asesino" : role == Role.Mage ? "Mago" : "Apoyo";

        public static string Pantheon(int region) => Pantheons[region];

        public static string Stats(ClassStats s) => $"{s.hp:N0} de vida  ·  {s.speed:0.#} m/s  ·  alcance {s.range:0.#} m";

        public static string Action(ActionSpec a, int slot, ClassStats stats)
        {
            string form = a.self ? "Propia"
                : a.shape == Shape.Bolt ? "Proyectil"
                : a.shape == Shape.Aid ? (a.group ? "Aliados" : "Propia o aliado")
                : a.shape == Shape.Melee ? "Cuerpo a cuerpo"
                : a.shape == Shape.Area ? "Área"
                : a.shape == Shape.Dash ? "Embestida" : "Trampa";
            float hit = slot == 0 ? stats.damage : a.damage;
            string effect = hit > 0 ? $"{hit:0} de daño" : a.heal > 0 ? $"{a.heal:0} de curación" : a.shield > 0 ? $"{a.shield:0} de escudo" : "Protección";
            effect += Extra(a);
            string rhythm = slot == 0 ? $"{stats.frequency:0.#}/s" : $"{a.cooldown:0.#} s";
            return $"{form}  ·  {effect}  ·  {rhythm}";
        }

        static string Extra(ActionSpec a) =>
            a.chains > 0 ? " + cadena" : a.slow > 0 ? " + ralentiza" : a.root > 0 ? " + inmoviliza"
            : a.blind > 0 ? " + ciega" : a.selfHeal > 0 ? " + se cura" : a.drain > 0 ? " + absorbe vida"
            : a.haste > 0 ? " + acelera" : a.vulnerable > 0 ? " + expone" : "";
    }
}
