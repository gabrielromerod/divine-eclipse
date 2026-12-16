Shader "Divine Eclipse/Capture"
{
    Properties
    {
        _OwnerColor ("Owner swatch", Color) = (1,.825,.38,1)
        _Progress ("Fill",Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-30" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _OwnerColor;
            float _Progress;
            CBUFFER_END
            struct Vary {float4 positionCS:SV_POSITION; float2 pos:TEXCOORD0;};
            Vary vert(float3 p:POSITION)
            {
                Vary o;
                o.positionCS=TransformObjectToHClip(p);
                o.pos=p.xz;
                return o;
            }
            half4 frag(Vary i):SV_Target
            {
                float r=length(i.pos);
                float aa=max(.003, fwidth(r)*.6);
                float turn=frac(atan2(i.pos.x,i.pos.y+.00001)*.15915494+1);
                float stepIndex=abs(frac(turn*16+.5)-.5);
                float ticks=1-smoothstep(.02,.095,stepIndex);
                float lens=abs(r-.884);
                float gold=1-smoothstep(.014,.014+aa,abs(r-.949));
                float groove=1-smoothstep(.018,.018+aa,abs(r-.792));
                float notch=abs(r-.733)*10+stepIndex*4;
                float teeth=1-smoothstep(.35,.51,notch);
                float ink=1-smoothstep(.101,.101+aa,lens);
                float band=1-smoothstep(.046,.046+aa,lens);
                float filled=1-step(_Progress,turn);
                float tip=(1-smoothstep(.005,.017,abs(turn-_Progress)))*step(.005,_Progress);
                float active=band*filled;
                half3 dye=_OwnerColor.rgb;
                half3 color=lerp(half3(.024,.018,.066),dye*1.83,active);
                color+=dye*(gold+groove*.42+teeth*1.4+ticks*band*.39);
                color+=half3(1.5,1.15,.789)*tip*ink;
                color+=dye*(1-ink)*.54;
                float a=saturate(ink*.84+gold+teeth+active+.13*smoothstep(.28,.8,r));
                return half4(color,a*(1-smoothstep(.959,1.,r)));
            }
            ENDHLSL
        }
    }
}
