Shader "Ilhado/Water"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-100" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Water"
            Tags { "LightMode" = "UniversalForward" }
            Blend Off
            ZWrite On
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex WaterVertex
            #pragma fragment WaterFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "WaterUnity.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 side : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings WaterVertex(Attributes input)
            {
                Varyings output;
                float2 p = input.positionOS.xz + floor(_WorldSpaceCameraPos.xz / 8.0) * 8.0;
                float fade = SwellFade(distance(p, _WorldSpaceCameraPos.xz));
                float height = SeaHeight(p + input.side, fade);
                if (any(input.side != 0.0)) height = (height + SeaHeight(p - input.side, fade)) * 0.5;
                output.positionWS = float3(p.x, height, p.y);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                return output;
            }

            float4 WaterFragment(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                clip(SeaDryGap(input.positionWS.xz));
                if (SeaInHull(input.positionWS) && (front || SeaInHull(_WorldSpaceCameraPos))) discard;
                SeaSurfaceInput surface;
                surface.position = input.positionWS;
                surface.uv = GetNormalizedScreenSpaceUV(input.positionCS);
                float noise = WaterNoise(input.positionCS.xy);
                if (!front) return float4(SeaCeiling(surface, noise), 1.0);
                float3 sea = SeaAbove(surface, noise);
                [branch] if (_CavernAir.x > 0.5)
                {
                    float3 way = input.positionWS - _WorldSpaceCameraPos;
                    float range = max(length(way), 0.001);
                    float4 air = CavernBreath(_WorldSpaceCameraPos, way / range, range, input.positionWS);
                    sea = sea * air.a + air.rgb;
                }
                sea = BlendDistanceFog(sea, input.positionCS);
                float2 away = abs(input.positionWS.xz - _WorldSpaceCameraPos.xz);
                return float4(lerp(sea, unity_FogColor.rgb, smoothstep(1500.0, 2900.0, max(away.x, away.y))), 1.0);
            }
            ENDHLSL
        }
    }
}
