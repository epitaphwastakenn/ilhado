Shader "Ilhado/WellShafts"
{
    Properties
    {
        _Tint ("Cor da luz", Color) = (0.72, 0.87, 1, 1)
        _Warm ("Cor do sol", Color) = (1, 0.92, 0.78, 1)
        _Strength ("Forca", Range(0, 2)) = 0.3
        _Radius ("Raio", Float) = 4.6
        _Height ("Altura", Float) = 5.4
        _Fall ("Alcance", Float) = 2.3
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One, Zero One
            ZWrite Off
            ZTest Always
            Cull Front

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float4 _Warm;
                float _Strength;
                float _Radius;
                float _Height;
                float _Fall;
            CBUFFER_END

            float _WellSteps;

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 middleWS : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.middleWS = TransformObjectToWorld(float3(0.0, 0.0, 0.0));
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                float3 eye = _WorldSpaceCameraPos - i.middleWS;
                float3 way = i.positionWS - _WorldSpaceCameraPos;
                float range = max(length(way), 0.01);
                float3 ray = way / range;
                float scene = LinearEyeDepth(SampleSceneDepth(GetNormalizedScreenSpaceUV(i.positionCS)), _ZBufferParams) * range / max(i.positionCS.w, 0.01);
                float flat = max(dot(ray.xz, ray.xz), 0.0001);
                float middle = -dot(eye.xz, ray.xz) / flat;
                float2 closest = eye.xz + ray.xz * middle;
                float inside = _Radius * _Radius - dot(closest, closest);
                if (inside <= 0.0) return 0.0;
                float half_ = sqrt(inside / flat);
                float rise = abs(ray.y) < 0.0001 ? 0.0001 : ray.y;
                float low = -eye.y / rise;
                float high = (_Height - eye.y) / rise;
                float from = max(0.0, max(middle - half_, min(low, high)));
                float to = min(min(scene, middle + half_), max(low, high));
                if (to <= from) return 0.0;
                int steps = _WellSteps < 1.0 ? 20 : (int)clamp(_WellSteps * 0.55, 8.0, 20.0);
                float stride = (to - from) / steps;
                float at = from + stride * (0.25 + 0.5 * FxHash(floor(i.positionCS.xy) + frac(_Time.y) * 61.0));
                float2 light = 0.0;
                for (int k = 0; k < steps; k++)
                {
                    float3 p = eye + ray * at;
                    float2 foot = p.xz + float2(0.2, -0.5) * p.y * 0.45;
                    float edge = smoothstep(_Radius, _Radius - 1.3, length(p.xz));
                    float fade = exp(-max(p.y, 0.0) / _Fall) * smoothstep(_Height, _Height * 0.6, p.y);
                    float time = _Time.y;
                    float column = FxNoise(foot * 1.05 + float2(time * 0.045, 3.0)) * 0.62 + FxNoise(foot * 2.7 + float2(11.0, time * -0.06)) * 0.38;
                    float shaft = smoothstep(0.50, 0.80, column);
                    float dust = 0.75 + 0.5 * FxNoise3(p * 1.7 + float3(0.0, time * -0.12, 0.0));
                    light += float2(0.09, shaft) * (edge * fade * dust);
                    at += stride;
                }
                light *= stride * _Strength * lerp(1.0, 0.16, smoothstep(0.08, 0.55, -ray.y)) * lerp(0.5, 1.0, smoothstep(_Radius - 2.0, _Radius + 0.4, length(eye.xz)));
                float3 color = _Tint.rgb * light.x + lerp(_Tint.rgb, _Warm.rgb, 0.45) * light.y;
                return float4(clamp(color, 0.0, 2.0), 0.0);
            }
            ENDHLSL
        }
    }
}
