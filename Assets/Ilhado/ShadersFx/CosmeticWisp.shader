Shader "Ilhado/CosmeticWisp"
{
    Properties
    {
        [HDR] _Edge ("Borda", Color) = (0.8, 0.09, 0.01, 1)
        [HDR] _Body ("Corpo", Color) = (1.2, 0.42, 0.03, 1)
        [HDR] _Core ("Miolo", Color) = (1.6, 1.15, 0.35, 1)
        _BodyFrom ("Comeco do corpo", Float) = 0.24
        _CoreFrom ("Comeco do miolo", Float) = 0.52
        _Climb ("Corpo e miolo recuam na ponta", Vector) = (0.35, 0.9, 0, 0)
        _Grain ("Desenho", Vector) = (2.4, 2.3, 0, 0)
        _Flow ("Velocidade", Float) = 2
        _Ragged ("Recorte", Float) = 1.35
        _Lean ("Balanco", Float) = 1.5
        _Tip ("Ponta fina", Float) = 1.15
        _Girth ("Largura", Float) = 1.12
        _Dies ("Comeca a sumir na idade", Range(0, 0.95)) = 0.5
        _Blur ("Borda macia", Range(0, 1)) = 0.02
        _Drop ("Escorre", Range(0, 1)) = 0
        _Ambient ("Luz do lugar", Range(0, 1)) = 0
        _Softness ("Suavidade", Float) = 0.05
        _NearFrom ("Some perto de", Float) = 0.35
        _NearTo ("Inteiro a partir de", Float) = 0.75
        _FarFrom ("Comeca a sumir longe", Float) = 45
        _FarTo ("Some longe", Float) = 60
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

            CBUFFER_START(UnityPerMaterial)
                float4 _Edge;
                float4 _Body;
                float4 _Core;
                float4 _Grain;
                float4 _Climb;
                float _BodyFrom;
                float _CoreFrom;
                float _Flow;
                float _Ragged;
                float _Lean;
                float _Tip;
                float _Girth;
                float _Dies;
                float _Blur;
                float _Drop;
                float _Ambient;
                float _Softness;
                float _NearFrom;
                float _NearTo;
                float _FarFrom;
                float _FarTo;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float4 data : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float4 data : TEXCOORD0;
                half3 light : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(positionWS);
                o.color = v.color;
                o.data = v.data;
                half3 place = SampleSH(half3(0.0, 1.0, 0.0)) + GetMainLight().color * 0.6;
                o.light = lerp(half3(1.0, 1.0, 1.0), place, half(_Ambient));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float age = i.data.z;
                float seed = i.data.w * 57.0;
                float x = i.data.x * 2.0 - 1.0;
                float y = lerp(i.data.y, 1.0 - i.data.y, _Drop);
                float time = _Time.y * _Flow;
                x += (FxNoise(float2(seed, y * 1.6 - time * 0.8)) - 0.5) * _Lean * (0.25 + 1.5 * y) * smoothstep(0.0, 0.25, y);
                float wide = max(0.02, pow(max(0.001, y + 0.02), 0.42) * pow(max(0.0, 1.0 - y), _Tip) * _Girth);
                float across = x / wide;
                float2 p = float2(x * _Grain.x + seed, y * _Grain.y - time + seed * 1.7);
                float noise = FxNoise(p) * 0.62 + FxNoise(float2(p.x * 2.3 + 11.3, p.y * 2.1 - time * 0.6 + 11.3)) * 0.38;
                float field = max(-1.2, (1.0 - across * across) * min(1.0, wide * 2.6));
                field += (noise - 0.5) * _Ragged * (0.35 + 1.2 * y);
                field -= smoothstep(0.17, 0.0, y) + smoothstep(0.78, 1.0, y);
                field -= smoothstep(0.18, 0.0, age) * 0.8 + smoothstep(_Dies, 1.0, age) * (1.55 - 0.75 * y);
                float blur = max(fwidth(field), _Blur);
                half edge = half(smoothstep(-blur, blur, field - blur) * smoothstep(1.0, 0.8, abs(i.data.x * 2.0 - 1.0)));
                half body = half(smoothstep(-blur, blur, field - _BodyFrom - y * _Climb.x));
                half core = half(smoothstep(-blur, blur, field - _CoreFrom - y * _Climb.y));
                half4 paint = lerp(lerp(half4(_Edge), half4(_Body), body), half4(_Core), core);
                half fade = edge * paint.a * i.color.a * FxNear(i.positionCS.w, _NearFrom, _NearTo) * (1.0 - FxNear(i.positionCS.w, _FarFrom, _FarTo));
                fade *= FxSoft(i.positionCS, _Softness);
                half3 color = paint.rgb * i.color.rgb * i.light;
                half clear = lerp(FxFogShare(i.positionCS.w), 1.0, 0.2);
                return half4(color * (fade * clear) + half3(unity_FogColor.rgb) * ((1.0 - clear) * fade), fade);
            }
            ENDHLSL
        }
    }
}
