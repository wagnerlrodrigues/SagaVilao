// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Saga/Water"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (0.16,0.62,0.85,0.88)
        _DeepColor ("Deep Color", Color) = (0.05,0.35,0.62,0.95)
        _FoamColor ("Foam Color", Color) = (0.94,0.98,1,1)
        _FoamWidth ("Foam Width", Float) = 0.18
        _WaveSpeed ("Wave Speed", Float) = 1.6
        _WaveHeight ("Wave Height", Float) = 0.05
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        CGPROGRAM
        #pragma surface surf Lambert vertex:vert alpha:fade
        #pragma target 3.0
        sampler2D _CameraDepthTexture;
        fixed4 _Color, _DeepColor, _FoamColor;
        float _FoamWidth, _WaveSpeed, _WaveHeight;
        struct Input
        {
            float3 worldPos;
            float4 screenPos;
            float2 uv_MainTex;
        };
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float3 wp = mul(unity_ObjectToWorld, v.vertex).xyz;
            float wave = sin(wp.x * 1.5 + _Time.y * _WaveSpeed * 2.0)
                       + cos(wp.z * 1.2 + _Time.y * _WaveSpeed * 1.5);
            v.vertex.y += wave * _WaveHeight;
            o.screenPos = ComputeScreenPos(UnityObjectToClipPos(v.vertex));
        }
        void surf(Input IN, inout SurfaceOutput o)
        {
            // Gradiente + faixas de correnteza animadas.
            float flow = sin(IN.worldPos.x * 0.35 - _Time.y * 2.2
                           + sin(IN.worldPos.z * 2.4) * 1.2) * 0.5 + 0.5;
            fixed3 col = lerp(_DeepColor.rgb, _Color.rgb, 0.35 + flow * 0.45);
            float alpha = lerp(_DeepColor.a, _Color.a, flow);
            // Espuma de borda via depth texture (Gemini); se a depth
            // estiver indisponivel, sceneDepth fica longe e nao ha espuma.
            float2 suv = IN.screenPos.xy / max(IN.screenPos.w, 0.0001);
            float sceneDepth = LinearEyeDepth(
                SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, suv));
            float waterDepth = IN.screenPos.w;
            float diff = sceneDepth - waterDepth;
            float foam = 1.0 - saturate(diff / max(_FoamWidth, 0.01));
            foam = smoothstep(0.55, 0.98, foam) * step(0.02, diff);
            // Espuma de margem garantida pelas bordas do plano (UV),
            // independente da depth texture estar disponivel.
            float edge = 1.0 - saturate(min(IN.uv_MainTex.y, 1.0 - IN.uv_MainTex.y) / 0.16);
            foam = max(foam, smoothstep(0.35, 1.0, edge) * 0.85);
            // Quebra a espuma com ruido animado p/ nao virar faixa solida.
            float n = sin(IN.worldPos.x * 6.0 + _Time.y * 3.0)
                    * sin(IN.worldPos.z * 7.0 - _Time.y * 2.0);
            foam *= saturate(0.75 + n * 0.35);
            col = lerp(col, _FoamColor.rgb, foam);
            alpha = max(alpha, foam);
            o.Albedo = col;
            o.Alpha = alpha;
            o.Emission = col * 0.18;
        }
        ENDCG
    }
    FallBack "Transparent/Diffuse"
}
