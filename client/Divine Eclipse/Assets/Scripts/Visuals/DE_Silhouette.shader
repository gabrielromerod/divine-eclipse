Shader "Divine Eclipse/Practice silhouette"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+46" }
        Pass
        {
            // The player alone receives this pass. Geometry closer to the lens hides the
            // body, while ordinary self-occlusion (arm over chest) should not trigger it.
            Cull Back ZTest Greater ZWrite Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            struct Fragment { float4 positionCS:SV_POSITION; half3 normalVS:TEXCOORD0; };
            Fragment vert(float3 positionOS:POSITION, float3 normal:NORMAL)
            {
                Fragment o;
                o.positionCS=TransformObjectToHClip(positionOS);
                o.normalVS=TransformWorldToViewDir(TransformObjectToWorldNormal(normal));
                return o;
            }
            half4 frag(Fragment i):SV_Target
            {
                float2 uv=i.positionCS.xy/_ScaledScreenParams.xy;
                float diff=abs(SampleSceneDepth(uv)-i.positionCS.z)*(_ProjectionParams.z-_ProjectionParams.y);
                clip(diff-.86);
                half3 n=normalize(i.normalVS);
                half3 shade=lerp(half3(.015,.057,.105),half3(.045,.684,.798),saturate(.55+n.y*.53));
                half edge=1.0-smoothstep(.24,.51,abs(n.z));
                return half4(lerp(shade,half3(1.32,.94,.40),edge),1);
            }
            ENDHLSL
        }
    }
}
