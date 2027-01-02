#ifndef ILHADO_FX_LIT
#define ILHADO_FX_LIT

#include "FxCommon.hlsl"
#include "FarLight.hlsl"

float4 _SkyMood;
float4 _LeafLook;

half FxThrough(float3 positionWS, half3 normalWS, half3 toSun, half leaf, half near)
{
    float3 path = positionWS - _WorldSpaceCameraPos;
    float away = length(path);
    half3 ray = half3(path / max(away, 0.0001));
    half behind = saturate(dot(ray, toSun));
    half open = near;
    UNITY_BRANCH
    if (away < 14.0) open = lerp(SampleMainLightRealtimeShadow(TransformWorldToShadowCoord(positionWS + float3(toSun) * _LeafLook.z, false), false), near, smoothstep(10.0, 14.0, away));
    return leaf * open * (half(_LeafLook.x) * saturate(0.35 - dot(normalWS, toSun)) + half(_LeafLook.y) * behind * behind * behind);
}

half3 FxLitLeaf(float3 positionWS, half3 normalWS, half3 albedo, float4 positionCS, half leaf)
{
    half3 light = SampleSH(normalWS);
    Light sun = GetMainLight();
    sun.shadowAttenuation = SunShade(positionWS);
    light += sun.color * (sun.distanceAttenuation * sun.shadowAttenuation * saturate(dot(normalWS, sun.direction)));
    UNITY_BRANCH
    if (leaf > 0.01 && _SkyMood.w > 1.5) light += sun.color * half3(1.0, 0.94, 0.5) * FxThrough(positionWS, normalWS, sun.direction, leaf, sun.shadowAttenuation);
    #if defined(_ADDITIONAL_LIGHTS)
    InputData inputData = (InputData)0;
    inputData.positionWS = positionWS;
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(positionCS);
    uint count = GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(count)
        Light lamp = GetAdditionalLight(lightIndex, positionWS, half4(1.0, 1.0, 1.0, 1.0), true);
        light += lamp.color * (lamp.distanceAttenuation * lamp.shadowAttenuation * saturate(dot(normalWS, lamp.direction)));
    LIGHT_LOOP_END
    #endif
    light += LampFar(positionWS, normalWS);
    return albedo * light * 0.96;
}

half3 FxLit(float3 positionWS, half3 normalWS, half3 albedo, float4 positionCS)
{
    return FxLitLeaf(positionWS, normalWS, albedo, positionCS, 0.0);
}

half3 FxOpaqueFog(half3 color, float4 positionCS)
{
    return BlendDistanceFog(color, positionCS);
}

half3 FxEmber(half heat)
{
    half value = saturate(heat);
    return half3(1.0, 0.22 + 0.5 * value * value, 0.02 + 0.25 * value * value * value) * (value * value * 5.5);
}

#endif
