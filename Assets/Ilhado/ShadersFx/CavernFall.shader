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

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float4 flow : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float4 color : TEXCOORD1;
                float4 flow : TEXCOORD2;
                float3 light : TEXCOORD3;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                float t = _CavernAirShape.w;
                float loose = v.color.r;
                o.positionWS.xz += float2(sin(v.flow.y * 2.3 - t * 2.3 + v.flow.x * 0.4), cos(v.flow.y * 1.9 - t * 1.9 + v.flow.x * 0.5)) * (loose * 0.5 * saturate(v.flow.y * 0.6) * v.flow.w);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.color = v.color;
                o.flow = v.flow;
                Light sun = GetMainLight();
                o.light = SampleSH(float3(0.0, 1.0, 0.0)) + sun.color * 0.45 + CavernShine(o.positionWS, float3(0.0, 1.0, 0.0)) * 1.4 + _Glow;
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                float steep = saturate(i.color.r);
                float curtain = i.flow.w;
                float beat = (i.flow.y - _CavernAirShape.w * _Speed) * 1.35;
                float2 q = float2(i.flow.x * lerp(1.15, 0.85, steep), beat);
                float broad = FxNoise(q);
                float fine = FxNoise(q * float2(2.7, 1.9) + 7.3 + broad * 0.6);
                float hair = FxNoise(q * float2(7.1, 2.6) + 3.1);
                float web = broad * 0.45 + fine * 0.35 + hair * 0.2;
                float depth = i.flow.z;
                float shore = smoothstep(0.2, 0.02, depth + (web - 0.5) * 0.22) * (1.0 - curtain);
                float2 thin = float2(fwidth(fine), fwidth(broad));
                float2 stripe = max(float2(0.045, 0.05), thin * 1.6);
                float2 shown = saturate(1.15 - thin * 5.0);
                float ripple = smoothstep(stripe.x, 0.0, abs(fine - 0.5)) * 0.3 * shown.x + smoothstep(stripe.y, 0.0, abs(broad - 0.5)) * 0.22 * shown.y;
                float froth = fine * 0.5 + FxNoise(q * float2(4.3, 3.4) + 19.7) * 0.5;
                float churn = smoothstep(0.0, 0.07 + fwidth(froth), froth - lerp(0.86, 0.47, saturate(i.color.g)));
                float calm = saturate(ripple * 0.6 + shore * 0.62 + churn * 0.8);
                float foam = lerp(calm, smoothstep(0.3, 0.62, web), steep);
                float edge = lerp(smoothstep(-0.02, 0.09, depth), smoothstep(0.0, 0.38, depth - (web - 0.35) * 0.3), curtain);
                float body = lerp(_Cover * lerp(0.5, 1.05, smoothstep(0.0, 0.55, depth)), _Cover * smoothstep(0.16, 0.5, web + 0.1 + (1.0 - curtain) * 0.22), steep);
                float alpha = saturate(max(body, foam * 0.8 * (1.0 - steep))) * edge * i.color.a;
                alpha *= FxSoft(i.positionCS, lerp(0.12, 1.6, steep * curtain));
                float3 deep = _Body.rgb * lerp(1.35, 0.72, smoothstep(0.05, 0.7, depth) * (1.0 - curtain));
                float3 color = lerp(deep, _Foam.rgb, foam) * i.light;
                float3 way = i.positionWS - _WorldSpaceCameraPos;
                float range = max(length(way), 0.001);
                float4 air = CavernBreath(_WorldSpaceCameraPos, way / range, range, i.positionWS);
                return float4(color * lerp(air.a, 1.0, 0.18 * steep) + air.rgb, 1.0) * alpha;
            }
            ENDHLSL
        }
    }
}
