Shader "Ilhado/LumeMote"
{
    Properties
    {
        _Box ("Caixa", Vector) = (46, 13, 46, 0)
        _Size ("Tamanho", Vector) = (0.018, 0.05, 0.0016, 0)
        _Drift ("Deriva", Vector) = (0.35, 0.12, 0.22, 0)
        _Power ("Forca", Float) = 2.6
        _Least ("Minimo sem lume", Range(0, 1)) = 0.1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+25" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"
            #include "Lume.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Box;
                float4 _Size;
                float4 _Drift;
                float _Power;
                float _Least;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                uint id : SV_InstanceID;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 color : TEXCOORD1;
            };

            float3 MoteSeed(uint id)
            {
                float a = id * 0.6180340 + 0.17;
                float b = id * 0.7548777 + 0.43;
                float c = id * 0.5698403 + 0.71;
                return frac(float3(a, b, c));
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 seed = MoteSeed(v.id);
                float t = _LumeMood.z;
                float turn = seed.y * 6.2831853;
                float2 wander = float2(sin(t * (0.21 + 0.3 * seed.x) + turn), cos(t * (0.17 + 0.3 * seed.z) + turn * 1.7)) * 1.3 + float2(sin(t * 0.73 + turn * 3.0), cos(t * 0.61 + turn * 2.0)) * 0.35;
                float2 flat01 = frac((seed.xz * _Box.xz + wander + _Drift.xz * t * 0.25 - _WorldSpaceCameraPos.xz) / _Box.xz) - 0.5;
                float2 place = _WorldSpaceCameraPos.xz + flat01 * _Box.xz;
                float4 spot = SAMPLE_TEXTURE2D_LOD(_LumeMap, sampler_LinearClamp, (place - _LumeArea.xy) * _LumeArea.z, 0);
                float rise = frac(seed.y * 7.31 + t * _Drift.y * (0.02 + 0.03 * seed.z));
                float low = 0.35 + rise * rise * _Box.y;
                float3 centre = float3(place.x, spot.a + low, place.y);
                float3 toEye = _WorldSpaceCameraPos - centre;
                float away = max(length(toEye), 0.01);
                toEye /= away;
                float lume = max(spot.r, max(spot.g, spot.b));
                half3 tint = half3(lerp(_LumeTones[0].rgb, spot.rgb / max(lume, 0.0001), saturate(lume * 6.0)));
                float share = saturate(_Least + lume * 1.7);
                float shown = step(frac(seed.x * 13.7 + seed.z * 5.1), share);
                float blink = pow(saturate(0.5 + 0.5 * sin(t * (0.6 + 1.4 * seed.x) + turn * 5.0)), 2.5);
                float edge = saturate(3.2 - 6.4 * max(abs(flat01.x), abs(flat01.y))) * smoothstep(0.7, 2.4, away) * smoothstep(0.0, 0.12, rise) * smoothstep(1.0, 0.8, rise);
                float size = max(lerp(_Size.x, _Size.y, seed.z * seed.z), away * _Size.z);
                float power = _Power * shown * edge * (0.12 + 0.88 * blink) * _LumeMood.x * _LumeArea.w;
                float3 side = normalize(cross(float3(0.0, 1.0, 0.0), toEye));
                float3 top = cross(toEye, side);
                float3 positionWS = centre + (side * v.positionOS.x + top * v.positionOS.y) * (power > 0.004 ? size : 0.0);
                o.positionCS = TransformWorldToHClip(positionWS);
                o.uv = v.positionOS.xy;
                o.color = tint * half(power) * FxFogShare(away);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half ring = half(saturate(1.0 - dot(i.uv, i.uv)));
                half core = ring * ring;
                return half4(i.color * (core * core + core * 0.18), 0.0);
            }
            ENDHLSL
        }
    }
}
