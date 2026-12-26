Shader "Ilhado/CavernShaft"
{
    Properties
    {
        [HDR] _Tint ("Cor", Color) = (0.62, 0.82, 0.95, 1)
        _Power ("Forca", Float) = 0.5
        _Edge ("Borda", Float) = 2.2
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-45" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One, Zero One
            ZWrite Off
            Cull Front

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "FxCommon.hlsl"
            #include "CavernAir.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float _Power;
                float _Edge;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 color : TEXCOORD2;
                float3 inside : TEXCOORD3;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.color = v.color;
                o.inside = v.positionOS.xyz;
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                float3 way = i.positionWS - _WorldSpaceCameraPos;
                float range = max(length(way), 0.001);
                float3 ray = way / range;
                float3 flat = normalize(float3(i.normalWS.x, 0.0, i.normalWS.z));
                float2 across = normalize(ray.xz + 0.00001);
                float facing = saturate(dot(flat.xz, across));
                float t = _CavernAirShape.w;
                float2 round = normalize(i.inside.xz + 0.0001);
                float beam = FxNoise(round * 2.3 + float2(9.0, t * 0.05)) * 0.55 + FxNoise(round * 5.1 + float2(3.0 - t * 0.06, 7.0)) * 0.45;
                float dust = 0.75 + 0.5 * FxNoise3(float3(round * 2.6, i.inside.y * 0.06 + t * 0.12));
                float light = pow(facing, _Edge) * i.color.a * lerp(0.45, 1.35, beam) * dust;
                float fade = exp(-_CavernAir.y * range * 0.7) * FxSoft(i.positionCS, 8.0);
                return float4(_Tint.rgb * i.color.rgb * (_Power * light * lerp(fade, 1.0, 0.2) * _CavernGlowCount.w), 0.0);
            }
            ENDHLSL
        }
    }
}
