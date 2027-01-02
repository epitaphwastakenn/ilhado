Shader "Ilhado/FarLight"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        struct FarLamp
        {
            float4 seat;
            float4 color;
            float4 beam;
            float4 mark;
        };

        StructuredBuffer<FarLamp> _FarLamps;
        ENDHLSL

        Pass
        {
            Name "Varredura"
            Tags { "LightMode" = "MapaDeLonge" }
            ZWrite Off
            ZTest Always
            Cull Off
            Blend Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D(_FarTops);
            float4 _FarSweep;
            float4 _FarSun;

            float4 Vert(uint id : SV_VertexID) : SV_POSITION
            {
                return float4(id == 1 ? 3.0 : -1.0, id == 2 ? 3.0 : -1.0, 0.0, 1.0);
            }

            float Frag(float4 positionCS : SV_POSITION) : SV_Target
            {
                float2 uv = positionCS.xy * _FarSweep.x;
                float top = -200.0;
                for (int i = 0; i < 24; i++)
                {
                    float reach = _FarSun.w + i * _FarSun.z;
                    float2 at = uv + _FarSun.xy * reach * _FarSweep.y;
                    top = max(top, SAMPLE_TEXTURE2D_LOD(_FarTops, sampler_LinearClamp, at, 0.0).r * 400.0 - 100.0 - reach * _FarSweep.z);
                }
                return top;
            }
            ENDHLSL
        }

        Pass
        {
            Name "Poca"
            Tags { "LightMode" = "MapaDeLonge" }
            ZWrite Off
            ZTest Always
            Cull Off
            Blend One One

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag

            float4 _FarMap;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 offset : TEXCOORD0;
                nointerpolation uint lamp : TEXCOORD1;
            };

            Varyings Vert(uint id : SV_VertexID)
            {
                static const float2 corners[6] = { float2(-1, -1), float2(-1, 1), float2(1, 1), float2(-1, -1), float2(1, 1), float2(1, -1) };
                Varyings o;
                o.lamp = id / 6u;
                FarLamp lamp = _FarLamps[o.lamp];
                o.offset = corners[id % 6u] * lamp.seat.w;
                float2 uv = (lamp.seat.xz + o.offset - _FarMap.x) * _FarMap.y;
                o.positionCS = float4(uv.x * 2.0 - 1.0, 1.0 - uv.y * 2.0, 0.0, 1.0);
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                FarLamp lamp = _FarLamps[i.lamp];
                float3 path = float3(i.offset.x, -lamp.mark.x, i.offset.y);
                float square = dot(path, path);
                float window = saturate(1.0 - square * square / (lamp.seat.w * lamp.seat.w * lamp.seat.w * lamp.seat.w));
                float near = rsqrt(square);
                float cone = saturate(dot(path * near, lamp.beam.xyz) * lamp.beam.w + lamp.mark.y);
                float3 light = lamp.color.rgb * (window * window * cone * cone * lamp.mark.x * near * near * near);
                return float4(light, dot(light, 1.0) * lamp.seat.y);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Halo"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite Off
            ZTest LEqual
            Cull Off
            Blend One One

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"

            float4 _FarHalo;
            float4 _FarHaloFade;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 spot : TEXCOORD0;
                half3 color : TEXCOORD1;
            };

            Varyings Vert(uint id : SV_VertexID)
            {
                static const float2 corners[6] = { float2(-1, -1), float2(-1, 1), float2(1, 1), float2(-1, -1), float2(1, 1), float2(1, -1) };
                Varyings o = (Varyings)0;
                FarLamp lamp = _FarLamps[id / 6u];
                float3 path = _WorldSpaceCameraPos - lamp.seat.xyz;
                float away = length(path);
                path /= max(away, 0.001);
                float share = smoothstep(_FarHaloFade.x, _FarHaloFade.y, away) * lamp.color.a;
                if (share <= 0.001) return o;
                float pixel = away * 2.0 / (UNITY_MATRIX_P._m11 * -_ProjectionParams.x * _ScaledScreenParams.y);
                pixel = abs(pixel);
                float size = lamp.mark.z;
                float wide = max(size, pixel * _FarHalo.y);
                float facing = lamp.beam.w > 0.0 ? lerp(1.0, smoothstep(-0.1, 0.75, dot(path, lamp.beam.xyz)), lamp.mark.w) : 1.0;
                float3 seat = lamp.seat.xyz + path * min(_FarHalo.w, away * 0.5);
                float3 right = UNITY_MATRIX_V[0].xyz;
                float3 up = UNITY_MATRIX_V[1].xyz;
                o.spot = corners[id % 6u];
                o.positionCS = TransformWorldToHClip(seat + (right * o.spot.x + up * o.spot.y) * wide);
                float clear = pow(abs(DistanceFogOcclusionFactor(max(away - _ProjectionParams.y, 0.0))), 0.6);
                o.color = half3(lamp.color.rgb * (share * facing * clear * _FarHalo.x * pow(abs(size / wide), _FarHalo.z)));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half square = half(saturate(1.0 - dot(i.spot, i.spot)));
                half core = square * square;
                return half4(i.color * (core * core * core + core * 0.12), 0.0);
            }
            ENDHLSL
        }
    }
}
