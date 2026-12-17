Shader "Hidden/DivineEclipse/Proof"
{
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _Scene;
            sampler2D _Play;
            sampler2D _Sheet;

            float4 frag(v2f_img i):SV_Target
            {
                float4 world=tex2D(_Scene,i.uv);
                float4 hud=tex2D(_Play,i.uv);
                float4 ui=tex2D(_Sheet,i.uv);
                float3 canvas=hud.rgb+world.rgb*(1-hud.a);
                return float4(ui.rgb+canvas*(1-ui.a),1);
            }
            ENDCG
        }
    }
}
