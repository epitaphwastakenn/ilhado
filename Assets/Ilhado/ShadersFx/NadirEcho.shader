Shader "Ilhado/NadirEcho"
{
    Properties
    {
        [MainTexture] _BaseMap ("Aparencia copiada", 2D) = "white" {}
        _Crust ("Casca", Color) = (0.018, 0.01, 0.016, 1)
        _Blood ("Meio", Color) = (0.17, 0.008, 0.018, 1)
        [HDR] _Hot ("Aceso", Color) = (3.4, 0.2, 0.26, 1)
        [HDR] _Rim ("Contorno", Color) = (2.2, 0.07, 0.12, 1)
        _Cracks ("Rachaduras", Float) = 26
        _Power ("Forca", Float) = 1
        _Tear ("Desfeito", Range(0, 1)) = 0
        _Glitch ("Falha", Range(0, 1)) = 0.12
        _Flash ("Clarao", Range(0, 1)) = 0
        _Smear ("Arrasto", Vector) = (0, 0, 0, 0)
        _Seed ("Semente", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest+10" "RenderPipeline" = "UniversalPipeline" "DisableBatching" = "True" }

        HLSLINCLUDE
        #pragma target 3.5
        #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
        #include "FxCommon.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            float4 _Crust;
            float4 _Blood;
            float4 _Hot;
            float4 _Rim;
            float4 _Smear;
            float _Cracks;
            float _Power;
            float _Tear;
            float _Glitch;
            float _Flash;
            float _Seed;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            float3 normalWS : TEXCOORD1;
            float2 uv : TEXCOORD2;
            float drag : TEXCOORD3;
        };

        Varyings Vert(Attributes v)
        {
            Varyings o;
            float3 world = TransformObjectToWorld(v.positionOS.xyz);
            float3 normal = TransformObjectToWorldNormal(v.normalOS);
            float reach = length(_Smear.xyz);
            float3 back = _Smear.xyz / max(0.0001, reach);
            float cell = FxHash3(floor(v.positionOS.xyz * 9.0) + _Seed);
            float lag = saturate(dot(normal, back) * 1.4) * cell * cell;
            world += _Smear.xyz * lag;
            float beat = floor(_Time.y * 13.0);
            float band = floor(world.y * 7.0 + _Seed);
            float slip = FxHash(float2(band, beat));
            float jump = step(1.0 - _Glitch * 0.6 - _Tear * 0.5, slip);
            float3 aside = normalize(cross(float3(0.0, 1.0, 0.0), _WorldSpaceCameraPos - world + 0.0001));
            world += aside * (jump * (FxHash(float2(band + 7.1, beat)) - 0.5) * (0.16 + _Tear * 0.7));
            world += normal * (_Tear * _Tear * 0.09 * (cell - 0.2));
            o.positionWS = world;
            o.positionCS = TransformWorldToHClip(world);
            o.normalWS = normal;
            o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
            o.drag = max(lag, jump * 0.45);
            return o;
        }

        float Hold(Varyings i)
        {
            float slab = FxHash(float2(floor(i.positionWS.y * 26.0 + _Seed), floor(_Time.y * 9.0)));
            float dust = FxNoise3(i.positionWS * 17.0 + _Seed);
            return lerp(dust, slab, 0.45) + 0.02 - _Tear * 1.08;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            half4 Frag(Varyings i) : SV_Target
            {
                float hold = Hold(i);
                clip(hold);
                float3 normal = normalize(i.normalWS);
                float3 view = normalize(_WorldSpaceCameraPos - i.positionWS);
                float facing = saturate(dot(normal, view));
                float3 copy = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                float dark = 1.0 - dot(copy, float3(0.3, 0.55, 0.15));
                float3 color = lerp(_Crust.rgb, _Blood.rgb, smoothstep(0.35, 0.95, dark));
                color += _Hot.rgb * (0.1 * smoothstep(0.95, 0.995, dark));
                color *= 0.45 + 0.55 * saturate(normal.y * 0.5 + 0.6);
                float vein = FxNoise(i.uv * _Cracks + _Seed);
                float fine = FxNoise(i.uv * _Cracks * 2.3 - _Seed);
                float crack = pow(saturate(1.0 - abs(vein - 0.5) * 9.0), 2.0) * step(0.42, fine);
                float beat = 0.72 + 0.28 * sin(_Time.y * 3.1 + i.positionWS.y * 4.0);
                color += _Hot.rgb * (crack * beat * _Power * 0.6);
                float rim = pow(1.0 - facing, 3.8);
                color += _Rim.rgb * (rim * (0.2 + 0.55 * _Power));
                color += _Rim.rgb * (i.drag * 0.32 * _Power);
                color *= 0.88 + 0.12 * sin(i.positionWS.y * 150.0 - _Time.y * 9.0);
                float edge = saturate(1.0 - hold * 9.0) * saturate(_Tear * 6.0);
                color = lerp(color, _Hot.rgb * 1.5, edge);
                color = lerp(color, _Hot.rgb * 1.8, _Flash * 0.75);
                half clear = lerp(1.0, FxFogShare(i.positionCS.w), 0.55);
                return half4(lerp(unity_FogColor.rgb, color, clear), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            half4 Frag(Varyings i) : SV_Target
            {
                clip(Hold(i));
                return i.positionCS.z;
            }
            ENDHLSL
        }
    }
}
