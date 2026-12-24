Shader "Hidden/Ilhado/Scenery"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        ZTest Always
        Cull Off
        Blend Off

        HLSLINCLUDE
        #include "Scenery.hlsl"
        ENDHLSL

        Pass
        {
            Name "Contato"
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment ContactFrag
            ENDHLSL
        }

        Pass
        {
            Name "ContatoBorrado"
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment ContactBlurFrag
            ENDHLSL
        }

        Pass
        {
            Name "ContatoAplicado"
            Blend DstColor Zero
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment ContactApplyFrag
            ENDHLSL
        }

        Pass
        {
            Name "Raios"
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment RayFrag
            #pragma multi_compile_fragment _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "SceneryRays.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "RaiosBorrados"
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment RayBlurFrag
            ENDHLSL
        }

        Pass
        {
            Name "RaiosAplicados"
            Blend One One
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment RayApplyFrag
            ENDHLSL
        }

        Pass
        {
            Name "Profundidade"
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment DepthFrag
            ENDHLSL
        }
    }
}
