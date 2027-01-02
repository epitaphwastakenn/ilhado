Shader "Ilhado/VultoFigure"
{
    Properties
    {
        [HDR] _KeyColor ("Luz propria", Color) = (1.0, 1.012, 1.035, 1)
        [HDR] _SkyTint ("Alto", Color) = (0.572, 0.57, 0.578, 1)
        [HDR] _GroundTint ("Baixo", Color) = (0.224, 0.221, 0.225, 1)
        _Borrow ("Quanto usa da cena", Range(0, 1)) = 0.22
        _Lamps ("Quanto sente lampadas", Range(0, 1)) = 0.35
        _Canopy ("E o guarda chuva", Range(0, 1)) = 0
        _Baked ("Usa as texturas", Range(0, 1)) = 0
        _Tint ("Cor e sombra", 2D) = "white" {}
        [NoScaleOffset] _Relief ("Relevo", 2D) = "bump" {}
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back
            Stencil
            {
                Ref 64
                WriteMask 64
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex VultoVert
            #pragma fragment VultoFrag
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "VultoFigure.hlsl"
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
            #pragma vertex VultoVert
            #pragma fragment VultoDepth
            #include "VultoFigure.hlsl"
            ENDHLSL
        }
    }
}
