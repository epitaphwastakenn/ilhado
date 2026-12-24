Shader "Ilhado/MoleWave"
{
    Properties
    {
        [HDR] _Color ("Cor", Color) = (2.1, 0.68, 0.18, 1)
        _Power ("Forca", Float) = 1
        _Center ("Centro e raio", Vector) = (0, 0, 0, 5)
        _Width ("Largura da frente", Float) = 1.1
        _Trail ("Rastro de calor", Float) = 5
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            ZTest Always
            Cull Front

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _Center;
                float _Power;
                float _Width;
                float _Trail;
            CBUFFER_END

            float4 Vert(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS.xyz);
            }

            half4 Frag(float4 positionCS : SV_POSITION) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(positionCS);
                float raw = SampleSceneDepth(uv);
                float3 scene = ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP);
                float away = length(scene - _Center.xyz);
                float ragged = (FxNoise3(scene * 0.55 + _Center.xyz) - 0.5) * 1.6 + (FxNoise3(scene * 1.9) - 0.5) * 0.5;
                float gap = away + ragged - _Center.w;
                float front = exp(-gap * gap / (_Width * _Width));
                float trail = gap < 0.0 ? exp(gap / _Trail) * 0.24 : 0.0;
                float veins = 0.55 + 0.9 * FxNoise3(scene * 2.7 + float3(0.0, _Time.y, 0.0));
                float amount = (front + trail * veins) * _Power * smoothstep(_Center.w + _Width * 3.0, _Center.w, away) * FxFogShare(LinearEyeDepth(raw, _ZBufferParams));
                clip(amount - 0.003);
                return half4(_Color.rgb * amount, 0.0);
            }
            ENDHLSL
        }
    }
}
