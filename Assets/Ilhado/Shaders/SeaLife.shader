Shader "Ilhado/SeaLife"
{
    Properties
    {
        _BaseMap("Palette", 2D) = "white" {}
        _Sway("Sway", Float) = 0
        _Swim("Swim", Float) = 0
        _Lift("Soft Normals", Float) = 0
        _Glow("Glow", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Life"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex LifeVertexMain
            #pragma fragment LifeFragment
            #pragma multi_compile_instancing
            #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "SeaLife.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 tint : TEXCOORD2;
            };

            Varyings LifeVertexMain(LifeVertex input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output;
                uint id = 0;
#if defined(UNITY_INSTANCING_ENABLED)
                id = input.instanceID;
#endif
                output.positionWS = LifePosition(input, id);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                float shade = _Swim > 0.0 ? frac(id * 0.618) : LifeHash(LifeRoot().xz);
                output.tint = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_PointClamp, input.uv, 0).rgb * lerp(0.8, 1.16, shade);
                return output;
            }

            float4 LifeFragment(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 normal = normalize(input.normalWS) * (front ? 1.0 : -1.0);
                normal = normalize(lerp(normal, float3(0.0, 1.0, 0.0), _Lift));
                float3 sun = _SeaSun.rgb * saturate(dot(normal, _SeaSunDirection.xyz) * 0.72 + 0.28);
                float3 light = sun + _SeaAmbient.rgb * (0.72 + 0.28 * normal.y);
                float3 soft;
                float3 spark;
                float3 view = normalize(_WorldSpaceCameraPos - input.positionWS);
                EnvLamps(input.positionWS, normal, view, GetNormalizedScreenSpaceUV(input.positionCS), 24.0, soft, spark);
                float3 color = input.tint * (light + soft) + input.tint * _Glow;
                return float4(BlendDistanceFog(color, input.positionCS), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex DepthVertex
            #pragma fragment DepthFragment
            #pragma multi_compile_instancing
            #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
            #include "SeaLife.hlsl"

            float4 DepthVertex(LifeVertex input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                uint id = 0;
#if defined(UNITY_INSTANCING_ENABLED)
                id = input.instanceID;
#endif
                return TransformWorldToHClip(LifePosition(input, id));
            }

            float DepthFragment(float4 positionCS : SV_POSITION) : SV_Target
            {
                return positionCS.z;
            }
            ENDHLSL
        }
    }
}
