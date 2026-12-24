Shader "Ilhado/VultoDark"
{
    Properties
    {
        _Tint ("Cor do escuro", Color) = (0.0022, 0.0021, 0.0026, 1)
        _Weight ("Peso", Float) = 7.5
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+5" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha, Zero One
            ZWrite Off
            ZTest Always
            Cull Front

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            #define DARK_SPOKES 24

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                float _Weight;
            CBUFFER_END

            half4 _CaveAmbient;
            float4 _DarkMouth;
            float4 _DarkInward;
            float4 _DarkSpan;
            float _DarkRing[DARK_SPOKES];

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS.xyz);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.positionCS);
                float depth = SampleSceneDepth(uv);
                float3 spot = ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP);
                float3 inward = _DarkInward.xyz;
                float deep = dot(spot - _DarkMouth.xyz, inward);
                float before = -dot(_WorldSpaceCameraPos - _DarkMouth.xyz, inward);
                clip(min(deep, before - 0.5));
                float passing = before / (before + deep);
                float3 cross = lerp(_WorldSpaceCameraPos, spot, passing) - _DarkMouth.xyz;
                float2 plane = float2(dot(cross, float3(inward.z, 0.0, -inward.x)), cross.y);
                float turn = frac(atan2(plane.y, plane.x) * 0.15915494 + 1.0) * DARK_SPOKES;
                int first = (int)floor(turn) % DARK_SPOKES;
                float ring = lerp(_DarkRing[first], _DarkRing[(first + 1) % DARK_SPOKES], frac(turn));
                float hole = 1.0 - smoothstep(ring + 0.3, ring + 1.1, length(plane));
                float x = max(0.0, deep - _DarkSpan.x) / max(0.5, _DarkSpan.y - _DarkSpan.x);
                float open = exp(-_Weight * x * x / (0.35 + 0.65 * min(x, 1.0)));
                float dark = (1.0 - open) * hole * _DarkMouth.w * lerp(smoothstep(2.5, 8.0, before), 1.0, _DarkSpan.z);
                float eye = LinearEyeDepth(depth, _ZBufferParams);
                half3 tint = lerp(half3(unity_FogColor.rgb), _Tint.rgb + _CaveAmbient.rgb * 0.014, FxFogShare(eye * passing));
                return half4(tint, dark);
            }
            ENDHLSL
        }
    }
}
