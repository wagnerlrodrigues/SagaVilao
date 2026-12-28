Shader "Saga/PremiumToon"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo", 2D) = "white" {}
        _BumpMap ("Normal", 2D) = "bump" {}
        _BumpScale ("Normal Scale", Float) = 0.6
        _ShadowTint ("Shadow Tint", Color) = (0.42,0.46,0.72,1)
        _ShadowStrength ("Shadow Strength", Range(0,1)) = 0.55
        _RimColor ("Rim Color", Color) = (1,0.88,0.66,1)
        _RimPower ("Rim Power", Float) = 3.0
        _RimStrength ("Rim Strength", Range(0,2)) = 0.32
        _SpecTint ("Spec Color", Color) = (1,1,1,1)
        _SpecPower ("Spec Power", Float) = 48
        _SpecStrength ("Spec Strength", Range(0,2)) = 0.35
        _GradientStrength ("Vertical Gradient", Range(0,1)) = 0.22
        _EmissionColor ("Emission", Color) = (0,0,0,1)
        _EmissionStrength ("Emission Strength", Float) = 1
        _Glossiness ("Glossiness (compat)", Float) = 0.3
        _Metallic ("Metallic (compat)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf PremiumToon fullforwardshadows
        #pragma target 3.0
        sampler2D _MainTex;
        sampler2D _BumpMap;
        fixed4 _Color;
        fixed4 _ShadowTint;
        fixed4 _RimColor;
        fixed4 _SpecTint;
        fixed4 _EmissionColor;
        float _BumpScale, _ShadowStrength, _RimPower, _RimStrength;
        float _SpecPower, _SpecStrength, _GradientStrength, _EmissionStrength;

        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
            float3 viewDir;
            fixed4 color : COLOR;
        };

        half4 LightingPremiumToon(SurfaceOutput s, half3 lightDir, half3 viewDir, half atten)
        {
            half ndl = dot(s.Normal, lightDir);
            half halfLambert = ndl * 0.5 + 0.5;
            // Terminador suave com banda cartoon.
            half band = smoothstep(0.32, 0.62, halfLambert);
            half diffuse = lerp(halfLambert, band, 0.65);
            // Sombra colorida: o terminador mistura o tom azul/roxo,
            // mas a magnitude vem da luz (passes aditivos nao estouram).
            fixed3 tint = lerp(_ShadowTint.rgb, fixed3(1,1,1), diffuse);
            fixed3 col = s.Albedo * _LightColor0.rgb * atten
                       * lerp(diffuse, diffuse * tint, _ShadowStrength);
            // Especular estilizado com corte suave.
            half3 h = normalize(lightDir + viewDir);
            half spec = pow(max(dot(s.Normal, h), 0), _SpecPower);
            spec = smoothstep(0.55, 0.85, spec) * _SpecStrength;
            col += _SpecTint.rgb * _LightColor0.rgb * spec * atten;
            return half4(col, s.Alpha);
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 tex = tex2D(_MainTex, IN.uv_MainTex);
            fixed3 albedo = tex.rgb * _Color.rgb * IN.color.rgb;
            // Gradiente vertical: base levemente mais escura/quente assenta o objeto.
            float grad = saturate(IN.worldPos.y * 0.14 + 0.45);
            albedo *= lerp(1.0 - _GradientStrength, 1.0 + _GradientStrength * 0.35, grad);
            o.Albedo = albedo;
            o.Alpha = tex.a * _Color.a;
            o.Normal = UnpackNormal(tex2D(_BumpMap, IN.uv_MainTex));
            o.Normal.xy *= _BumpScale;
            o.Normal = normalize(o.Normal);
            // Rim Fresnel quente.
            half fres = pow(1.0 - saturate(dot(normalize(IN.viewDir), o.Normal)), _RimPower);
            o.Emission = _EmissionColor.rgb * _EmissionStrength
                       + _RimColor.rgb * fres * _RimStrength;
        }
        ENDCG
    }
    FallBack "Standard"
}
