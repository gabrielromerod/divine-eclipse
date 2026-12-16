using UnityEngine;

namespace DivineEclipse.Arena
{
    [DisallowMultipleComponent]
    public sealed class ArenaWorld : MonoBehaviour
    {
        public TextAsset layout;
        ArenaMap map;
        public ArenaMap Map => map ??= JsonUtility.FromJson<ArenaMap>(layout.text);
    }
}
