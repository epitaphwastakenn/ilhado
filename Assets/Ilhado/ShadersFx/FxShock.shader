Shader "Ilhado/FxShock"
{
    Properties
    {
        _Strength ("Forca", Float) = 0.05
        _Ring ("Anel", Range(0, 1)) = 1
        _Inner ("Raio interno", Range(0, 1)) = 0.62
        _Tint ("Brilho", Float) = 0.12
        _Scale ("Escala do calor", Float) = 3
        _Speed ("Velocidade do calor", Float) = 1.6
        _Softness ("Suavidade", Float) = 0.6
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-60" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha, Zero One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "FxCommon.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Strength;
                float _Ring;
                float _Inner;
                float _Tint;
                float _Scale;
                float _Speed;
                float _Softness;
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
                o.uv = v.uv;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.uv * 2.0 - 1.0;
                float radius = length(p);
                float ring = smoothstep(_Inner, lerp(_Inner, 1.0, 0.7), radius) * smoothstep(1.0, 0.9, radius);
                float2 outward = p / max(0.001, radius);
                float2 flow = float2(FxNoise(float2(i.positionWS.x + i.positionWS.z, i.positionWS.y - _Time.y * _Speed) * _Scale), FxNoise(float2(i.positionWS.z - i.positionWS.x, i.positionWS.y - _Time.y * _Speed * 1.2 + 9.0) * _Scale)) - 0.5;
                float body = smoothstep(1.0, 0.25, radius);
                float2 offset = lerp(flow * body, outward * ring, _Ring) * _Strength;
                float mask = lerp(body, ring, _Ring);
                float2 screen = GetNormalizedScreenSpaceUV(i.positionCS);
                half fade = FxSoft(i.positionCS, _Softness) * i.color.a;
                half3 scene = SampleSceneColor(screen + offset * fade);
                scene += scene * half(_Tint * ring * _Ring);
                return half4(scene, saturate(mask * 3.0) * fade);
            }
            ENDHLSL
        }
    }
}
