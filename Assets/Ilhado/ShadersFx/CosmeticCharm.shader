Shader "Ilhado/CosmeticCharm"
{
    Properties
    {
        _Self ("Brilho proprio", Float) = 0.2
        _Wrap ("Luz macia", Range(0, 1)) = 0.4
        _Through ("Luz que atravessa", Range(0, 1)) = 0
        [HDR] _Rim ("Contorno", Color) = (0, 0, 0, 1)
        _Gloss ("Reflexo", Float) = 0
        _Softness ("Suavidade", Float) = 0.03
        _NearFrom ("Some perto de", Float) = 0.35
        _NearTo ("Inteiro a partir de", Float) = 0.75
        _FarFrom ("Comeca a sumir longe", Float) = 45
        _FarTo ("Some longe", Float) = 60
        _Cull ("Lado", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+22" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Rim;
                float _Self;
                float _Wrap;
                float _Through;
                float _Gloss;
                float _Softness;
                float _NearFrom;
                float _NearTo;
                float _FarFrom;
                float _FarTo;
                float _Cull;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.color = v.color;
                return o;
            }

            half Share(half3 normal, half3 toLight)
            {
                half facing = dot(normal, toLight);
                return saturate((facing + half(_Wrap)) / (1.0 + half(_Wrap))) + saturate(-facing) * half(_Through);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 view = half3(normalize(_WorldSpaceCameraPos - i.positionWS));
                half3 normal = normalize(i.normalWS);
                half facing = dot(normal, view);
                normal = facing < 0.0 ? -normal : normal;
                half3 light = SampleSH(normal);
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.positionWS, false), true, false);
                light += sun.color * (sun.distanceAttenuation * sun.shadowAttenuation * Share(normal, sun.direction));
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = i.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light lamp = GetAdditionalLight(lightIndex, i.positionWS, half4(1.0, 1.0, 1.0, 1.0), false);
                    light += lamp.color * (lamp.distanceAttenuation * Share(normal, lamp.direction));
                LIGHT_LOOP_END
                #endif
                half fade = i.color.a * FxNear(i.positionCS.w, _NearFrom, _NearTo) * (1.0 - FxNear(i.positionCS.w, _FarFrom, _FarTo));
                fade *= _Softness > 0.001 ? FxSoft(i.positionCS, _Softness) : 1.0;
                half edge = 1.0 - abs(facing);
                half glint = saturate(dot(reflect(-view, normal), half3(0.36, 0.86, 0.36)));
                glint *= glint;
                glint *= glint * glint;
                half3 lit = i.color.rgb * light * 0.96;
                half3 own = i.color.rgb * half(_Self) + half3(_Rim.rgb) * (edge * edge) + (light * 0.6 + half(_Self)) * i.color.rgb * (glint * half(_Gloss));
                return FxFog(lit * fade, fade, own * fade, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
