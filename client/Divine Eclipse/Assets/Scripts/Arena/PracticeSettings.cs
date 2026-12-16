using UnityEngine;

namespace DivineEclipse.Arena
{
    [CreateAssetMenu(fileName="DE_Practice",menuName="Divine Eclipse/Practice settings")]
    public sealed class PracticeSettings : ScriptableObject
    {
        public CombatTuning combat=new CombatTuning();
        public Climate climate=new Climate();
        public ProgressionRules progression=new ProgressionRules();
    }
}
