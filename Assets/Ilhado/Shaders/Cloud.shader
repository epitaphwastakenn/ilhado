Shader "Ilhado/Cloud"
{
    Properties
    {
        _BaseMap ("Paleta", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+400" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex CloudVert
            #pragma fragment CloudFrag
            #pragma multi_compile_instancing
            #include "Sky.hlsl"

            float4 _CloudLit;
            float4 _CloudShade;
            float4 _CloudLook;

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float base : TEXCOORD2;
            };

            Varyings CloudVert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.base = input.positionOS.y;
                return output;
            }

            float4 CloudFrag(Varyings input) : SV_Target
            {
                float3 normal = normalize(input.normalWS);
                float3 ray = normalize(input.positionWS - _WorldSpaceCameraPos);
                float3 lamp = _SkyMood.x > 0.5 ? _SkyMoon.xyz : _SkySun.xyz;
                float sun = saturate(dot(normal, lamp) * 0.55 + 0.45);
                float top = saturate(normal.y * 0.42 + 0.5 + input.base * 0.35);
                float belly = smoothstep(-0.75, 0.1, normal.y + input.base * 0.9);
                float lit = saturate(sun * 0.78 + top * 0.26) * lerp(0.3, 1.0, belly);
                lit = lerp(lit, floor(lit * 5.0 + 0.5) / 5.0, _CloudLook.x);
                float3 color = lerp(_CloudShade.rgb, _CloudLit.rgb, lit * lit * (3.0 - 2.0 * lit));
                float behind = pow(saturate(dot(ray, _SkySun.xyz)), 7.0) * _SkySun.w;
                float rim = pow(1.0 - saturate(-dot(normal, ray)), 2.0);
                color += _CloudLit.rgb * (behind * (_CloudLook.y + rim * _CloudLook.z));
                float haze = exp(-max(ray.y, 0.0) * _CloudShade.w);
                return float4(lerp(color, _SkyHorizon.rgb, haze), 1.0);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 DepthVert(Attributes input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                return TransformObjectToHClip(input.positionOS.xyz);
            }

            float4 DepthFrag(float4 positionCS : SV_POSITION) : SV_Target
            {
                return positionCS.z;
            }
            ENDHLSL
        }
    }
}
