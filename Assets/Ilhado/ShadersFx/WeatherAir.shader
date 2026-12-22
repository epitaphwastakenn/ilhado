Shader "Ilhado/WeatherAir"
{
    Properties
    {
        _Depth ("Altura da nuvem baixa", Float) = 5.5
        _Thickness ("Densidade", Float) = 0.07
        _Reach ("Alcance", Float) = 120
        _Gain ("Contraste dos bancos", Float) = 3.6
        _Cut ("Corte dos bancos", Float) = 1.62
        _Shade ("Luz e sombra dos bancos", Float) = 0.5
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-50" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "WeatherCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Depth;
                float _Thickness;
                float _Reach;
                float _Gain;
                float _Cut;
                float _Shade;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = WxScreen(positionOS.xy * 2.0 - 1.0, UNITY_NEAR_CLIP_VALUE);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.positionCS);
                float raw = SampleSceneDepth(uv);
                float3 ray = WxRay(uv);
                float3 eye = _WorldSpaceCameraPos.xyz;
                float dist = WxFar(raw) ? 420.0 : distance(ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP), eye);
                if (ray.y < -0.0005 && eye.y > _WxTravel.w) dist = min(dist, (eye.y - _WxTravel.w) / -ray.y);
                float held = _WxAir.x;
                float billows = _WxAir.y;
                float reach = min(dist, _Reach);
                float dither = WxDither(i.positionCS.xy);
                float outside = max(0.0, dist - reach);
                float mist = 0.0;
                float bright = 0.0;
                float3 flow = float3(_WxTravel.x, _WxTravel.y * 0.3, _WxTravel.z);
                int steps = (int)max(4.0, _WxAir.w);
                [loop] for (int k = 0; k < steps; k++)
                {
                    float a = k / (float)steps;
                    float b = (k + 1.0) / steps;
                    float piece = (b * b - a * a) * reach;
                    float at = lerp(a * a, b * b, dither) * reach;
                    float3 q = eye + ray * at;
                    float roof = WxRoof(q.xz);
                    float open = q.y > roof - 0.05 ? 1.0 : 0.0;
                    outside += piece * open;
                    float base = roof > WX_EMPTY ? roof : _WxTravel.w;
                    float height = max(0.0, q.y - base);
                    float2 drift = q.xz - flow.xz * 0.9;
                    float grain = piece * 180.0;
                    float large = WxNoise(drift * 0.0125 + float2(0.0, height * 0.011), grain * 0.0125).r;
                    float small = WxNoise(drift * 0.041 + float2(height * 0.02, -_WxTravel.y * 0.012), grain * 0.041).g;
                    float cloud = saturate((large * 0.62 + small * 0.38) * _Gain - _Cut);
                    float share = open * piece * cloud * exp(-height / _Depth);
                    mist += share;
                    bright += share * small;
                }
                float seal = 1.0 - exp(-held * outside * outside);
                float puff = 1.0 - exp(-mist * billows * _Thickness);
                float tone = mist > 0.001 ? bright / mist : 0.5;
                float3 air = _WxAirTint.rgb;
                float3 billow = air * (1.0 + _Shade * _WxAirTint.w * (tone * 2.0 - 0.95));
                float alpha = 1.0 - (1.0 - seal) * (1.0 - puff);
                float3 color = lerp(air, billow, puff);
                float2 middle = (uv - 0.5) * float2(1.0, 0.86);
                float rim = length(middle) * 1.55;
                float2 wide = uv * float2(_ScaledScreenParams.x / _ScaledScreenParams.y, 1.0);
                [branch] if (_WxLens.x > 0.01)
                {
                    float crystal = WxNoise(wide * 0.9).g * 0.55 + WxNoise(wide * 2.7 + 0.4).b * 0.45;
                    float ice = smoothstep(1.24 - 0.5 * _WxLens.x, 1.5 - 0.35 * _WxLens.x, rim + (crystal - 0.5) * 0.85) * _WxLens.x * 0.62;
                    float3 cold = air * 1.12 + 0.02;
                    color = lerp(color * alpha, cold, ice) / max(0.001, 1.0 - (1.0 - alpha) * (1.0 - ice));
                    alpha = 1.0 - (1.0 - alpha) * (1.0 - ice);
                }
                [branch] if (_WxLens.y > 0.01)
                {
                    float grit = WxNoise(wide * 0.55 - float2(_WxTravel.y * 0.11, 0.0)).a;
                    float veil = smoothstep(0.62, 1.35, rim + (grit - 0.5) * 0.7) * _WxLens.y * 0.4;
                    float3 brown = air * 0.62;
                    color = lerp(color * alpha, brown, veil) / max(0.001, 1.0 - (1.0 - alpha) * (1.0 - veil));
                    alpha = 1.0 - (1.0 - alpha) * (1.0 - veil);
                }
                return half4(color * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
