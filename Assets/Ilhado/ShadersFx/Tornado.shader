Shader "Ilhado/Tornado"
{
    Properties
    {
        _SunShare ("Sol", Float) = 1.7
        _SkyShare ("Ceu", Float) = 1.05
        _Haze ("Neblina", Range(0, 1)) = 0.17
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-60" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "WeatherCommon.hlsl"

            TEXTURE2D(_WxPuffs);

            #define TN_STEPS 64
            #define TN_PUFFS(uv, lod) SAMPLE_TEXTURE2D_LOD(_WxPuffs, sampler_TrilinearRepeat, uv, lod)
            #define TN_NOISE(uv, lod) SAMPLE_TEXTURE2D_LOD(_WxNoise, sampler_TrilinearRepeat, uv, lod)

            #include "Tornado.hlsl"
            #include "TornadoMarch.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _SunShare;
                float _SkyShare;
                float _Haze;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = WxScreen(positionOS.xy * 2.0 - 1.0, UNITY_NEAR_CLIP_VALUE);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.positionCS);
                float raw = SampleSceneDepth(uv);
                float3 ray = WxRay(uv);
                float3 eye = _WorldSpaceCameraPos.xyz;
                float limit = WxFar(raw) ? 9000.0 : distance(ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP), eye);
                Light lamp = GetMainLight();
                float3 sun = lamp.color * _SunShare;
                float3 sky = max(SampleSH(half3(0.0, 1.0, 0.0)), 0.0) * _SkyShare + WxSpark(ray) * 0.9;
                float middle;
                float4 body = TnMarch(eye, ray, limit, WxDither(i.positionCS.xy), WxPixel(1.0), lerp(1.7, 1.0, saturate(_WxLens.z * 2.0 - 1.0)), lamp.direction, sun, sky, middle);
                clip(body.a - 0.003);
                float clear = FxFogShare(middle * _Haze);
                return half4(lerp(unity_FogColor.rgb * body.a, body.rgb, clear), body.a);
            }
            ENDHLSL
        }
    }
}
