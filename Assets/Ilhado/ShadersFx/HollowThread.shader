Shader "Ilhado/HollowThread"
{
    Properties
    {
        [HDR] _Glow ("Brilho", Color) = (0.5, 2.3, 2.9, 1)
        [HDR] _Pulse ("Pulso", Color) = (2.4, 3.4, 3.6, 1)
        _Width ("Largura", Float) = 0.05
        _Slack ("Folga", Float) = 0.12
        _Speed ("Velocidade", Float) = 1.4
        _Pixels ("Largura minima em pixels", Float) = 1.6
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+10" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Glow;
                float4 _Pulse;
                float _Width;
                float _Slack;
                float _Speed;
                float _Pixels;
            CBUFFER_END

            float4x4 _JointA[16];
            float4x4 _JointB[16];
            float4 _JointLife[16];

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 from : TEXCOORD0;
                float4 to : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 flow : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                int joint = (int)(v.from.w + 0.5);
                float life = _JointLife[joint].x;
                float loose = _JointLife[joint].y;
                float u = v.positionOS.x;
                float seed = v.positionOS.z;
                float3 a = mul(_JointA[joint], float4(v.from.xyz, 1.0)).xyz;
                float3 b = mul(_JointB[joint], float4(v.to.xyz, 1.0)).xyz;
                float3 along = b - a;
                float full = max(0.001, length(along));
                float3 axis = along / full;
                float3 hint = abs(axis.y) > 0.92 ? float3(1.0, 0.0, 0.0) : float3(0.0, 1.0, 0.0);
                float3 right = normalize(cross(hint, axis));
                float3 up = cross(axis, right);
                float arch = u * (1.0 - u) * 4.0;
                float time = _Time.y * _Speed;
                float2 drift = float2(FxNoise(float2(u * 2.7 + time, seed * 9.1)), FxNoise(float2(u * 2.7 - time + 17.0, seed * 5.3))) - 0.5;
                float spread = _Slack * (0.4 + full * 0.22) * (1.0 + loose);
                float3 center = a + along * u + (right * drift.x + up * drift.y) * (arch * spread * 2.0);
                float3 toEye = _WorldSpaceCameraPos - center;
                float eye = length(toEye);
                float3 side = cross(axis, toEye);
                side /= max(0.0001, length(side));
                float pixel = eye * 2.0 / (UNITY_MATRIX_P[1][1] * _ScreenParams.y);
                float wide = max(_Width * lerp(1.0, 0.42, arch * saturate(full * 0.12)), pixel * _Pixels) * saturate(life * 3.0);
                float3 positionWS = center + side * (v.positionOS.y * wide);
                o.positionCS = TransformWorldToHClip(positionWS);
                o.flow = float4(u, v.positionOS.y, seed, life * lerp(1.0, 0.62, saturate(full * 0.05)));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float across = 1.0 - abs(i.flow.y);
                float body = smoothstep(0.0, 0.75, across);
                float pulse = pow(saturate(0.5 + 0.5 * sin(i.flow.x * 9.0 - _Time.y * 7.0 + i.flow.z * 21.0)), 7.0);
                float3 color = _Glow.rgb * body + _Pulse.rgb * (pulse * body * body);
                half fade = half(saturate(i.flow.w));
                return FxFog(half3(0.0, 0.0, 0.0), half(body * 0.55) * fade, half3(color) * fade, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
