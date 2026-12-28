Shader "Hidden/SagaPost"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            fixed4 frag(v2f_img i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                // Contraste +12 e saturacao +8 (material ChatGPT).
                col.rgb = (col.rgb - 0.5) * 1.12 + 0.5;
                float lum = dot(col.rgb, fixed3(0.299, 0.587, 0.114));
                col.rgb = lerp(fixed3(lum, lum, lum), col.rgb, 1.08);
                // Vinheta storybook suave.
                float2 d = i.uv - 0.5;
                float vig = 1.0 - dot(d, d) * 0.55;
                col.rgb *= vig;
                return col;
            }
            ENDCG
        }
    }
}
