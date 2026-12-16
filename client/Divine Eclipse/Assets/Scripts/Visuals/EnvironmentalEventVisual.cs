using UnityEngine;

namespace DivineEclipse.Visuals
{
    // The caller schedules all transitions, including Stop. Seconds only scale the shader motion.
    [DisallowMultipleComponent]
    public sealed class EnvironmentalEventVisual : MonoBehaviour
    {
        [SerializeField] GameObject warning;
        [SerializeField] GameObject effect;
        [SerializeField] Renderer[] warningSurfaces;
        [SerializeField] Renderer[] effectSurfaces;
        [SerializeField] GameObject[] closures;
        MaterialPropertyBlock block;
        static readonly int Rate = Shader.PropertyToID("_Rate");

        public bool WarningVisible => warning.activeSelf;
        public bool EffectVisible => effect.activeSelf;

        public void ShowWarning(float seconds)
        {
            Stop();
            SetRate(warningSurfaces, seconds);
            warning.SetActive(true);
        }

        public void Play(float duration)
        {
            warning.SetActive(false);
            SetRate(effectSurfaces, duration);
            effect.SetActive(true);
            SetClosures(true);
        }

        public void Stop()
        {
            warning.SetActive(false);
            effect.SetActive(false);
            SetClosures(false);
        }

        void SetClosures(bool visible)
        {
            // Each Inca rock assembly includes its collider and a carving NavMeshObstacle.
            if (closures == null) return;
            foreach (var assembly in closures)
                if (assembly && assembly.activeSelf != visible) assembly.SetActive(visible);
        }

        void SetRate(Renderer[] surfaces, float seconds)
        {
            block ??= new MaterialPropertyBlock();
            foreach (var surface in surfaces)
            {
                surface.GetPropertyBlock(block);
                block.SetFloat(Rate, seconds > 0 ? 1f / seconds : 0);
                surface.SetPropertyBlock(block);
            }
        }
    }
}
