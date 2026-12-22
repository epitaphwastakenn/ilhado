Shader "Ilhado/HeliGuide"
{
    Properties
    {
        _Color ("Cor", Color) = (0.45, 1, 0.55, 1)
        _Center ("Centro e raio", Vector) = (0, 0, 0, 3.4)
        _Heading ("Direcao", Vector) = (0, 1, 0, 0)
        _Normal ("Inclinacao do chao", Vector) = (0, 1, 0, 0)
        _Close ("Anel que fecha", Float) = 2
        _Presence ("Presenca", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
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
                half4 _Color;
                float4 _Center;
                float4 _Heading;
                float4 _Normal;
                float _Close;
                float _Presence;
            CBUFFER_END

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

            float Ring(float radius, float at, float width, float blur)
            {
                return 1.0 - smoothstep(width - blur, width + blur, abs(radius - at));
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.positionCS);
                float raw = SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                raw = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, raw);
                #endif
                float3 world = ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP);
                float3 offset = world - _Center.xyz;
                float size = _Center.w;
                float eye = LinearEyeDepth(raw, _ZBufferParams);
                float radius = length(offset.xz);
                clip(max(size * _Close + 0.4, size + 1.3) - radius);
                float lift = dot(offset, _Normal.xyz);
                float slack = 0.4 + max(radius - size, 0.0) * 0.35;
                float level = (1.0 - smoothstep(slack, slack * 1.7, lift)) * (1.0 - smoothstep(0.7 + slack, 1.2 + slack, -lift));
                clip(level - 0.01);
                float blur = max(eye * 0.0016, 0.01);
                float width = max(0.055, eye * 0.0024);
                float2 along = float2(dot(offset.xz, float2(_Heading.y, -_Heading.x)), dot(offset.xz, _Heading.xy));
                float edge = Ring(radius, size, width * 1.35, blur);
                float closing = Ring(radius, size * _Close, width, blur) * 0.85;
                float fill = 1.0 - smoothstep(size - blur, size, radius);
                float2 bars = abs(along);
                float arm = max(0.16, eye * 0.003);
                float legs = (1.0 - smoothstep(arm - blur, arm + blur, abs(bars.x - 0.92))) * (1.0 - smoothstep(1.3 - blur, 1.3 + blur, bars.y));
                float bridge = (1.0 - smoothstep(arm - blur, arm + blur, bars.y)) * (1.0 - smoothstep(0.92 - blur, 0.92, bars.x));
                float mark = saturate(legs + bridge);
                float nose = 1.0 - smoothstep(-blur, blur, max(abs(along.x) * 1.5 + along.y - size - 0.95, size + 0.28 - along.y));
                float alpha = max(max(edge, closing), max(fill * 0.13, max(mark * 0.55, nose * 0.9)));
                half day = saturate(dot(SampleSH(half3(0.0, 1.0, 0.0)), half3(1.0, 1.0, 1.0)) * 0.9);
                half3 color = _Color.rgb * lerp(0.62, 1.15, day);
                return half4(color, saturate(alpha * level) * _Presence * _Color.a * lerp(0.6, 0.9, day));
            }
            ENDHLSL
        }
    }
}
