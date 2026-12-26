Shader "Ilhado/CavernStar"
{
    Properties
    {
        _Power ("Forca", Float) = 1
        _Thread ("Fio", Float) = 0.3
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
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "FxCommon.hlsl"
            #include "CavernAir.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Power;
                float _Thread;
            CBUFFER_END

            float4 _CavernStarMood;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float4 other : TEXCOORD0;
                float4 look : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 corner : TEXCOORD0;
                float3 tint : TEXCOORD1;
                float2 kind : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 seat = v.positionOS.xyz;
                float t = _CavernAirShape.w;
                float3 way = seat - _WorldSpaceCameraPos;
                float range = max(length(way), 0.01);
                float3 ray = way / range;
                float band = sin(dot(seat.xz, float2(0.0079, 0.0051)) - t * 0.17) * 0.5 + 0.5;
                band = band * band * band;
                float blink = 0.66 + 0.34 * sin(t * (0.6 + 0.5 * frac(v.look.z * 3.7)) + v.look.z * 5.0);
                float size = max(v.look.y, range * 0.0011) * (1.0 + 0.35 * band);
                float faint = v.look.y / size;
                float3 position;
                if (v.look.w > 0.5)
                {
                    float3 along = normalize(v.other.xyz - seat);
                    float3 side = normalize(cross(along, ray));
                    position = seat + side * (v.look.x * size);
                    float beat = (frac(v.look.z * 0.16 - t * 0.045) - 0.5) * 9.0;
                    blink = 0.35 + 1.6 * exp(-beat * beat);
                }
                else
                {
                    float3 side = normalize(cross(float3(0.0, 1.0, 0.0), ray) + float3(0.0001, 0.0, 0.0));
                    float3 up = cross(ray, side);
                    position = seat + (side * v.look.x + up * v.other.w) * (size * 3.4);
                }
                float fade = exp(-dot(CavernThickness(_WorldSpaceCameraPos.y, ray.y, range), 1.0));
                o.positionCS = TransformWorldToHClip(position);
                o.corner = float2(v.look.x, v.other.w);
                o.kind = float2(v.look.w, v.other.w);
                o.tint = v.color.rgb * v.color.rgb * (_CavernStarMood.x * _Power * blink * (1.0 + 1.8 * band) * lerp(fade, 1.0, 0.45) * saturate(faint * 1.4));
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                float shine;
                if (i.kind.x > 0.5) shine = _Thread * saturate(1.0 - abs(i.corner.x)) * _CavernStarMood.y;
                else
                {
                    float2 q = abs(i.corner);
                    float d = length(i.corner);
                    shine = smoothstep(0.32, 0.12, d) * 2.4 + saturate(1.0 - d) * saturate(1.0 - d) * 0.22;
                    shine += smoothstep(0.07, 0.0, min(q.x, q.y)) * saturate(1.0 - max(q.x, q.y)) * 0.5;
                }
                return float4(i.tint * shine, 0.0);
            }
            ENDHLSL
        }
    }
}
