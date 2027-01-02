Shader "Ilhado/CavernCrystal"
{
    Properties
    {
        _Char ("Carvao", Color) = (0.03, 0.026, 0.024, 1)
        _Gain ("Brilho proprio", Float) = 1.5
        _Bounce ("Luz recebida", Float) = 1
        _Shade ("Sombra assada", Range(0, 1)) = 0.6
        _Pierce ("Fura neblina", Range(0, 1)) = 0.25
        _Gem ("Pedra", Float) = 1
        _Rim ("Contorno", Float) = 1.5
        _Glint ("Lampejo", Float) = 2.2
        _Fade ("Some ao longe", Vector) = (0, 0, 0, 0)
        _Grain ("Fundura do veio", Float) = 1.6
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex CavernVert
            #pragma fragment CavernFrag
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #define CAVERN_GEM 1
            #include "CavernFlora.hlsl"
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
            #pragma vertex CavernShadowVert
            #pragma fragment CavernShadowFrag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #define CAVERN_GEM 1
            #include "CavernFlora.hlsl"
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
            #pragma vertex CavernDepthVert
            #pragma fragment CavernDepthFrag
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE
            #pragma multi_compile_instancing
            #define CAVERN_GEM 1
            #include "CavernFlora.hlsl"
            ENDHLSL
        }
    }
}
