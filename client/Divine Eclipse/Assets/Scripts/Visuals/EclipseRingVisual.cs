using UnityEngine;

namespace DivineEclipse.Visuals
{
    // The external caller supplies the interpolated world radius and a zero-based color index.
    [DisallowMultipleComponent]
    public sealed class EclipseRingVisual : MonoBehaviour
    {
        [SerializeField] Renderer overlay;
        [SerializeField, Min(2)] int paletteSteps;
        MaterialPropertyBlock block;
        static readonly int RadiusId = Shader.PropertyToID("_Radius");
        static readonly int IntensityId = Shader.PropertyToID("_Intensity");

        public float Radius { get; private set; }
        public int DamageTier { get; private set; }
        public bool Visible => overlay.enabled;

        public void SetRadius(float meters)
        {
            Radius = Mathf.Clamp(meters, 4, 113);
            Draw();
            overlay.enabled = true;
        }

        public void SetDamageTier(int tier)
        {
            DamageTier = Mathf.Clamp(tier, 0, paletteSteps - 1);
            Draw();
        }

        public void Hide() => overlay.enabled = false;

        void Draw()
        {
            block ??= new MaterialPropertyBlock();
            overlay.GetPropertyBlock(block);
            block.SetFloat(RadiusId, Radius);
            block.SetFloat(IntensityId, DamageTier / (float)(paletteSteps - 1));
            overlay.SetPropertyBlock(block);
        }
    }
}
