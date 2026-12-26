#ifndef ILHADO_GEODE
#define ILHADO_GEODE

#include "FxLit.hlsl"

half3 GeodeHeat(half3 tone, half power)
{
    half3 hot = lerp(tone, half3(1.0, 0.86, 0.98), saturate(power * 0.24 - 0.12));
    return hot * power;
}

half GeodeGlints(half3 normalWS, half3 viewWS, half3 toSun)
{
    half3 bounce = reflect(-viewWS, normalWS);
    half glint = pow(saturate(dot(bounce, half3(0.36, 0.84, 0.4))), 38.0);
    glint += pow(saturate(dot(bounce, half3(-0.7, 0.5, -0.51))), 46.0) * 0.7;
    glint += pow(saturate(dot(bounce, half3(0.62, 0.12, -0.78))), 60.0) * 0.6;
    glint += pow(saturate(dot(bounce, toSun)), 52.0) * 0.8;
    return glint;
}

half3 GeodeGem(
    float3 positionWS,
    float3 rest,
    half3 normalWS,
    half3 viewWS,
    float4 positionCS,
    half3 tone,
    half power
)
{
    half facing = saturate(dot(normalWS, viewWS));
    float3 inside = rest * 1.15 - float3(viewWS) * 0.85;
    half veil = half(FxNoise3(inside * 1.7 + float3(0.0, _Time.y * 0.22, 0.0)));
    half vein = half(FxNoise3(inside * 4.3 - float3(0.0, _Time.y * 0.35, 0.0)));
    half energy = smoothstep(0.32, 0.86, veil * 0.72 + vein * 0.34);
    half facet = 0.74 + 0.42 * half(FxHash3(floor(float3(normalWS) * 5.0 + 0.5) + floor(rest * 0.55)));
    half depth = lerp(0.42, 1.0, facing * sqrt(facing));
    half rim = pow(1.0 - facing, 3.0);
    half3 lit = FxLit(positionWS, normalWS, tone, positionCS) * (0.5 * facet);
    half3 inner = GeodeHeat(tone, power * (0.34 + 0.95 * energy) * depth * facet);
    half3 edge = lerp(tone, half3(1.0, 0.9, 1.0), 0.55) * (rim * (0.3 + 0.35 * power));
    half glint = GeodeGlints(normalWS, viewWS, GetMainLight().direction) * (0.55 + 0.3 * power);
    return lit + inner + edge + half3(1.0, 0.93, 1.0) * glint;
}

half3 GeodeFog(half3 lit, half3 glow, float4 positionCS)
{
    half clear = FxFogShare(positionCS.w);
    return BlendDistanceFog(lit, positionCS) + glow * lerp(clear, 1.0, 0.3);
}

#endif
