Shader "Ilhado/WaterSpray"
{
    Properties
    {
        _Shape("Shape", Float) = 0
        _Tint("Tint", Color) = (1, 1, 1, 1)
        _Glow("Night Glow", Float) = 0
        _Cull("Cull", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "PreviewType" = "Plane" }

        Pass
        {
            Name "Spray"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex SprayVertex
            #pragma fragment SprayFragment
            #pragma multi_compile_vertex _ _MAIN_LIGHT_SHADOWS_CASCADE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "WaterUnity.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float _Shape;
                float _Cull;
                float _Glow;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 light : TEXCOORD2;
            };

            Varyings SprayVertex(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.color = input.color * _Tint;
                output.uv = input.uv * 2.0 - 1.0;
                output.light = _SeaAmbient.rgb * 1.05 + _SeaSun.rgb * (0.62 * EnvShadow(output.positionWS));
                return output;
            }

            float4 SprayFragment(Varyings input) : SV_Target
            {
                float reach = length(input.uv);
                float3 light = input.light;
                float depth = SEA_LEVEL - input.positionWS.y;
                float3 color = input.color.rgb * light;
                float alpha = input.color.a;
                if (_Shape < 0.5)
                {
                    alpha *= smoothstep(1.0, 0.72, reach);
                    color += float3(0.06, 0.5, 0.46) * (_Glow * _SeaClock.z * smoothstep(-0.05, 0.3, depth));
                }
                else if (_Shape < 1.5)
                {
                    float shell = smoothstep(1.0, 0.86, reach) * lerp(0.2, 1.0, smoothstep(0.35, 0.92, reach));
                    float spot = smoothstep(0.34, 0.16, length(input.uv - float2(-0.36, 0.4)));
                    color = lerp(_SeaMurk.rgb * 2.2 + 0.25, 1.35, spot) * light * SeaDaylight(depth);
                    alpha *= saturate(shell * 0.75 + spot);
                }
                else
                {
                    float cloud = SAMPLE_TEXTURE2D(_SeaFoam, sampler_LinearRepeat, input.uv * 0.21 + input.color.r * 3.1).g;
                    alpha *= saturate(1.0 - reach) * smoothstep(0.2, 0.75, cloud + 0.35 - reach * 0.4);
                }
                clip(alpha - 0.02);
                return float4(BlendDistanceFog(color, input.positionCS), saturate(alpha));
            }
            ENDHLSL
        }
    }
}
