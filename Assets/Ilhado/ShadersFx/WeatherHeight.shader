Shader "Ilhado/WeatherHeight"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Height"
            ZTest Always
            ZWrite Off
            Cull Off
            Blend One One
            BlendOp Max

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float4 _WxDrawArea;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float height : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(positionOS);
                float2 uv = (world.xz - _WxDrawArea.xy) * _WxDrawArea.z;
                float2 clipPosition = uv * 2.0 - 1.0;
                #if UNITY_UV_STARTS_AT_TOP
                clipPosition.y = -clipPosition.y;
                #endif
                o.positionCS = float4(clipPosition, 0.5, 1.0);
                o.height = world.y;
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                return float4(i.height, 0.0, 0.0, 0.0);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Sweep"
            ZTest Always
            ZWrite Off
            Cull Off
            Blend Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_WxSweepFrom);
            float4 _WxSweep;

            float4 Vert(uint id : SV_VertexID) : SV_POSITION
            {
                return float4(id == 1 ? 3.0 : -1.0, id == 2 ? 3.0 : -1.0, 0.5, 1.0);
            }

            float4 Frag(float4 place : SV_POSITION) : SV_Target
            {
                int2 seat = int2(place.xy);
                int2 way = int2(_WxSweep.xy);
                int last = (int)_WxSweep.w - 1;
                float best = _WxSweepFrom.Load(int3(seat, 0)).r;
                for (int k = 1; k <= 3; k++)
                {
                    float ahead = _WxSweepFrom.Load(int3(min(seat + way * k, last), 0)).r;
                    float behind = _WxSweepFrom.Load(int3(max(seat - way * k, 0), 0)).r;
                    best = _WxSweep.z > 0.5 ? max(best, max(ahead, behind)) : min(best, min(ahead, behind));
                }
                return float4(best, 0.0, 0.0, 0.0);
            }
            ENDHLSL
        }
    }
}
