Shader "Hidden/Ilhado/VultoVoid"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Background" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite Off
            ZTest Always
            Blend Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment VoidFrag
            #include "../ShadersFx/VultoVoid.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
