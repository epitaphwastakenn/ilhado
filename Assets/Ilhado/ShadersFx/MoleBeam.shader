Shader "Ilhado/MoleBeam"
{
    Properties
    {
        [HDR] _Color ("Cor", Color) = (2.4, 1.1, 0.4, 1)
        _Power ("Forca", Float) = 1
        _Softness ("Suavidade", Float) = 0.7
        _Edge ("Borda", Float) = 1.6
        _Drift ("Poeira passando", Float) = 0.5
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+24" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Power;
                float _Softness;
                float _Edge;
                float _Drift;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float along : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
                o.along = v.positionOS.z;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 view = normalize(_WorldSpaceCameraPos - i.positionWS);
                float facing = abs(dot(normalize(i.normalWS), view));
                float body = smoothstep(0.04, 1.0, facing);
                body = pow(body, _Edge);
                float fall = saturate(1.0 - i.along);
                fall *= fall * smoothstep(0.0, 0.04, i.along);
                float dust = FxNoise3(i.positionWS * 1.3 + float3(0.13, -0.21, 0.09) * _Time.y * 2.0) * 0.7 + FxNoise3(i.positionWS * 3.7 - float3(0.1, 0.3, 0.05) * _Time.y) * 0.3;
                float near = FxNear(i.positionCS.w, 0.2, 1.6);
                float amount = body * fall * lerp(1.0, 0.35 + 1.3 * dust, _Drift) * near * FxSoft(i.positionCS, _Softness) * _Power * FxFogShare(i.positionCS.w);
                return half4(_Color.rgb * amount, 0.0);
            }
            ENDHLSL
        }
    }
}
