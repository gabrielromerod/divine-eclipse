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
            // A serialized volume lets URP preserve exactly the effects the
            // film needs. Animate a private copy, never the shared asset.
            layer.sharedProfile=Resources.Load<VolumeProfile>("Journey/PrologueLens");
            treatment=layer.profile;
            treatment.TryGet(out color);
            treatment.TryGet(out falloff);
            treatment.TryGet(out focus);
            if(!MotionQuality.Detailed)
            {
                focus.active=false;
                focus=null;
            }
            else
            {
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
