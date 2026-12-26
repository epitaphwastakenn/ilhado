Shader "Ilhado/FxSigil"
{
    Properties
    {
        _Tint ("Cor", Color) = (0.32, 0.78, 1, 1)
        _Boost ("Brilho", Float) = 2.2
        _Grow ("Desenhado", Range(0, 1)) = 1
        _Strength ("Forca", Float) = 1
        _Break ("Quebra", Range(0, 1)) = 0
        _Spin ("Giro", Float) = 0
        _Flat ("Plano solto", Float) = 0
        _Pool ("Luz no chao", Float) = 1
        _Cull ("Lado", Float) = 1
        _ZTest ("Teste de fundo", Float) = 8
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-70" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One, Zero One
            ZWrite Off
            ZTest [_ZTest]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float _Boost;
                float _Grow;
                float _Strength;
                float _Break;
                float _Spin;
                float _Flat;
                float _Pool;
                float _Cull;
                float _ZTest;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionOS = v.positionOS.xyz;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                return o;
            }

            float Span(float2 p, float2 a, float2 b)
            {
                float2 way = b - a;
                return length(p - a - way * saturate(dot(p - a, way) / dot(way, way)));
            }

            float2 Turned(float2 p, float angle)
            {
                float s, c;
                sincos(angle, s, c);
                return float2(p.x * c - p.y * s, p.x * s + p.y * c);
            }

            float Glyph(float2 p, float id)
            {
                float lean = lerp(0.28, 0.5, FxHash(float2(id, 3.1)));
                float side = FxHash(float2(id, 9.7)) < 0.5 ? -1.0 : 1.0;
                float d = Span(p, float2(-lean * side, -0.86), float2(-lean * side, 0.86));
                for (int k = 0; k < 3; k++)
                {
                    float from = floor(FxHash(float2(id, 17.0 + k * 5.3)) * 4.0) / 3.0 * 1.6 - 0.8;
                    float to = floor(FxHash(float2(id, 41.0 + k * 7.9)) * 4.0) / 3.0 * 1.6 - 0.8;
                    float back = FxHash(float2(id, 71.0 + k)) < 0.35 ? -lean : lean;
                    d = min(d, Span(p, float2(-lean * side, from), float2(back * side, to)));
                }
                return d;
            }

            float Drawn(float angle, float heads, float grow, float offset)
            {
                return smoothstep(0.0, 0.05, grow * 1.08 - frac(angle * heads + offset));
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.positionOS.xz * 2.0;
                float eye = i.positionCS.w;
                float cover = 1.0;
                if (_Flat < 0.5)
                {
                    float2 screen = GetNormalizedScreenSpaceUV(i.positionCS);
                    float raw = SampleSceneDepth(screen);
                    #if !UNITY_REVERSED_Z
                    raw = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, raw);
                    #endif
                    float3 world = ComputeWorldSpacePosition(screen, raw, UNITY_MATRIX_I_VP);
                    float3 local = TransformWorldToObject(world);
                    clip(0.5 - abs(local));
                    p = local.xz * 2.0;
                    float3 surface = normalize(cross(ddy(world), ddx(world)));
                    float3 up = normalize(TransformObjectToWorldDir(float3(0.0, 1.0, 0.0)));
                    cover = smoothstep(0.2, 0.55, abs(dot(surface, up))) * smoothstep(0.5, 0.34, abs(local.y));
                    eye = LinearEyeDepth(raw, _ZBufferParams);
                }
                float grow = saturate(_Grow);
                p /= lerp(0.55, 1.0, 1.0 - (1.0 - grow) * (1.0 - grow)) * (1.0 + _Break * 0.12);
                float r = length(p);
                clip(1.06 - r);
                float aa = clamp(fwidth(r) * 1.4, 0.0035, 0.05);
                float2 band = Turned(p, _Spin);
                float around = atan2(band.y, band.x) / TWO_PI + 0.5;
                float ink = (1.0 - smoothstep(0.007, 0.007 + aa, abs(r - 0.965))) * Drawn(around, 3.0, grow, 0.0);
                ink += (1.0 - smoothstep(0.0035, 0.0035 + aa, abs(r - 0.93))) * Drawn(around, 2.0, grow, 0.4) * 0.8;
                ink += (1.0 - smoothstep(0.005, 0.005 + aa, abs(r - 0.755))) * Drawn(around, 4.0, grow, 0.2);
                const float letters = 22.0;
                float cell = floor(around * letters);
                float2 spot = float2((frac(around * letters) - 0.5) * 2.0 * 1.25, (r - 0.843) / 0.062);
                float rune = 1.0 - smoothstep(0.09, 0.09 + aa * 16.0, Glyph(spot, cell));
                rune *= step(abs(spot.y), 1.15) * smoothstep(0.0, 0.12, grow * 1.25 - frac(cell * 0.381));
                float flicker = 0.75 + 0.45 * sin(_Time.y * 5.0 + cell * 2.4);
                ink += rune * flicker;
                float2 star = Turned(p, -_Spin * 1.6);
                float edge = 1.0;
                float node = 1.0;
                for (int k = 0; k < 8; k++)
                {
                    float a = k * TWO_PI / 8.0;
                    float b = (k + 3) * TWO_PI / 8.0;
                    float2 from = float2(cos(a), sin(a)) * 0.735;
                    float2 to = float2(cos(b), sin(b)) * 0.735;
                    edge = min(edge, Span(star, from, lerp(from, to, saturate(grow * 1.4 - 0.25))));
                    node = min(node, abs(length(star - from * 0.93) - 0.035));
                }
                ink += (1.0 - smoothstep(0.0028, 0.0028 + aa, edge)) * 0.75 * step(0.18, grow);
                ink += (1.0 - smoothstep(0.004, 0.004 + aa, node)) * smoothstep(0.5, 0.9, grow);
                ink += (1.0 - smoothstep(0.004, 0.004 + aa, abs(r - 0.275))) * Drawn(around, 1.0, grow, 0.7);
                float2 flame = p * float2(1.0 + 1.1 * smoothstep(-0.08, 0.2, p.y), 1.0) - float2(0.0, -0.045);
                float wick = length(flame) - 0.125 - 0.05 * smoothstep(0.0, 0.24, flame.y);
                ink += (1.0 - smoothstep(0.004, 0.004 + aa, abs(wick))) * smoothstep(0.55, 0.85, grow);
                float heart = smoothstep(0.06, -0.09, wick) * smoothstep(0.55, 0.9, grow);
                float wave = frac(_Time.y * 0.9);
                float ripple = exp(-pow((r - wave) * 9.0, 2.0)) * (1.0 - wave);
                float pool = (exp(-r * r * 3.0) * 0.3 + 0.12 * smoothstep(1.02, 0.7, r) + 0.2 * ripple + 0.16 * exp(-abs(r - 0.95) * 11.0)) * _Pool * grow;
                float haze = 0.7 + 0.6 * FxNoise(p * 5.0 + float2(_Time.y * 0.5, -_Time.y * 0.35));
                float gone = FxNoise(p * 8.0 + 3.7) * 0.65 + FxNoise(p * 19.0) * 0.35;
                float left = smoothstep(_Break * 1.25 - 0.25, _Break * 1.25, gone);
                float bright = 1.0 + 2.5 * _Break;
                float3 tint = _Tint.rgb * _Boost;
                float3 color = lerp(tint, (tint.r + tint.g + tint.b).xxx * 0.4, 0.2) * (min(ink, 1.7) * left * bright);
                color += tint * (pool * haze + heart * 0.4) * lerp(1.0, left, 0.7);
                return half4(color * (cover * _Strength * FxFogShare(eye)), 0.0);
            }
            ENDHLSL
        }
    }
}
