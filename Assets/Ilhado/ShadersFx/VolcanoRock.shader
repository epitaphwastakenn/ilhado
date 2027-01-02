Shader "Ilhado/VolcanoRock"
{
    Properties
    {
        [HDR] _Hot ("Quente", Color) = (4.2, 0.75, 0.035, 1)
        _Crust ("Pedra", Color) = (0.05, 0.042, 0.04, 1)
        _Scale ("Fendas", Float) = 3.2
        _Heat ("Calor", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Transparent-300" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        HLSLINCLUDE
        #include "FxCommon.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _Hot;
            half4 _Crust;
            float _Scale;
            float _Heat;
        CBUFFER_END

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 rest : TEXCOORD0;
            float3 normalWS : TEXCOORD1;
            float3 positionWS : TEXCOORD2;
        };

        Varyings Vert(float3 positionOS : POSITION, float3 normalOS : NORMAL)
        {
            Varyings o;
            o.positionWS = TransformObjectToWorld(positionOS);
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.normalWS = TransformObjectToWorldNormal(normalOS);
            o.rest = positionOS;
            return o;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"

            half4 Frag(Varyings i) : SV_Target
            {
                float ridge = abs(FxNoise3(i.rest * _Scale + 4.0) - 0.5) + abs(FxNoise3(i.rest * _Scale * 2.1 + 11.0) - 0.5) * 0.5;
                float heat = (1.0 - smoothstep(0.02, 0.05 + 0.3 * _Heat, ridge)) * _Heat;
                float3 normal = normalize(i.normalWS);
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                half3 light = SampleSH(half3(normal)) + sun.color * (saturate(dot(normal, sun.direction)) * sun.shadowAttenuation);
                half3 color = _Crust.rgb * light * half(0.7 + 0.8 * FxNoise3(i.rest * 9.0)) + _Hot.rgb * half(heat * heat + heat * 0.12);
                return half4(BlendDistanceFog(color, i.positionCS), 1.0);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment DepthFrag

            half4 DepthFrag(Varyings i) : SV_Target
            {
                return i.positionCS.z;
            }
            ENDHLSL
        }
    }
}
