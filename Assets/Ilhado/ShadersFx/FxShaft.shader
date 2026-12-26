Shader "Ilhado/FxShaft"
{
    Properties
    {
        [HDR] _Color ("Cor", Color) = (0.55, 1.5, 2.6, 1)
        _Strength ("Forca", Float) = 1
        _Streaks ("Riscos", Float) = 7
        _Fall ("Queda", Float) = 1.9
        _Ends ("Pontas", Range(0.01, 0.5)) = 0.14
        _Softness ("Suavidade", Float) = 0.9
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+6" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One, Zero One
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Strength;
                float _Streaks;
                float _Fall;
                float _Ends;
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
                float3 positionOS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                float2 uv : TEXCOORD3;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.positionOS = v.positionOS.xyz;
                o.uv = v.uv;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 view = _WorldSpaceCameraPos - i.positionWS;
                view.y = 0.0;
                float3 normal = normalize(float3(i.normalWS.x, 0.0, i.normalWS.z));
                float facing = saturate(dot(normal, normalize(view + 0.0001)));
                float2 ring = normalize(i.positionOS.xz + 0.0001);
                float tall = length(float3(GetObjectToWorldMatrix()._m01, GetObjectToWorldMatrix()._m11, GetObjectToWorldMatrix()._m21)) * 2.0;
                float drop = i.uv.y * tall;
                float streak = FxNoise3(float3(ring * _Streaks, drop * 0.09 + _Time.y * _Fall));
                float mote = FxNoise3(float3(ring * _Streaks * 2.7, drop * 0.7 + _Time.y * _Fall * 3.4));
                float ends = smoothstep(0.0, _Ends, i.uv.y) * smoothstep(1.0, 1.0 - _Ends, i.uv.y);
                float body = pow(facing, 2.2) * (0.35 + 0.65 * smoothstep(0.35, 0.75, streak)) + pow(saturate(mote - 0.62) * 2.6, 3.0) * facing;
                float3 color = _Color.rgb * (body * ends * _Strength) * FxSoft(i.positionCS, _Softness);
                return half4(color * FxFogShare(i.positionCS.w), 0.0);
            }
            ENDHLSL
        }
    }
}
