Shader "Ilhado/FxGround"
{
    Properties
    {
        _RevealA ("Terra sob a neve A", Color) = (0.3, 0.32, 0.18, 1)
        _RevealB ("Terra sob a neve B", Color) = (0.28, 0.2, 0.13, 1)
        _Singe ("Capim tostado", Color) = (0.3, 0.2, 0.08, 1)
        _Char ("Carvao", Color) = (0.028, 0.024, 0.022, 1)
        _Ash ("Cinza", Color) = (0.32, 0.31, 0.3, 1)
        _Snow ("Neve", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+300" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Offset -1, -1
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxLit.hlsl"
            #include "BurnMap.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _RevealA;
                half4 _RevealB;
                half4 _Singe;
                half4 _Char;
                half4 _Ash;
                float _Snow;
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
                half3 normalWS : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.positionWS.xz;
                half4 burn = SampleBurn(p);
                half most = max(max(burn.r, burn.b), burn.g);
                clip(most - 0.02);
                float broad = FxNoise(p * 0.9) * 0.6 + FxNoise(p * 2.3 + 7.0) * 0.4;
                float grain = FxNoise(p * 6.1 + 3.0);
                float fine = FxHash(floor(p * 15.0));
                half rough = half(broad * 0.62 + grain * 0.38) - 0.5;
                half charred = smoothstep(0.36, 0.47, burn.r + rough * 0.5);
                half singed = smoothstep(0.08, 0.36, burn.r + rough * 0.36) * step(0.004, burn.r);
                half melted = smoothstep(0.22, 0.34, burn.b + rough * 0.4) * half(_Snow);
                half wet = smoothstep(0.06, 0.24, burn.b + rough * 0.3) * half(_Snow);
                half3 soil = lerp(_RevealA.rgb, _RevealB.rgb, half(smoothstep(0.42, 0.62, broad + (grain - 0.5) * 0.3)));
                soil *= 0.86 + 0.28 * half(fine);
                half3 base = lerp(_Singe.rgb * (0.8 + 0.4 * half(grain)), soil, half(_Snow));
                half cold = 1.0 - saturate(burn.g * 2.0);
                float dusting = FxNoise(p * 8.7 + 21.0) * 0.62 + FxNoise(p * 21.0 + 4.0) * 0.38;
                half ash = half(smoothstep(0.62, 0.86, dusting) * 0.55 + smoothstep(0.3, 0.62, grain * broad) * 0.4) * cold;
                half3 coal = lerp(_Char.rgb * (0.7 + 0.7 * half(grain)), _Ash.rgb, ash * 0.6);
                half3 albedo = lerp(base, coal, charred);
                half cover = lerp(singed * 0.82, max(melted, wet * 0.35), half(_Snow));
                cover = max(cover, charred * 0.995);
                half3 color = FxLit(i.positionWS, normalize(i.normalWS), albedo, i.positionCS) * cover;
                float footprint = saturate((fwidth(p.x) + fwidth(p.y)) * 6.0);
                half ember = 0.0;
                UNITY_BRANCH
                if (burn.g > 0.004)
                {
                    float drift = _Time.y * 0.35;
                    float2 flow = float2(drift, -drift * 1.4);
                    float2 bend = float2(FxNoise(p * 2.1 + 3.0), FxNoise(p * 2.1 + 41.0)) * 0.55;
                    float ridge = 1.0 - abs(FxNoise((p + bend) * 5.7) - 0.5) * 2.0;
                    float broken = smoothstep(0.46, 0.7, FxNoise(p * 7.9 + 13.0));
                    float vein = lerp(smoothstep(0.86, 0.99, ridge) * broken, 0.07, footprint);
                    float grit = FxNoise(p * 17.0 + flow * 0.4) * 0.6 + FxNoise(p * 37.0 + 5.0) * 0.4;
                    float bed = lerp(smoothstep(0.58, 0.82, grit), 0.16, footprint);
                    float2 cell = floor(p * 5.0);
                    float2 seat = float2(FxHash(cell + 3.1), FxHash(cell + 17.7)) * 0.6 + 0.2;
                    float twinkle = step(0.72, FxHash(cell + 7.3)) * (0.35 + 0.65 * FxNoise(float2(FxHash(cell) * 40.0, _Time.y * 2.2)));
                    float spark = lerp(smoothstep(0.17, 0.04, length(frac(p * 5.0) - seat)) * twinkle, 0.03, footprint);
                    float patch = smoothstep(0.38, 0.72, FxNoise(p * 1.25 + flow * 0.6));
                    float pulse = 0.6 + 0.4 * FxNoise(p * 2.6 + flow * 2.0);
                    half rim = charred * (1.0 - smoothstep(0.45, 0.52, burn.r + rough * 0.5));
                    ember = burn.g * charred * half((vein * 0.6 + bed * 0.5 + spark * 0.85) * (0.2 + 0.8 * patch) * pulse);
                    ember = max(ember, burn.g * rim * half(pulse * (0.38 + 0.42 * grain)));
                }
                half3 glow = FxEmber(min(ember, 0.72));
                return FxFog(color, cover, glow, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
