Shader "Ilhado/GeodeHide"
{
    Properties
    {
        _BaseMap ("Paleta", 2D) = "white" {}
        _BaseColor ("Tom", Color) = (1, 1, 1, 1)
        _Glow ("Brilho dos cristais", Float) = 1
        _Heart ("Coracao", Float) = 1
        _Eyes ("Olhos", Float) = 1
        _Beat ("Fase da batida", Float) = 0
        _BeatGain ("Forca da batida", Float) = 0.5
        _WaveAt ("Onda de carga", Float) = -100
        _WaveWide ("Largura da onda", Float) = 2.4
        _WaveGain ("Forca da onda", Float) = 0
        _Fury ("Furia", Range(0, 1)) = 0
        _Turn ("Vira cristal", Range(0, 1)) = 0
        _Rim ("Contorno no escuro", Float) = 0.22
        _HeartAt ("Lugar do coracao", Vector) = (0, 4.85, 4.4, 0)
        _Span ("Da cauda ao focinho", Vector) = (-22, 19, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "Lit" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #pragma target 3.5
        #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
        #include "Geode.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            float4 _HeartAt;
            float4 _Span;
            float _Glow;
            float _Heart;
            float _Eyes;
            float _Beat;
            float _BeatGain;
            float _WaveAt;
            float _WaveWide;
            float _WaveGain;
            float _Fury;
            float _Turn;
            float _Rim;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
            float4 rest : TEXCOORD1;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            half3 normalWS : TEXCOORD1;
            float2 uv : TEXCOORD2;
            float4 rest : TEXCOORD3;
        };

        Varyings Vert(Attributes v)
        {
            Varyings o;
            o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
            o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.uv = v.uv;
            o.rest = v.rest;
            return o;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP

            half4 Frag(Varyings i) : SV_Target
            {
                half3 normalWS = normalize(i.normalWS);
                half3 viewWS = half3(GetWorldSpaceNormalizeViewDir(i.positionWS));
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
                float3 rest = i.rest.xyz;
                float kind = i.rest.w;
                half gem = kind > 0.5 && kind < 1.5 ? 1.0 : 0.0;
                half agate = kind > 1.5 && kind < 2.5 ? 1.0 : 0.0;
                half heart = kind > 2.5 && kind < 3.5 ? 1.0 : 0.0;
                half eye = kind > 3.5 ? 1.0 : 0.0;
                float away = distance(rest, _HeartAt.xyz);

                float ragged = (FxNoise3(rest * 1.3) - 0.5) * 3.2;
                float front = lerp(_Span.x - 3.0, _Span.y + 3.0, _Turn);
                half turned = half(saturate((front - rest.z + ragged) * 1.4)) * step(0.001, _Turn);
                half seam = half(exp(-abs(front - rest.z + ragged) * 1.5)) * step(0.001, _Turn) * step(_Turn, 0.999);
                if (turned > 0.0 && gem < 0.5)
                {
                    half pick = half(FxHash3(floor(float3(normalWS) * 3.0 + 0.5) + floor(rest * 0.8)));
                    half3 crystal = pick < 0.4 ? half3(0.42, 0.14, 0.62) : pick < 0.75 ? half3(0.36, 0.2, 0.92) : half3(0.86, 0.24, 0.62);
                    albedo = lerp(albedo, crystal, turned);
                }
                half stone = (1.0 - gem) * (1.0 - heart) * (1.0 - eye) * (1.0 - turned);
                half clearGem = saturate(gem + turned * (1.0 - eye) * (1.0 - heart));

                half beat = half(pow(0.5 + 0.5 * sin(_Beat - away * 0.62), 6.0)) * half(_BeatGain);
                half wave = half(exp(-(rest.z - _WaveAt) * (rest.z - _WaveAt) / max(0.01, _WaveWide * _WaveWide)) * _WaveGain);
                half swell = half(smoothstep(_WaveAt + _WaveWide, _WaveAt - _WaveWide * 0.5, rest.z)) * half(saturate(_WaveGain)) * step(rest.z, 40.0) * step(2.0, rest.z);
                half power = half(_Glow) * (0.72 + beat) + wave + swell * 0.55 + half(_Fury) * (0.35 + 0.25 * beat) + seam * 5.0;

                half3 lit = half3(0.0, 0.0, 0.0);
                half3 glow = half3(0.0, 0.0, 0.0);
                UNITY_BRANCH
                if (stone > 0.01)
                {
                    half facing = saturate(dot(normalWS, viewWS));
                    lit += FxLit(i.positionWS, normalWS, albedo, i.positionCS) * stone;
                    half rim = pow(1.0 - facing, 3.0) * half(_Rim);
                    glow += half3(0.5, 0.34, 0.9) * (rim * stone);
                    glow += albedo * (agate * stone * (0.05 + 0.3 * half(_Heart) * half(exp(-away * 0.55))));
                    glow += half3(0.9, 0.42, 0.8) * (stone * half(_Heart) * half(exp(-away * 0.9)) * 0.16 * (0.6 + beat));
                }
                UNITY_BRANCH
                if (clearGem > 0.01) glow += GeodeGem(i.positionWS, rest, normalWS, viewWS, i.positionCS, albedo, power) * clearGem;
                if (heart > 0.5)
                {
                    half facing = saturate(dot(normalWS, viewWS));
                    half throb = 0.62 + 0.38 * half(pow(0.5 + 0.5 * sin(_Beat), 3.0));
                    glow += GeodeHeat(lerp(half3(1.0, 0.42, 0.82), albedo, 0.5), half(_Heart) * throb * (1.5 + 1.6 * facing)) + half3(1.0, 0.8, 0.95) * GeodeGlints(normalWS, viewWS, normalWS);
                }
                if (eye > 0.5) glow += lerp(half3(1.0, 0.1, 0.55) * 1.7, half3(1.0, 0.72, 0.92) * 1.35, half(saturate(albedo.g * 2.2 - 1.1))) * half(_Eyes);
                glow += half3(1.0, 0.6, 0.95) * (seam * 1.6 * stone);
                return half4(GeodeFog(lit, glow, i.positionCS), 1.0);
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
