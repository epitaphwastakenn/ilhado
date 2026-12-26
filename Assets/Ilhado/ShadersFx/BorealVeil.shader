Shader "Ilhado/BorealVeil"
{
    Properties
    {
        [HDR] _Low ("Cor de baixo", Color) = (0.12, 1.5, 0.72, 1)
        [HDR] _Mid ("Cor do meio", Color) = (0.1, 0.72, 1.35, 1)
        [HDR] _High ("Cor de cima", Color) = (1.15, 0.2, 1.25, 1)
        _Intensity ("Brilho", Float) = 1.3
        _Cover ("Cobertura", Range(0, 2)) = 0.7
        _Day ("Mais cobertura de dia", Float) = 1.5
        _Rays ("Raios por metro", Float) = 0.9
        _Flow ("Velocidade", Float) = 0.8
        _Wave ("Onda: raiz, ponta, por metro, por segundo", Vector) = (0.05, 0.7, 0.45, 0.9)
        _Drag ("Arrasto", Vector) = (0, 0, 0, 0)
        _Rise ("Pe, topo curto, topo alto, queda", Vector) = (0.06, 0.45, 1, 1.35)
        _Ends ("Some nas pontas", Float) = 0.08
        _Sunk ("Enterrado", Float) = 0
        _Foot ("Risco do pe", Float) = 0.6
        _Power ("Forca", Range(0, 2)) = 1
        _Flare ("Clarao", Float) = 0
        _Seed ("Semente", Float) = 0
        _Gaps ("Vaos: centros e meia largura", Vector) = (0, 0, 0, 0)
        _GapCount ("Quantos vaos", Float) = 0
        _Softness ("Suavidade", Float) = 0.7
        _FogShare ("Neblina", Range(0, 1)) = 0.6
        _Near ("Some perto", Vector) = (0.4, 1.6, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+24" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Low;
                float4 _Mid;
                float4 _High;
                float4 _Wave;
                float4 _Drag;
                float4 _Rise;
                float4 _Gaps;
                float4 _Near;
                float _Intensity;
                float _Cover;
                float _Day;
                float _Rays;
                float _Flow;
                float _Ends;
                float _Sunk;
                float _Foot;
                float _Power;
                float _Flare;
                float _Seed;
                float _GapCount;
                float _Softness;
                float _FogShare;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float2 more : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 flow : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float4 normalWS : TEXCOORD2;
            };

            float Sway(float u, float t)
            {
                return sin(u * _Wave.z * 2.1 + t * 1.7) * 0.5 + sin(u * _Wave.z * 4.7 - t * 2.3 + 1.7) * 0.3 + sin(u * _Wave.z * 9.1 + t * 3.1 + 4.2) * 0.2;
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(v.normalOS);
                float t = _Time.y * _Wave.w + _Seed * 7.0;
                float high = saturate(v.uv.y);
                float reach = lerp(_Wave.x, _Wave.y, high * high) * (1.0 + _Flare * 0.5);
                float here = Sway(v.uv.x, t);
                float next = Sway(v.uv.x + 0.12, t);
                float slope = (next - here) / 0.12 * reach;
                positionWS += normalWS * (here * reach) + _Drag.xyz * (high * high) + float3(0.0, _Flare * 0.35 * high, 0.0);
                float3 along = normalize(cross(normalWS, float3(0.0, 1.0, 0.0)) + 0.0001);
                o.positionWS = positionWS;
                o.positionCS = TransformWorldToHClip(positionWS);
                o.normalWS = float4(normalize(normalWS - along * slope), saturate(dot(SampleSH(half3(0.0, 1.0, 0.0)), 0.5) * 1.25));
                o.flow = float4(v.uv, v.more);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float u = i.flow.x;
                float v = i.flow.y;
                float t = _Time.y * _Flow + _Seed * 11.0;
                float broad = FxNoise(float2(u * _Rays * 0.45 + t * 0.55, _Seed * 3.0 + t * 0.23));
                float fine = FxNoise(float2(u * _Rays * 2.3 - t * 0.9, 7.3 + t * 0.41));
                float hair = FxNoise(float2(u * _Rays * 8.0 + t * 0.6, 3.1 + v * 0.7));
                float ray = saturate(broad * 0.62 + fine * 0.38);
                float top = lerp(_Rise.y, _Rise.z, smoothstep(0.18, 0.82, broad * 0.55 + fine * 0.45));
                float climb = saturate(1.0 - v / max(0.05, top));
                float body = pow(max(climb, 0.0001), _Rise.w) * (0.3 + 1.15 * ray * ray + 0.32 * hair * climb);
                float lower = lerp(smoothstep(0.0, max(0.001, _Rise.x), v), 1.0, _Sunk);
                body *= lower;
                float edge = min(i.flow.z, 1.0 - i.flow.z);
                body *= smoothstep(0.0, max(0.001, _Ends), edge);
                float foot = exp(-max(0.0, v) * 26.0) * _Foot * lower * smoothstep(0.0, max(0.001, _Ends), edge);
                float3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                float facing = abs(dot(normalize(i.normalWS.xyz), view));
                body *= 0.62 + 0.75 * pow(saturate(1.0 - facing), 2.5);
                float open = 1.0;
                float rim = 0.0;
                int gaps = (int)_GapCount;
                for (int k = 0; k < gaps; k++)
                {
                    float away = abs(u - _Gaps[k]) - _Gaps.w;
                    float bend = away + (hair - 0.5) * 0.35;
                    open *= smoothstep(-0.1, 0.55, bend);
                    rim += exp(-pow(max(0.0, bend - 0.25), 2.0) * 3.0) * step(-0.1, bend);
                }
                body = body * open;
                foot *= open;
                rim *= lower;
                float tint = saturate(v / max(0.2, top) + (fine - 0.5) * 0.22);
                float3 color = lerp(_Low.rgb, _Mid.rgb, smoothstep(0.08, 0.5, tint));
                color = lerp(color, _High.rgb, smoothstep(0.42, 0.95, tint));
                float3 light = color * body * (1.0 + _Flare) + lerp(_Low.rgb, float3(1.6, 1.9, 1.8), 0.4) * foot * (0.6 + 0.8 * fine) + _Low.rgb * (rim * open * climb * 1.6);
                float day = i.normalWS.w;
                float cover = saturate((body + foot * 0.8 + rim * open * climb * 0.6) * _Cover * (1.0 + _Day * day));
                light *= lerp(1.0, 1.4, day);
                float fade = _Power * FxSoft(i.positionCS, _Softness) * smoothstep(_Near.x, _Near.y, i.positionCS.w);
                half clear = lerp(1.0, FxFogShare(i.positionCS.w), half(_FogShare));
                return half4(light * (_Intensity * fade * clear), cover * saturate(fade) * clear);
            }
            ENDHLSL
        }
    }
}
