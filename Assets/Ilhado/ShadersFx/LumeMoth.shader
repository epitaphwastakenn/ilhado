Shader "Ilhado/LumeMoth"
{
    Properties
    {
        _Pale ("Asa", Color) = (0.78, 0.9, 0.94, 1)
        _Size ("Tamanho", Float) = 0.11
        _Beat ("Batida", Float) = 17
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxLit.hlsl"
            #include "Lume.hlsl"

            #define MOTH_LIMIT 32

            float4 _Moths[MOTH_LIMIT];
            float4 _MothLooks[MOTH_LIMIT];

            CBUFFER_START(UnityPerMaterial)
                half4 _Pale;
                float _Size;
                float _Beat;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                uint id : SV_InstanceID;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3 color : TEXCOORD0;
            };

            float3 MothPath(float4 home, float seed, float t)
            {
                float a = t * (0.55 + 0.35 * frac(seed * 3.7)) + seed * 40.0;
                float b = t * (0.83 + 0.3 * frac(seed * 5.3)) + seed * 71.0;
                float reach = home.w * (0.62 + 0.38 * sin(t * 0.37 + seed * 19.0));
                float3 way = float3(cos(a) * reach + 0.18 * sin(b * 4.1), 0.45 * reach * sin(b) + 0.14 * sin(a * 5.3), sin(a) * reach + 0.18 * cos(b * 3.7));
                return home.xyz + way;
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float4 home = _Moths[v.id];
                float4 look = _MothLooks[v.id];
                float t = _LumeMood.z;
                float3 centre = MothPath(home, look.x, t);
                float3 ahead = normalize(MothPath(home, look.x, t + 0.06) - centre + float3(0.0001, 0.0, 0.0));
                float3 side = normalize(cross(float3(0.0, 1.0, 0.0), ahead));
                float3 top = cross(ahead, side);
                float beat = sin(t * _Beat * (0.8 + 0.4 * look.x) + look.x * 31.0);
                float lift = beat * 0.95 + 0.25;
                float span = abs(v.positionOS.x);
                float3 local = side * (v.positionOS.x * cos(lift)) + top * (span * sin(lift)) + ahead * v.positionOS.z;
                float size = _Size * (0.75 + 0.6 * frac(look.x * 7.9)) * look.y;
                float3 positionWS = centre + local * size;
                o.positionCS = TransformWorldToHClip(positionWS);
                half3 lume = LumeTone(look.z);
                half3 color = _Pale.rgb * (SampleSH(half3(0.0, 1.0, 0.0)) + lume * 0.55 * half(_LumeMood.y)) + lume * half(v.uv.x * 0.9 * _LumeMood.x);
                o.color = FxOpaqueFog(color, o.positionCS);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                return half4(i.color, 1.0);
            }
            ENDHLSL
        }
    }
}
