Shader "Unlit/Grid"
{
    Properties
    {
        [HDR] _Colour ("Colour", Color) = (0.255, 0.0, 0.0, 1)
        [HDR] _Colour_2 ("Colour 2", Color) = (0.0, 0.0, 0.0, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float3 pos : TEXCOORD1;
                float4 vertex : SV_POSITION;
            };

            float4 _Colour;
            float4 _Colour_2;
            
            sampler2D _MainTex;
            float4 _MainTex_ST;

            v2f vert (appdata v)
            {
                v2f output;
                output.vertex = TransformObjectToHClip(v.vertex.xyz);
                output.uv = TRANSFORM_TEX(v.uv, _MainTex);
                output.pos = v.vertex.xyz;
                return output;
            }

            float4 frag(v2f i) : SV_Target
            {
                float3 dir = normalize(i.pos);
                float4 gradientColor = lerp(_Colour_2, _Colour, smoothstep(.8, 1.5, dir.y));
                return float4(gradientColor);
            }
            ENDHLSL
        }
    }
}
