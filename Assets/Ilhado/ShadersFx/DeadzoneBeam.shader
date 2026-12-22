Shader "Ilhado/DeadzoneBeam"
{
    Properties
    {
        _Color ("Cor", Color) = (0.5, 1, 0.3, 1)
        _Intensity ("Intensidade", Float) = 1
        _Power ("Potência", Range(0, 2)) = 1
        _FogShare ("Neblina", Range(0, 1)) = 0.45
        _Softness ("Suavidade", Float) = 1.6
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Intensity;
                float _Power;
                float _FogShare;
                float _Softness;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.uv = v.uv;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                float2 flat = normalize(view.xz + 0.0001);
                float2 side = normalize(i.normalWS.xz + 0.0001);
                half body = half(pow(saturate(abs(dot(flat, side))), 2.2));
                half rise = half(smoothstep(0.0, 0.03, i.uv.y) * pow(saturate(1.0 - i.uv.y), 1.7));
                float swirl = i.uv.x * 7.0 + _Time.y * 0.11;
                half dust = half(0.55 + 0.75 * FxFractal(float2(swirl, i.uv.y * 5.0 - _Time.y * 0.16)));
                half fade = FxSoft(i.positionCS, _Softness);
                half clear = lerp(1.0, FxFogShare(i.positionCS.w), half(_FogShare));
                half amount = body * rise * dust * fade * clear * half(_Intensity * _Power);
                return half4(_Color.rgb * amount, 0.0);
            }
            ENDHLSL
        }
    }
}
