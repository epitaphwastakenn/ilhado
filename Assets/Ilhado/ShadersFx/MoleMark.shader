Shader "Ilhado/MoleMark"
{
    Properties
    {
        _Kind ("0 rachadura na parede, 1 queimado, 2 sulco, 3 chao rachado", Float) = 0
        _Size ("Raio em metros", Float) = 4
        _Open ("Abertura", Range(0, 1)) = 1
        _Heat ("Calor", Range(0, 1)) = 0
        _Fade ("Presenca", Range(0, 1)) = 1
        _Seed ("Semente", Float) = 0
        _Tint ("Cor", Color) = (0.022, 0.019, 0.017, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-78" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Offset -3, -3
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
            #include "MoleHole.hlsl"

            half4 _MoleDark;

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                float _Kind;
                float _Size;
                float _Open;
                float _Heat;
                float _Fade;
                float _Seed;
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

            float2 Plates(float2 p, out float2 cell)
            {
                float2 base = floor(p);
                float near = 9.0;
                float next = 9.0;
                cell = 0.0;
                [unroll] for (int y = -1; y <= 1; y++)
                {
                    [unroll] for (int x = -1; x <= 1; x++)
                    {
                        float2 at = base + float2(x, y);
                        float2 spot = at + 0.15 + 0.7 * float2(FxHash(at + _Seed), FxHash(at + _Seed + 31.7));
                        float reach = length(p - spot);
                        if (reach < near)
                        {
                            next = near;
                            near = reach;
                            cell = at;
                        }
                        else next = min(next, reach);
                    }
                }
                return float2(next - near, near);
            }

            float Shards(float2 p, float count, float rows, out float2 cell)
            {
                float r = length(p);
                float2 q = float2(atan2(p.y, p.x) / 6.2831853 * count, log(r + 0.35) * rows);
                float2 base = floor(q);
                float near = 9.0;
                float next = 9.0;
                float2 first = 0.0;
                float2 second = 0.0;
                cell = 0.0;
                [unroll] for (int y = -1; y <= 1; y++)
                {
                    [unroll] for (int x = -1; x <= 1; x++)
                    {
                        float2 at = base + float2(x, y);
                        float2 key = float2(at.x - count * floor(at.x / count), at.y);
                        float2 spot = at + 0.12 + 0.76 * float2(FxHash(key + _Seed), FxHash(key + _Seed + 31.7));
                        float reach = length(q - spot);
                        if (reach < near)
                        {
                            next = near;
                            second = first;
                            near = reach;
                            first = spot;
                            cell = key;
                        }
                        else if (reach < next)
                        {
                            next = reach;
                            second = spot;
                        }
                    }
                }
                float2 way = second - first;
                return abs(dot(q - (first + second) * 0.5, way)) / max(0.0001, length(way)) * max(r, 0.25) * 0.62;
            }

            float2 Cracks(float2 p, float reach, float width)
            {
                float r = length(p);
                float2 bent = p + (float2(FxNoise(p * 5.0 + _Seed), FxNoise(p * 5.0 + 40.0 + _Seed)) - 0.5) * 0.11;
                float2 cell;
                float edge = Shards(bent, 11.0, 1.75, cell);
                float limit = reach * (0.5 + 0.75 * FxHash(cell + 5.0));
                float grown = saturate((limit - r) / max(0.2, reach * 0.6));
                float wide = width * (0.12 + 0.9 * grown * grown) * (0.55 + 0.9 * FxHash(cell + 8.0));
                float lines = (1.0 - smoothstep(wide * 0.4, wide + 0.006, edge)) * smoothstep(0.0, 0.1, grown);
                float2 other;
                float2 small = Plates(bent * 2.3 + 9.0, other);
                float inner = saturate((reach * 0.42 - r) / max(0.2, reach * 0.3)) * step(0.4, FxHash(other + 12.0));
                float thin = max(width * 0.6 * inner, 0.001);
                lines = max(lines, (1.0 - smoothstep(thin * 0.4, thin, small.x)) * smoothstep(0.0, 0.2, inner));
                return float2(lines, exp(-edge * 8.0) * grown);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_BRANCH
                if (_Kind < 0.5) MoleCut(i.positionWS);
                float2 p = i.uv * _Size;
                float r = length(i.uv);
                float cover = 0.0;
                float ember = 0.0;
                half3 tint = _Tint.rgb;
                float soot = 0.0;
                if (_Kind < 0.5 || _Kind > 2.5)
                {
                    float wall = step(_Kind, 0.5);
                    float open = saturate(_Open);
                    float2 crack = Cracks(p, _Size * lerp(0.12, 0.92, open), lerp(0.016, 0.105, open * open) * lerp(0.8, 1.0, wall));
                    cover = crack.x * 0.96;
                    float close = saturate(1.0 - length(p) / (_Size * 0.85));
                    float pulse = 0.72 + 0.5 * FxNoise(p * 1.6 + float2(_Time.y * 2.4, -_Time.y * 1.7));
                    ember = (crack.x * (0.3 + 0.62 * close) + crack.y * 0.2 * close) * _Heat * pulse * smoothstep(0.02, 0.4, open);
                    cover = max(cover, crack.y * 0.35 * open);
                    cover *= smoothstep(1.0, 0.86, r);
                    ember *= smoothstep(1.0, 0.8, r);
                }
                else if (_Kind < 1.5)
                {
                    float angle = atan2(i.uv.y, i.uv.x);
                    float ray = FxNoise(float2(angle * 3.2 + _Seed, r * 1.3)) * 0.55 + FxNoise(float2(angle * 9.0, r * 2.1 + _Seed)) * 0.45;
                    float body = smoothstep(1.0, 0.18, r + (ray - 0.5) * 0.62);
                    float grain = FxFractal(p * 1.7 + _Seed);
                    cover = saturate(body * 1.45 * (0.62 + 0.6 * grain)) * smoothstep(1.0, 0.9, r);
                    float2 cell;
                    float vein = Shards(p + (FxNoise(p * 4.0) - 0.5) * 0.14, 13.0, 2.4, cell);
                    vein = (1.0 - smoothstep(0.02, 0.075, vein)) * step(0.3, FxHash(cell + 2.0));
                    ember = (vein * smoothstep(0.62, 0.1, r + (grain - 0.5) * 0.5) + smoothstep(0.3, 0.02, r + (grain - 0.5) * 0.35) * 0.7) * _Heat * (0.7 + 0.6 * FxNoise(p * 2.0 + _Time.y * 0.35));
                }
                else
                {
                    float x = abs(i.uv.x);
                    float link = abs(frac(i.uv.y * 9.0) - 0.5) * 2.0;
                    float worn = FxFractal(p * 3.1 + _Seed);
                    float belt = smoothstep(0.17, 0.11, abs(x - 0.42));
                    float drag = smoothstep(0.62, 0.3, worn + x * 0.42) * smoothstep(0.95, 0.6, x);
                    cover = saturate(belt * (0.42 + 0.5 * smoothstep(0.25, 0.55, link)) + drag * 0.5) * (0.55 + 0.65 * worn) * smoothstep(1.0, 0.8, abs(i.uv.y));
                    tint = lerp(_MoleDark.rgb * 0.4, _Tint.rgb, 0.35);
                    ember = drag * step(0.72, FxNoise(p * 7.0)) * _Heat * 0.55;
                }
                cover = saturate(cover * _Fade);
                ember *= _Fade;
                clip(cover + ember - 0.004);
                half3 color = FxLit(i.positionWS, normalize(i.normalWS), tint, i.positionCS) * half(cover);
                return FxFog(color, half(cover), MoleEmber(half(ember)), i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
