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
            half4 motion: COLOR;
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
            if (_Flow == 1)
            {
                float bend = saturate((v.pos.y-.94)*.302);
                float gust = sin(t*1.47+.18*p.x+.091*p.z);
                p.xz += float2(.076,.044)*(gust+breeze*.73)*bend;
                p.y -= .036*abs(breeze)*bend*bend;
            }
            if (_Flow == 2) p.xz += float2(.083,.045)*breeze*v.motion.a;
            // Banners use shared skinned folds in this pass and the caster pass.
            if (_Flow == 4)
            {
                // Offset each flock with a different heading. Wing tips fold up
                // on the recovery stroke and flatten on the power stroke.
                float3 origin=TransformObjectToWorld(float3(0,0,0));
                float phase=t*.79+origin.y*.49+origin.x*.052;
                float s,c;
                sincos(phase,s,c);
                float beat=sin(11.3*t+phase+abs(v.pos.x)*.28);
                float glide=.21+.79*saturate(2.2*cos(.87*t+phase));
                float3 body=p-origin;
                float2 turn=float2(c*body.x-s*body.z,s*body.x+c*body.z);
                p.xz=origin.xz+turn+float2(4.44*s,3.92*c);
                p.y+=.61*sin(phase*2)+v.pos.x*.28*s+abs(v.pos.x)*(.163+.56*beat*glide);
            }
            if (_Flow == 5)
            {
                float phase=1.69*t+v.pos.y*1.75+p.x*.24;
                p.xz+=float2(.29+.21*sin(phase),.144*cos(phase))*v.pos.y;
                p.y+=.16*sin(p.z+t*1.9+v.pos.y)+.14*sin(phase);
            }
            if (_Flow == 6) p.y += .011*sin(4*p.x+p.z*6+t*3)+.004*cos(10*p.z+5*t);
            if (_Flow == 7) p.xz += float2(1.72,.94)*sin(.36*t+p.y*.24);
            if (_Flow == 8)
            {
                p.xz += float2(.64,.42)*sin(1.24*t+p.y*.42);
                p.z += .059*cos(9*t+v.pos.z*7.2);
                p.y += .019*sin(4.71*t+v.pos.x);
            }
            if (_Flow == 11)
            {
                float age=frac(t*.274+v.motion.a);
                float a=6.283185*(v.motion.a+age);
                p.xz+=float2(.68*cos(a),.61*sin(1.75*a))+age*float2(.68,1.42);
                p.y+=.093*v.motion.r*sin(a*3)-age*2.58;
            }
            if (_Flow==12 || _Flow==13)
            {
                float a=6.283185*v.motion.a+1.81*t;
                p.xz+=float2(.86*cos(a),.577*sin(a*2.0));
                p.y+=.26*sin(a*1.61)+v.motion.r*.152*sin(19.4*t+a*2);
            }
            if (_Flow==14 && v.pos.y>1.89)
            {
                float a=t*.57;
                float s,c;
                sincos(a,s,c);
                float2 ring=float2(c*v.pos.x-s*v.pos.z,s*v.pos.x+c*v.pos.z);
                p=TransformObjectToWorld(float3(ring.x,v.pos.y,ring.y));
            }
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
                    float2 w=i.ws.xz;
                    float streak=sin(2.44*w.x+.68*w.y+.71*waves+t)+cos(2.14*w.y-.68*w.x+t*1.23);
                    half caustic=saturate(1-6*abs(streak))*.11;
                    half gleam=smoothstep(1.42,1.96,streak)*smoothstep(.47,.93,flow);
                    half3 water=lerp(_Tint.rgb*(.81+.13*waves+.27*edge),half3(.62,.95,.92),saturate(foam));
                    Light light=GetMainLight(TransformWorldToShadowCoord(i.ws));
                    return half4((water+caustic+gleam*.72)*(.42+.58*light.shadowAttenuation),1);
                }
                if (_Flow == 5)
                {
                    half density=.3+.25*sin(2.4*t+i.ws.y*4+i.ws.x);
                    clip(frac(dot(floor(i.pos.xy),float2(.75487766,.56984029)))-1+density);
                    return half4(c*.68,1);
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
                if (_Flow==9 || _Flow==14) lit = c*(1.29+.37*sin(t*2.6+i.ws.z*.15));
                if (_Flow==11) lit = c*1.2+half3(.27,.045,.082);
                if (_Flow==12) lit=lerp(lit,c*1.55,.61);
                if (_Flow==13) lit=c*1.8+half3(.48,.267,.08);
                if (_Flow==10)
                {
                    // The copper inlay occupies atlas cell eight. Match the cell
                    // directly so cool palettes keep the ember inlay.
                    half seam = step(i.uv.x,.25)*step(.5,i.uv.y)*step(i.uv.y,.75);
                    half glint = seam*(.89+.68*sin(t*2.6+i.ws.z*1.5));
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
            #pragma vertex shadow
            #pragma fragment frag
            #pragma multi_compile_instancing
            float3 _LightDirection;
            Varyings shadow(Attributes v)
            {
                Varyings o=vert(v);
                float3 offset=ApplyShadowBias(o.ws,normalize(o.normal),_LightDirection);
                o.pos=ApplyShadowClamping(TransformWorldToHClip(offset));
                return o;
            }
            half4 frag(Varyings i):SV_Target {return 0;}
            ENDHLSL
        }
    }
}
