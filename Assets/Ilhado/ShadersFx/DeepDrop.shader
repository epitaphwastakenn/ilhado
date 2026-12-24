Shader "Ilhado/DeepDrop"
{
    Properties
    {
        _Gloss ("Brilho", Range(0, 4)) = 0.75
        _Rim ("Contorno", Range(0, 2)) = 0.7
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite On

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half _Gloss;
                half _Rim;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.color = v.color;
                o.uv = v.uv * 2.0 - 1.0;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float range = dot(i.uv, i.uv);
                clip(0.96 - range);
                float3 bulge = float3(i.uv, sqrt(saturate(1.0 - range)));
                float3 normal = normalize(mul(bulge, (float3x3)UNITY_MATRIX_V));
                float3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                Light sun = GetMainLight();
                half3 light = SampleSH(normal) + sun.color * saturate(dot(normal, sun.direction)) * 0.8;
                half3 gleam = SampleSH(half3(0.0, 1.0, 0.0)) * pow(saturate(dot(bulge, normalize(float3(-0.35, 0.55, 0.75)))), 24.0) * 2.0;
                gleam += sun.color * pow(saturate(dot(normal, normalize(sun.direction + view))), 60.0);
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = i.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light lamp = GetAdditionalLight(lightIndex, i.positionWS, half4(1.0, 1.0, 1.0, 1.0));
                    light += lamp.color * lamp.distanceAttenuation * saturate(dot(normal, lamp.direction)) * 0.8;
                    gleam += lamp.color * lamp.distanceAttenuation * pow(saturate(dot(normal, normalize(lamp.direction + view))), 60.0);
                LIGHT_LOOP_END
                #endif
                half edge = half(pow(range, 2.0));
                half3 color = i.color.rgb * light * (0.55 + _Rim * edge) + gleam * _Gloss;
                return FxFog(color, 1.0, 0.0, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
