Shader "Ilhado/FxCircle"
{
    Properties
    {
        [HDR] _Color ("Cor", Color) = (1, 0.22, 0.12, 1)
        _Grow ("Avanco", Range(0, 1)) = 1
        _Fill ("Preenchimento", Range(0, 1)) = 0.3
        _Edge ("Borda", Range(0, 1)) = 0.9
        _Marks ("Mira", Range(0, 1)) = 0
        _Thick ("Espessura em metros", Float) = 0.5
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+2" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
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
                float _Grow;
                float _Fill;
                float _Edge;
                float _Marks;
                float _Thick;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                nointerpolation float4 shape : TEXCOORD0;
                nointerpolation float reach : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float4x4 m = GetObjectToWorldMatrix();
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.shape = float4(m._m03, m._m13, m._m23, length(float3(m._m00, m._m10, m._m20)) * 0.5);
                o.reach = length(float3(m._m01, m._m11, m._m21)) * 0.5;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.positionCS);
                float depth = SampleSceneDepth(uv);
                float3 world = ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP);
                float3 slopeX = ddx(world);
                float3 slopeY = ddy(world);
                float2 offset = (world.xz - i.shape.xz) / i.shape.w;
                float radius = length(offset);
                clip(1.0 - radius);
                clip(i.reach - abs(world.y - i.shape.y));
                float eye = LinearEyeDepth(depth, _ZBufferParams);
                float3 normal = normalize(cross(slopeY, slopeX) + float3(0.0, 1e-6, 0.0));
                float flat01 = lerp(0.3, 1.0, saturate((abs(normal.y) - 0.25) * 3.0));
                float blur = clamp(eye * 0.0022 / i.shape.w, 0.0012, 0.03);
                float inner = 1.0 - _Thick / i.shape.w;
                float edge = smoothstep(inner - blur, inner + blur, radius);
                float grown = 1.0 - smoothstep(_Grow - blur, _Grow + blur, radius);
                float front = grown * smoothstep(_Grow - 0.45 * _Thick / i.shape.w - blur, _Grow, radius) * step(_Grow, 0.985);
                float angle = atan2(offset.y, offset.x) * 0.63661977 + _Time.y * 0.35;
                float ticks = step(abs(frac(angle) - 0.5), 0.07) * step(0.8, radius) * step(radius, 0.9);
                float2 bars = abs(offset) * i.shape.w;
                float cross = max(step(bars.x, 0.14) * step(bars.y, 1.5), step(bars.y, 0.14) * step(bars.x, 1.5));
                float dots = step(abs(radius - 0.5), 0.13 / i.shape.w * 1.2) * step(0.45, frac(angle * 9.0));
                float alpha = max(edge * _Edge, max(grown * _Fill, front * _Edge * 0.8));
                alpha = max(alpha, _Marks * max(max(ticks, cross), dots * 0.6));
                alpha *= flat01 * smoothstep(0.7, 1.5, eye) * FxFogShare(eye);
                half3 color = _Color.rgb * half(1.0 + 0.6 * max(edge, front));
                return half4(color, saturate(alpha) * _Color.a);
            }
            ENDHLSL
        }
    }
}
