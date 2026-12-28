Shader "Saga/Outline"
{
    Properties
    {
        _Color ("Color", Color) = (0.13,0.07,0.19,1)
        _OutlineColor ("Outline Color", Color) = (0.13,0.07,0.19,1)
        _OutlineWidth ("Outline Width", Float) = 0.02
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Cull Front
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _OutlineColor;
            float _OutlineWidth;
            struct v2f { float4 pos : SV_POSITION; float fog : TEXCOORD0; };
            v2f vert(appdata_base v)
            {
                v2f o;
                float3 p = v.vertex.xyz + v.normal * _OutlineWidth;
                o.pos = UnityObjectToClipPos(float4(p, 1));
                float depth = -UnityObjectToViewPos(v.vertex).z;
                o.fog = exp(-depth * depth * 0.00008);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                return fixed4(_OutlineColor.rgb, 1);
            }
            ENDCG
        }
    }
    FallBack Off
}
