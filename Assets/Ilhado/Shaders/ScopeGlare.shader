Shader "Ilhado/ScopeGlare"
{
    Properties
    {
        _Strength("Strength", Float) = 1
        _Core("Core", Color) = (1, 0.987, 0.955, 1)
        _Warm("Warm", Color) = (1, 0.556, 0.151, 1)
        _Shape("Core size, halo size, ray length, ray width", Vector) = (0.07, 0.3, 0.36, 0.022)
        _Gain("Core, halo, rays, cover", Vector) = (8, 1, 2.8, 0.97)
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+80" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "PreviewType" = "Plane" }

        Pass
        {
            Name "Glare"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex GlareVertex
            #pragma fragment GlareFragment
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Core;
                float4 _Warm;
                float4 _Shape;
                float4 _Gain;
                float _Strength;
            CBUFFER_END

            static const float lensRadius = 0.07;
            static const float leastPixels = 2.5;
            static const float bodyDepth = 0.9;
            static const float goldenTurn = 2.39996;
            static const int sightSamples = 16;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                nointerpolation float2 seen : TEXCOORD1;
            };

            float Sight(float4 lens)
            {
                float2 middle = lens.xy / lens.w * 0.5 + 0.5;
                #if UNITY_UV_STARTS_AT_TOP
                middle.y = 1.0 - middle.y;
                #endif
                float2 spread = max(lensRadius * abs(float2(UNITY_MATRIX_P._m00, UNITY_MATRIX_P._m11)) * 0.5 / lens.w, leastPixels / _ScreenParams.xy);
                float open = 0.0;
                for (int i = 0; i < sightSamples; i++)
                {
                    float2 turn;
                    sincos(i * goldenTurn, turn.y, turn.x);
                    float2 uv = middle + turn * spread * sqrt((i + 0.5) / sightSamples);
                    float scene = LinearEyeDepth(SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0.0).r, _ZBufferParams);
                    open += step(lens.w - bodyDepth, scene);
                }
                return open / sightSamples;
            }

            Varyings GlareVertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv * 2.0 - 1.0;
                float4 lens = TransformObjectToHClip(float3(0.0, 0.0, 0.0));
                float haze = DistanceFogAvailable() ? DistanceFogOcclusionFactor(lens.w - _ProjectionParams.y) : 1.0;
                output.seen = float2(lens.w > 0.1 ? smoothstep(0.0, 0.6, Sight(lens)) : 0.0, lerp(0.3, 1.0, sqrt(saturate(haze))));
                return output;
            }

            float Ray(float2 p, float width, float reach)
            {
                return exp(-abs(p.y) / (width * (0.35 + exp(-abs(p.x) / reach)))) * exp(-abs(p.x) / reach);
            }

            float4 GlareFragment(Varyings input) : SV_Target
            {
                float2 p = input.uv;
                float reach = length(p);
                float edge = smoothstep(1.0, 0.55, reach);
                float strength = _Strength * input.seen.x * input.seen.y;
                float2 turn;
                sincos(0.42 + sin(_Time.y * 1.7) * 0.07, turn.y, turn.x);
                float2 q = float2(dot(p, turn), dot(p, float2(-turn.y, turn.x)));
                float2 d = float2(q.x + q.y, q.x - q.y) * 0.70711;
                float core = exp(-reach * reach / (_Shape.x * _Shape.x));
                float halo = exp(-reach * reach / (_Shape.y * _Shape.y));
                float mist = exp(-reach / (_Shape.y * 1.1));
                float rays = Ray(p, _Shape.w, _Shape.z) + 0.55 * Ray(p.yx, _Shape.w, _Shape.z * 0.55) + 0.6 * (Ray(d, _Shape.w * 0.8, _Shape.z * 0.42) + Ray(d.yx, _Shape.w * 0.8, _Shape.z * 0.42));
                float3 light = _Core.rgb * (core * _Gain.x + rays * _Gain.z) + _Warm.rgb * (halo * _Gain.y + mist * _Gain.y * 0.45 + rays * 0.6);
                float cover = saturate(core + halo * 0.95 + mist * 0.4 + rays * 0.8) * _Gain.w;
                float amount = edge * saturate(strength);
                return float4(light * (edge * strength), cover * amount);
            }
            ENDHLSL
        }
    }
}
