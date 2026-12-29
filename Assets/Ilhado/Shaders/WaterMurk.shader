Shader "Ilhado/WaterMurk"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-120" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Murk"
            Tags { "LightMode" = "UniversalForward" }
            Blend Off
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex MurkVertex
            #pragma fragment MurkFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #include "WaterUnity.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                nointerpolation float3 plane : TEXCOORD0;
            };

            Varyings MurkVertex(float3 positionOS : POSITION)
            {
                Varyings output;
                output.plane = SeaPlaneAt(_WorldSpaceCameraPos.xz);
                float2 corner = positionOS.xy * 2.0 - 1.0;
                float above = _WorldSpaceCameraPos.y - output.plane.x;
                output.positionCS = above > 0.35 || SeaDryGap(_WorldSpaceCameraPos.xz) < 0.0 || SeaInHull(_WorldSpaceCameraPos) || above < -300.0 ? float4(2.0, 2.0, 2.0, 1.0) : float4(corner, UNITY_NEAR_CLIP_VALUE, 1.0);
                return output;
            }

            float4 MurkFragment(Varyings input) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(input.positionCS);
                float3 near = ComputeWorldSpacePosition(uv, UNITY_NEAR_CLIP_VALUE, UNITY_MATRIX_I_VP);
                float gap = input.plane.x + dot(input.plane.yz, near.xz - _WorldSpaceCameraPos.xz) - near.y;
                clip(gap);
                float3 ray = normalize(near - _WorldSpaceCameraPos.xyz);
                return float4(SeaSubmerged(uv, _WorldSpaceCameraPos.xyz, ray, WaterNoise(input.positionCS.xy)), 1.0);
            }
            ENDHLSL
        }
    }
}
