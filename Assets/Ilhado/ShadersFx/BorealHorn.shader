Shader "Ilhado/BorealHorn"
{
    Properties
    {
        _Dead ("Apagada", Color) = (0.2, 0.3, 0.36, 1)
        [HDR] _Low ("Raiz", Color) = (0.16, 1.15, 0.62, 1)
        [HDR] _Mid ("Meio", Color) = (0.12, 0.72, 1.25, 1)
        [HDR] _High ("Ponta", Color) = (1.25, 0.42, 1.35, 1)
        [HDR] _Rim ("Contorno", Color) = (1.5, 1.9, 1.75, 1)
        _Span ("Altura: comeco e fim", Vector) = (0, 6.6, 0, 0)
        _Flow ("Velocidade", Float) = 0.35
        _Power ("Forca", Range(0, 2)) = 1
        _Flare ("Clarao", Float) = 0
        _Pulse ("Pulso: altura, largura", Vector) = (-1, 0.2, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+12" "RenderPipeline" = "UniversalPipeline" "DisableBatching" = "True" }

        HLSLINCLUDE
        #pragma target 3.5
        #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
        #include "FxCommon.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _Dead;
            float4 _Low;
            float4 _Mid;
            float4 _High;
            float4 _Rim;
            float4 _Span;
            float4 _Pulse;
            float _Flow;
            float _Power;
            float _Flare;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            float3 normalWS : TEXCOORD1;
            float3 positionOS : TEXCOORD2;
        };

        Varyings Vert(Attributes v)
        {
            Varyings o;
            o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.normalWS = TransformObjectToWorldNormal(v.normalOS);
            o.positionOS = v.positionOS.xyz;
            return o;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            half4 Frag(Varyings i) : SV_Target
            {
                float3 normal = normalize(i.normalWS);
                float3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                float facing = saturate(dot(normal, view));
                float rise = saturate((i.positionOS.y - _Span.x) / max(0.01, _Span.y - _Span.x));
                float t = _Time.y * _Flow;
                float drift = FxNoise(float2(i.positionOS.y * 0.55 - t * 3.0, i.positionOS.x * 0.35 + t));
                float fine = FxNoise(float2(i.positionOS.y * 1.9 - t * 7.0, i.positionOS.z * 0.9 + i.positionOS.x * 0.7));
                float tint = saturate(rise * 0.95 + (drift - 0.5) * 0.55);
                float3 color = lerp(_Low.rgb, _Mid.rgb, smoothstep(0.05, 0.5, tint));
                color = lerp(color, _High.rgb, smoothstep(0.45, 0.95, tint));
                color *= 0.72 + 0.62 * fine + _Flare * 0.8;
                float rim = pow(1.0 - facing, 2.2);
                color = lerp(color * (0.62 + 0.5 * facing), _Rim.rgb * lerp(color, float3(1.0, 1.0, 1.0), 0.45), rim * 0.55);
                float wave = (rise - _Pulse.x) / max(0.01, _Pulse.y);
                color += _Rim.rgb * exp(-wave * wave) * step(0.0, _Pulse.x);
                Light sun = GetMainLight();
                float3 cold = _Dead.rgb * (SampleSH(normal) + sun.color * saturate(dot(normal, sun.direction)) * 0.8);
                float power = saturate(_Power);
                float3 final = lerp(cold, color * max(1.0, _Power), power);
                half clear = FxFogShare(i.positionCS.w);
                final = lerp(unity_FogColor.rgb, final, lerp(clear, 1.0, 0.25 * power));
                return half4(final, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment Blank

            float3 _LightDirection;

            float4 ShadowVert(Attributes v) : SV_POSITION
            {
                float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(v.normalOS);
                float4 clip = TransformWorldToHClip(positionWS + _LightDirection * 0.02 - normalWS * 0.01);
                #if UNITY_REVERSED_Z
                clip.z = min(clip.z, UNITY_NEAR_CLIP_VALUE);
                #else
                clip.z = max(clip.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return clip;
            }

            half4 Blank() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Depth

            half4 Depth(Varyings i) : SV_Target { return i.positionCS.z; }
            ENDHLSL
        }
    }
}
