Shader "Ilhado/FxCircle"
{
    Properties
    {
        [HDR] _Color ("Cor", Color) = (1, 0.22, 0.12, 1)
        _Circle ("Centro e raio", Vector) = (0, 0, 0, 10)
        _Grow ("Avanco", Range(0, 1)) = 1
        _Fill ("Preenchimento", Range(0, 1)) = 0.3
        _Edge ("Borda", Range(0, 1)) = 0.9
        _Marks ("Mira", Range(0, 1)) = 0
        _Thick ("Espessura em metros", Float) = 0.5
        _Curtain ("Cortina", Range(0, 1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+2" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Offset -1, -1
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _Circle;
                float _Grow;
                float _Fill;
                float _Edge;
                float _Marks;
                float _Thick;
                float _Curtain;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 offset : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(world);
                o.uv = v.uv;
                o.offset = world.xz - _Circle.xz;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float eye = i.positionCS.w;
                float size = _Circle.w;
                half clear = FxFogShare(eye);
                if (i.uv.x > 0.5)
                {
                    float rise = saturate(1.0 - i.uv.y);
                    float shimmer = 0.75 + 0.25 * sin(i.uv.y * 9.0 - _Time.y * 5.0);
                    return half4(_Color.rgb * 1.3, saturate(rise * rise * _Curtain * _Edge * shimmer) * clear * _Color.a);
                }
                float2 offset = i.offset / size;
                float radius = length(offset);
                clip(1.0 - radius);
                float blur = max(fwidth(radius) * 0.75, 0.0008);
                float thick = max(_Thick, eye * 0.0065) / size;
                float edge = smoothstep(1.0 - thick - blur, 1.0 - thick + blur, radius);
                float grown = 1.0 - smoothstep(_Grow - blur, _Grow + blur, radius);
                float front = grown * smoothstep(_Grow - thick * 0.8 - blur, _Grow, radius) * step(_Grow, 0.985);
                float angle = atan2(offset.y, offset.x) * 0.63661977 + _Time.y * 0.35;
                float ticks = step(abs(frac(angle) - 0.5), 0.07) * step(0.8, radius) * step(radius, 0.9);
                float2 bars = abs(i.offset);
                float arm = max(0.14, eye * 0.0026);
                float mark = max(step(bars.x, arm) * step(bars.y, 1.6), step(bars.y, arm) * step(bars.x, 1.6));
                float dots = step(abs(radius - 0.5), max(0.12, eye * 0.0022) / size) * step(0.45, frac(angle * 9.0));
                float alpha = max(edge * _Edge, max(grown * _Fill, front * _Edge * 0.8));
                alpha = max(alpha, _Marks * max(max(ticks, mark), dots * 0.6));
                half day = saturate(dot(SampleSH(half3(0.0, 1.0, 0.0)), half3(1.0, 1.0, 1.0)) * 0.9);
                float outline = max(edge, front);
                alpha *= lerp(lerp(0.42, 0.85, outline), 1.0, day);
                half3 color = _Color.rgb * half(1.0 + 0.6 * outline) * lerp(0.7, 1.0, day);
                return half4(color, saturate(alpha) * clear * _Color.a);
            }
            ENDHLSL
        }
    }
}
