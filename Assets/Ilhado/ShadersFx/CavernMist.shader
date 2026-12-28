Shader "Ilhado/CavernMist"
{
    Properties
    {
        [HDR] _Tint ("Cor", Color) = (0.5, 0.78, 0.86, 1)
        _Softness ("Suavidade", Float) = 6
        _Near ("Some perto", Float) = 5
        _Glow ("Luz propria", Float) = 0.1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-40" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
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
                float4 _Tint;
                float _Softness;
                float _Near;
                float _Glow;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float4 corner : TEXCOORD0;
                float4 drift : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 corner : TEXCOORD1;
                float4 light : TEXCOORD2;
                float2 seed : TEXCOORD3;
                float wide : TEXCOORD4;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float life = frac(_CavernAirShape.w * v.corner.w + v.color.a);
                float3 seat = TransformObjectToWorld(v.positionOS.xyz) + v.drift.xyz * life;
                float size = v.corner.z * lerp(0.55, 1.0 + v.drift.w, life);
                float3 ray = normalize(seat - _WorldSpaceCameraPos);
                float3 side = normalize(cross(float3(0.0, 1.0, 0.0), ray) + float3(0.0001, 0.0, 0.0));
                float3 up = lerp(cross(ray, side), float3(0.0, 1.0, 0.0), 0.35);
                float turn = v.color.a * 37.0 + life * (frac(v.color.a * 7.0) - 0.5) * 1.6;
                float2 spin = float2(v.corner.x * cos(turn) - v.corner.y * sin(turn), v.corner.x * sin(turn) + v.corner.y * cos(turn));
                o.positionWS = seat + (side * spin.x + up * spin.y) * size;
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.corner = v.corner.xy;
                float fade = smoothstep(0.0, 0.22, life) * smoothstep(1.0, 0.45, life);
                float3 light = SampleSH(float3(0.0, 1.0, 0.0)) + GetMainLight().color * 0.3 + CavernShine(seat, float3(0.0, 1.0, 0.0)) * 1.6 + _Glow;
                o.light = float4(light * v.color.rgb, fade);
                o.seed = float2(v.color.a * 91.0, life);
                o.wide = size;
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                float d = length(i.corner);
                float cloud = FxNoise(i.corner * 1.7 + i.seed.x + i.seed.y * 0.5) * 0.62 + FxNoise(i.corner * 4.1 + i.seed.x * 1.7 - i.seed.y) * 0.38;
                float body = saturate(1.0 - d);
                body = body * body * smoothstep(0.12, 0.75, cloud + body * 0.55);
                float alpha = body * i.light.a * _Tint.a * FxSoft(i.positionCS, min(_Softness, i.wide * 1.6)) * FxNear(i.positionCS.w, i.wide < 1.6 ? i.wide * 0.4 : max(_Near * 0.3, i.wide * 0.3), i.wide < 1.6 ? i.wide * 1.6 : max(_Near, i.wide * 1.5));
                float3 way = i.positionWS - _WorldSpaceCameraPos;
                float range = max(length(way), 0.001);
                float4 air = CavernBreath(_WorldSpaceCameraPos, way / range, range, i.positionWS);
                return float4(_Tint.rgb * i.light.rgb * air.a + air.rgb, 1.0) * alpha;
            }
            ENDHLSL
        }
    }
}
