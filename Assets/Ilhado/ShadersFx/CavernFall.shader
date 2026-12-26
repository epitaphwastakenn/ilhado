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
                o.positionWS.xz += float2(sin(v.flow.y * 0.21 - t * 2.3 + v.flow.x * 0.4), cos(v.flow.y * 0.17 - t * 1.9 + v.flow.x * 0.5)) * (loose * 0.5 * saturate(v.flow.y * 0.05));
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.color = v.color;
                o.flow = v.flow;
                Light sun = GetMainLight();
                o.light = SampleSH(float3(0.0, 1.0, 0.0)) + sun.color * 0.45 + CavernShine(o.positionWS, float3(0.0, 1.0, 0.0)) * 1.4 + _Glow;
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                float t = _CavernAirShape.w * _Speed;
                float steep = i.color.r;
                float2 p = float2(i.flow.x, i.flow.y);
                float run = t * lerp(2.2, 15.0, steep);
                float2 stretch = lerp(float2(1.5, 0.5), float2(0.85, 0.085), steep);
                float2 q = float2(p.x, p.y - run) * stretch;
                float broad = FxNoise(q);
                float fine = FxNoise(q * float2(2.7, 1.9) + 7.3 + broad * 0.6);
                float hair = FxNoise(q * float2(7.1, 2.6) + 3.1);
                float web = broad * 0.45 + fine * 0.35 + hair * 0.2;
                float side = abs(i.flow.z);
                float rim = 1.0 - smoothstep(0.62 + web * 0.3, 1.0, side);
                float ripple = smoothstep(0.045, 0.0, abs(fine - 0.5)) * 0.5 + smoothstep(0.05, 0.0, abs(broad - 0.5)) * 0.35;
                float bank = smoothstep(0.62, 0.98, side + (web - 0.5) * 0.5);
                float foam = lerp(saturate(ripple * 0.55 + bank * 0.8 + smoothstep(0.5, 0.75, web) * i.color.g), smoothstep(0.3, 0.62, web), steep);
                float alpha = lerp(_Cover * 0.82, _Cover * smoothstep(0.16, 0.5, web + 0.1), steep) * rim * i.color.a;
                alpha *= FxSoft(i.positionCS, lerp(0.25, 1.6, steep));
                float3 color = lerp(_Body.rgb, _Foam.rgb, foam) * i.light;
                float3 way = i.positionWS - _WorldSpaceCameraPos;
                float range = max(length(way), 0.001);
                float4 air = CavernBreath(_WorldSpaceCameraPos, way / range, range, i.positionWS);
                return float4(color * lerp(air.a, 1.0, 0.18 * steep) + air.rgb, 1.0) * alpha;
            }
            ENDHLSL
        }
    }
}
