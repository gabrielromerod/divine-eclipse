using UnityEngine;

namespace DivineEclipse.Arena
{
    [CreateAssetMenu(fileName="DE_Practice",menuName="Divine Eclipse/Practice settings")]
    public sealed partial class PracticeSettings : ScriptableObject
    {
        public Climate climate=new Climate();
        public ProgressionRules progression=new ProgressionRules();
    }
}
