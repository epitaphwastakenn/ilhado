Shader "Ilhado/Cave"
{
    Properties
    {
        _CellMap ("Planos da pedra", 3D) = "" {}
        _CellOrigin ("Origem dos planos", Vector) = (0, 0, 0, 0)
        _CellCount ("Quantidade de planos", Vector) = (0, 0, 0, 0)
        _LayerLight ("Camada clara", Color) = (1.16, 1.1, 1.02, 1)
        _LayerDark ("Camada escura", Color) = (0.8, 0.74, 0.72, 1)
        _Dust ("Cobertura no topo", Color) = (0.3, 0.42, 0.2, 1)
        _LayerSize ("Altura da camada", Float) = 1.25
        _LayerSeam ("Linha entre camadas", Range(0, 1)) = 0.12
        _FacetSize ("Tamanho da faceta", Float) = 1.25
        _FacetBevel ("Chanfro da faceta", Float) = 0.05
        _FacetFlat ("Faceta plana", Range(0, 1)) = 0.92
        _FacetTilt ("Inclinacao da faceta", Range(0, 1)) = 0.14
        _FacetTone ("Tom da faceta", Range(0, 1)) = 0.16
        _FacetEdge ("Luz na quina", Range(0, 1)) = 0.05
        _FacetShade ("Sombra na fenda", Range(0, 1)) = 0.12
        _DustLevel ("Inclinacao da cobertura", Range(0, 1)) = 0.68
        _DustSoft ("Borda da cobertura", Range(0, 1)) = 0.05
        _MaskSoft ("Borda com o chao", Range(0, 1)) = 0.08
        _MaskRough ("Recorte com o chao", Range(0, 1)) = 0.7
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "Lit" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex CaveVert
            #pragma fragment CaveFrag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Cave.hlsl"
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
            #pragma vertex CaveShadowVert
            #pragma fragment CaveShadowFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Cave.hlsl"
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
            #pragma vertex CaveVert
            #pragma fragment CaveDepthFrag
            #include "Cave.hlsl"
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
            #pragma vertex CaveVert
            #pragma fragment CaveNormalsFrag
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include "Cave.hlsl"
            ENDHLSL
        }
    }
}
