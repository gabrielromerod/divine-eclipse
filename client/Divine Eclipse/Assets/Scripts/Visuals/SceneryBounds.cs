using UnityEngine;

namespace DivineEclipse.Visuals
{
    // MeshRenderer discards its custom local bounds on reload. Restore the
    // displacement envelope when a scene or a single prop enters the world.
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
    public sealed class SceneryBounds : MonoBehaviour
    {
        [Min(0)] public float travel;
        void OnEnable()=>Refresh();
        public void Refresh()
        {
            var mesh=GetComponent<MeshFilter>().sharedMesh;
            if(!mesh || travel<=0)return;
            var b=mesh.bounds;
            // The flight orbit is in world metres even on a smaller bird.
            var s=transform.lossyScale;
            float k=Mathf.Min(Mathf.Abs(s.x),Mathf.Abs(s.y),Mathf.Abs(s.z));
            b.Expand(2*travel/Mathf.Clamp(k,.01f,1f));
            GetComponent<MeshRenderer>().localBounds=b;
        }

        void OnDisable()
        {
            if(TryGetComponent<MeshRenderer>(out var part))part.ResetLocalBounds();
        }
    }
}
