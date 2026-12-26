Shader "Ilhado/HollowBoard"
{
    Properties
    {
        [HDR] _Line ("Risco", Color) = (1.75, 1.08, 0.34, 1)
        [HDR] _Doom ("Vai cair", Color) = (1.5, 0.75, 0.16, 1)
        [HDR] _Abyss ("Fundo", Color) = (0.12, 0.9, 1.3, 1)
        _Stone ("Laje", Color) = (0.2, 0.24, 0.31, 1)
        _Tile ("Lado da casa", Float) = 5
        _Count ("Casas por lado", Float) = 12
        _Deep ("Fundura", Float) = 16
        _Show ("Aparece", Range(0, 1)) = 1
        _Even ("Casas pares", Vector) = (0, 0, 0, 0)
        _Odd ("Casas impares", Vector) = (0, 0, 0, 0)
        _Axis ("Eixo", Vector) = (1, 0, 0, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Back
            Offset -2, -2

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Line;
                float4 _Doom;
                float4 _Abyss;
                float4 _Stone;
                float4 _Even;
                float4 _Odd;
                float4 _Axis;
                float _Tile;
                float _Count;
                float _Deep;
                float _Show;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 board : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 board : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.board = v.board;
                return o;
            }

            float Cracks(float2 p, float seed)
            {
                float best = 9.0;
                float next = 9.0;
                float2 cell = floor(p);
                for (int y = -1; y <= 1; y++)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 id = cell + float2(x, y);
                        float2 spot = id + 0.15 + 0.7 * float2(FxHash(id + seed), FxHash(id * 1.7 + seed + 5.3));
                        float d = length(spot - p);
                        if (d < best)
                        {
                            next = best;
                            best = d;
                        }
                        else if (d < next) next = d;
                    }
                }
                return next - best;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 middle = i.board - _Count * 0.5;
                float ring = length(middle) / (_Count * 0.5);
                float reveal = saturate((_Show * 1.35 - ring) * 6.0);
                float border = saturate((1.0 - ring) * 7.0);
                clip(min(reveal, border) - 0.004);
                float2 id = floor(i.board);
                float2 f = frac(i.board);
                float odd = frac((id.x + id.y) * 0.5) > 0.25 ? 1.0 : 0.0;
                float4 state = lerp(_Even, _Odd, odd);
                float warn = state.x;
                float drop = state.y;
                float flash = state.z;
                float seed = FxHash(id + 3.7);
                float2 edge = min(f, 1.0 - f);
                float rim = min(edge.x, edge.y);
                float pixel = max(fwidth(i.board.x), fwidth(i.board.y));
                float stroke = 1.0 - smoothstep(0.013, 0.013 + max(0.007, pixel * 1.5), rim);
                float inlay = 1.0 - smoothstep(0.006, 0.006 + max(0.006, pixel * 1.2), abs(rim - 0.07));
                float other = lerp(_Odd.x, _Even.x, odd);
                float safe = saturate(other * 2.4) * (1.0 - saturate(warn * 4.0)) * step(drop, 0.001);
                float halo = exp(-max(0.0, rim - 0.07) * 13.0) * step(0.066, rim);
                float3 light = _Line.rgb * (stroke * 0.7 + inlay * 0.16 * (1.0 - safe)) + _Abyss.rgb * safe * (inlay * 0.8 + halo * 0.34);
                float cover = max(stroke * 0.5, safe * halo * 0.12);
                float3 solid = float3(0.0, 0.0, 0.0);
                if (warn > 0.001 && drop < 0.001)
                {
                    float close = 0.5 - 0.5 * warn;
                    float fill = 1.0 - smoothstep(-0.02, 0.02, rim - (0.5 - close));
                    float beat = 0.75 + 0.25 * sin(_Time.y * (7.0 + 16.0 * warn));
                    float crack = 1.0 - smoothstep(0.02, 0.02 + 0.09 * warn, Cracks(f * 3.4 + seed * 9.0, seed * 31.0));
                    crack *= saturate(warn * 1.7 - 0.5);
                    light += _Doom.rgb * ((0.1 + 0.3 * fill * warn) * beat + crack * 1.5 * warn + stroke * warn * 1.4);
                    cover = max(cover, saturate(0.18 + 0.3 * fill * warn));
                }
                if (drop > 0.001)
                {
                    float3 view = i.positionWS - _WorldSpaceCameraPos;
                    float3 ray = float3(dot(view.xz, _Axis.xy), view.y, dot(view.xz, _Axis.zw));
                    ray /= max(0.0001, length(ray));
                    ray.y = min(ray.y, -0.02);
                    float2 p = f * _Tile;
                    float floorAt = drop * _Deep;
                    float down = floorAt / -ray.y;
                    float2 wall = float2(ray.x > 0.0 ? (_Tile - p.x) / max(1e-4, ray.x) : p.x / max(1e-4, -ray.x), ray.z > 0.0 ? (_Tile - p.y) / max(1e-4, ray.z) : p.y / max(1e-4, -ray.z));
                    float side = min(wall.x, wall.y);
                    float hit = min(down, side);
                    float depth = -ray.y * hit;
                    float2 at = p + float2(ray.x, ray.z) * hit;
                    float dark = exp(-depth * 0.34);
                    half3 place = SampleSH(half3(0.0, 1.0, 0.0)) + GetMainLight().color * 0.35;
                    if (side < down)
                    {
                        float along = wall.x < wall.y ? at.y : at.x;
                        float course = abs(frac(depth * 0.62) - 0.5);
                        float seam = abs(frac(along * 0.45 + floor(depth * 0.62) * 0.5) - 0.5);
                        float joint = max(smoothstep(0.455, 0.49, course), smoothstep(0.475, 0.495, seam));
                        float shade = 0.55 + 0.35 * FxNoise(float2(along * 0.9, depth * 1.3) + id * 7.0) - 0.4 * joint;
                        solid = _Stone.rgb * shade * (place * dark + 0.02);
                        light = _Abyss.rgb * (saturate(depth / _Deep) * 0.2 * drop + 0.5 * exp(-depth * 2.6));
                        light += _Line.rgb * exp(-depth * 9.0) * 0.8;
                    }
                    else
                    {
                        float2 g = saturate(at / _Tile);
                        float2 r2 = min(g, 1.0 - g);
                        float slab = 1.0 - smoothstep(0.02, 0.05, min(r2.x, r2.y));
                        float gone = saturate(drop * 1.6 - 0.45);
                        solid = _Stone.rgb * (place * dark + 0.02) * (1.0 - gone);
                        light = _Line.rgb * slab * dark * (1.0 - gone) * 0.7;
                        float mist = FxFractal(at * 0.35 + float2(_Time.y * 0.24, id.x * 3.1 + id.y * 1.7));
                        float star = pow(FxHash(floor(at * 7.0) + id * 13.0), 46.0);
                        light += _Abyss.rgb * gone * (0.05 + 0.3 * mist * mist + star * 3.0 * (0.6 + 0.4 * sin(_Time.y * 5.0 + star * 90.0)));
                    }
                    light += _Line.rgb * stroke * (1.0 - saturate(drop * 3.0));
                    cover = 1.0;
                }
                light += (_Line.rgb * 0.5 + 0.6) * flash * (0.35 + 0.65 * (1.0 - smoothstep(0.0, 0.3, rim)));
                cover = max(cover, flash * 0.4);
                half fade = half(min(reveal, border));
                return FxFog(half3(solid) * fade, half(cover) * fade, half3(light) * fade, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
