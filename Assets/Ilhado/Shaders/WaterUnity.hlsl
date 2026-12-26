#ifndef ILHADO_WATER_UNITY
#define ILHADO_WATER_UNITY

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/GlobalSamplers.hlsl"

float EnvRawDepth(float2 uv)
{
    return SampleSceneDepth(uv);
}

float EnvEye(float raw)
{
    return LinearEyeDepth(raw, _ZBufferParams);
}

float3 EnvColor(float2 uv)
{
    return SampleSceneColor(uv);
}

float3 EnvPosition(float2 uv, float raw)
{
    return ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP);
}

float2 EnvProject(float3 position, out float eye)
{
    float4 clipPosition = TransformWorldToHClip(position);
    eye = clipPosition.w;
    float2 uv = clipPosition.xy / clipPosition.w * 0.5 + 0.5;
#if UNITY_UV_STARTS_AT_TOP
    uv.y = 1.0 - uv.y;
#endif
    return uv;
}

float3 EnvViewDirection(float3 direction)
{
    return mul((float3x3)UNITY_MATRIX_V, direction);
}

float EnvShadow(float3 position)
{
    if (!MainLightShadowsAvailable()) return 1.0;
    float shadow = SampleMainLightRealtimeShadow(TransformWorldToShadowCoord(position, false), false);
    return lerp(shadow, 1.0, GetMainLightShadowFade(position));
}

float WaterNoise(float2 pixel)
{
    return frac(52.9829189 * frac(dot(pixel, float2(0.06711056, 0.00583715))));
}

void EnvLamps(float3 position, float3 normal, float3 view, float2 uv, float gloss, out float3 soft, out float3 spark)
{
    soft = 0.0;
    spark = 0.0;
#if defined(_ADDITIONAL_LIGHTS)
    InputData inputData = (InputData)0;
    inputData.positionWS = position;
    inputData.normalizedScreenSpaceUV = uv;
    uint lampCount = GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(lampCount)
        Light lamp = GetAdditionalLight(lightIndex, position, half4(1.0, 1.0, 1.0, 1.0), true);
        float3 energy = lamp.color * (lamp.distanceAttenuation * lamp.shadowAttenuation);
        soft += energy * saturate(dot(normal, lamp.direction) * 0.6 + 0.4);
        spark += energy * pow(saturate(dot(normal, normalize(lamp.direction + view))), gloss);
    LIGHT_LOOP_END
#endif
}

#include "../ShadersFx/WeatherRings.hlsl"
#include "WaterMath.hlsl"
#include "WaterSky.hlsl"
#include "../ShadersFx/CavernLake.hlsl"
#include "WaterShade.hlsl"
#include "WaterDepths.hlsl"

#endif
