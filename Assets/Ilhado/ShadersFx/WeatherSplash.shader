Shader "Ilhado/WeatherSplash"
{
    Properties
    {
        _Amount ("Quantidade", Range(0, 1)) = 1
        _Reach ("Alcance", Float) = 22
        _Size ("Tamanho", Float) = 1
        _Life ("Duracao", Float) = 0.26
        _Opacity ("Opacidade", Float) = 0.5
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+40" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Offset -1, -1
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "WeatherCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Amount;
                float _Reach;
                float _Size;
                float _Life;
                float _Opacity;
            CBUFFER_END

            struct Attributes
            {
                float3 seed : POSITION;
                float3 corner : TEXCOORD0;
                float4 random : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float4 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0;
                o.positionCS = float4(2.0, 2.0, 2.0, 1.0);
                float4 random = v.random;
                float rate = lerp(1.5, 2.6, random.x);
                float beat = _WxTravel.y * rate + random.y * 17.0;
                float cycle = floor(beat);
                float age = (beat - cycle) / (rate * _Life);
                if (age > 1.0 || random.w > _Amount || WxStudio()) return o;
                if (v.corner.z > 0.5 && random.z > 0.45) return o;
                float2 seat = float2(FxHash(v.seed.xy * 57.0 + frac(cycle * 0.137) * 91.0), FxHash(v.seed.zx * 83.0 + frac(cycle * 0.211) * 67.0));
                float3 ahead = -UNITY_MATRIX_V[2].xyz;
                float2 middle = _WorldSpaceCameraPos.xz + ahead.xz * (_Reach * 0.3);
                float2 place = middle + (frac(seat - middle / _Reach) - 0.5) * _Reach;
                float ground = WxRoof(place);
                if (ground < WX_EMPTY || ground < _WxTravel.w + 0.03) return o;
                float2 slope = float2(WxRoof(place + float2(0.25, 0.0)), WxRoof(place + float2(0.0, 0.25))) - ground;
                if (any(abs(slope) > 0.35)) slope = 0.0;
                float3 normal = normalize(float3(-slope.x, 0.25, -slope.y));
                float3 base = float3(place.x, ground, place.y) + normal * 0.012;
                float3 toEye = _WorldSpaceCameraPos.xyz - base;
                float dist = length(toEye);
                float fade = 1.0 - smoothstep(_Reach * 0.36, _Reach * 0.62, dist);
                if (fade <= 0.0) return o;
                float big = _Size * lerp(0.7, 1.35, random.z);
                float3 position;
                if (v.corner.z > 0.5)
                {
                    float3 tangent = normalize(cross(normal, float3(0.0, 0.0, 1.0)));
                    float3 other = cross(tangent, normal);
                    float reach = lerp(0.02, 0.085, sqrt(age)) * big;
                    position = base + (tangent * v.corner.x + other * v.corner.y) * max(reach, WxPixel(dist) * 1.5);
                }
                else
                {
                    float3 side = normalize(cross(float3(0.0, 1.0, 0.0), toEye));
                    position = base + side * (v.corner.x * 0.06 * big) + float3(0.0, (v.corner.y * 0.5 + 0.5) * 0.12 * big - 0.012, 0.0);
                }
                half3 light = WxLight(base + normal * 0.1, 0.25, 0.5) + half3(0.6, 0.74, 1.0) * half(_WxFlash.w * 0.4);
                o.positionCS = TransformWorldToHClip(position);
                o.color = half4(light * half3(0.92, 0.97, 1.0) * 1.15, fade * _Opacity);
                o.uv = float4(v.corner, age);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float age = i.uv.w;
                half shape;
                if (i.uv.z > 0.5)
                {
                    float d = length(i.uv.xy);
                    shape = half(smoothstep(0.5, 0.78, d) * smoothstep(1.0, 0.86, d) * (1.0 - age) * 0.8);
                }
                else
                {
                    float2 p = float2(i.uv.x, i.uv.y * 0.5 + 0.5);
                    shape = 0.0;
                    for (int k = -1; k <= 1; k++)
                    {
                        float2 drop = float2(k * 0.72 * age, 4.0 * age * (1.0 - age) * (0.86 - abs(k) * 0.24) + 0.05);
                        float2 gap = (p - drop) * float2(1.0, 1.7);
                        shape = max(shape, half(smoothstep(0.2, 0.09, length(gap))));
                    }
                    shape *= half(1.0 - age * age);
                }
                half alpha = saturate(shape * i.color.a);
                clip(alpha - 0.01);
                return FxFog(i.color.rgb * alpha, alpha, 0.0, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
