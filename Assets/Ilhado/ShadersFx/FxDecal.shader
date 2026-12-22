Shader "Ilhado/FxDecal"
{
    Properties
    {
        _Map ("Marca", 2D) = "white" {}
        _Tint ("Cor", Color) = (0.03, 0.027, 0.025, 1)
        _Fade ("Presenca", Range(0, 1)) = 1
        _Heat ("Calor", Range(0, 1)) = 0
        [HDR] _Brand ("Brasa propria", Color) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-80" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Offset -2, -2
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxLit.hlsl"

            TEXTURE2D(_Map);
            SAMPLER(sampler_Map);

            CBUFFER_START(UnityPerMaterial)
                float4 _Map_ST;
                half4 _Tint;
                float _Fade;
                float _Heat;
                half4 _Brand;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half3 normalWS : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.uv = v.uv;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half4 map = SAMPLE_TEXTURE2D(_Map, sampler_Map, i.uv);
                half cover = saturate((map.a - (1.0 - half(_Fade))) / max(0.05, half(_Fade))) * saturate(half(_Fade) * 4.0);
                clip(cover - 0.004);
                half3 color = FxLit(i.positionWS, normalize(i.normalWS), _Tint.rgb * (0.7 + 0.6 * map.g), i.positionCS) * cover;
                float pulse = 0.5 + 0.7 * FxNoise(i.uv * 9.0 + float2(_Time.y * 0.6, -_Time.y * 0.4));
                half burn = saturate(map.r * half(_Heat * pulse));
                half3 glow = lerp(FxEmber(burn), _Brand.rgb * (burn * burn), saturate(_Brand.a)) * cover;
                return FxFog(color, cover, glow, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
