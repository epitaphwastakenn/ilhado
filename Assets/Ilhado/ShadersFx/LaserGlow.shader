Shader "Ilhado/LaserGlow"
{
    Properties
    {
        _Color("Color", Color) = (1, 0.09, 0.05, 1)
        _Gain("Gain", Float) = 6
        _Beam("Dot 0, beam 1", Float) = 0
        _Fade("Fade", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Laser"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex LaserVertex
            #pragma fragment LaserFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Gain;
                float _Beam;
                float _Fade;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings LaserVertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                return output;
            }

            float4 LaserFragment(Varyings input) : SV_Target
            {
                float flicker = 0.92 + 0.08 * sin(_Time.y * 61.0) * sin(_Time.y * 23.0);
                if (_Beam > 0.5)
                {
                    float across = abs(input.uv.y * 2.0 - 1.0);
                    float fade = pow(saturate(1.0 - input.uv.x), 1.8) * 0.34 * flicker;
                    float glow = exp(-across * across * 5.0) * fade;
                    return float4(_Color.rgb * _Gain * glow, glow * 0.25) * _Fade;
                }
                float reach = length(input.uv * 2.0 - 1.0);
                float core = smoothstep(0.42, 0.24, reach);
                float halo = exp(-reach * reach * 6.0) * smoothstep(1.0, 0.7, reach) * 0.4;
                float3 color = _Color.rgb * (core + halo * 0.6) * _Gain + float3(1.0, 0.75, 0.7) * smoothstep(0.2, 0.04, reach) * 0.55;
                return float4(color * flicker, saturate(core + halo * 0.5)) * _Fade;
            }
            ENDHLSL
        }
    }
}
