Shader "Ilhado/GasVisor"
{
    Properties
    {
        [PerRendererData] _MainTex("Sprite", 2D) = "white" {}
        _Cracks("Cracks", 2D) = "black" {}
        _Show("Show", Range(0, 1)) = 1
        _Wear("Wear", Range(0, 1)) = 0
        _Break("Break", Range(0, 1)) = 0
        _Breath("Breath", Range(0, 1)) = 0
        _Fog("Fog", Range(0, 1)) = 0.25
        _Gloom("Gloom", Range(0, 1)) = 0
        _Aspect("Aspect", Float) = 1.7778
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend One OneMinusSrcAlpha

        Pass
        {
            Name "Visor"
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex VisorVertex
            #pragma fragment VisorFragment
            #include "UnityCG.cginc"

            #define SHARDS 18

            sampler2D _Cracks;
            float _Show;
            float _Wear;
            float _Break;
            float _Breath;
            float _Fog;
            float _Gloom;
            float _Aspect;

            struct Attributes
            {
                float4 position : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Varyings VisorVertex(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.position);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

            float Pick(int shard, float k) { return frac(sin((shard * 7.3 + k) * 12.9898) * 43758.5453); }

            float Noise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = p - cell;
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(cell), Hash(cell + float2(1.0, 0.0)), f.x), lerp(Hash(cell + float2(0.0, 1.0)), Hash(cell + 1.0), f.x), f.y);
            }

            float Cloud(float2 p) { return Noise(p) * 0.5 + Noise(p * 2.1 + float2(3.7, 1.3)) * 0.3 + Noise(p * 4.3 + float2(9.1, 7.7)) * 0.2; }

            void Over(inout float4 base, float3 color, float alpha)
            {
                alpha = saturate(alpha);
                base = float4(color * alpha, alpha) + base * (1.0 - alpha);
            }

            void Shards(inout float4 result, float2 p, float light)
            {
                float life = smoothstep(0.0, 0.06, _Break) * (1.0 - smoothstep(0.8, 1.0, _Break));
                [loop]
                for (int i = 0; i < SHARDS; i++)
                {
                    float t = max(0.0, _Break - 0.03 * Pick(i, 3.0)) * 1.25;
                    float2 home = (float2(Pick(i, 1.0), Pick(i, 2.0)) * 2.0 - 1.0) * float2(_Aspect * 0.86, 0.8);
                    float2 center = float2(home.x * (1.0 + t * 0.9 * Pick(i, 4.0)), home.y * (1.0 + 0.5 * t) + 0.5 * Pick(i, 5.0) * t - 3.6 * t * t);
                    float angle = (Pick(i, 6.0) * 2.0 - 1.0) * 5.0 * t + Pick(i, 7.0) * 6.28;
                    float size = (0.1 + 0.17 * Pick(i, 8.0)) * (1.0 + t * 0.8);
                    float s;
                    float c;
                    sincos(angle, s, c);
                    float2 q = p - center;
                    q = float2(q.x * c + q.y * s, q.y * c - q.x * s) / size;
                    if (dot(q, q) > 3.0) continue;
                    float edge = -9.0;
                    float lit = 0.0;
                    [unroll]
                    for (int k = 0; k < 4; k++)
                    {
                        float side = 1.5708 * k + (Pick(i, 10.0 + k) - 0.5) * 1.1;
                        float reach = dot(q, float2(cos(side), sin(side))) - (0.34 + 0.5 * Pick(i, 20.0 + k));
                        lit = reach > edge ? 0.5 + 0.5 * cos(side + angle - 2.2) : lit;
                        edge = max(edge, reach);
                    }
                    float inside = 1.0 - smoothstep(-0.02, 0.02, edge);
                    float rim = inside * smoothstep(-0.075, -0.02, edge);
                    Over(result, float3(0.5, 0.68, 0.68) * light, inside * life * (0.05 + 0.17 * Pick(i, 30.0)) * (1.0 + 0.5 * (q.x - q.y)));
                    Over(result, float3(0.1 + 0.85 * lit * lit, 0.16 + 0.84 * lit * lit, 0.17 + 0.83 * lit * lit) * light, rim * life * (0.3 + 0.42 * lit));
                }
            }

            float4 VisorFragment(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;
                float2 wide = float2(p.x * _Aspect, p.y);
                float light = 1.0 - 0.78 * _Gloom;
                float fall = _Break * _Break;
                float s;
                float c;
                sincos(fall * 0.5, s, c);
                float2 f = float2(wide.x, p.y + fall * 3.4);
                f = float2((f.x * c - f.y * s) / _Aspect, f.x * s + f.y * c) * lerp(0.62, 1.0, _Show);
                float nose = exp(-f.x * f.x * 26.0) * 0.2 + exp(-f.x * f.x * 3.2) * 0.05;
                float limit = f.y < 0.0 ? 0.985 - nose : 1.0 - 0.025 * f.x * f.x;
                float d = pow(pow(abs(f.x * 0.992), 4.6) + pow(abs(f.y) / limit, 4.6), 1.0 / 4.6);
                float whole = (1.0 - smoothstep(0.95, 0.965, d)) * (1.0 - smoothstep(0.02, 0.1, _Break)) * smoothstep(0.2, 0.9, _Show);
                float4 result = 0.0;

                Over(result, float3(0.36, 0.56, 0.54) * light, whole * (0.035 + 0.09 * smoothstep(0.55, 1.0, d)));

                float lean = wide.x + p.y * 0.55;
                float streak = smoothstep(-1.62, -1.56, lean) * (1.0 - smoothstep(-1.3, -1.24, lean)) * 0.8;
                streak += smoothstep(-1.18, -1.15, lean) * (1.0 - smoothstep(-1.1, -1.07, lean)) * 0.55;
                streak += smoothstep(1.42, 1.46, lean) * (1.0 - smoothstep(1.52, 1.56, lean)) * 0.45;
                streak *= smoothstep(-0.35, 0.75, p.y) * (1.0 - smoothstep(0.8, 0.95, d));
                Over(result, float3(0.8, 0.93, 0.92) * light, whole * streak * 0.1);

                float cloud = Cloud(float2(wide.x * 2.2 + 1.7, p.y * 2.6));
                float2 mouth = float2(p.x / 0.62, (p.y + 0.86) / 0.52);
                float mist = _Fog * (exp(-dot(mouth, mouth)) * _Breath * (0.45 + 0.9 * cloud) * 1.5 + smoothstep(0.62, 0.98, d) * (0.25 + cloud) * (0.3 + 0.35 * _Breath));
                Over(result, float3(0.8, 0.88, 0.86) * light, whole * min(mist * 0.5, 0.34));

                float4 crack = tex2Dlod(_Cracks, float4(input.uv, 0.0, 0.0));
                float seen = smoothstep(-0.02, 0.02, _Wear - crack.g);
                float facet = saturate(smoothstep(0.25, 1.0, _Wear) * (crack.a - 0.5));
                Over(result, float3(0.9, 1.0, 1.0) * light, whole * facet * 0.07 * smoothstep(0.45, 0.95, d));
                Over(result, float3(0.02, 0.05, 0.05), whole * crack.b * seen * 0.42);
                Over(result, float3(0.86, 0.96, 0.95) * (1.0 - 0.45 * _Gloom), whole * crack.r * seen * 0.55);

                if (_Break > 0.0) Shards(result, wide, 1.0 - 0.45 * _Gloom);

                float body = smoothstep(0.955, 0.966, d) * (_Break > 0.0 ? 1.0 - smoothstep(1.2, 1.215, d) : 1.0);
                Over(result, float3(0.0, 0.01, 0.01), (1.0 - smoothstep(0.955, 0.975, d)) * smoothstep(0.7, 0.965, d) * 0.5 * (1.0 - smoothstep(0.0, 0.25, _Break)));
                float lip = exp(-pow((d - 0.976) / 0.0075, 2.0));
                float ridge = exp(-pow((d - 1.03) / 0.011, 2.0)) + 0.7 * exp(-pow((d - 1.075) / 0.011, 2.0));
                float up = 0.3 + 0.7 * saturate(f.y * 0.62 - f.x * 0.3 + 0.4);
                float tone = 0.034 + 0.3 * lip * up + 0.085 * ridge * up + 0.018 * Cloud(f * 30.0) * (1.0 - smoothstep(1.0, 1.1, d));
                Over(result, tone * float3(1.0, 1.02, 1.06) * (0.35 + 0.65 * light), body);

                #ifndef UNITY_COLORSPACE_GAMMA
                result.rgb = result.a > 0.0001 ? GammaToLinearSpace(result.rgb / result.a) * result.a : 0.0;
                #endif
                return result * input.color.a;
            }
            ENDHLSL
        }
    }
}
