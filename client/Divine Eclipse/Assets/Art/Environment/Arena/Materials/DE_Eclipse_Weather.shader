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
            float _DE_ReferenceTime;
            float4 _DE_StormObserver;
            float SceneryTime()
            {
                if(_DE_ReferenceTime>0)return _DE_ReferenceTime;
                return _DE_StormObserver.w>0?_DE_StormObserver.w-1:_Time.y;
            }
            struct Vary
            {
                float4 positionCS : SV_POSITION;
                float3 local : TEXCOORD0;
                float2 uv : TEXCOORD1;
                half3 normalWS : TEXCOORD3;
                half transmission : TEXCOORD4;
                float phase : TEXCOORD2;
            };
            Vary vert(float3 p:POSITION,float2 uv:TEXCOORD0,float3 n:NORMAL)
            {
                Vary o;
                o.local = p;
                o.normalWS = TransformObjectToWorldNormal(n);
                o.uv = uv;
                o.transmission=1;
                o.phase = (_Review<0 ? SceneryTime() : _Review) * _Rate;
                if ((_Style>1.5 && _Style<2.5) || _Style>5.5)
                {
                    float clock = _Review<0?SceneryTime():_Review;
                    if (p.y<3)
                    {
                        float s,c;
                        sincos(clock*1.69,s,c);
                        p.xz = float2(c*p.x-s*p.z,s*p.x+c*p.z);
                        p.y+=.13*sin(clock*4.17+o.local.z*.81);
                    }
                    else
                    {
                        p.xz+=.12*float2(sin(p.z*.86+clock*.95),cos(p.x*1.2+clock*.57));
                        p.y+=.15*sin(clock*1.32+p.x*.91);
                        if(_DE_StormObserver.w>0)
                        {
                            float3 delta=TransformObjectToWorld(p)-_DE_StormObserver.xyz;
                            float d=length(mul((float3x3)UNITY_MATRIX_V,delta).xy);
                            o.transmission=.034+.966*smoothstep(1.7,3.2,d);
                        }
                    }
                }
                else if (_Style>=3)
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
                if (_Style<2.5 || _Style>5.5)
                {
                    float clock = _Review<0?SceneryTime():_Review;
                    half charge=.5+.5*sin(25.13*t);
                    if(i.local.y<3)
                    {
                        // Tapered strands circle just above the burnt stones.
                        half gust=saturate(.38+.29*sin(6*clock-5*i.local.y+2*p.y));
                        return half4(_Style>6.5?half3(1.55,.73,.23):half3(.52,.78,1.24),gust);
                    }
                    float2 drift=p*.146+float2(.071*clock,-.035*clock);
                    half mist=SAMPLE_TEXTURE2D(_Pattern,sampler_Pattern,drift).r;
                    half curl=SAMPLE_TEXTURE2D(_Pattern,sampler_Pattern,drift*2.7+mist*.15-clock*.14).g;
                    half height=saturate((i.local.y-4.26)*.47);
                    half light=saturate(height*.86+mist*.25+.18*curl);
                    half facing=saturate(dot(normalize(i.normalWS),half3(-.45,.77,-.42)));
                    half bright=smoothstep(.51,1.09,light*.58+.48*facing+.11*curl);
                    half3 bank=lerp(half3(.012,.017,.056),half3(.184,.22,.34),bright);
                    half edge=smoothstep(.71,.99,height)*(.54+.46*mist);
                    bank+=half3(.22,.31,.47)*edge;
                    half opacity=saturate(.50+.26*mist-.12*curl);
                    half streak=saturate(1-abs(i.local.y-4.94-.14*sin(5*p.x+2*curl)-.074*sin(13*p.x))*36);
                    half glimmer=pow(saturate(.43+.56*cos(2.4*clock-2.1*p.x+curl)),6);
                    bank+=half3(.48,.846,1.3)*glimmer*(streak+.08);
                    if(_Style>6.5)
                        return half4(lerp(half3(.26,.036,.029),half3(1.56,.76,.21),
                            saturate(.31*light+charge*curl*1.86)),(.29+.38*charge)*i.transmission);
                    if(_Style<2.5)
                        return half4(lerp(half3(.09,.18,.87),half3(1.63,2.2,2.55),
                            saturate(.66*light+charge)),(.35+.54*charge)*i.transmission);
                    return half4(bank,opacity*i.transmission);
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
