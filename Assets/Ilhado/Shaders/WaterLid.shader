Shader "Ilhado/WaterLid"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-110" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Lid"
            Tags { "LightMode" = "UniversalForward" }
            ColorMask 0
            ZWrite On
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex LidVertex
            #pragma fragment LidFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float4 LidVertex(float3 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS);
            }

            float4 LidFragment() : SV_Target
            {
                return 0.0;
            }
            ENDHLSL
        }
    }
}
