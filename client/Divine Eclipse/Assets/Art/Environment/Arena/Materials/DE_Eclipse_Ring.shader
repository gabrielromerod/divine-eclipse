Shader "Divine Eclipse/Boundary"
{
    Properties
    {
        _Radius ("Radius in meters", Float) = 0
        _Intensity ("Color intensity",Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+40" }
        Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Radius;
            half _Intensity;
            CBUFFER_END
            struct Vary {float4 positionCS:SV_POSITION; float2 plane:TEXCOORD0; float2 center:TEXCOORD1;};
            Vary vert(float3 p:POSITION)
            {
                Vary o;
                o.positionCS=TransformObjectToHClip(p);
                o.plane=TransformObjectToWorld(p).xz;
                o.center=TransformObjectToWorld(float3(0,0,0)).xz;
                return o;
            }
            half4 frag(Vary i):SV_Target
            {
                // Sample opaque world positions so elevated terraces and actors darken correctly.
                // Continue the visible contour across empty sky beyond the square's corners.
                float2 uv=i.positionCS.xy/_ScaledScreenParams.xy;
                float raw=SampleSceneDepth(uv);
                #if UNITY_REVERSED_Z
                float z=raw;
                float geometry=step(.00001,raw);
                #else
                float z=lerp(UNITY_NEAR_CLIP_VALUE,1,raw);
                float geometry=1-step(.99999,raw);
                #endif
                float2 world=ComputeWorldSpacePosition(uv,z,UNITY_MATRIX_I_VP).xz;
                float d=length(lerp(i.plane,world,geometry)-i.center)-_Radius;
                // Limit derivative width at silhouettes. Keep the arc legible on a full-map preview.
                float w=clamp(fwidth(d),.015,.23);
                float stroke=1-smoothstep(.072,.088+w*1.45,abs(d));
                float ember=exp2(-5.3*abs(d-.08));
                float rim=1-smoothstep(.027,.044+w,abs(d-.415));
                float outside=smoothstep(-w,w,d);
                half3 dusk=half3(.017,.003,.05);
                half3 flare=lerp(half3(.55,.39,1.31),half3(1.55,.118,.11),_Intensity);
                half3 color=dusk+flare*(ember*.79+rim*.78);
                color=lerp(color,half3(1.74,1.32,.673)+flare*.34,stroke);
                half shade=outside*geometry*(.22+.51*_Intensity);
                return half4(color,saturate(shade+stroke+.58*ember+.34*rim));
            }
            ENDHLSL
        }
    }
}
