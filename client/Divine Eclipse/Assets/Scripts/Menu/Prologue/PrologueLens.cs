using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DivineEclipse.Menu
{
    public sealed partial class PrologueStage
    {
        VolumeProfile treatment;
        DepthOfField focus;
        ColorAdjustments color;
        Vignette falloff;

        void MakeLens()
        {
            var layer=gameObject.AddComponent<Volume>();
            layer.isGlobal=true;layer.priority=150;
            treatment=ScriptableObject.CreateInstance<VolumeProfile>();
            layer.sharedProfile=treatment;
            color=treatment.Add<ColorAdjustments>();
            color.contrast.Override(14);color.saturation.Override(-9);
            falloff=treatment.Add<Vignette>();
            falloff.intensity.Override(.365f);
            falloff.smoothness.Override(.48f);
            falloff.color.Override(new Color(.038f,.014f,.10f));
            var bloom=treatment.Add<Bloom>();
            bloom.threshold.Override(.85f);bloom.intensity.Override(.29f);
            bloom.scatter.Override(.61f);
            if(MotionQuality.Detailed)
            {
                focus=treatment.Add<DepthOfField>();
                focus.mode.Override(DepthOfFieldMode.Gaussian);
                focus.gaussianMaxRadius.Override(1.48f);
                focus.highQualitySampling.Override(true);
                var extra=lens.GetUniversalAdditionalCameraData();
                extra.requiresDepthTexture=true;
                extra.antialiasing=AntialiasingMode.FastApproximateAntialiasing;
            }
        }
        void FrameLens(float distance,float eclipse)
        {
            bool close=distance<10&&time>9;
            if(focus)
            {
                focus.active=close;
                focus.gaussianStart.Override(distance+.58f);
                focus.gaussianEnd.Override(distance+4.2f);
            }
            float dim=close?.03f:-.36f;
            color.postExposure.Override(Mathf.Lerp(.4f,dim,eclipse));
            color.colorFilter.Override(Color.Lerp(new Color(1,.96f,.90f),new Color(.87f,.9f,1),eclipse));
            falloff.intensity.Override(close?.35f:.31f);
        }
        void RemoveLens()
        {
            if(!treatment)return;
            foreach(var effect in treatment.components)if(effect)Destroy(effect);
            Destroy(treatment);treatment=null;
        }
    }
}
