Shader "Ilhado/WetLens"
{
    Properties
    {
        _Shine ("Brilho", Float) = 0.9
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+90" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Shine;
            CBUFFER_END

            float4 _WetLens;
            float4 _WetEye;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = float4(v.uv * 2.0 - 1.0, UNITY_NEAR_CLIP_VALUE, 1.0);
                if (distance(_WetEye.xyz, _WorldSpaceCameraPos) > 0.6) o.positionCS = float4(2.0, 2.0, 2.0, 1.0);
                o.uv = v.uv;
                return o;
            }

            void Layer(float2 p, float seed, float slide, inout float2 normal, inout float mask)
            {
                p.y += _WetLens.y * slide;
                float2 cell = floor(p);
                float2 at = frac(p) - 0.5;
                float roll = FxHash(cell + seed);
                float gate = saturate((_WetLens.x * 0.62 - roll) * 9.0);
                if (gate <= 0.0) return;
                float2 seat = float2(FxHash(cell + seed + 3.7), FxHash(cell + seed + 8.1)) - 0.5;
                float size = lerp(0.1, 0.27, FxHash(cell + seed + 5.3)) * gate;
                float2 off = (at - seat * 0.45) * float2(1.0, lerp(0.72, 0.9, roll));
                float reach = length(off) / size;
                if (reach >= 1.0) return;
                float body = smoothstep(1.0, 0.72, reach);
                normal = lerp(normal, off / size * reach, body);
                mask = max(mask, body * gate);
            }

            float4 Frag(Varyings i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.positionCS);
                float2 wide = float2(uv.x * _ScreenParams.x / _ScreenParams.y, uv.y);
                float2 normal = 0.0;
                float mask = 0.0;
                Layer(wide * 7.0, 1.3, 0.0, normal, mask);
                Layer(wide * 12.0 + 4.1, 17.9, 0.05, normal, mask);
                Layer(wide * float2(5.0, 3.2) + 9.7, 41.7, 0.32, normal, mask);
                clip(mask - 0.01);
                float rim = smoothstep(0.35, 1.0, length(normal));
                float glint = smoothstep(0.55, 0.9, dot(normal, float2(-0.6, 0.8)));
                float low = smoothstep(0.35, 0.95, dot(normal, float2(0.5, -0.85)));
                float3 light = saturate(SampleSH(float3(0.0, 1.0, 0.0)) * 1.4 + GetMainLight().color * 0.3 + 0.12) * float3(0.72, 0.94, 1.0);
                return float4(light * (0.75 + glint * _Shine), mask * (0.05 + rim * 0.09 + low * 0.14 + glint * 0.42));
            }
            ENDHLSL
        }
    }
}
