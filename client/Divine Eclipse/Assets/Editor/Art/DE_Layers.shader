// One sample per rasterized particle fragment before blending. Green counts visible fragments.
Shader "Hidden/Divine Eclipse/Layer Count"
{
    Properties { _BaseMap("Mask", 2D) = "white" {} }
    SubShader
    {
        Pass
        {
            ZWrite Off ZTest Always Cull Off Blend One One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _BaseMap;
            struct Uv { float4 vertex:SV_POSITION; float2 uv:TEXCOORD0; float4 color:COLOR; };
            Uv vert(appdata_full v)
            {
                Uv o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.color = v.color;
                return o;
            }
            float4 frag(Uv i):SV_Target
            {
                return float4(1,step(0.04,tex2D(_BaseMap,i.uv).a*i.color.a),0,1);
            }
            ENDHLSL
        }
    }
}
