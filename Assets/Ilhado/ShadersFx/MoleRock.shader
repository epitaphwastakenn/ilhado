Shader "Ilhado/MoleRock"
{
    Properties
    {
        _Heat ("Calor", Range(0, 1)) = 0
        _Depth ("Escuro no fundo", Float) = 0
        _Grooves ("Sulcos da broca", Range(0, 1)) = 0
        _Grain ("Manchas da pedra", Range(0, 1)) = 1
        _Loose ("Solta no ar", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "Lit" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
        #include "MoleSurface.hlsl"

        half4 _MoleDark;
        half4 _MoleMiddle;
        half4 _MoleLight;
        half4 _CaveAmbient;

        CBUFFER_START(UnityPerMaterial)
            float _Heat;
            float _Depth;
            float _Grooves;
            float _Grain;
            float _Loose;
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
                half tone = i.color.r;
                float grain = lerp(0.5, MoleNoise(i.positionOS * 3.1 + i.color.g * 40.0), _Grain);
                half3 albedo = lerp(_MoleDark.rgb, _MoleMiddle.rgb, saturate(tone * 2.0));
                albedo = lerp(albedo, _MoleLight.rgb, saturate(tone * 2.0 - 1.0));
                albedo *= half((0.9 + 0.2 * smoothstep(0.35, 0.65, grain)) * 0.74);
                half burn = i.color.b;
                half depth = 0.0;
                UNITY_BRANCH
                if (_Depth > 0.01)
                {
                    depth = half(saturate(-i.positionOS.z / _Depth));
                    float angle = atan2(i.positionOS.y, i.positionOS.x);
                    float groove = abs(frac(i.positionOS.z * 1.35 + angle * 0.477) - 0.5) * 2.0;
                    albedo *= half(lerp(1.0, 0.45 + 0.75 * smoothstep(0.1, 0.5, groove), _Grooves));
                    albedo *= (1.0 - depth) * (1.0 - depth);
                }
                half3 color = MoleLit(i, normalWS, albedo, 0.0, 0.08, 1.0 - depth, lerp(_CaveAmbient.rgb * (0.46 * (1.0 - depth * 0.8)), SampleSH(normalWS), half(_Loose)));
                half ember = half(_Heat) * burn * half(0.55 + 0.75 * grain) * (1.0 - depth * 0.5);
                color += MoleEmber(ember);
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
