Shader "Ilhado/MoleGuide"
{
    Properties
    {
        [HDR] _Color ("Cor", Color) = (1, 0.55, 0.12, 1)
        _Kind ("0 anel, 1 seta, 2 parede", Float) = 0
        _Power ("Forca", Float) = 1
        _Shift ("Atraso", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Front

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Kind;
                float _Power;
                float _Shift;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }

            float Line(float value, float at, float width, float blur) { return 1.0 - smoothstep(width, width + blur, abs(value - at)); }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.positionCS);
                float3 scene = ComputeWorldSpacePosition(uv, SampleSceneDepth(uv), UNITY_MATRIX_I_VP);
                float3 local = TransformWorldToObject(scene);
                clip(1.0 - max(abs(local.x), max(abs(local.y), abs(local.z))));
                float blur = 0.012 + 0.0016 * length(scene - _WorldSpaceCameraPos);
                float shape = 0.0;
                float fill = 0.0;
                if (_Kind < 0.5 || _Kind > 1.5)
                {
                    float2 p = _Kind < 0.5 ? local.xz : local.xy;
                    float depth = _Kind < 0.5 ? local.y : local.z;
                    float r = length(p);
                    float angle = atan2(p.y, p.x);
                    float turn = _Time.y * 0.9;
                    float teeth = frac((angle + turn) * 16.0 / 6.2831853);
                    float saw = 0.86 + 0.1 * (1.0 - teeth) * step(teeth, 0.86);
                    shape = max(shape, Line(r, saw - 0.02, 0.02, blur));
                    shape = max(shape, Line(r, 0.74, 0.008, blur) * 0.8);
                    float arm = (angle - turn * 1.7 + r * 2.4) * 6.0 / 6.2831853;
                    float blade = 1.0 - smoothstep(0.07, 0.07 + blur * 3.0 / max(0.08, r), abs(frac(arm) - 0.5));
                    shape = max(shape, blade * step(r, 0.6) * smoothstep(0.12, 0.2, r) * 0.75);
                    shape = max(shape, 1.0 - smoothstep(0.045, 0.045 + blur, r));
                    float wave = frac(_Time.y * 0.7);
                    shape = max(shape, Line(r, lerp(0.96, 0.1, wave), 0.008, blur * 2.0) * wave * (1.0 - wave) * 2.4);
                    fill = smoothstep(0.98, 0.5, r) * 0.1 * step(r, saw);
                    float level = 1.0 - smoothstep(0.55, 1.0, abs(depth));
                    shape *= level;
                    fill *= level;
                }
                else
                {
                    float2 p = local.xz;
                    float bend = p.y + abs(p.x) * 0.8;
                    float mark = 1.0 - smoothstep(0.16, 0.16 + blur * 2.0, abs(bend - 0.1));
                    mark *= 1.0 - smoothstep(0.62, 0.62 + blur, abs(p.x));
                    float beat = frac(_Time.y * 1.1 - _Shift);
                    shape = mark * (0.3 + 0.9 * exp(-beat * 4.0)) * (1.0 - smoothstep(0.6, 1.0, abs(local.y)));
                }
                float amount = saturate(shape + fill) * _Color.a;
                clip(amount - 0.004);
                half3 glow = half3(_Color.rgb) * half((shape * 1.9 + fill * 1.4) * _Color.a * _Power);
                return half4(glow, saturate(shape * 0.4) * _Color.a);
            }
            ENDHLSL
        }
    }
}
