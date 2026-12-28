Shader "Ilhado/CavernFall"
{
    Properties
    {
        [HDR] _Foam ("Espuma", Color) = (0.62, 0.95, 1.05, 1)
        [HDR] _Body ("Agua", Color) = (0.03, 0.2, 0.3, 1)
        _Speed ("Velocidade", Float) = 1
        _Cover ("Cobertura", Range(0, 1)) = 0.85
        _Glow ("Luz propria", Float) = 0.35
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-65" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "FxCommon.hlsl"
            #include "CavernAir.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Foam;
                float4 _Body;
                float _Speed;
                float _Cover;
                float _Glow;
            CBUFFER_END

            #define FALL_GUESTS 4
            #define POOL_RINGS 24

            float4 _FallGuests[FALL_GUESTS];
            float _FallGuestCount;
            float4 _SeaRings[POOL_RINGS];
            float4 _SeaRingShape;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float4 flow : TEXCOORD0;
                float4 extra : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float4 color : TEXCOORD1;
                float4 flow : TEXCOORD2;
                float3 light : TEXCOORD3;
                float4 extra : TEXCOORD4;
            };

            float PoolRings(float2 spot)
            {
                float shown = 0.0;
                int count = (int)_SeaRingShape.x;
                [loop] for (int k = 0; k < count; k++)
                {
                    float4 ring = _SeaRings[k];
                    float width = 0.1 + ring.z * 0.09;
                    float band = (length(spot - ring.xy) - 0.15 - ring.z * 1.35) / width;
                    shown = max(shown, exp(-band * band) * ring.w * exp(-ring.z * 1.45));
                }
                return saturate(shown);
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                float t = _CavernAirShape.w;
                float loose = v.color.r;
                o.positionWS.xz += float2(sin(v.flow.y * 2.3 - t * 2.3 + v.flow.x * 0.4), cos(v.flow.y * 1.9 - t * 1.9 + v.flow.x * 0.5)) * (loose * lerp(0.5, 0.03, saturate(v.extra.x)) * saturate(v.flow.y * 0.6) * v.flow.w);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.color = v.color;
                o.flow = v.flow;
                Light sun = GetMainLight();
                o.light = SampleSH(float3(0.0, 1.0, 0.0)) + sun.color * 0.45 + CavernShine(o.positionWS, float3(0.0, 1.0, 0.0)) * 1.4 + _Glow + v.extra.z * float3(0.16, 0.95, 1.0);
                o.extra = v.extra;
                return o;
            }

            float PoolNoise(float2 a, float2 b, float share, float scale)
            {
                return saturate((lerp(FxNoise(a * scale), FxNoise(b * scale + 5.3), share) - 0.5) * 1.35 + 0.5);
            }

            float4 Frag(Varyings i) : SV_Target
            {
                float steep = saturate(i.color.r);
                float curtain = i.flow.w;
                float small = saturate(i.extra.x);
                float grain = 1.0 + i.extra.x;
                float run = i.flow.y - _CavernAirShape.w * _Speed;
                float beat = run * 1.35 * grain;
                float2 q = float2(i.flow.x * lerp(1.15, 0.85, steep) * grain, beat);
                float broad = FxNoise(q);
                float fine = FxNoise(q * float2(2.7, 1.9) + 7.3 + broad * 0.6);
                float hair = FxNoise(q * float2(7.1, 2.6) + 3.1);
                float froth = 0.0;
                [branch] if (i.extra.w > 0.5)
                {
                    float away = max(length(i.flow.xy), 0.001);
                    float2 out2 = i.flow.xy / away;
                    float early = frac(_CavernAirShape.w * 0.55);
                    float late = frac(early + 0.5);
                    float share = abs(early * 2.0 - 1.0);
                    float2 a = (i.flow.xy - out2 * ((early - 0.5) * lerp(2.6, 1.3, small))) * grain * 0.9;
                    float2 b = (i.flow.xy - out2 * ((late - 0.5) * lerp(2.6, 1.3, small))) * grain * 0.9 + 7.7;
                    broad = PoolNoise(a, b, share, 1.0);
                    fine = PoolNoise(a, b, share, 2.3);
                    froth = fine * 0.5 + PoolNoise(a, b, share, 4.1) * 0.5;
                    run = away * lerp(0.48, 1.15, small) - _CavernAirShape.w;
                }
                else froth = fine * 0.5 + FxNoise(q * float2(4.3, 3.4) + 19.7) * 0.5;
                float web = broad * 0.45 + fine * 0.35 + hair * 0.2;
                float depth = i.flow.z;
                float shore = smoothstep(0.2, 0.02, depth + (web - 0.5) * 0.22) * (1.0 - curtain);
                float2 thin = float2(fwidth(fine), fwidth(broad));
                float2 stripe = max(float2(0.045, 0.05), thin * 1.6);
                float2 shown = saturate(1.15 - thin * 5.0);
                float ripple = smoothstep(stripe.x, 0.0, abs(fine - 0.5)) * 0.3 * shown.x + smoothstep(stripe.y, 0.0, abs(broad - 0.5)) * 0.22 * shown.y;
                float churn = smoothstep(0.0, 0.07 + fwidth(froth), froth - lerp(0.86, 0.47, saturate(i.color.g)));
                float calm = saturate(ripple * 0.6 + shore * 0.62 + churn * 0.8);
                [branch] if (i.extra.y > 0.001)
                {
                    float wave = frac(run * lerp(0.9, 2.2, small) + (broad - 0.5) * 0.16);
                    calm = saturate(calm + smoothstep(0.0, 0.1, wave) * smoothstep(0.42, 0.12, wave) * i.extra.y * (0.35 + 0.65 * fine));
                }
                [branch] if (curtain < 0.5) calm = saturate(calm + PoolRings(i.positionWS.xz) * 0.7);
                float foam = lerp(calm, smoothstep(0.3, 0.62, web), steep);
                float edge = lerp(smoothstep(-0.02, 0.09, depth), smoothstep(0.0, 0.38, depth - (web - 0.35) * 0.3), curtain);
                float body = lerp(_Cover * lerp(0.5, 1.05, smoothstep(0.0, 0.55, depth)), _Cover * smoothstep(0.16, 0.5, web + 0.1 + (1.0 - curtain) * 0.22), steep);
                body *= 1.0 - i.extra.w;
                float cut = 1.0;
                [branch] if (curtain > 0.5)
                {
                    int guests = (int)_FallGuestCount;
                    [loop] for (int g = 0; g < guests; g++)
                    {
                        float3 off = i.positionWS - _FallGuests[g].xyz;
                        float reach = length(off.xz) + (web - 0.5) * 0.16;
                        float below = smoothstep(0.12, -0.05, off.y);
                        cut *= lerp(1.0, smoothstep(_FallGuests[g].w * 0.8, _FallGuests[g].w, reach), below);
                        foam = max(foam, smoothstep(_FallGuests[g].w * 1.7, _FallGuests[g].w, reach) * smoothstep(0.4, 0.0, off.y));
                    }
                }
                float alpha = cut * saturate(max(body, foam * 0.8 * (1.0 - steep))) * edge * i.color.a;
                alpha *= FxSoft(i.positionCS, lerp(lerp(0.12, 1.6, steep * curtain), 0.05, small));
                float3 deep = _Body.rgb * lerp(1.35, 0.72, smoothstep(0.05, 0.7, depth) * (1.0 - curtain));
                float3 color = lerp(deep, _Foam.rgb, foam) * i.light;
                float3 way = i.positionWS - _WorldSpaceCameraPos;
                float range = max(length(way), 0.001);
                alpha *= lerp(1.0, lerp(0.35, 1.0, smoothstep(0.3, 1.7, range)), curtain);
                float4 air = CavernBreath(_WorldSpaceCameraPos, way / range, range, i.positionWS);
                return float4(color * lerp(air.a, 1.0, 0.18 * steep) + air.rgb, 1.0) * alpha;
            }
            ENDHLSL
        }
    }
}
