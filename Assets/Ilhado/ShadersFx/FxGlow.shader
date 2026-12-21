Shader "Ilhado/FxGlow"
{
    Properties
    {
        _Map ("Forma", 2D) = "white" {}
        _Intensity ("Intensidade", Float) = 6
        _Cover ("Cobertura", Range(0, 1)) = 0
        _Softness ("Suavidade", Float) = 0.4
        _FogShare ("Neblina", Range(0, 1)) = 0.6
        _Ztest ("ZTest", Float) = 4
        _Fine ("Queda fina", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+30" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest [_Ztest]
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            TEXTURE2D(_Map);
            SAMPLER(sampler_Map);

            CBUFFER_START(UnityPerMaterial)
                float4 _Map_ST;
                float _Intensity;
                float _Cover;
                float _Softness;
                float _FogShare;
                float _Ztest;
                float _Fine;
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
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half shape = SAMPLE_TEXTURE2D(_Map, sampler_Map, i.uv).a;
                shape = lerp(shape, shape * shape * shape, half(_Fine));
                half fade = _Softness > 0.001 ? FxSoft(i.positionCS, _Softness) : 1.0;
                half clear = lerp(1.0, FxFogShare(i.positionCS.w), half(_FogShare));
                half amount = shape * i.color.a * fade * clear;
                return half4(i.color.rgb * (amount * half(_Intensity)), amount * half(_Cover));
            }
            ENDHLSL
        }
    }
}
