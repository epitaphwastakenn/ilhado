Shader "Hidden/Ilhado/CavernAir"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        ZTest Always
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
        #include "CavernAir.hlsl"

        float4 _CavernView;

        float2 RaySeat()
        {
            float4 clip = TransformWorldToHClip(_CavernLight.xyz - float3(0.0, 2.0, 0.0));
            float2 uv = clip.xy / max(clip.w, 0.01) * 0.5 + 0.5;
            #if UNITY_UV_STARTS_AT_TOP
            uv.y = 1.0 - uv.y;
            #endif
            return uv;
        }

        struct AirVaryings
        {
            float4 positionCS : SV_POSITION;
        };

        AirVaryings AirVert(uint id : SV_VertexID)
        {
            AirVaryings o;
            o.positionCS = GetFullScreenTriangleVertexPosition(id);
            return o;
        }
        ENDHLSL

        Pass
        {
            Name "Ar"
            Blend One SrcAlpha, Zero One

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex AirVert
            #pragma fragment AirFrag

            float4 AirFrag(AirVaryings i) : SV_Target
            {
                float2 uv = i.positionCS.xy * _CavernView.xy;
                float raw = SampleSceneDepth(uv);
                float3 spot = ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP);
                float3 way = spot - _WorldSpaceCameraPos;
                float range = max(length(way), 0.001);
                float4 air = CavernBreath(_WorldSpaceCameraPos, way / range, range, spot);
                float grain = frac(52.9829189 * frac(dot(i.positionCS.xy, float2(0.06711056, 0.00583715)))) - 0.5;
                air.rgb = max(air.rgb + grain * 0.0035, 0.0);
                return air;
            }
            ENDHLSL
        }
        Pass
        {
            Name "Fresta"
            Blend Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex AirVert
            #pragma fragment GapFrag

            float4 _CavernRay;
            float4 _CavernRayShape;

            float4 GapFrag(AirVaryings i) : SV_Target
            {
                float2 uv = i.positionCS.xy * _CavernView.xy;
                float eye = LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
                float open = smoothstep(_CavernRayShape.x * 0.86 - 6.0, _CavernRayShape.x * 0.94, eye);
                float2 away = (uv - RaySeat()) * float2(_CavernRay.w, 1.0) / max(_CavernRayShape.yz, 0.001);
                float body = exp(-dot(away, away));
                return float4(open * body, 0.0, 0.0, 1.0);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Raio"
            Blend Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex AirVert
            #pragma fragment StreakFrag

            TEXTURE2D(_CavernRayMap);
            SAMPLER(sampler_CavernRayMap_LinearClamp);
            float4 _CavernRay;
            float4 _CavernRayStep;

            float4 StreakFrag(AirVaryings i) : SV_Target
            {
                float2 uv = i.positionCS.xy * _CavernView.xy;
                float2 way = (RaySeat() - uv) * _CavernRayStep.x;
                float sum = 0.0;
                float total = 0.0;
                float weight = 1.0;
                [loop] for (int k = 0; k < 12; k++)
                {
                    float2 spot = uv + way * ((k + 0.5) / 12.0);
                    sum += SAMPLE_TEXTURE2D_LOD(_CavernRayMap, sampler_CavernRayMap_LinearClamp, spot, 0).r * weight * step(0.0, spot.x) * step(spot.x, 1.0) * step(0.0, spot.y) * step(spot.y, 1.0);
                    total += weight;
                    weight *= _CavernRayStep.y;
                }
                return float4(sum / total, 0.0, 0.0, 1.0);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Soma"
            Blend One One, Zero One

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex AirVert
            #pragma fragment SumFrag

            TEXTURE2D(_CavernRayMap);
            SAMPLER(sampler_CavernRayMap_LinearClamp);
            float4 _CavernRay;
            float4 _CavernRayTint;

            float4 SumFrag(AirVaryings i) : SV_Target
            {
                float2 uv = i.positionCS.xy * _CavernView.xy;
                float ray = SAMPLE_TEXTURE2D_LOD(_CavernRayMap, sampler_CavernRayMap_LinearClamp, uv, 0).r;
                return float4(_CavernRayTint.rgb * (ray * ray * _CavernRay.z), 0.0);
            }
            ENDHLSL
        }
    }
}
