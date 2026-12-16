Shader "Divine Eclipse/Corona"
{
    Properties { _Panorama("Eclipse panorama", 2D) = "black" {} }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Panorama);
            SAMPLER(sampler_Panorama);
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 ray : TEXCOORD0;
            };
            Varyings vert(float3 p : POSITION)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(p);
                output.ray = p;
                return output;
            }
            half4 frag(Varyings input) : SV_Target
            {
                // A single sky. The orthographic board floats over the dusk band.
                // Use a fixed illustration plane for those parallel rays only.
                float3 d = normalize(input.ray);
                float az = dot(d.xz, float2(-.438371,-.898794));
                float side = dot(d.xz, float2(.898794,-.438371));
                float2 uv = .5 + float2(atan2(side,az) * .15915494, asin(clamp(d.y,-1,1)) * .31830989);
                if (unity_OrthoParams.w > .5)
                {
                    float2 q = GetNormalizedScreenSpaceUV(input.positionCS);
                    float aspect = _ScreenParams.x / _ScreenParams.y;
                    uv = float2(.5 + (q.x-.861)*aspect*.267, .685 + (q.y-.823)*.448);
                    float2 offset = float2((q.x-.861)*aspect,q.y-.823);
                    half3 sky = SAMPLE_TEXTURE2D(_Panorama,sampler_Panorama,uv).rgb;
                    return half4(lerp(sky, sky*half3(.17,.23,.41),smoothstep(.12,.40,length(offset))),1);
                }
                return half4(SAMPLE_TEXTURE2D(_Panorama,sampler_Panorama,uv).rgb,1);
            }
            ENDHLSL
        }
    }
}
