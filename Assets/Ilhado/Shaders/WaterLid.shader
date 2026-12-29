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

        Pass
        {
            Name "Hull"
            Tags { "LightMode" = "SeaHull" }
            ColorMask RG
            ZWrite Off
            ZTest Always
            Cull Off
            BlendOp Max
            Blend One One

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex HullVertex
            #pragma fragment HullFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float4 _SeaHullRect;
            float4 _SeaSurf;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float depth : TEXCOORD0;
            };

            Varyings HullVertex(float3 positionOS : POSITION)
            {
                Varyings output;
                float3 place = TransformObjectToWorld(positionOS);
                float2 uv = (place.xz - _SeaHullRect.xy) * _SeaHullRect.z * 2.0 - 1.0;
            #if UNITY_UV_STARTS_AT_TOP
                uv.y = -uv.y;
            #endif
                output.positionCS = float4(uv, 0.5, 1.0);
                output.depth = saturate((_SeaSurf.w - place.y) / _SeaHullRect.w);
                return output;
            }

            float4 HullFragment(Varyings input) : SV_Target
            {
                return float4(1.0, input.depth, 0.0, 1.0);
            }
            ENDHLSL
        }
    }
}
