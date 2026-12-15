Shader "Custom/ARShadowReceiver"
{
    Properties
    {
        _ShadowColor ("Warna Bayangan", Color) = (0.1, 0.1, 0.1, 0.55)
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #include "UnityCG.cginc"
            #include "AutoLight.cginc"

            struct v2f
            {
                float4 pos : SV_POSITION;
                LIGHTING_COORDS(0,1)
            };

            fixed4 _ShadowColor;

            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                TRANSFER_VERTEX_TO_FRAGMENT(o);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float attenuation = LIGHT_ATTENUATION(i);
                fixed4 col = _ShadowColor;
                col.a = (1.0 - attenuation) * _ShadowColor.a;
                return col;
            }
            ENDCG
        }
    }
    Fallback "Transparent/Cutout/VertexLit"
}
