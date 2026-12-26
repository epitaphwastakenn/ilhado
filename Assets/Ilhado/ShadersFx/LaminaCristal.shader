Shader "Ilhado/LaminaCristal"
{
    Properties
    {
        _BaseMap ("Paleta", 2D) = "white" {}
        _Body ("Luz do lugar", Range(0, 2)) = 0.7
        _Glow ("Brilho proprio", Float) = 0.85
        [HDR] _Vein ("Veio de luz", Color) = (1.2, 0.5, 2.2, 1)
        [HDR] _Rim ("Contorno", Color) = (1.1, 0.7, 1.9, 1)
        _Scale ("Escala do veio", Float) = 14
        _Speed ("Velocidade do veio", Float) = 0.35
        _Span ("Comeco e fim da lamina", Vector) = (0, 1, 0, 0)
        _Power ("Forca", Float) = 1
        _Wave ("Onda que sobe", Float) = -1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "Lit" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #pragma target 3.5
        #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
        #include "FxCommon.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            float4 _Vein;
            float4 _Rim;
            float4 _Span;
            float _Body;
            float _Glow;
            float _Scale;
            float _Speed;
            float _Power;
            float _Wave;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            float3 positionWS : TEXCOORD1;
            half3 normalWS : TEXCOORD2;
            float3 positionOS : TEXCOORD3;
            float3 viewOS : TEXCOORD4;
        };

        Varyings Vert(Attributes v)
        {
            Varyings o;
            o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
            o.uv = v.uv;
            o.positionOS = v.positionOS.xyz;
            o.viewOS = v.positionOS.xyz - TransformWorldToObject(_WorldSpaceCameraPos);
            return o;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE

            half4 Frag(Varyings i) : SV_Target
            {
                half3 normal = normalize(i.normalWS);
                half3 view = half3(normalize(_WorldSpaceCameraPos - i.positionWS));
                half3 tint = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                half facing = saturate(dot(normal, view));
                half facet = 0.5 + 0.5 * dot(normal, half3(0.37, 0.79, -0.49));
                half3 light = SampleSH(normal);
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.positionWS, false), true, false);
                light += sun.color * (sun.distanceAttenuation * sun.shadowAttenuation * saturate(dot(normal, sun.direction) * 0.75 + 0.25));
                float3 inward = normalize(i.viewOS);
                float energy = 0.0;
                float weight = 1.0;
                for (int k = 0; k < 2; k++)
                {
                    float3 p = (i.positionOS + inward * (0.007 + 0.017 * k)) * _Scale + float3(0.0, -_Time.y * _Speed, k * 7.3);
                    float cloud = FxNoise3(p * 1.7 + FxNoise3(p * 3.1 + _Time.y * _Speed) * 1.4);
                    energy += pow(saturate(1.0 - abs(cloud - 0.5) * 3.4), 3.0) * weight;
                    weight *= 0.6;
                }
                half power = half(_Power);
                half bright = saturate(dot(tint, half3(0.35, 0.45, 0.2)) * 1.5 + 0.12);
                float along = saturate((i.positionOS.y - _Span.x) / max(0.001, _Span.y - _Span.x));
                half wave = _Wave < -0.5 ? 0.0 : half(smoothstep(0.17, 0.0, abs(along - _Wave)));
                half edge = 1.0 - facing;
                half rim = edge * edge * edge;
                half glint = saturate(dot(reflect(-view, normal), half3(0.36, 0.83, 0.42)));
                glint *= glint;
                glint *= glint;
                glint *= glint * glint;
                half3 color = tint * light * half(_Body);
                color += tint * (half(_Glow) * power * (0.38 + 0.78 * facet));
                color += half3(_Vein.rgb) * (half(energy) * bright * (0.25 + 0.6 * power));
                color += half3(_Rim.rgb) * (rim * (0.3 + 0.55 * power) + glint * (0.35 + 0.5 * power));
                color += (tint * 1.6 + half3(_Rim.rgb) * 0.7) * wave;
                half clear = lerp(1.0, FxFogShare(i.positionCS.w), 0.7);
                return half4(lerp(half3(unity_FogColor.rgb), color, clear), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            float3 _LightDirection;
            float3 _LightPosition;

            float4 ShadowVert(Attributes v) : SV_POSITION
            {
                float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(v.normalOS);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 direction = normalize(_LightPosition - positionWS);
                #else
                float3 direction = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, direction)));
            }

            half4 ShadowFrag() : SV_Target
            {
                return 0.0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment DepthFrag

            half4 DepthFrag(Varyings i) : SV_Target
            {
                return i.positionCS.z;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment NormalsFrag
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT

            half4 NormalsFrag(Varyings i) : SV_Target
            {
                return half4(half3(PackNormalWSToTexture(normalize(i.normalWS))), 0.0);
            }
            ENDHLSL
        }
    }
}
