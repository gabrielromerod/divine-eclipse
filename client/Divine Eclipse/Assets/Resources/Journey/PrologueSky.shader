Shader "Divine Eclipse/Prologue/Totality"
{
    Properties
    {
        _Tint ("Horizon", Color) = (1,.43,.18,1)
        _Disc ("Sun direction and angular size", Vector) = (0,.2,.98,.1)
        _TimeOfDay ("Eclipse", Range(0,1)) = 1
        _Drift ("Wind", Float) = 0
    }
    SubShader
    {
        Tags {"Queue"="Background" "RenderType"="Background" "RenderPipeline"="UniversalPipeline" "PreviewType"="Skybox"}
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Tint, _Disc;
            float _TimeOfDay, _Drift;
            CBUFFER_END
            struct Varyings { float4 p:SV_POSITION; float3 ray:TEXCOORD0; };
            Varyings vert(float3 p:POSITION)
            {
                Varyings v;
                v.p=TransformObjectToHClip(p);
                v.ray=p;
                return v;
            }
            float hash21(float2 p)
            {
                float3 r=frac(p.xyx*float3(.1031,.1030,.0973));
                r+=dot(r,r.yzx+33.33);
                return frac((r.x+r.y)*r.z);
            }
            float pattern(float2 p)
            {
                float2 f=frac(p), q=floor(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash21(q),hash21(q+float2(1,0)),f.x),
                            lerp(hash21(q+float2(0,1)),hash21(q+1),f.x),f.y);
            }
            float relief(float2 p)
            {
                const float2x2 m=float2x2(1.74,-1.23,1.23,1.74);
                float f=.52*pattern(p);p=mul(m,p);
                f+=.27*pattern(p);p=mul(m,p);
                return f+.14*pattern(p)+.07*pattern(mul(m,p));
            }
            half4 frag(Varyings input):SV_Target
            {
                float3 d=normalize(input.ray);
                float3 sun=normalize(_Disc.xyz);
                float3 side=normalize(cross(float3(0,1,0),sun));
                float3 up=cross(sun,side);
                float2 v=float2(dot(d,side),dot(d,up))/max(.001,_Disc.w);
                float h=saturate(d.y);
                float x=_TimeOfDay;
                float facing=saturate(dot(d,sun));
                float angle=atan2(v.y,v.x);
                float r=length(v)+100*step(dot(d,sun),0);
                float rim=abs(r-1);
                float3 tint=_Tint.rgb;
                float3 gold=float3(1,.57,.20);
                float3 noon=lerp(float3(.38,.42,.73),float3(.027,.052,.143),saturate(h*1.6));
                float3 dusk=lerp(float3(.113,.067,.18),float3(.008,.004,.046),saturate(h*2.6));
                float glint=pow(facing,14);
                float band=exp(-h*7);
                float3 sky=lerp(noon,dusk,x)+tint*(.34+.82*glint)*(band+.24*glint);
                // A sparse fixed star field and a few bands of high cloud.
                float2 skyXY=d.xz/(1.17+h);
                float2 stars=skyXY*490;
                float star=hash21(floor(stars));
                sky+=smoothstep(.994,1,star)*saturate(1-length(frac(stars)-.5)*5)*smoothstep(.08,.24,h)*x;
                float2 coord=d.xz/(h+.075)*float2(2.3,3.8)+float2(_Drift*.014,0);
                float cloud=relief(coord);
                float density=smoothstep(.47,.78,cloud)*smoothstep(0,.13,h);
                float spoke=.56+.19*sin(14*angle+_Drift*.21)+.1*sin(39*angle-.19*_Drift)+.17*sin(73*angle+_Drift*.31);
                float halo=exp(-rim*2.65);
                sky+=lerp(gold,tint,.25)*(exp(-rim*9)*1.4+halo*.67+spoke*exp(-rim*1.55)*.85);
                sky+=float3(1,.9,.61)*5*exp(-rim*48);
                float arc=1-smoothstep(.993,1.004,r);
                float moon=length(v-float2(-1,.075)*2.22*(1-x));
                sky=lerp(sky,float3(3.6,2.27,1.1),arc);
                float occlude=(1-smoothstep(.985,1.001,moon))*step(0,facing-.2);
                sky=lerp(sky,float3(.005,.004,.024)+tint*.019*pow(saturate(moon),3),occlude);
                float3 vapor=float3(.021,.018,.084)+tint*(.10+.24*glint+.4*halo)*(1-density*.70);
                sky=lerp(sky,vapor,density*(1-occlude)*lerp(.74,.09,exp(-r*.72)));
                // Distant painted ridgelines meet the fog at the arena horizon.
                float ridge=relief(d.xz*12);
                float ridge2=relief(d.xz*23+7);
                sky=lerp(sky,tint*.22+float3(.13,.077,.17),1-smoothstep(-.001,.0015,d.y-.17*ridge+.036));
                sky=lerp(sky,tint*.09+float3(.084,.053,.132),1-smoothstep(-.001,.0015,d.y-.097*ridge2+.025));
                return half4(sky,1);
            }
            ENDHLSL
        }
    }
}
