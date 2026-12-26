Shader "Ilhado/CavernDust"
{
    Properties
    {
        [HDR] _Tint ("Cor", Color) = (0.5, 0.95, 1.1, 1)
        _Box ("Caixa", Vector) = (46, 26, 46, 0)
        _Fall ("Queda", Float) = 0.35
        _Power ("Forca", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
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
                float4 _Box;
                float _Fall;
                float _Power;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 corner : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 corner : TEXCOORD0;
                float3 tint : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float t = _CavernAirShape.w;
                float rain = _CavernGlowCount.z;
                float3 seed = v.positionOS.xyz;
                float3 drift = float3(sin(t * 0.11 + seed.y * 40.0) * 0.8 + t * 0.12, -t * _Fall * (0.55 + 0.9 * seed.x), cos(t * 0.09 + seed.x * 40.0) * 0.8);
                float3 place = (frac(seed + (drift - _WorldSpaceCameraPos) / _Box.xyz) - 0.5) * _Box.xyz;
                float3 seat = _WorldSpaceCameraPos + place;
                float range = max(length(place), 0.01);
                float3 ray = place / range;
                float3 side = normalize(cross(float3(0.0, 1.0, 0.0), ray) + float3(0.0001, 0.0, 0.0));
                float3 up = cross(ray, side);
                float show = step(v.corner.w, 0.34 + 0.66 * rain);
                float size = v.corner.z * show;
                float3 position = seat + (side * v.corner.x + up * v.corner.y) * size;
                float3 share = abs(place) / (_Box.xyz * 0.5);
                float fade = saturate((1.0 - max(share.x, max(share.y, share.z))) * 3.0) * smoothstep(0.7, 2.4, range);
                float beat = 0.55 + 0.45 * sin(t * (0.7 + v.corner.w) + v.corner.w * 60.0);
                float3 light = CavernShine(seat, float3(0.0, 1.0, 0.0));
                float most = max(light.r, max(light.g, light.b));
                o.positionCS = TransformWorldToHClip(position);
                o.corner = v.corner.xy;
                o.tint = lerp(_Tint.rgb, light / max(most, 0.001), 0.62) * (_Power * fade * beat);
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                float body = saturate(1.0 - length(i.corner));
                return float4(i.tint * (body * body * 1.4 + smoothstep(0.62, 0.8, body)), 0.0);
            }
            ENDHLSL
        }
    }
}
