Shader "Ilhado/LumeFlame"
{
    Properties
    {
        _Map ("Brilho e fumaca", 2D) = "white" {}
        _GlowGain ("Brilho", Float) = 1
        _GlowCover ("Cobertura", Float) = 2.2
        _Smoke ("Fumaca", Float) = 0.35
        _Softness ("Suavidade", Float) = 0.35
        _NearFrom ("Some perto de", Float) = 0.15
        _NearTo ("Inteiro a partir de", Float) = 0.7
        _Lean ("Inclinacao com o vento", Float) = 0.08
        _Wave ("Ondulacao", Float) = 0.05
        _Ahead ("Avanco para a camera", Float) = 0.14
        _Free ("Ignora a cena atras", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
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
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            TEXTURE2D(_Map);
            SAMPLER(sampler_Map);

            CBUFFER_START(UnityPerMaterial)
                float4 _Map_ST;
                float _GlowGain;
                float _GlowCover;
                float _Smoke;
                float _Softness;
                float _NearFrom;
                float _NearTo;
                float _Lean;
                float _Wave;
                float _Ahead;
                float _Free;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float4 uv : TEXCOORD0;
                float4 life : TEXCOORD1;
                float4 custom : TEXCOORD2;
                float3 center : TEXCOORD3;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float4 uv : TEXCOORD0;
                half4 custom : TEXCOORD1;
                float3 wave : TEXCOORD2;
            };

            half3 FxLume(half value)
            {
                half3 color = half3(0.0, 0.012, 0.06) * saturate(value / 0.1);
                color = lerp(color, half3(0.01, 0.16, 0.62), saturate((value - 0.1) / 0.18));
                color = lerp(color, half3(0.05, 0.85, 1.9), saturate((value - 0.28) / 0.22));
                color = lerp(color, half3(0.55, 2.7, 4.1), saturate((value - 0.5) / 0.25));
                color = lerp(color, half3(3.0, 6.0, 7.2), saturate((value - 0.75) / 0.25));
                return lerp(color, half3(8.5, 10.5, 11.5), saturate((value - 1.0) / 0.6));
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
                float3 center = TransformObjectToWorld(v.center);
                float rise = max(0.0, positionWS.y - center.y);
                float2 sway = float2(sin(_Time.y * 2.3 + center.x * 1.7 + v.life.z * 6.0), cos(_Time.y * 1.9 + center.z * 1.3 + v.life.w * 6.0)) * 0.35;
                positionWS.xz += (_FxWind.xz * (0.6 + 0.8 * v.life.z) + sway) * (rise * rise * _Lean / (1.0 + rise * _Lean));
                o.positionCS = FxAhead(positionWS, _Ahead);
                o.color = v.color;
                o.uv = v.uv;
                o.custom = half4(v.life.x, v.custom.x, v.custom.y, v.custom.z);
                o.wave = float3(center.x * 3.1 + v.life.z * 17.0, center.z * 2.7 + positionWS.y * 2.2 - _Time.y * 3.2, saturate(rise * 1.4));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float push = (FxNoise(i.wave.xy) - 0.5) * _Wave * 0.03 * i.wave.z;
                float4 uv = i.uv + float4(push, 0.0, push, 0.0);
                half2 a = SAMPLE_TEXTURE2D(_Map, sampler_Map, uv.xy).rg;
                half2 b = SAMPLE_TEXTURE2D(_Map, sampler_Map, uv.zw).rg;
                half2 body = lerp(a, b, i.custom.x);
                half fade = max(half(_Free), FxSoftAhead(i.positionCS, _Softness, _Ahead)) * FxNear(i.positionCS.w, _NearFrom, _NearTo);
                half root = lerp(half(smoothstep(0.02, 0.14, frac(i.uv.y * 8.0))), 1.0, i.color.b);
                half glow = max(0.0, body.x * body.x * half(1.6 * _GlowGain) - i.custom.z) * i.custom.y * root;
                glow *= glow / (glow + 0.09);
                half presence = i.color.a * fade;
                half3 fire = FxLume(glow) * (i.color.r * presence);
                half cover = saturate(1.0 - exp(-glow * half(_GlowCover))) * presence;
                half smoke = body.y * half(_Smoke) * i.custom.w * presence * root;
                half total = 1.0 - (1.0 - cover) * (1.0 - smoke);
                half3 haze = half3(0.012, 0.03, 0.045) * smoke * (1.0 - cover);
                return FxFog(haze, total, fire, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
