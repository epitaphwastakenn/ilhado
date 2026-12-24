Shader "Ilhado/BlackWater"
{
    Properties
    {
        _Deep ("Cor do fundo", Color) = (0.006, 0.013, 0.014, 1)
        _Murk ("Turvo por metro", Vector) = (7.5, 5.6, 5.0, 0)
        _Swell ("Ondulacao", Range(0, 1)) = 0.35
        _Drips ("Pingos", Range(0, 1)) = 0.5
        _Mirror ("Espelho", Range(0, 1)) = 0.85
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One Zero, Zero One
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Deep;
                float4 _Murk;
                float _Swell;
                float _Drips;
                half _Mirror;
            CBUFFER_END

            #define MIRROR_STEPS 24

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }

            float Wave(float2 p)
            {
                float time = _Time.y;
                return FxNoise(p * 1.3 + float2(time * 0.11, time * 0.07)) + 0.5 * FxNoise(p * 3.1 - float2(time * 0.16, time * 0.05) + 7.0);
            }

            float2 Drip(float2 p)
            {
                float2 cell = floor(p * 0.55);
                float seed = FxHash(cell + 5.7);
                float clock = _Time.y * (0.21 + 0.16 * seed) + seed * 17.0;
                float2 spot = 0.25 + 0.5 * float2(FxHash(cell + floor(clock) * 1.3), FxHash(cell.yx + floor(clock) * 2.9));
                float2 way = p * 0.55 - cell - spot;
                float range = length(way);
                float age = frac(clock);
                float front = range - age * 0.36;
                return way / max(range, 0.01) * (sin(front * 90.0) * smoothstep(0.08, 0.0, abs(front)) * (1.0 - age) * (1.0 - age) * smoothstep(0.42, 0.3, range));
            }

            float2 Project(float3 position, out float eye)
            {
                float4 clip = TransformWorldToHClip(position);
                eye = clip.w;
                float2 uv = clip.xy / clip.w * 0.5 + 0.5;
                #if UNITY_UV_STARTS_AT_TOP
                uv.y = 1.0 - uv.y;
                #endif
                return uv;
            }

            half4 Mirror(float3 from, float3 ray)
            {
                float stride = 0.14;
                float at = 0.12;
                float before = 0.0;
                half4 found = 0.0;
                for (int k = 0; k < MIRROR_STEPS; k++)
                {
                    float eye;
                    float2 uv = Project(from + ray * at, eye);
                    if (eye < 0.05 || any(uv < 0.0) || any(uv > 1.0)) break;
                    float scene = LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
                    float behind = eye - scene;
                    if (behind > 0.0 && behind < stride * 1.6 + 0.12)
                    {
                        float low = before;
                        float high = at;
                        for (int n = 0; n < 5; n++)
                        {
                            float mid = (low + high) * 0.5;
                            uv = Project(from + ray * mid, eye);
                            if (eye > LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams)) high = mid;
                            else low = mid;
                        }
                        uv = Project(from + ray * high, eye);
                        float miss = abs(eye - LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams));
                        float close = 0.12 + 0.03 * eye;
                        if (miss > close * 2.0)
                        {
                            before = at;
                            stride *= 1.16;
                            at += stride;
                            continue;
                        }
                        float2 edge = smoothstep(0.0, 0.1, uv) * smoothstep(0.0, 0.1, 1.0 - uv);
                        found = half4(SampleSceneColor(uv), half(edge.x * edge.y * (1.0 - smoothstep(close, close * 2.0, miss)) * (1.0 - smoothstep(12.0, 22.0, at))));
                        break;
                    }
                    before = at;
                    stride *= 1.16;
                    at += stride;
                }
                return found;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                float eye = i.positionCS.w;
                float2 screen = GetNormalizedScreenSpaceUV(i.positionCS);
                float2 p = i.positionWS.xz;
                const float reach = 0.06;
                float here = Wave(p);
                float2 slope = float2(Wave(p + float2(reach, 0.0)) - here, Wave(p + float2(0.0, reach)) - here) / reach * (0.05 * _Swell);
                slope += Drip(p) * (0.16 * _Drips);
                float calm = 1.0 / (1.0 + eye * 0.09);
                slope *= calm;
                float3 normal = normalize(float3(-slope.x, 1.0, -slope.y));

                float2 bent = screen + mul((float3x3)UNITY_MATRIX_V, normal - float3(0.0, 1.0, 0.0)).xy * (0.35 / max(1.0, eye));
                float under = LinearEyeDepth(SampleSceneDepth(bent), _ZBufferParams);
                if (under < eye)
                {
                    bent = screen;
                    under = LinearEyeDepth(SampleSceneDepth(screen), _ZBufferParams);
                }
                float depth = max(0.0, under - eye) * saturate(view.y * 1.1 + 0.05);
                half3 through = half3(exp(-_Murk.xyz * depth));
                half3 color = SampleSceneColor(bent) * through * half3(0.72, 0.82, 0.8) + _Deep.rgb * (1.0 - through);

                float facing = saturate(dot(normal, view));
                half fresnel = half(0.035 + 0.965 * pow(saturate(1.0 - facing), 5.0));
                float3 ray = reflect(-view, normal);
                ray.y = max(ray.y, 0.02);
                half4 mirror = Mirror(i.positionWS + normal * 0.02, normalize(ray));
                half3 dim = SampleSH(half3(0.0, 1.0, 0.0)) * 0.3;
                color = lerp(color, lerp(dim, mirror.rgb, mirror.a), saturate(fresnel * 1.35 + 0.05) * _Mirror);

                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = i.positionWS;
                inputData.normalizedScreenSpaceUV = screen;
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light lamp = GetAdditionalLight(lightIndex, i.positionWS, half4(1.0, 1.0, 1.0, 1.0), true);
                    half gleam = half(saturate(dot(normal, normalize(lamp.direction + view))));
                    color += lamp.color * (lamp.distanceAttenuation * lamp.shadowAttenuation) * (pow(gleam, 700.0) * 5.0 + pow(gleam, 90.0) * 0.22);
                LIGHT_LOOP_END
                #endif

                half edge = half(1.0 - smoothstep(0.0, 0.035, depth));
                color = lerp(color, SampleSceneColor(screen) * 0.8, edge * 0.7);
                half clear = FxFogShare(eye);
                return half4(lerp(half3(unity_FogColor.rgb), color, clear), 1.0);
            }
            ENDHLSL
        }
    }
}
