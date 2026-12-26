Shader "Ilhado/BorealGround"
{
    Properties
    {
        [HDR] _Danger ("Perigo", Color) = (1.5, 0.12, 0.85, 1)
        [HDR] _Safe ("Seguro", Color) = (0.1, 0.95, 0.5, 1)
        _Arms ("Bracos", Float) = 0
        _Spin ("Giro", Float) = 0
        _Way ("Sentido", Float) = 1
        _Reach ("Alcance: perto, longe, meia largura, frente em graus", Vector) = (3, 32, 1.1, 16)
        _Warn ("Aviso", Range(0, 1)) = 0
        _Power ("Forca", Range(0, 1)) = 1
        _Track ("Trilha: feita, comprimento", Vector) = (0, 1, 0, 0)
        _Cover ("Cobertura", Range(0, 1)) = 0.75
        _FogShare ("Neblina", Range(0, 1)) = 0.8
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            Offset -2, -2

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Danger;
                float4 _Safe;
                float4 _Reach;
                float4 _Track;
                float _Arms;
                float _Spin;
                float _Way;
                float _Warn;
                float _Power;
                float _Cover;
                float _FogShare;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 place : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(positionWS);
                o.place = float4(v.uv, positionWS.xz);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float grain = FxNoise(i.place.zw * 1.7) * 0.6 + FxNoise(i.place.zw * 5.3 + 3.0) * 0.4;
                float3 light = 0.0;
                float cover = 0.0;
                if (_Arms > 0.5)
                {
                    float2 p = i.place.xy;
                    float r = length(p);
                    float inside = smoothstep(_Reach.x * 0.5, _Reach.x, r) * (1.0 - smoothstep(_Reach.y - 0.6, _Reach.y, r));
                    float sector = 360.0 / _Arms;
                    float angle = degrees(atan2(p.x, p.y)) - _Spin;
                    float at = frac(angle / sector) * sector;
                    float before = _Way > 0.0 ? at : sector - at;
                    float off = min(at, sector - at) * 0.0174533 * r;
                    float line_ = 1.0 - smoothstep(_Reach.z * 0.75, _Reach.z, off);
                    float ahead = saturate(1.0 - before / max(1.0, _Reach.w));
                    ahead = ahead * ahead;
                    float stripes = 0.72 + 0.28 * smoothstep(0.35, 0.65, frac(r * 0.24 - _Time.y * 0.9));
                    float danger = max(line_ * (0.75 + 0.35 * grain), ahead * 0.55 * stripes) * inside;
                    float middle = abs(at / sector - 0.5) * 2.0;
                    float petal = (1.0 - smoothstep(0.34, 0.62, middle + (grain - 0.5) * 0.12)) * inside * smoothstep(_Reach.x, _Reach.x + 3.0, r);
                    float edge = exp(-pow((middle - 0.46) * r * 0.42, 2.0)) * inside * smoothstep(_Reach.x, _Reach.x + 3.0, r);
                    float ring = exp(-pow((r - _Reach.y + 0.4) * 2.6, 2.0));
                    float blink = 0.7 + 0.3 * sin(_Time.y * 9.0) * _Warn;
                    light = _Danger.rgb * (danger * blink + ring * 0.7) + _Safe.rgb * (petal * (0.13 + 0.24 * grain) + edge * 0.55);
                    cover = saturate(danger * 0.8 + ring * 0.6 + petal * 0.28 + edge * 0.5);
                }
                else
                {
                    float across = abs(i.place.x * 2.0 - 1.0);
                    float along = i.place.y;
                    float side = smoothstep(1.0, 0.82, across);
                    float border = exp(-pow((across - 0.86) * 13.0, 2.0));
                    float ahead = smoothstep(_Track.x, _Track.x + 0.015, along) * smoothstep(1.0, 0.94, along);
                    float dash = 0.55 + 0.45 * smoothstep(0.35, 0.6, frac(along * _Track.y * 0.32 + _Time.y * 0.8));
                    float near = exp(-max(0.0, along - _Track.x) * 2.2);
                    light = _Safe.rgb * (border * 0.9 + side * dash * (0.18 + 0.2 * grain)) * ahead * (0.35 + 0.65 * near);
                    cover = saturate(border * 0.7 + side * dash * 0.3) * ahead * (0.35 + 0.65 * near);
                }
                float day = saturate(dot(SampleSH(half3(0.0, 1.0, 0.0)), 0.5) * 1.25);
                cover = saturate(cover * _Cover * (1.0 + 0.9 * day));
                light *= lerp(1.0, 1.1, day);
                half clear = lerp(1.0, FxFogShare(i.positionCS.w), half(_FogShare));
                return half4(light * (_Power * clear), cover * _Power * clear);
            }
            ENDHLSL
        }
    }
}
