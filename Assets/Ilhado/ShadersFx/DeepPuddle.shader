Shader "Ilhado/DeepPuddle"
{
    Properties
    {
        _Deep ("Agua", Color) = (0.008, 0.02, 0.024, 1)
        [HDR] _Glow ("Brilho", Color) = (0.12, 0.72, 0.64, 1)
        _Open ("Abertura", Range(0, 1)) = 1
        _Boil ("Fervura", Range(0, 1)) = 0
        _Seed ("Semente", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-10" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Back
            Offset -1, -1

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Deep;
                half4 _Glow;
                float _Open;
                float _Boil;
                float _Seed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.uv = v.uv * 2.0 - 1.0;
                return o;
            }

            float Surface(float2 p, float range)
            {
                float time = _Time.y;
                float calm = FxNoise(p * 2.4 + float2(time * 0.23, _Seed)) * 0.5 + sin(range * 16.0 - time * 3.1) * 0.12;
                float wild = FxNoise(p * 7.0 + float2(_Seed, time * 3.4)) * 0.8 + FxNoise(p * 13.0 - float2(time * 4.1, _Seed)) * 0.45 + sin(range * 30.0 - time * 15.0) * 0.25;
                return lerp(calm, wild, _Boil);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float range = length(i.uv);
                float2 way = i.uv / max(range, 0.001);
                float ragged = (FxNoise(way * 1.7 + _Seed) - 0.5) * 0.34 + (FxNoise(way * 4.3 - _Seed) - 0.5) * 0.14;
                float edge = _Open * (0.86 + ragged) - range;
                clip(edge);
                float2 p = i.positionWS.xz;
                const float reach = 0.03;
                float here = Surface(p, range);
                float2 slope = float2(Surface(p + float2(reach, 0.0), range) - here, Surface(p + float2(0.0, reach), range) - here) / reach;
                float3 normal = normalize(float3(-slope.x * 0.05, 1.0, -slope.y * 0.05));
                float3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                half fresnel = half(0.04 + 0.7 * pow(saturate(1.0 - dot(normal, view)), 4.0));
                half3 color = _Deep.rgb + SampleSH(normal) * fresnel * 0.6;
                half rim = half(smoothstep(0.07, 0.0, edge));
                half foam = half(smoothstep(0.62, 0.95, here) * _Boil);
                half pulse = half(0.75 + 0.25 * sin(_Time.y * 14.0));
                half3 glow = _Glow.rgb * (rim * (0.16 + 2.6 * _Boil * pulse) + foam * 1.7 + _Boil * pulse * 0.22 * half(smoothstep(0.0, 0.7, range)));
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = i.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light lamp = GetAdditionalLight(lightIndex, i.positionWS, half4(1.0, 1.0, 1.0, 1.0));
                    half gleam = half(saturate(dot(normal, normalize(lamp.direction + view))));
                    color += lamp.color * lamp.distanceAttenuation * (pow(gleam, 420.0) * 3.0 + pow(gleam, 40.0) * 0.12);
                LIGHT_LOOP_END
                #endif
                half alpha = half(smoothstep(0.0, 0.03, edge) * lerp(0.82, 0.95, saturate(edge * 4.0)));
                return FxFog(color * alpha, alpha, glow * alpha, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
