Shader "Ilhado/WeatherDrops"
{
    Properties
    {
        _Amount ("Quantidade", Range(0, 1)) = 1
        _Tint ("Cor", Color) = (1, 1, 1, 1)
        _Box ("Caixa e altura", Vector) = (30, 18, 30, 3)
        _Fall ("Queda", Float) = 11
        _WindShare ("Vento", Float) = 1
        _Width ("Largura", Float) = 0.012
        _Length ("Comprimento", Float) = 0.5
        _Blur ("Rastro", Float) = 0
        _MinPixels ("Pixels minimos", Float) = 1
        _Sway ("Balanco", Float) = 0
        _Round ("Floco", Range(0, 1)) = 0
        _Opacity ("Opacidade", Float) = 0.4
        _SunShare ("Sol", Float) = 0.2
        _LampShare ("Luzes", Float) = 0.6
        _Glare ("Claro como a neblina", Float) = 1
        _Vary ("Variacao de tom", Range(0, 1)) = 0
        _NearFade ("Perto", Vector) = (0.6, 1.8, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+60" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "WeatherCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                float4 _Box;
                float4 _NearFade;
                float _Amount;
                float _Fall;
                float _WindShare;
                float _Width;
                float _Length;
                float _Blur;
                float _MinPixels;
                float _Sway;
                float _Round;
                float _Opacity;
                float _SunShare;
                float _LampShare;
                float _Glare;
                float _Vary;
            CBUFFER_END

            struct Attributes
            {
                float3 seed : POSITION;
                float2 corner : TEXCOORD0;
                float4 random : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0;
                float4 random = v.random;
                float show = saturate((_Amount - random.w) * 14.0);
                float3 box = _Box.xyz;
                float pace = lerp(0.82, 1.18, random.x);
                float time = _WxTravel.y;
                float3 moved = float3(_WxTravel.x * _WindShare, -time * _Fall, _WxTravel.z * _WindShare) * pace;
                float3 middle = _WorldSpaceCameraPos.xyz + float3(0.0, _Box.w, 0.0) - UNITY_MATRIX_V[2].xyz * (box * 0.24);
                float3 offset = frac(v.seed + (moved - middle) / box) - 0.5;
                float3 p = middle + offset * box;
                p.xz += float2(sin(time * (0.9 + random.y) + random.z * 40.0), cos(time * (0.7 + random.x) + random.y * 40.0)) * _Sway;
                float3 toEye = _WorldSpaceCameraPos.xyz - p;
                float dist = max(0.001, length(toEye));
                toEye /= dist;
                float edge = 1.0 - smoothstep(0.34, 0.5, max(abs(offset.x), abs(offset.z)));
                show *= edge * smoothstep(_NearFade.x, _NearFade.y, dist);
                if (show > 0.003 && (p.y < WxRoof(p.xz) || WxInCabin(p))) show = 0.0;
                if (show <= 0.003 || WxStudio())
                {
                    o.positionCS = float4(2.0, 2.0, 2.0, 1.0);
                    return o;
                }
                float3 velocity = float3(_WxWind.x * _WindShare, -_Fall, _WxWind.z * _WindShare);
                float speed = max(0.05, length(velocity));
                float3 way = velocity / speed;
                float3 across = way - toEye * dot(way, toEye);
                float share = length(across);
                across = share > 0.02 ? across / share : normalize(cross(toEye, float3(0.71, 0.0, 0.70)) + float3(0.0, 0.0001, 0.0));
                float3 side = cross(across, toEye);
                float size = _Width * lerp(0.65, 1.35, random.z);
                float wide = max(size, WxPixel(dist) * _MinPixels);
                float tall = max(wide, (_Length + speed * _Blur) * lerp(0.7, 1.3, random.y) * share);
                float3 position = p + side * (v.corner.x * wide * 0.5) + across * (v.corner.y * tall * 0.5);
                half3 light = WxLight(p, _SunShare, _LampShare);
                light = max(light, half3(unity_FogColor.rgb) * half(_Glare)) + half3(0.6, 0.74, 1.0) * half(_WxFlash.w * 0.4);
                o.positionCS = TransformWorldToHClip(position);
                light *= half(lerp(1.0 - _Vary, 1.0 + _Vary * 0.6, step(0.45, frac(random.y * 7.31))));
                o.color = half4(light * _Tint.rgb, show * lerp(1.0, size / wide, 0.55) * _Opacity);
                o.uv = v.corner;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half streak = saturate(1.0 - abs(i.uv.x)) * smoothstep(1.0, 0.25, abs(i.uv.y));
                half flake = smoothstep(1.0, 0.35, dot(i.uv, i.uv));
                half alpha = saturate(lerp(streak, flake, half(_Round)) * i.color.a);
                return FxFog(i.color.rgb * alpha, alpha, 0.0, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
