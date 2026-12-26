#ifndef ILHADO_LUME_JELLY
#define ILHADO_LUME_JELLY

#include "FxLit.hlsl"

float LumeSquare(float x)
{
    return x * x;
}

half3 LumeNormal(float3 positionWS, half3 view)
{
    half3 normal = half3(normalize(cross(ddy(positionWS), ddx(positionWS)) + float3(0.0, 0.000001, 0.0)));
    return dot(normal, view) < 0.0 ? -normal : normal;
}

half3 LumeFury(half3 tint, half fury)
{
    half pale = min(tint.r, min(tint.g, tint.b));
    half3 hot = half3(0.35 * tint.b + 0.75 * tint.g + 0.3 * tint.r, 0.5 * tint.r + 0.1 * tint.g, 0.55 * tint.b + 0.1 * tint.g);
    hot = lerp(hot, half3(1.15, 0.76, 0.5), pale * pale);
    return lerp(tint, hot, fury * 0.88);
}

half LumePale(half3 tint, half hot)
{
    half pale = min(tint.r, min(tint.g, tint.b));
    return 1.0 + hot * pale * pale;
}

half3 LumeAir(half3 normal)
{
    Light sun = GetMainLight();
    half wrap = saturate(dot(normal, sun.direction) * 0.5 + 0.5);
    return max(half3(0.0, 0.0, 0.0), SampleSH(normal)) + sun.color * (wrap * wrap * 0.75);
}

half LumeGlint(half3 normal, half3 view)
{
    half3 bounce = reflect(-view, normal);
    half key = saturate(dot(bounce, half3(0.36, 0.86, 0.36)));
    half side = saturate(dot(bounce, half3(-0.62, 0.46, -0.64)));
    return pow(key, 60.0) + 0.4 * pow(side, 34.0);
}

half LumeThrough(float3 positionWS, half3 view, float3 heart, half reach)
{
    float3 way = heart - positionWS;
    float along = max(0.0, -dot(way, view));
    float3 miss = way + view * along;
    return half(exp(-dot(miss, miss) / max(0.01, reach * reach)));
}

half LumeVeilNoise(float3 positionOS, float size)
{
    return half(FxNoise3(positionOS * size) * 0.7 + FxNoise3(positionOS * size * 2.7 + 9.0) * 0.3);
}

#endif
