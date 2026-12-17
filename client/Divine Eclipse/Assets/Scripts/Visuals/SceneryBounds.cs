using UnityEngine;

namespace DivineEclipse.Visuals
{
    // MeshRenderer discards its custom local bounds on reload. Restore the
    // displacement envelope when a scene or a single prop enters the world.
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
    public sealed class SceneryBounds : MonoBehaviour
    {
        [Min(0)] public float travel;
        void OnEnable()
        {
            var mesh=GetComponent<MeshFilter>().sharedMesh;
            if(!mesh || travel<=0)return;
            var b=mesh.bounds;
            b.Expand(2*travel);
            GetComponent<MeshRenderer>().localBounds=b;
        }

        void OnDisable()
        {
            if(TryGetComponent<MeshRenderer>(out var part))part.ResetLocalBounds();
        }
    }
}
