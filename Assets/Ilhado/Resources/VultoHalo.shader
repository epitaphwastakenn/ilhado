Shader "Hidden/Ilhado/VultoHalo"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite Off
            ZTest Always
            Blend One One

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment HaloFrag
            #include "../ShadersFx/VultoVoid.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
