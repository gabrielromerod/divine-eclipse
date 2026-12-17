Shader "Divine Eclipse/Living landscape"
{
    Properties
    {
        _BaseMap ("Atlas", 2D) = "white" {}
        _Flow ("Motion", Float) = 0
        _Tint ("River", Color) = (0.12,0.56,0.65,1)
    }
    SubShader
    {
        Tags {"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+8"}
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        // Editor comparisons hold scenery motion while sampling a weather phase.
        float _DE_ReferenceTime;
        float SceneryTime() { return _DE_ReferenceTime>0 ? _DE_ReferenceTime : _Time.y; }
        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _Tint;
            float _Flow;
        CBUFFER_END
        struct Attributes
        {
            float3 pos: POSITION;
            float3 normal: NORMAL;
            float2 uv: TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };
        struct Varyings
        {
            float4 pos: SV_POSITION;
            float3 ws: TEXCOORD0;
            half3 normal: TEXCOORD1;
            float2 uv: TEXCOORD2;
        };
        Varyings vert(Attributes v)
        {
            UNITY_SETUP_INSTANCE_ID(v);
            Varyings o;
            float3 p = TransformObjectToWorld(v.pos);
            float t = SceneryTime();
            float breeze = sin(p.x*.87 + p.z*.96 + 2*t) + .48*sin(3.4*t + p.z*2.01);
            if (_Flow == 1) p.xz += float2(.063,.028)*breeze*saturate((v.pos.y-1.1)*.6);
            if (_Flow == 2) p.xz += float2(.048,.031)*breeze;
            // Banners use shared skinned folds in this pass and the caster pass.
            if (_Flow == 4)
            {
                float phase = t*.63 + p.y*.31;
                p += float3(sin(phase)*5, .6*sin(phase*2), cos(phase)*4);
                p.y += abs(v.pos.x)*sin(t*5.7)*.46;
            }
            if (_Flow == 5)
            {
                p.x += .34*sin(t*1.7+p.y*1.51)*v.pos.y;
                p.y += .32*sin(p.z+t*1.9+v.pos.y);
            }
            if (_Flow == 6) p.y += .008*sin(4*p.x+p.z*6+t*3);
            if (_Flow == 7) p.xz += float2(1.72,.94)*sin(.36*t+p.y*.24);
            if (_Flow == 8) p.xz += float2(.64,.42)*sin(1.24*t+p.y*.42);
            o.pos = TransformWorldToHClip(p);
            o.ws = p; o.normal = TransformObjectToWorldNormal(v.normal);
            o.uv = v.uv;
            return o;
        }
        ENDHLSL
        Pass
        {
            Tags {"LightMode"="UniversalForward"}
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            half4 frag(Varyings i) : SV_Target
            {
                float t = SceneryTime();
                half3 c = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb;
                if (_Flow == 6)
                {
                    float2 uv = i.uv;
                    float waves = sin(i.ws.x*3+i.ws.z*2+t*2)+sin(i.ws.z*4-t*2+i.ws.x*2);
                    float flow = sin(uv.y*29+t*3+waves+sin(uv.x*23+t*2));
                    float edge = abs(uv.x*2-1)+.035*waves;
                    float foam = .53*smoothstep(.944,.994,flow)*smoothstep(.88,1.5,waves)
                        + .68*smoothstep(.924,.98,edge);
                    foam += .099*sin(.53*i.ws.z+i.ws.x*.28+waves*.423+t*.64);
                    return half4(lerp(_Tint.rgb*(.81+.13*waves+.27*edge),half3(.62,.95,.92),saturate(foam)),1);
                }
                if (_Flow == 5)
                {
                    clip(frac(dot(floor(i.pos.xy),float2(.75487766,.56984029)))-.58);
                    return half4(c*.75,1);
                }
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.ws));
                half a = saturate(dot(normalize(i.normal), sun.direction)*.68+.36);
                half3 lit = c * (half3(.37,.415,.55) + a*.84*sun.color*sun.shadowAttenuation);
                if (_Flow==7) lit = lerp(half3(.32,.41,.61),half3(.90,.89,.98),a*.92);
                if (_Flow==0)
                {
                    float rim = saturate((max(abs(i.ws.z),abs(i.ws.x))-80) * .041);
                    lit = lerp(lit,half3(.222,.245,.443),rim*.33);
                }
                if (_Flow==9) lit = c*(1.33+.34*sin(t*2.6+i.ws.z*.15));
                if (_Flow==10)
                {
                    half glint = smoothstep(.13,.54,c.r-c.g)*(.48+.26*sin(t*2.6+i.ws.z*1.5));
                    lit=lit*.37+half3(.75,.145,.026)*glint;
                }
                return half4(lit,1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="ShadowCaster"}
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            half4 frag(Varyings i):SV_Target {return 0;}
            ENDHLSL
        }
    }
}
