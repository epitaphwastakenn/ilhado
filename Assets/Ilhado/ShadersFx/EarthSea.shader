Shader "Ilhado/EarthSea"
{
    Properties
    {
        [MainTexture] _BaseMap ("Cores do chao", 2D) = "white" {}
        [MainColor] _BaseColor ("Cor", Color) = (1, 1, 1, 1)
        _Soil ("Terra", Color) = (0.32, 0.17, 0.08, 1)
        _SoilDeep ("Terra funda", Color) = (0.13, 0.07, 0.04, 1)
        _Foam ("Espuma", Color) = (0.05, 0.85, 0.42, 1)
        _FoamPale ("Espuma clara", Color) = (0.45, 1, 0.72, 1)
        _FoamPower ("Brilho da espuma", Float) = 1.5
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+2" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex SeaVert
            #pragma fragment SeaFrag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "EarthSea.hlsl"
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
            #pragma vertex SeaVert
            #pragma fragment SeaDepthFrag
            #include "EarthSea.hlsl"
            ENDHLSL
        }
    }
}
