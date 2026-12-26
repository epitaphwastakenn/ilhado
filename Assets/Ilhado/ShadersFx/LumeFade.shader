Shader "Ilhado/LumeFade"
{
    Properties
    {
        _BaseMap ("Paleta", 2D) = "white" {}
        _Fade ("Some", Range(0, 1)) = 0
        _Scale ("Tamanho do grao", Float) = 9
        [HDR] _Edge ("Borda", Color) = (0.6, 3.2, 4.4, 1)
        _Band ("Largura da borda", Float) = 0.09
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            float4 _Edge;
            float _Fade;
            float _Scale;
            float _Band;
        CBUFFER_END

        float FadeHash(float3 p)
        {
            p = frac(p * 0.1031);
            p += dot(p, p.zyx + 31.32);
            return frac((p.x + p.y) * p.z);
        }

        float FadeNoise(float3 p)
        {
            float3 cell = floor(p);
            float3 f = frac(p);
            f = f * f * (3.0 - 2.0 * f);
            float a = lerp(FadeHash(cell), FadeHash(cell + float3(1.0, 0.0, 0.0)), f.x);
            float b = lerp(FadeHash(cell + float3(0.0, 1.0, 0.0)), FadeHash(cell + float3(1.0, 1.0, 0.0)), f.x);
            float c = lerp(FadeHash(cell + float3(0.0, 0.0, 1.0)), FadeHash(cell + float3(1.0, 0.0, 1.0)), f.x);
            float d = lerp(FadeHash(cell + float3(0.0, 1.0, 1.0)), FadeHash(cell + float3(1.0, 1.0, 1.0)), f.x);
            return lerp(lerp(a, b, f.y), lerp(c, d, f.y), f.z);
        }

        float FadeLeft(float3 positionWS)
        {
            float grain = FadeNoise(positionWS * _Scale) * 0.68 + FadeNoise(positionWS * _Scale * 2.9 + 7.3) * 0.32;
            return grain - _Fade * 1.12 + 0.06;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxLit.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
                o.uv = v.uv;
                return o;
            }

            half4 Frag(Varyings i, bool front : SV_IsFrontFace) : SV_Target
            {
                float left = FadeLeft(i.positionWS);
                clip(left);
                half3 normal = normalize(i.normalWS) * (front ? 1.0 : -1.0);
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                half edge = half(saturate(1.0 - left / max(0.001, _Band)) * saturate(_Fade * 14.0));
                half3 color = FxLit(i.positionWS, normal, albedo, i.positionCS) + half3(_Edge.rgb) * (edge * edge);
                return half4(FxOpaqueFog(color, i.positionCS), 1.0);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 toLight = normalize(_LightPosition - o.positionWS);
                #else
                float3 toLight = _LightDirection;
                #endif
                float4 place = TransformWorldToHClip(ApplyShadowBias(o.positionWS, normalWS, toLight));
                #if UNITY_REVERSED_Z
                place.z = min(place.z, UNITY_NEAR_CLIP_VALUE);
                #else
                place.z = max(place.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                o.positionCS = place;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                clip(FadeLeft(i.positionWS));
                return 0;
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                clip(FadeLeft(i.positionWS));
                return i.positionCS.z;
            }
            ENDHLSL
        }
    }
}
