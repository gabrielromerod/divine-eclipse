Shader "Divine Eclipse/Aim and telegraphs"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+50" }
        Pass
        {
            ZWrite Off
            ZTest LEqual
            Offset -1, -1
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct In { float4 position : POSITION; half4 color : COLOR; };
            struct Out { float4 position : SV_POSITION; half4 color : COLOR; };
            Out Vert(In input)
            {
                Out o;
                o.position = TransformObjectToHClip(input.position.xyz);
                o.color = input.color;
                return o;
            }
            half4 Frag(Out i) : SV_Target { return i.color; }
            ENDHLSL
        }
    }
}
