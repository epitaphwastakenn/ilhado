Shader "Ilhado/CavernDraft"
{
    Properties
    {
        [HDR] _Tint ("Cor", Color) = (0.32, 1.25, 1.35, 1)
        [HDR] _Core ("Miolo", Color) = (1.1, 1.7, 1.7, 1)
        _Power ("Forca", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-30" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One, Zero One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "FxCommon.hlsl"
            #include "CavernAir.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float4 _Core;
                float _Power;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float4 corner : TEXCOORD0;
                float4 path : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 corner : TEXCOORD0;
                float4 look : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float t = _CavernAirShape.w;
                float kind = v.corner.w;
                float tall = v.path.x;
                float wide = v.path.y;
                o.corner = v.corner;
                o.look = float4(1.0, 0.0, kind, v.path.w);
                float3 root = TransformObjectToWorld(float3(0.0, 0.0, 0.0));
                if (kind > 1.5)
                {
                    float speed = v.path.z;
                    float life = frac(t * speed + v.path.w);
                    float ease = life * life * (3.0 - 2.0 * life) * 0.35 + life * 0.65;
                    float turn = v.positionOS.x + life * (3.4 + 2.0 * frac(v.path.w * 13.0));
                    float reach = v.positionOS.z * wide * (0.75 + 0.5 * life + 0.35 * smoothstep(0.82, 1.0, life));
                    float3 seat = root + float3(cos(turn) * reach, ease * tall * 1.06, sin(turn) * reach);
                    float3 ray = normalize(seat - _WorldSpaceCameraPos);
                    float3 side = normalize(cross(float3(0.0, 1.0, 0.0), ray) + float3(0.0001, 0.0, 0.0));
                    float3 up = float3(0.0, 1.0, 0.0);
                    float away = distance(seat, _WorldSpaceCameraPos);
                    float size = max(v.corner.z, away * 0.0012);
                    o.positionWS = seat + (side * v.corner.x + up * v.corner.y * 2.6) * size;
                    o.look.x = smoothstep(0.0, 0.08, life) * smoothstep(1.0, 0.8, life) * saturate(v.corner.z / size * 1.3);
                }
                else
                {
                    float3 p = v.positionOS.xyz * float3(wide, tall, wide);
                    float share = v.positionOS.y;
                    float swell = 1.0 + 0.16 * sin(t * 1.1 + share * 7.0) * kind + 0.55 * smoothstep(0.8, 1.0, share) * kind;
                    p.xz *= swell;
                    o.positionWS = root + p;
                    o.look.y = share;
                }
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                float t = _CavernAirShape.w;
                float range = distance(i.positionWS, _WorldSpaceCameraPos);
                float fade = lerp(exp(-_CavernAir.y * range * 0.75), 1.0, 0.35);
                float3 color;
                if (i.look.z > 1.5)
                {
                    float d = length(i.corner.xy * float2(1.0, 1.0));
                    float body = saturate(1.0 - d);
                    color = lerp(_Tint.rgb, _Core.rgb, body) * (body * body * 1.5 * i.look.x);
                }
                else if (i.look.z > 0.5)
                {
                    float share = i.look.y;
                    float turn = i.corner.x * 6.2831853;
                    float3 way = normalize(i.positionWS - _WorldSpaceCameraPos);
                    float2 out_ = float2(cos(turn), sin(turn));
                    float facing = abs(dot(out_, normalize(way.xz + 0.00001)));
                    float high = share * i.corner.z;
                    float streak = FxNoise(float2(turn * 2.6 + high * 0.07, high * 0.09 - t * 1.5)) * 0.6 + FxNoise(float2(turn * 6.3 - high * 0.05, high * 0.2 - t * 2.7)) * 0.4;
                    streak = smoothstep(0.42, 0.86, streak);
                    float edge = pow(saturate(facing), 1.6);
                    float ends = smoothstep(0.0, 0.05, share) * pow(saturate(1.0 - share), 0.8);
                    color = _Tint.rgb * ((0.1 + 0.5 * streak) * edge * ends) * FxSoft(i.positionCS, 1.2) * FxNear(range, 0.4, 3.0);
                }
                else
                {
                    float d = length(i.corner.xy);
                    float ring = frac(d * 1.4 + t * 0.55);
                    float glow = pow(saturate(1.0 - d), 2.0) * 0.8 + smoothstep(0.75, 1.0, ring) * saturate(1.0 - d) * 0.7;
                    color = _Tint.rgb * glow;
                }
                return float4(color * (_Power * fade), 0.0);
            }
            ENDHLSL
        }
    }
}
