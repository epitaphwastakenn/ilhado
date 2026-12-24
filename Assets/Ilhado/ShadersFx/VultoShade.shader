Shader "Ilhado/VultoShade"
{
    Properties
    {
        _Tint ("Cor da sombra", Color) = (0.42, 0.46, 0.6, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-90" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend DstColor Zero, Zero One
            ZWrite Off
            ZTest Always
            Cull Front
            Stencil
            {
                Ref 64
                ReadMask 64
                Comp NotEqual
            }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            #define VULTO_LIMBS 11

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
            CBUFFER_END

            float4 _VultoFrom[VULTO_LIMBS];
            float4 _VultoTo[VULTO_LIMBS];
            float4 _VultoCast;
            float4 _VultoRim;
            float4 _VultoAxis;
            float4 _VultoFeet;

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

            float Limb(float3 origin, float3 way, float3 a, float3 b, float radius)
            {
                float3 along = b - a;
                float3 back = origin - a;
                float mixed = dot(way, along);
                float size = max(1e-5, dot(along, along));
                float start = dot(way, back);
                float share = dot(along, back);
                float under = max(1e-5, size - mixed * mixed);
                float t = max(0.0, (mixed * share - size * start) / under);
                float s = saturate((mixed * t + share) / size);
                t = max(0.0, dot(a + along * s - origin, way));
                float away = length(origin + way * t - a - along * s);
                float soft = 0.012 + 0.045 * t;
                return (1.0 - smoothstep(radius - soft, radius + soft, away)) * step(0.0, t);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.positionCS);
                float depth = SampleSceneDepth(uv);
                float3 spot = ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP);
                float3 local = TransformWorldToObject(spot);
                clip(0.5 - max(abs(local.x), max(abs(local.y), abs(local.z))));
                float3 way = _VultoCast.xyz;
                float dark = 0.0;
                [unroll] for (int k = 0; k < VULTO_LIMBS; k++) dark = max(dark, Limb(spot, way, _VultoFrom[k].xyz, _VultoTo[k].xyz, _VultoFrom[k].w));
                float rise = dot(way, _VultoAxis.xyz);
                float t = dot(_VultoRim.xyz - spot, _VultoAxis.xyz) / max(0.05, rise);
                float3 hit = spot + way * t - _VultoRim.xyz;
                float soft = 0.02 + 0.045 * max(0.0, t);
                dark = max(dark, (1.0 - smoothstep(_VultoRim.w - soft, _VultoRim.w + soft, length(hit))) * step(0.0, t));
                float reach = length(spot.xz - _VultoFeet.xz);
                float edge = saturate((0.5 - max(abs(local.x), abs(local.z))) * 10.0);
                float press = exp(-dot(spot - _VultoFeet.xyz, spot - _VultoFeet.xyz) * 9.0) * 0.35;
                float strength = max(dark * _VultoCast.w * edge * (1.0 - 0.35 * saturate(reach / 3.5)), press * _VultoFeet.w);
                float3 lean = normalize(cross(ddx(spot), ddy(spot)));
                float flat = lean.y * (dot(lean, _WorldSpaceCameraPos - spot) < 0.0 ? -1.0 : 1.0);
                float drop = spot.y - _VultoFeet.y;
                strength *= smoothstep(-0.45, -0.12, drop + reach * 0.35) * (drop < -0.08 ? smoothstep(0.35, 0.65, flat) : 1.0);
                strength *= FxFogShare(LinearEyeDepth(depth, _ZBufferParams));
                return half4(lerp(half3(1.0, 1.0, 1.0), _Tint.rgb, half(strength)), 1.0);
            }
            ENDHLSL
        }
    }
}
