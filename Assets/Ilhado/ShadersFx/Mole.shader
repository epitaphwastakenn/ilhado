Shader "Ilhado/Mole"
{
    Properties
    {
        _BaseMap ("Paleta", 2D) = "white" {}
        _Heat ("Calor da broca", Range(0, 1)) = 0.6
        _Core ("Luz do nucleo", Float) = 1
        _Crack ("Rachaduras de luz", Range(0, 1)) = 0
        _Dead ("Queimada", Range(0, 1)) = 0
        _Lamp ("Lampadas", Float) = 1
        _DustColor ("Poeira", Color) = (0.36, 0.33, 0.3, 1)
        _DustShare ("Quanto de poeira", Range(0, 1)) = 0.78
        _Beat ("Pulso", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "Lit" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
        #include "MoleSurface.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _DustColor;
            float _Heat;
            float _Core;
            float _Crack;
            float _Dead;
            float _Lamp;
            float _DustShare;
            float _Beat;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex MoleVert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP

            half4 Frag(MoleVaryings i) : SV_Target
            {
                half3 normalWS = normalize(i.normalWS);
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                float3 p = i.positionOS;
                half hot = i.color.r;
                half metal = i.color.g;
                half lamp = step(0.75, i.color.b) * i.color.b;
                half painted = i.color.a;

                float streak = MoleNoise(float3(p.xy * 17.0, p.z * 1.5));
                float patchy = MoleNoise(p * 2.3 + 7.0);
                half scratch = half(smoothstep(0.80, 0.84, streak * 0.72 + patchy * 0.36)) * painted;
                albedo = lerp(albedo, half3(0.44, 0.43, 0.41), scratch * 0.85);
                metal = max(metal, scratch);

                float grime = MoleNoise(p * 5.1 + 3.0) * 0.6 + MoleNoise(p * 13.0) * 0.4;
                float settle = saturate(normalWS.y * 0.85 + 0.14) + saturate(-0.35 - p.y * 0.55) * 0.42;
                half dust = half(smoothstep(0.0, 0.1, settle * 0.75 + grime * 0.6 - lerp(1.35, 0.55, _DustShare))) * (1.0 - hot) * (1.0 - lamp);
                albedo = lerp(albedo, _DustColor.rgb * (0.86 + 0.28 * grime), dust * 0.85);
                metal *= 1.0 - dust;

                half burnt = half(saturate(_Dead * 1.5 - grime * 0.55));
                albedo = lerp(albedo, half3(0.018, 0.016, 0.015), burnt * 0.74);
                metal *= 1.0 - burnt * 0.7;

                half3 color = MoleLit(i, normalWS, albedo * (1.0 - hot * 0.75), metal * 0.55, 0.16 + 0.34 * metal, 1.0, SampleSH(normalWS));

                half flicker = half(0.88 + 0.24 * MoleNoise(float3(p.xy * 3.0, _Time.y * 5.0)));
                half swirl = half(MoleNoise(float3(p.xy * 5.0, p.z * 5.0 - _Time.y * 1.6)));
                half glow = hot * half(_Heat) * flicker * (0.78 + 0.44 * swirl);
                half white = smoothstep(0.78, 0.84, hot);
                half plasma = half(MoleNoise(float3(p.xy * 6.5, p.z * 6.5 + _Time.y * 2.6)) * 0.62 + MoleNoise(float3(p.yx * 15.0, p.z * 15.0 - _Time.y * 4.1)) * 0.38);
                glow *= lerp(1.0, half(_Core) * (0.5 + 1.0 * smoothstep(0.24, 0.72, plasma)), white);
                color += MoleEmber(glow * (1.0 - half(_Dead)));

                UNITY_BRANCH
                if (_Crack > 0.004 && hot < 0.004)
                {
                    float tone;
                    float other;
                    float3 bent = p * 0.95 + 0.16 * (MoleNoise(p * 6.0) - 0.5) + 0.3 * (MoleNoise(p * 1.7 + 5.0) - 0.5);
                    float edge = MoleCells(bent, tone, other);
                    float reach = saturate(_Crack * 1.7 - other * 0.7) * step(0.46, tone);
                    float wide = (0.008 + 0.05 * reach) * (0.35 + 1.1 * MoleNoise(p * 1.9 + 2.0));
                    half fissure = half((1.0 - smoothstep(wide * 0.35, wide + 0.004, edge)) * smoothstep(0.0, 0.12, reach));
                    half halo = half(exp(-edge * 8.0) * reach * 0.15);
                    half pulse = half(0.78 + 0.3 * sin(_Beat + tone * 6.3));
                    color += MoleEmber(saturate(fissure * (0.5 + 0.45 * half(_Crack)) + halo) * pulse);
                }

                color += albedo * (lamp * half(_Lamp) * lerp(2.6, 9.0, step(0.95, lamp)));
                return half4(BlendDistanceFog(color, i.positionCS), 1.0);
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
            #pragma target 3.5
            #pragma vertex MoleShadowVert
            #pragma fragment MoleShadowFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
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
            #pragma target 3.5
            #pragma vertex MoleVert
            #pragma fragment MoleDepthFrag
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex MoleVert
            #pragma fragment MoleNormalsFrag
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            ENDHLSL
        }
    }
}
