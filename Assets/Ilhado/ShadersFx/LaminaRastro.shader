Shader "Ilhado/LaminaRastro"
{
    Properties
    {
        _Edge ("Brilho do fio", Float) = 1.9
        _Veil ("Brilho do veu", Float) = 0.6
        _Cover ("Cobertura", Range(0, 1)) = 0.34
        _Lines ("Riscos", Float) = 16
        _Facet ("Facetas", Range(0, 1)) = 0
        _Wisp ("Fumaca de luz", Range(0, 1)) = 0
        _Beat ("Ondas", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha, Zero One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Edge;
                float _Veil;
                float _Cover;
                float _Lines;
                float _Facet;
                float _Wisp;
                float _Beat;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float4 track : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float4 track : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.color = v.color;
                o.track = v.track;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float age = saturate(i.track.x);
                float way = i.track.z;
                float fresh = 1.0 - age;
                float sway = (FxNoise(float2(way * 2.6 - _Time.y * 1.4, i.track.y * 3.0)) - 0.5) * _Wisp * (0.12 + age * 0.55);
                float across = saturate(i.track.y + sway * i.track.y);
                float grain = FxNoise(float2(across * _Lines, way * 0.7)) * 0.62 + FxNoise(float2(across * _Lines * 2.6 + 11.0, way * 1.3)) * 0.38;
                float2 cell = float2(way * 4.6 + across * 1.7, across * 4.2);
                float2 inside = frac(cell);
                float shard = FxHash(floor(cell) + step(1.0, inside.x + inside.y) * 17.3);
                grain = lerp(grain, shard, _Facet);
                float alive = smoothstep(age - 0.24, age + lerp(0.16, 0.02, _Facet), grain + fresh * 0.16);
                float rim = smoothstep(1.0, 0.965, i.track.y);
                float line1 = smoothstep(0.8, 0.95, across) * rim;
                float veil = across * across * rim;
                float beat = lerp(1.0, 0.45 + 0.55 * sin(way * 13.0) * sin(way * 13.0), _Beat);
                half power = i.color.a;
                half3 glow = i.color.rgb * half(line1 * _Edge * (0.35 + 0.65 * fresh) + veil * _Veil * (0.3 + grain) * beat);
                glow += half(line1 * fresh * fresh * fresh * 0.7);
                float strength = alive * fresh * power;
                return half4(glow * half(strength), half(saturate((veil * 0.55 + line1 * 0.8) * strength) * _Cover));
            }
            ENDHLSL
        }
    }
}
