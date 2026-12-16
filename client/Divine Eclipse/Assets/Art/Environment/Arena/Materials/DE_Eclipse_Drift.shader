Shader "Divine Eclipse/Drift"
{
    Properties
    {
        _Pattern("Linear wind channels",2D)="white"{}
        _Rate("Motion scale", Float)=1
        _Review("Editor sample", Float)=-1
        _Tint("Cloud tint", Color)=(1,.66,.25,.32)
        _Sector("Wedge",Float)=0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-2" }
        ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Pattern);
            SAMPLER(sampler_Pattern);
            CBUFFER_START(UnityPerMaterial)
            float _Rate;
            float _Review;
            half4 _Tint;
            half _Sector;
            CBUFFER_END
            struct Vary {float4 positionCS:SV_POSITION;float2 p:TEXCOORD0; float t:TEXCOORD1;};
            Vary vert(float3 p:POSITION)
            {
                Vary o;
                o.positionCS=TransformObjectToHClip(p);
                o.p=p.xz;
                o.t=(_Review<0?_Time.y:_Review)*_Rate;
                return o;
            }
            half4 frag(Vary i):SV_Target
            {
                float2 q=i.p;
                float weight=1.-smoothstep(.53,1.,length(q));
                if(_Sector>.5)
                {
                    // The desert widens from the interior gate to the outer wall.
                    weight=(1-smoothstep(.83,1.,abs(q.y)))*(1-smoothstep(.83,1.,abs(q.x)*3/(q.y+2)));
                    q*=float2(3,1.63);
                }
                half3 cloud=SAMPLE_TEXTURE2D(_Pattern,sampler_Pattern,q+float2(3.3,.7)*i.t).rgb;
                half3 dust=SAMPLE_TEXTURE2D(_Pattern,sampler_Pattern,q*1.7-float2(1.1,.6)*i.t+cloud.r*.076).rgb;
                half opacity=saturate(.4*cloud.r+.44*dust.r+.63*cloud.g+.28*dust.b);
                return half4(_Tint.rgb*(.47+opacity)+half3(.32,.22,.08)*cloud.b,weight*_Tint.a*opacity);
            }
            ENDHLSL
        }
    }
}
