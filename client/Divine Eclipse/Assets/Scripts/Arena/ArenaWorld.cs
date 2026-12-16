using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace DivineEclipse.Arena
{
    [DisallowMultipleComponent]
    public sealed class ArenaWorld : MonoBehaviour
    {
        public TextAsset layout;
        // Domain reload serializes even private fields. Never restore a transient empty layout.
        [System.NonSerialized] ArenaMap map;
        void OnValidate()=>map=null;
        // Capture the two inactive pass colliders in ground coordinates before they start carving.
        public ClosingPass[] Passes()=>GetComponentsInChildren<NavMeshObstacle>(true)
            .Where(o=>o.carving && o.shape==NavMeshObstacleShape.Box).Select(o=>
            {
                var t=o.transform;
                var extent=Vector3.Scale(o.size*.5f,t.lossyScale);
                return new ClosingPass(ArenaFooting.Flat(t.TransformPoint(o.center)),
                    ArenaFooting.Flat(t.right).Unit,Mathf.Abs(extent.x),Mathf.Abs(extent.z),
                    ArenaFooting.Radius);
            }).ToArray();
        public ArenaMap Map => map ??= JsonUtility.FromJson<ArenaMap>(layout.text);
    }
}
