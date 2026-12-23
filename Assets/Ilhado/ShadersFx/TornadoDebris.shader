Shader "Ilhado/TornadoDebris"
{
    Properties
    {
        _Wood ("Madeira", Color) = (0.42, 0.29, 0.18, 1)
        _Leaf ("Folhas", Color) = (0.27, 0.4, 0.16, 1)
        _Rock ("Terra", Color) = (0.3, 0.26, 0.22, 1)
        _Sheet ("Chapas", Color) = (0.55, 0.57, 0.6, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxLit.hlsl"
            #include "Tornado.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Wood;
                half4 _Leaf;
                half4 _Rock;
                half4 _Sheet;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 seed : TEXCOORD0;
                float4 kind : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3 color : COLOR;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
            };

            float3 Turned(float3 p, float3 axis, float angle)
            {
                float s, c;
                sincos(angle, s, c);
                return p * c + cross(axis, p) * s + axis * (dot(axis, p) * (1.0 - c));
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float t = _TnShape.x;
                float4 seed = v.seed;
                float life = frac(seed.x + t * lerp(0.035, 0.085, seed.y));
                float tall = lerp(10.0, 150.0, seed.z * seed.z * seed.z);
                float height = 0.6 + pow(life, 1.5) * tall;
                float spread = lerp(0.72, 1.55, seed.w) + 1.15 * seed.w * exp(-height / 14.0);
                float radius = (TnRadius(height) * spread) * lerp(1.25, 1.0, smoothstep(0.0, 0.3, life));
                float angle = seed.y * 251.3 + t * lerp(1.05, 1.9, frac(seed.x * 7.3)) * -1.0;
                float2 way = float2(cos(angle), sin(angle));
                float2 middle = TnAxis(height) + way * radius;
                float grown = smoothstep(0.0, 0.05, life) * smoothstep(1.0, 0.92, life) * v.kind.y;
                grown *= step(v.kind.z, _TnBase.w * _TnBody.w) * step(0.35, _TnBase.w);
                float3 center = _TnBase.xyz + float3(middle.x, height + 1.4 * sin(t * 1.7 + seed.x * 50.0) * smoothstep(1.5, 5.0, height), middle.y);
                grown *= step(_TnEye.x, distance(center, _WorldSpaceCameraPos.xyz));
                float3 axis = normalize(float3(seed.x - 0.5, seed.z - 0.5, seed.w - 0.5) + 0.001);
                float roll = t * lerp(2.5, 9.0, frac(seed.z * 5.7)) + seed.w * 40.0;
                float3 local = Turned(v.positionOS, axis, roll) * grown;
                o.positionWS = center + local;
                o.normalWS = half3(Turned(v.normalOS, axis, roll));
                o.positionCS = _TnBody.w < 0.01 || grown < 0.001 ? float4(2.0, 2.0, 2.0, 1.0) : TransformWorldToHClip(o.positionWS);
                half3 tone = v.kind.x < 0.5 ? _Wood.rgb : v.kind.x < 1.5 ? _Leaf.rgb : v.kind.x < 2.5 ? _Rock.rgb : _Sheet.rgb;
                o.color = tone * half(lerp(0.7, 1.2, frac(seed.y * 13.7)));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 color = FxLit(i.positionWS, normalize(i.normalWS), i.color, i.positionCS);
                return half4(FxOpaqueFog(color, i.positionCS), 1.0);
            }
            ENDHLSL
        }
    }
}
