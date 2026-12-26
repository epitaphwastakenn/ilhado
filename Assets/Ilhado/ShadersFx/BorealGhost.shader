Shader "Ilhado/BorealGhost"
{
    Properties
    {
        [HDR] _Low ("Cascos", Color) = (0.1, 0.95, 0.75, 1)
        [HDR] _Mid ("Corpo", Color) = (0.32, 0.4, 1.55, 1)
        [HDR] _High ("Galhada", Color) = (1.5, 0.3, 1.6, 1)
        [HDR] _Rim ("Contorno", Color) = (1.7, 1.5, 2.2, 1)
        _Span ("Altura: chao, tamanho", Vector) = (0, 17.5, 0, 0)
        _Body ("Miolo", Range(0, 1)) = 0.52
        _Edge ("Borda", Range(0, 2)) = 1.25
        _Alpha ("Opacidade", Range(0, 1)) = 0.8
        _Day ("Mais cobertura de dia", Float) = 0.9
        _Melt ("Desfaz", Range(0, 1.2)) = 0
        _Tail ("Rastro", Vector) = (0, 0, 0, 0)
        _Flow ("Velocidade", Float) = 1.6
        _FogShare ("Neblina", Range(0, 1)) = 0.7
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+22" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite On
            Cull Back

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
                float4 _Rim;
                float4 _Span;
                float4 _Tail;
                float _Body;
                float _Edge;
                float _Alpha;
                float _Day;
                float _Melt;
                float _Flow;
                float _FogShare;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float4 normalWS : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(v.normalOS);
                float grain = FxNoise(positionWS.xy * 0.8 + positionWS.z * 0.6 + _Time.y * 2.0);
                float back = length(_Tail.xyz) > 0.001 ? saturate(dot(normalWS, normalize(_Tail.xyz + 0.0001))) : 0.0;
                positionWS += _Tail.xyz * (back * back * (0.35 + 0.9 * grain));
                positionWS += normalWS * (_Melt * (0.3 + grain) * 0.8) + float3(0.0, _Melt * _Melt * 2.2 * grain, 0.0);
                o.positionWS = positionWS;
                o.positionCS = TransformWorldToHClip(positionWS);
                o.normalWS = float4(normalWS, saturate(dot(SampleSH(half3(0.0, 1.0, 0.0)), 0.5) * 1.25));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 normal = normalize(i.normalWS.xyz);
                float3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                float facing = saturate(dot(normal, view));
                float rise = saturate((i.positionWS.y - _Span.x) / max(0.1, _Span.y));
                float t = _Time.y * _Flow;
                float streak = FxNoise(float2((i.positionWS.x + i.positionWS.z) * 1.3 + t * 0.7, i.positionWS.y * 0.22 - t * 0.9));
                float fine = FxNoise(float2((i.positionWS.x - i.positionWS.z) * 3.1, i.positionWS.y * 0.6 - t * 2.2));
                float melt = streak * 0.55 + fine * 0.45 + 0.02 - _Melt;
                clip(melt);
                float3 color = lerp(_Low.rgb, _Mid.rgb, smoothstep(0.02, 0.34, rise));
                color = lerp(color, _High.rgb, smoothstep(0.42, 0.85, rise));
                float rim = pow(1.0 - facing, 1.8);
                float burn = smoothstep(0.14, 0.0, melt) * step(0.001, _Melt);
                float body = _Body * (0.35 + 1.1 * streak * streak + 0.3 * fine);
                float3 light = color * body + lerp(color, _Rim.rgb, 0.45) * (rim * _Edge) + _Rim.rgb * burn;
                float day = i.normalWS.w;
                float alpha = saturate((body * 0.9 + rim * 0.75 + burn) * (1.0 + _Day * day)) * _Alpha;
                light *= lerp(1.0, 1.25, day);
                half clear = lerp(1.0, FxFogShare(i.positionCS.w), half(_FogShare));
                float fade = _Alpha * smoothstep(0.4, 2.0, i.positionCS.w);
                return half4(light * (fade * clear), alpha * clear * smoothstep(0.4, 2.0, i.positionCS.w));
            }
            ENDHLSL
        }
    }
}
