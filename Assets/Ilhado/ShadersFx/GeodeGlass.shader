Shader "Ilhado/GeodeGlass"
{
    Properties
    {
        _BaseMap ("Paleta", 2D) = "white" {}
        _BaseColor ("Tom", Color) = (1, 1, 1, 1)
        _Fill ("Acende da raiz para a ponta", Range(0, 1.4)) = 0
        _Dim ("Brilho apagada", Float) = 0.32
        _Bright ("Brilho acesa", Float) = 1.9
        _Sweep ("Onda de luz", Float) = -10
        _SweepGain ("Forca da onda", Float) = 0
        _Strain ("Vidro cedendo", Range(0, 1)) = 0
        _Turn ("Apaga na morte", Range(0, 1)) = 0
        _Fury ("Furia", Range(0, 1)) = 0
        _BillowLeft ("Estufa esquerda", Vector) = (0, 0, 0, 0)
        _BillowRight ("Estufa direita", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #pragma target 3.5
        #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
        #include "Geode.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            float4 _BillowLeft;
            float4 _BillowRight;
            float _Fill;
            float _Dim;
            float _Bright;
            float _Sweep;
            float _SweepGain;
            float _Strain;
            float _Turn;
            float _Fury;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
            float4 rest : TEXCOORD1;
            float4 pane : TEXCOORD2;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            half3 normalWS : TEXCOORD1;
            float2 uv : TEXCOORD2;
            float4 rest : TEXCOORD3;
            float4 pane : TEXCOORD4;
        };

        float3 GlassPlace(Attributes v)
        {
            float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
            float3 billow = v.rest.x < 0.0 ? _BillowLeft.xyz : _BillowRight.xyz;
            float flutter = sin(_Time.y * 9.0 + v.pane.y * 11.0 + v.rest.w * 2.0) * 0.12 + 1.0;
            return positionWS + billow * (v.pane.x * flutter);
        }

        half GlassGone(float4 pane, float random)
        {
            return half(step(random, _Strain * 0.62 - 0.12));
        }

        Varyings Vert(Attributes v)
        {
            Varyings o;
            o.positionWS = GlassPlace(v);
            o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.uv = v.uv;
            o.rest = v.rest;
            o.pane = v.pane;
            if (GlassGone(v.pane, v.rest.w) > 0.5) o.positionCS = float4(0.0, 0.0, 0.0, -1.0);
            return o;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP

            half4 Frag(Varyings i) : SV_Target
            {
                half3 normalWS = normalize(i.normalWS);
                half3 viewWS = half3(GetWorldSpaceNormalizeViewDir(i.positionWS));
                half3 tone = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
                half random = half(i.rest.w);
                half reach = half(i.pane.y);
                half facing = saturate(dot(normalWS, viewWS));
                half on = smoothstep(0.0, 0.1, half(_Fill) * 1.22 - reach * 0.98 - random * 0.2);
                half flash = on * (1.0 - smoothstep(0.1, 0.34, half(_Fill) * 1.22 - reach * 0.98 - random * 0.2)) * step(half(_Fill), 1.05);
                half sweep = half(exp(-(reach - _Sweep) * (reach - _Sweep) * 34.0) * _SweepGain);
                half breath = 0.82 + 0.18 * half(sin(_Time.y * (1.3 + random * 2.1) + random * 40.0));
                half worn = half(saturate(_Strain * 1.5 - random));
                half stutter = lerp(1.0, half(step(0.42, FxHash(float2(floor(_Time.y * 17.0), random * 91.0)))), worn);
                half dead = half(saturate(_Turn * 2.4 - (1.0 - reach) - random * 0.4));
                half power = (lerp(half(_Dim), half(_Bright), on) + flash * 1.7 + sweep + half(_Fury) * 0.35) * breath * stutter * (1.0 - dead);
                float3 inside = i.rest.xyz * 0.8 - float3(viewWS) * 0.5;
                half veil = half(FxNoise3(inside * 1.5 + float3(0.0, _Time.y * 0.3, 0.0)));
                half streak = half(FxNoise(float2(i.pane.y * 26.0 - _Time.y * 0.5, random * 40.0 + i.rest.z * 0.4)));
                half body = 0.42 + 0.75 * smoothstep(0.25, 0.85, veil * 0.6 + streak * 0.45);
                half rim = pow(1.0 - facing, 2.4);
                half3 lit = FxLit(i.positionWS, normalWS, tone, i.positionCS);
                Light sun = GetMainLight();
                half3 through = tone * sun.color * (saturate(dot(-normalWS, sun.direction)) * 0.7 * sun.distanceAttenuation);
                half3 glow = GeodeHeat(tone, power * body) + tone * rim * (0.3 + 0.35 * power) + half3(1.0, 0.92, 1.0) * GeodeGlints(normalWS, viewWS, sun.direction) * (0.5 + 0.25 * power);
                half cover = saturate(0.5 + 0.3 * rim + 0.16 * power + 0.2 * dead);
                half clear = FxFogShare(i.positionCS.w);
                half3 color = (lit * 0.55 + through) * cover * clear + half3(unity_FogColor.rgb) * ((1.0 - clear) * cover) + glow * lerp(clear, 1.0, 0.35);
                return half4(color, cover);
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
            Cull Off

            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            float3 _LightDirection;
            float3 _LightPosition;

            float4 ShadowVert(Attributes v) : SV_POSITION
            {
                float3 positionWS = GlassPlace(v);
                float3 normalWS = TransformObjectToWorldNormal(v.normalOS);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 direction = normalize(_LightPosition - positionWS);
                #else
                float3 direction = _LightDirection;
                #endif
                if (GlassGone(v.pane, v.rest.w) > 0.5) return float4(0.0, 0.0, 0.0, -1.0);
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, direction)));
            }

            half4 ShadowFrag() : SV_Target
            {
                return 0.0;
            }
            ENDHLSL
        }
    }
}
