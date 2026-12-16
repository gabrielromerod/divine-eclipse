using UnityEngine;

namespace DivineEclipse.Visuals
{
    // A display, with no detection or ownership decisions. Swatch indices come from the caller.
    [DisallowMultipleComponent]
    public sealed class CaptureAreaVisual : MonoBehaviour
    {
        [SerializeField] Renderer dial;
        [SerializeField] Color[] swatches;
        MaterialPropertyBlock block;
        static readonly int Fill = Shader.PropertyToID("_Progress");
        static readonly int Tint = Shader.PropertyToID("_OwnerColor");

        public float Progress { get; private set; }
        public int Owner { get; private set; } = -1;

        public void SetProgress(float progress)
        {
            Progress = Mathf.Clamp01(progress);
            Draw();
        }

        public void SetOwner(int owner)
        {
            Owner = owner >= 0 && owner < swatches.Length ? owner : -1;
            Draw();
        }

        public void ResetProgress() => SetProgress(0);

        void Draw()
        {
            block ??= new MaterialPropertyBlock();
            dial.GetPropertyBlock(block);
            block.SetFloat(Fill, Progress);
            block.SetColor(Tint, Owner >= 0 ? swatches[Owner] : dial.sharedMaterial.GetColor(Tint));
            dial.SetPropertyBlock(block);
        }
    }
}
