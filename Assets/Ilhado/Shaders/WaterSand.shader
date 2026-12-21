Shader "Ilhado/WaterSand"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "AlphaTest+40" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "WetSand"
            Tags { "LightMode" = "UniversalForward" }
            Blend One SrcAlpha, Zero One
            ZWrite Off
            ZTest LEqual
            Offset -1, -1

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex SandVertex
            #pragma fragment SandFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "WaterUnity.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings SandVertex(float3 positionOS : POSITION)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                return output;
            }

            float4 SandFragment(Varyings input) : SV_Target
            {
                float3 toEye = _WorldSpaceCameraPos.xyz - input.positionWS;
                float dist = length(toEye);
                float4 sand = SeaSand(input.positionWS, toEye / dist, dist);
                float clear = BlendDistanceFogColor(float3(1.0, 1.0, 1.0), input.positionCS, float3(0.0, 0.0, 0.0)).x;
                return float4(sand.rgb * clear, lerp(1.0, sand.a, clear));
            }
            ENDHLSL
        }
    }
}
