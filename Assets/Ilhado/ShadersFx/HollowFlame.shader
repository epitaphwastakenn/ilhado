Shader "Ilhado/HollowFlame"
{
    Properties
    {
        [HDR] _Outer ("Borda", Color) = (0.02, 0.16, 0.85, 1)
        [HDR] _Body ("Corpo", Color) = (0.07, 0.78, 1.3, 1)
        [HDR] _Core ("Miolo", Color) = (1.05, 2.0, 2.2, 1)
        [HDR] _WarmOuter ("Borda quente", Color) = (1.0, 0.16, 0.02, 1)
        [HDR] _WarmBody ("Corpo quente", Color) = (1.6, 0.62, 0.1, 1)
        [HDR] _WarmCore ("Miolo quente", Color) = (2.4, 1.75, 0.8, 1)
        _Speed ("Velocidade", Float) = 1.7
        _Sway ("Balanco", Float) = 0.17
        _Flicker ("Tremor", Float) = 0.13
        _Upright ("Sobe para o ceu", Range(0, 1)) = 0.8
        _Grain ("Desenho", Float) = 1.25
        _Ragged ("Recorte", Float) = 1.25
        _Cover ("Cobertura", Range(0, 1)) = 0.78
        _Power ("Forca", Float) = 1
        _Warm ("Quente", Range(0, 1)) = 0
        _Lean ("Inclinacao", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+12" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Outer;
                float4 _Body;
                float4 _Core;
                float4 _WarmOuter;
                float4 _WarmBody;
                float4 _WarmCore;
                float4 _Lean;
                float _Speed;
                float _Sway;
                float _Flicker;
                float _Upright;
                float _Grain;
                float _Ragged;
                float _Cover;
                float _Power;
                float _Warm;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 shape : TEXCOORD0;
                float4 anchor : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 grain : TEXCOORD2;
                float2 height : TEXCOORD3;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 root = TransformObjectToWorld(v.anchor.xyz);
                float3 shape = v.positionOS.xyz - v.anchor.xyz;
                float size = length(TransformObjectToWorldDir(float3(1.0, 0.0, 0.0), false));
                float h = v.shape.y;
                float reach = v.shape.z * size;
                float seed = v.anchor.w;
                float power = max(0.0, _Power);
                float small = saturate(power);
                float big = max(0.0, power - 1.0);
                float time = _Time.y;
                float beat = 1.0 + _Flicker * 2.0 * (FxNoise(float2(time * 5.3 + seed * 13.0, seed * 3.0)) - 0.5);
                float3 own = TransformObjectToWorldDir(float3(0.0, 1.0, 0.0));
                float3 up = normalize(lerp(own, float3(0.0, 1.0, 0.0), _Upright) + float3(0.0, 0.001, 0.0));
                float3 side = normalize(cross(up, float3(0.23, 0.1, 0.97)));
                float3 ahead = cross(side, up);
                float2 sway = float2(FxNoise(float2(h * 2.1 - time * _Speed, seed * 7.1)), FxNoise(float2(h * 2.1 - time * _Speed + 31.7, seed * 3.3))) - 0.5;
                sway *= 2.0 * _Sway * reach * h * (1.0 + 0.5 * big);
                float pinch = 1.0 + 0.7 * h * (FxNoise(float2(h * 3.2 - time * _Speed * 1.7, seed * 5.7)) - 0.5);
                float girth = size * small * (1.0 + 0.22 * big) * pinch;
                float rise = h * reach * small * (0.55 + 0.45 * small + 0.42 * big) * beat;
                float3 positionWS = root + up * rise + side * (shape.x * girth + sway.x * small) + ahead * (shape.z * girth + sway.y * small) + _Lean.xyz * (h * h * reach);
                o.positionCS = TransformWorldToHClip(positionWS);
                o.positionWS = positionWS;
                o.normalWS = side * v.normalOS.x + ahead * v.normalOS.z + up * v.normalOS.y;
                float3 grain = float3(shape.x, shape.y * 0.55, shape.z) * (_Grain / max(0.05, v.shape.w)) * 0.5;
                grain.y -= time * _Speed * 1.35;
                o.grain = float4(grain + seed * 4.7, seed);
                o.height = float2(h, power);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 view = normalize(_WorldSpaceCameraPos - i.positionWS);
                float facing = saturate(dot(normalize(i.normalWS), view));
                float h = i.height.x;
                float noise = FxNoise3(i.grain.xyz) * 0.65 + FxNoise3(i.grain.xyz * 2.3 + 7.1) * 0.35;
                float wild = (noise - 0.5) * _Ragged;
                float heat = facing * (1.0 - 0.42 * h) + wild * (0.22 + h);
                float blur = max(0.02, fwidth(heat));
                float edge = smoothstep(0.2 - blur, 0.2 + blur, heat);
                float body = smoothstep(0.55 - blur, 0.55 + blur, heat);
                float hot = facing * (1.02 - 1.15 * h) + wild * 0.55 + 0.2 * saturate(i.height.y - 1.0);
                float core = smoothstep(0.72 - blur, 0.72 + blur, hot) * smoothstep(0.03, 0.12, h);
                float3 cold = lerp(lerp(_Outer.rgb, _Body.rgb, body), _Core.rgb, core);
                float3 warm = lerp(lerp(_WarmOuter.rgb, _WarmBody.rgb, body), _WarmCore.rgb, core);
                float3 color = lerp(cold, warm, _Warm) * (0.5 + 0.5 * smoothstep(0.0, 0.24, h)) * (0.75 + 0.35 * saturate(i.height.y) + 0.25 * saturate(i.height.y - 1.0));
                half fade = half(edge * smoothstep(0.0, 0.05, h) * saturate(i.height.y * 8.0));
                half cover = fade * half(lerp(_Cover, 1.0, core));
                return FxFog(half3(0.0, 0.0, 0.0), cover, half3(color) * fade, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
