Shader "Divine Eclipse/Prologue/Firelight"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+20" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off Blend SrcAlpha One
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Varyings { float4 pos:SV_POSITION; half4 tint:COLOR; float2 tex:TEXCOORD0; };
            Varyings vert(float3 p:POSITION,half4 c:COLOR,float2 uv:TEXCOORD0)
            {
                Varyings v;
                v.pos=TransformObjectToHClip(p);v.tint=c;v.tex=uv;
                return v;
            }
            half4 frag(Varyings v):SV_Target
            {
                float r=saturate(1-dot(v.tex,v.tex));
                float light=r*r*(.39+.61*r);
                return half4(v.tint.rgb*1.6,v.tint.a*light);
            }
            ENDHLSL
        }
    }
}
