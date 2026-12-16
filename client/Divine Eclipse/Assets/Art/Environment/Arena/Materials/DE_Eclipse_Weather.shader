Shader "Divine Eclipse/Weather"
{
    Properties
    {
        _Pattern("Linear channels",2D) = "black" {}
        _Style("Treatment", Float) = 0
        _Rate("Motion scale", Float) = 1
        _Review("Editor sample", Float) = -1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Pattern);
            SAMPLER(sampler_Pattern);
            CBUFFER_START(UnityPerMaterial)
            float _Rate;
            float _Review;
            half _Style;
            CBUFFER_END
            struct Vary
            {
                float4 positionCS : SV_POSITION;
                float3 local : TEXCOORD0;
                float2 uv : TEXCOORD1;
                float phase : TEXCOORD2;
            };
            Vary vert(float3 p:POSITION,float2 uv:TEXCOORD0)
            {
                Vary o;
                o.local = p;
                o.uv = uv;
                o.phase = (_Review<0 ? _Time.y : _Review) * _Rate;
                if (_Style>=3)
                {
                    // A soft moving edge above the ground. All landmarks stay fixed.
                    p.xz += .105*p.y*float2(sin(4*p.z+53*o.phase),cos(3*p.x+47*o.phase));
                }
                o.positionCS = TransformObjectToHClip(p);
                return o;
            }
            half4 frag(Vary i) : SV_Target
            {
                float2 p = i.local.xz;
                float r = length(p);
                float t = i.phase;
                if (_Style<.5)
                {
                    half3 emblem = SAMPLE_TEXTURE2D(_Pattern,sampler_Pattern,p*.5+.5).rgb;
                    half pulse = .5+.5*cos(t*25.13274);
                    half burn = saturate(emblem.g*(.65+.55*pulse)+emblem.r);
                    half3 lacquer = half3(.53,.009,.024);
                    half3 stroke = lerp(half3(1,.155,.02),half3(1.68,.96,.28),burn);
                    half3 core = lerp(stroke,half3(2,1.67,.83),emblem.r);
                    return half4(lerp(lacquer,core,burn),saturate(emblem.b*(.74+.21*pulse)+burn));
                }
                if (_Style<1.5)
                {
                    // The main fork has a white-hot core inside two graduated widths.
                    float d = abs(i.uv.x-.5)*2;
                    half falloff = exp2(-4*d);
                    half hot = 1-smoothstep(.128,.31,d);
                    half shimmer = .77+.23*sin(16*i.uv.y+13*t);
                    return half4(lerp(half3(.10,.39,2.15),half3(2,2.35,2.47),hot),
                        saturate(1.6*falloff+hot)*shimmer);
                }
                if (_Style<2.5)
                {
                    half corona = exp2(-55*abs(r-.94));
                    half spark = exp2(-4*r);
                    half light = max(corona,.83*spark)+.085*(.5+.5*sin(39*r-15*t));
                    return half4(lerp(half3(.026,.051,.57),half3(.53,1.49,2.1),saturate(light*2)),
                        saturate(.19+light)*(1-smoothstep(.94,1.,r)));
                }
                float y = i.local.y;
                half fine = step(1.5,i.uv.y);
                float2 local = i.uv-float2(0,2*fine);
                float2 flow = _Style<3.5 ? float2(-1.49,.22) : float2(-4.52,.39);
                float2 q = local*float2(1.25,.72)+float2(i.local.z,i.local.y)*.81;
                half3 wind = SAMPLE_TEXTURE2D(_Pattern,sampler_Pattern,q+flow*t).rgb;
                half3 curl = SAMPLE_TEXTURE2D(_Pattern,sampler_Pattern,q*float2(1.76,1.49)+flow*t*.72+
                    half2(.26,.31)*wind.r).rgb;
                half mist = .51*wind.r+.35*curl.r+.14*wind.g;
                float2 uvFade = 1.0-abs(local*2-1);
                half edge = smoothstep(0,.564,uvFade.x)*smoothstep(0,.674,uvFade.y)*smoothstep(-.047,.15,y);
                edge *= smoothstep(.12,.63,mist+.13*curl.g);
                if (_Style<3.5)
                {
                    half3 c = lerp(half3(.18,.102,.295),half3(1.06,.779,.89),saturate(1.61*mist));
                    c += half3(.19,.27,.29)*fine;
                    return half4(c,saturate(.25+.39*mist+.3*fine)*edge);
                }
                half streaks = pow(saturate(.68*wind.g+.32*curl.g),3);
                half3 c = lerp(half3(.17,.029,.003),half3(1.41,.64,.12),saturate(.76*mist+streaks));
                half strength = .19+mist*.46+streaks;
                if (_Style>4.5)
                {
                    c = lerp(half3(.22,.169,.24),half3(.76,.65,.56),mist);
                    strength *= .68;
                }
                c+=half3(.74,.446,.174)*fine;
                return half4(c+.57*wind.b, saturate(strength+fine*.32)*edge);
            }
            ENDHLSL
        }
    }
}
