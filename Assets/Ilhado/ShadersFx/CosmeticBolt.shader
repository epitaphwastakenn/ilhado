Shader "Ilhado/CosmeticBolt"
{
    Properties
    {
        [HDR] _Core ("Miolo", Color) = (1.7, 1.9, 2.1, 1)
        [HDR] _Halo ("Aura", Color) = (0.12, 0.5, 1.7, 1)
        _Cover ("Cobertura da aura", Range(0, 1)) = 0.7
        _Slim ("Largura do miolo", Range(0, 1)) = 0.34
        _Pixels ("Pixels minimos", Float) = 2.2
        _Rate ("Tremida", Float) = 34
        _Softness ("Suavidade", Float) = 0.02
        _NearFrom ("Some perto de", Float) = 0.35
        _NearTo ("Inteiro a partir de", Float) = 0.75
        _FarFrom ("Comeca a sumir longe", Float) = 45
        _FarTo ("Some longe", Float) = 60
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+24" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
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
                float4 _Core;
                float4 _Halo;
                float _Cover;
                float _Slim;
                float _Pixels;
                float _Rate;
                float _Softness;
                float _NearFrom;
                float _NearTo;
                float _FarFrom;
                float _FarTo;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 alongOS : NORMAL;
                half4 color : COLOR;
                float4 shape : TEXCOORD0;
                float4 life : TEXCOORD1;
                float3 center : TEXCOORD2;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float4 data : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
                float3 centerWS = TransformObjectToWorld(v.center);
                float3 along = normalize(TransformObjectToWorldDir(v.alongOS, false) + float3(0.00001, 0.0, 0.0));
                float size = distance(positionWS, centerWS) / max(0.05, v.shape.w);
                float3 toEye = _WorldSpaceCameraPos - positionWS;
                float eye = max(0.01, length(toEye));
                float3 side = cross(along, toEye / eye);
                side /= max(0.05, length(side));
                float pixel = eye * 2.0 / (abs(UNITY_MATRIX_P[1][1]) * _ScreenParams.y);
                float wide = max(v.shape.y * size, pixel * _Pixels * saturate(v.shape.y * 14.0));
                o.positionCS = TransformWorldToHClip(positionWS + side * (v.shape.x * wide));
                o.color = v.color;
                float beat = floor(_Time.y * _Rate + v.life.y * 13.0);
                o.data = float4(v.shape.x, v.shape.z, v.life.x, 0.62 + 0.38 * FxHash(float2(beat, v.life.z * 91.0)));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float x = abs(i.data.x);
                float along = i.data.y;
                float age = i.data.z;
                float head = age * 2.2;
                float tail = (age - 0.4) * 1.9;
                half shown = half(smoothstep(head + 0.02, head - 0.1, along) * smoothstep(tail - 0.12, tail + 0.12, along + 0.02));
                half core = half(smoothstep(_Slim * 1.3, _Slim * 0.7, x));
                half halo = half((1.0 - x) * (1.0 - x));
                half fade = shown * half(i.data.w) * i.color.a * FxNear(i.positionCS.w, _NearFrom, _NearTo) * (1.0 - FxNear(i.positionCS.w, _FarFrom, _FarTo));
                fade *= FxSoft(i.positionCS, _Softness) * lerp(1.0, FxFogShare(i.positionCS.w), 0.6);
                half3 color = lerp(half3(_Halo.rgb) * halo, half3(_Core.rgb), core) * i.color.rgb;
                return half4(color * fade, saturate(core + halo * half(_Cover)) * fade);
            }
            ENDHLSL
        }
    }
}
