#ifndef ILHADO_FX_LIT
#define ILHADO_FX_LIT

#include "FxCommon.hlsl"

half3 FxLit(float3 positionWS, half3 normalWS, half3 albedo, float4 positionCS)
{
    half3 light = SampleSH(normalWS);
    Light sun = GetMainLight(TransformWorldToShadowCoord(positionWS, false), true, false);
    light += sun.color * (sun.distanceAttenuation * sun.shadowAttenuation * saturate(dot(normalWS, sun.direction)));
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
    return albedo * light * 0.96;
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
