Shader "Ilhado/SightGlass"
{
    Properties
    {
        _Color("Reticle", Color) = (1, 0.09, 0.05, 1)
        _Tint("Glass", Color) = (0.42, 0.66, 0.78, 0.07)
        _Style("Holographic 0, prism 1", Float) = 0
        _Gain("Gain", Float) = 2.6
        _Window("Half size", Vector) = (0.02, 0.02, 0, 0)
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+40" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Glass"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex GlassVertex
            #pragma fragment GlassFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _Tint;
                float4 _Window;
                float _Style;
                float _Gain;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 ray : TEXCOORD1;
            };

            Varyings GlassVertex(Attributes input)
            {
                Varyings output;
                float3 world = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(world);
                output.uv = input.uv * 2.0 - 1.0;
                float3 view = world - _WorldSpaceCameraPos;
                float3 right = normalize(mul((float3x3)UNITY_MATRIX_M, float3(1.0, 0.0, 0.0)));
                float3 up = normalize(mul((float3x3)UNITY_MATRIX_M, float3(0.0, 1.0, 0.0)));
                float3 ahead = normalize(mul((float3x3)UNITY_MATRIX_M, float3(0.0, 0.0, 1.0)));
                output.ray = float3(dot(view, right), dot(view, up), dot(view, ahead));
                return output;
            }

            float Line(float distance, float width, float pixel)
            {
                return saturate((width - distance) / pixel + 0.5);
            }

            float Holographic(float2 p, float pixel)
            {
                float reach = length(p);
                float shape = Line(abs(reach - 0.0235), 0.0013, pixel);
                shape = max(shape, Line(reach, 0.0031, pixel));
                float2 a = abs(p);
                float along = max(a.x, a.y);
                float across = min(a.x, a.y);
                shape = max(shape, Line(across, 0.0013, pixel) * step(0.0235, along) * step(along, 0.031));
                return shape;
            }

            float Prism(float2 p, float pixel)
            {
                float2 a = abs(p);
                float slope = abs(p.y + a.x * 0.95 + 0.0004) * 0.725;
                float shape = Line(slope, 0.0016, pixel) * step(a.x, 0.0105);
                shape = max(shape, Line(a.x, 0.001, pixel) * step(p.y, -0.017) * step(-0.062, p.y));
                shape = max(shape, Line(a.y, 0.001, pixel) * step(0.026, a.x) * step(a.x, 0.062));
                for (int i = 1; i <= 3; i++) shape = max(shape, Line(abs(p.y + 0.017 + i * 0.0115), 0.0009, pixel) * step(a.x, 0.0105 - i * 0.0018));
                return shape;
            }

            float4 GlassFragment(Varyings input) : SV_Target
            {
                float2 p = input.ray.xy / max(0.0001, input.ray.z);
                float pixel = max(0.00001, fwidth(p.y));
                float round = length(input.uv);
                bool prism = _Style > 0.5;
                if (prism) clip(1.0 - round);
                float shape = prism ? Prism(p, pixel) : Holographic(p, pixel);
                float halo = exp(-dot(p, p) / (prism ? 0.00016 : 0.00009)) * 0.1;
                float facing = step(0.0, input.ray.z);
                float rim = prism ? smoothstep(0.62, 1.0, round) : smoothstep(0.7, 1.05, max(abs(input.uv.x), abs(input.uv.y)));
                float shade = _Tint.a + rim * (prism ? 0.72 : 0.12);
                float sheen = prism ? 0.0 : 0.035 * smoothstep(0.35, 0.0, abs(input.uv.x + input.uv.y * 0.6 + 0.55));
                float3 glass = _Tint.rgb * _Tint.a * (1.0 - rim) + sheen;
                float light = saturate(shape + halo) * facing;
                float3 color = glass * (1.0 - light) + _Color.rgb * _Gain * light;
                return float4(color, saturate(shade * (1.0 - light) + shape * facing));
            }
            ENDHLSL
        }
    }
}
