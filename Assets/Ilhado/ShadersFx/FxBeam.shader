Shader "Ilhado/FxBeam"
{
    Properties
    {
        [HDR] _Heart ("Nucleo", Color) = (9, 7.6, 9.6, 1)
        [HDR] _Body ("Corpo", Color) = (3.6, 0.7, 7.4, 1)
        [HDR] _Aura ("Aura", Color) = (0.5, 0.06, 1.5, 1)
        _Width ("Meia largura", Float) = 0.42
        _Mouth ("Largura na boca", Range(0, 1)) = 0.2
        _Open ("Abre ate", Float) = 6
        _Slim ("Nucleo fino", Range(0.02, 1)) = 0.2
        _Pixels ("Largura minima em pixels", Float) = 5
        _Swirl ("Raio da espiral", Float) = 0
        _Twist ("Voltas por metro", Float) = 0.6
        _Turn ("Giro por segundo", Float) = 3
        _Reach ("Comprimento desenhado", Float) = 400
        _Flow ("Velocidade da energia", Float) = 26
        _Shade ("Borda escura", Range(0, 1)) = 0.4
        _Phase ("Fase", Float) = 0
        _Strength ("Forca", Range(0, 1)) = 1
        _Tail ("Solta da boca", Range(0, 1)) = 0
        _Curl ("Fios abertos", Range(0, 1)) = 1
        _From ("De", Vector) = (0, 0, 0, 0)
        _To ("Ate", Vector) = (0, 0, 1, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+35" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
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
                float4 _Heart;
                float4 _Body;
                float4 _Aura;
                float4 _From;
                float4 _To;
                float _Width;
                float _Mouth;
                float _Open;
                float _Slim;
                float _Pixels;
                float _Swirl;
                float _Twist;
                float _Turn;
                float _Reach;
                float _Flow;
                float _Shade;
                float _Phase;
                float _Strength;
                float _Tail;
                float _Curl;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 flow : TEXCOORD0;
                float2 share : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 along = _To.xyz - _From.xyz;
                float full = max(0.01, length(along));
                float3 axis = along / full;
                float start = full * _Tail;
                float length01 = v.positionOS.x;
                float drawn = min(full - start, _Reach);
                float d = start + drawn * length01;
                float3 hint = abs(axis.y) > 0.96 ? float3(1.0, 0.0, 0.0) : float3(0.0, 1.0, 0.0);
                float3 right = normalize(cross(hint, axis));
                float3 up = cross(axis, right);
                float open = smoothstep(0.0, _Open, d);
                float3 center = _From.xyz + axis * d;
                if (_Swirl > 0.0)
                {
                    float angle = 6.2831853 * (d * _Twist - _Time.y * _Turn) + _Phase;
                    float jag = (FxNoise(float2(d * 2.7 + _Phase * 9.0, _Time.y * 17.0)) - 0.5) * 0.9;
                    float radius = _Swirl * _Curl * lerp(_Mouth * 0.6, 1.0, open) * (0.72 + 0.4 * FxNoise(float2(d * 0.6 - _Time.y * 5.0, _Phase))) * saturate((full - d) * 1.4 + 0.25);
                    center += (right * cos(angle) + up * sin(angle)) * radius * (1.0 + jag);
                }
                float3 toEye = _WorldSpaceCameraPos - center;
                float3 side = cross(axis, toEye);
                side /= max(0.0001, length(side));
                float eye = length(toEye);
                float pixel = eye * 2.0 / (UNITY_MATRIX_P[1][1] * _ScreenParams.y);
                float beat = 1.0 + 0.09 * sin(_Time.y * 73.0) + 0.06 * sin(_Time.y * 121.0 + 1.3);
                float half01 = _Width * lerp(_Mouth, 1.0, open) * beat * lerp(0.15, 1.0, _Strength);
                if (_Swirl > 0.0) half01 *= lerp(0.4, 1.0, _Curl);
                half01 = max(half01, pixel * abs(_Pixels) * saturate(_Strength * 3.0));
                float3 positionWS = center + side * (v.positionOS.y * half01);
                o.positionCS = TransformWorldToHClip(positionWS);
                o.flow = float3(d, v.positionOS.y, full - d);
                o.share = float2(length01, eye);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float d = i.flow.x;
                float across = i.flow.y;
                float time = _Time.y;
                float broad = FxNoise(float2(d * 0.75 - time * _Flow * 0.75, across * 1.7 + _Phase));
                float fine = FxNoise(float2(d * 2.6 - time * _Flow * 2.1, across * 4.3 - time * 2.0 + _Phase * 3.0));
                float edge = 0.62 + 0.3 * broad + 0.2 * fine;
                float r = abs(across) / edge;
                float slim = _Slim * (0.86 + 0.3 * fine);
                float core = smoothstep(slim * 1.5, slim * 0.55, r);
                float body = exp(-r * r * 5.6 / max(0.05, _Slim * 3.4));
                float aura = saturate(1.0 - r);
                aura *= aura * (0.45 + 0.75 * fine);
                float packet = pow(0.5 + 0.5 * sin(d * 1.35 - time * _Flow * 1.7 + broad * 2.0), 5.0);
                float fade = _Strength * saturate(d * 9.0 + 0.15) * FxSoft(i.positionCS, 0.18);
                if (_Swirl > 0.0) fade *= saturate((1.0 - i.share.x) * 5.0 + 0.05);
                float3 light = _Heart.rgb * core + _Body.rgb * (body * (0.7 + 1.1 * packet)) + _Aura.rgb * aura;
                float cover = saturate(core + body * 0.85 + aura * _Shade);
                half clear = lerp(1.0, FxFogShare(i.positionCS.w), 0.45);
                return half4(light * (fade * clear), cover * fade * clear);
            }
            ENDHLSL
        }
    }
}
