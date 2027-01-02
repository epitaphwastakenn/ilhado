Shader "Ilhado/BoatFoam"
{
    Properties
    {
        _FoamMap ("Espuma", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-90" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Foam"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FoamVertex
            #pragma fragment FoamFragment
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_FoamMap);
            SAMPLER(sampler_FoamMap);
            float4 _SeaFoamTint;
            float4 _SeaSun;
            float4 _SeaAmbient;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 place : TEXCOORD0;
                float4 color : COLOR;
                float fog : TEXCOORD1;
            };

            Varyings FoamVertex(Attributes input)
            {
                Varyings output;
                output.place = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.place);
                output.color = input.color;
                output.fog = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            float4 FoamFragment(Varyings input) : SV_Target
            {
                float lace = SAMPLE_TEXTURE2D(_FoamMap, sampler_FoamMap, input.place.xz * 0.23).r;
                float fine = SAMPLE_TEXTURE2D(_FoamMap, sampler_FoamMap, input.place.zx * 0.61 + 0.37).r;
                float cover = input.color.a;
                float foam = saturate((lace * 0.75 + fine * 0.45 - (1.0 - cover) * 0.85) * 1.9) * saturate(cover * 1.6);
                float3 light = _SeaSun.rgb * 0.62 + _SeaAmbient.rgb;
                float3 tone = MixFog(_SeaFoamTint.rgb * max(light, 0.02), input.fog);
                return float4(tone, foam * 0.85);
            }
            ENDHLSL
        }
    }
}
