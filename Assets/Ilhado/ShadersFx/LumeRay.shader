Shader "Ilhado/LumeRay"
{
    Properties
    {
        [HDR] _InkA ("Cor de baixo", Color) = (0.3, 0.36, 1, 1)
        [HDR] _InkB ("Cor de cima", Color) = (0.35, 0.85, 1.1, 1)
        [HDR] _InkC ("Cor do sino", Color) = (1.2, 0.8, 0.4, 1)
        _Force ("Forca", Float) = 0.34
        _Rays ("Feixes", Float) = 12
        _Span ("Raio de cima, raio de baixo, altura, giro", Vector) = (2.4, 14, 7, 0)
        _Mood ("Brilho, furia, presenca, clarao", Vector) = (1, 0, 1, 0)
        _FogShare ("Neblina", Range(0, 1)) = 0.8
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _InkA;
                float4 _InkB;
                float4 _InkC;
                float _Force;
                float _Rays;
                float4 _Span;
                float4 _Mood;
                float _FogShare;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 data : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float t = saturate(v.positionOS.y);
                float2 way = normalize(v.positionOS.xz + float2(0.0, 0.00001));
                float wide = lerp(_Span.x, _Span.y, t);
                float3 local = float3(way.x * wide, -t * _Span.z, way.y * wide);
                float slope = (_Span.y - _Span.x) / max(0.1, _Span.z);
                o.positionWS = TransformObjectToWorld(local);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = normalize(float3(way.x, slope, way.y));
                o.data = float4(t, way.x, way.y, 0.0);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float t = i.data.x;
                float time = _Time.y;
                float3 view = normalize(_WorldSpaceCameraPos - i.positionWS);
                float facing = abs(dot(normalize(i.normalWS), view));
                float soft = smoothstep(0.02, 0.6, facing);
                float angle = atan2(i.data.y, i.data.z) + _Span.w;
                float ray = 0.5 + 0.5 * cos(angle * _Rays);
                float drift = FxNoise(float2(angle * 3.0 + time * 0.35, t * 1.4 - time * 0.24)) * 0.65 + FxNoise(float2(angle * 8.0 - time * 0.3, t * 0.7 + time * 0.1)) * 0.35;
                float body = (0.25 + 0.75 * ray * ray) * smoothstep(0.24, 0.72, drift);
                float fall = (1.0 - t) * (1.0 - t) * 0.85 + 0.15 * (1.0 - t);
                float start = smoothstep(0.0, 0.05, t);
                float3 ink = lerp(_InkC.rgb, _InkB.rgb, smoothstep(0.0, 0.3, t));
                ink = lerp(ink, _InkA.rgb, smoothstep(0.25, 0.95, t));
                float eye = distance(_WorldSpaceCameraPos, i.positionWS);
                float close = smoothstep(0.6, 3.0, eye);
                float clear = lerp(1.0, FxFogShare(i.positionCS.w), _FogShare);
                float power = _Force * _Mood.x * _Mood.z * body * fall * start * soft * close * clear;
                return half4(half3(ink * power), 0.0);
            }
            ENDHLSL
        }
    }
}
