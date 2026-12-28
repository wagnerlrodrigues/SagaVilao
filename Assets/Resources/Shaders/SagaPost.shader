Shader "Hidden/SagaPost"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BloomTex ("Bloom", 2D) = "black" {}
        _Threshold ("Bloom Threshold", Float) = 1.0
        _BloomIntensity ("Bloom Intensity", Float) = 0.4
        _BlurDir ("Blur Direction", Vector) = (1,0,0,0)
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        // Pass 0: bright-pass (so emissivos acima do threshold).
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Threshold;
            fixed4 frag(v2f_img i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                float lum = dot(col.rgb, fixed3(0.299, 0.587, 0.114));
                float soft = saturate((lum - _Threshold) * 2.0);
                return fixed4(col.rgb * soft, 1);
            }
            ENDCG
        }
        // Pass 1: blur gaussiano 9 taps (direcao via _BlurDir).
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float4 _BlurDir;
            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 step = _MainTex_TexelSize.xy * _BlurDir.xy * 1.5;
                fixed4 col = tex2D(_MainTex, i.uv) * 0.227;
                col += tex2D(_MainTex, i.uv + step) * 0.194;
                col += tex2D(_MainTex, i.uv - step) * 0.194;
                col += tex2D(_MainTex, i.uv + step * 2.0) * 0.121;
                col += tex2D(_MainTex, i.uv - step * 2.0) * 0.121;
                col += tex2D(_MainTex, i.uv + step * 3.0) * 0.054;
                col += tex2D(_MainTex, i.uv - step * 3.0) * 0.054;
                col += tex2D(_MainTex, i.uv + step * 4.0) * 0.016;
                col += tex2D(_MainTex, i.uv - step * 4.0) * 0.016;
                return col;
            }
            ENDCG
        }
        // Pass 2: composite bloom + contraste/saturacao/vinheta.
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            sampler2D _BloomTex;
            float _BloomIntensity;
            fixed4 frag(v2f_img i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                col.rgb += tex2D(_BloomTex, i.uv).rgb * _BloomIntensity;
                col.rgb = (col.rgb - 0.5) * 1.12 + 0.5;
                float lum = dot(col.rgb, fixed3(0.299, 0.587, 0.114));
                col.rgb = lerp(fixed3(lum, lum, lum), col.rgb, 1.08);
                float2 d = i.uv - 0.5;
                float vig = 1.0 - dot(d, d) * 0.55;
                col.rgb *= vig;
                return col;
            }
            ENDCG
        }
    }
}
