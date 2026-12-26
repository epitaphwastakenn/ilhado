#ifndef ILHADO_CAVERN_GROUND
#define ILHADO_CAVERN_GROUND

#include "CavernAir.hlsl"

float4 _GroundCave;

float2 CaveSlabs(float2 p, out float2 heart)
{
    float2 cell = floor(p);
    float2 f = p - cell;
    float near = 8.0;
    float next = 8.0;
    heart = 0.0;
    for (int j = -1; j <= 1; j++)
    {
        for (int i = -1; i <= 1; i++)
        {
            float2 seat = float2(i, j);
            float2 id = cell + seat;
            float2 away = seat + float2(FxHash(id), FxHash(id + 71.7)) * 0.86 + 0.07 - f;
            float gap = max(abs(away.x), abs(away.y)) * 0.55 + (abs(away.x) + abs(away.y)) * 0.45;
            if (gap < near)
            {
                next = near;
                near = gap;
                heart = id;
            }
            else if (gap < next) next = gap;
        }
    }
    return float2(near, next - near);
}

void CavernGround(float3 positionWS, float3 away, inout half3 albedo, inout half3 normal)
{
    float range = length(away);
    float2 p = positionWS.xz;
    half close = half(saturate(1.0 - range / 42.0));
    half middle = half(saturate(1.0 - range / 190.0));
    float3 face = cross(ddy(away), ddx(away));
    face *= rsqrt(max(dot(face, face), 1e-20));
    if (dot(face, away) > 0.0) face = -face;
    normal = normalize(lerp(normal, half3(face), half(_GroundCave.y)));
    half3 soft = sqrt(max(albedo, 0.0001));
    half green = saturate((soft.g - soft.r) / max(soft.r, max(soft.g, soft.b)) * 2.7 - 0.36);
    float broad = FxNoise(p * 0.37 + 3.0);
    float fine = FxNoise(p * 1.55 + 9.0);
    float grain = FxNoise(p * 5.1 + 1.0);
    half rough = half(broad * 0.5 + fine * 0.32 + grain * 0.18) - 0.5;
    half edge = lerp(0.36, 0.05, middle);
    half steep = saturate((0.86 - normal.y) * 5.0);
    half moss = smoothstep(0.5 - edge, 0.5 + edge, green + rough * 1.05 - steep * 0.55);
    half3 bare = half3(soft.r, lerp(soft.r * 1.17, soft.g, 0.2), lerp(soft.r * 1.42, soft.b, 0.3));
    half3 rock = lerp(albedo, bare * bare, green);
    float wide = FxNoise(p * 0.021 + 41.0) * 0.65 + FxNoise(p * 0.067 + 5.0) * 0.35;
    half3 lush = half3(soft.g * 0.5, soft.g, soft.g * 0.84);
    lush = lerp(lush * lush * 0.8, albedo, green);
    lush = lerp(lush * half3(0.62, 0.7, 0.86), lush * half3(1.25, 1.06, 0.8), half(smoothstep(0.3, 0.72, wide)));
    rock *= half(0.74 + 0.52 * wide);
    UNITY_BRANCH
    if (middle > 0.02)
    {
        float2 heart;
        float2 warp = float2(fine, broad) * 0.5;
        float2 slab = CaveSlabs(p * 0.62 + warp, heart);
        half tone = half(FxHash(heart + 5.0)) - 0.5;
        half crack = half(1.0 - smoothstep(0.0, 0.055 + range * 0.0016, slab.y));
        rock *= 1.0 + (tone * 0.42 + rough * 0.4) * middle;
        rock *= 1.0 - crack * 0.42 * middle;
        half2 tilt = half2(FxHash(heart + 11.0), FxHash(heart + 23.0)) - 0.5;
        normal = normalize(normal + half3(tilt.x, 0.0, tilt.y) * (0.34 * middle * (1.0 - moss)));
        half tuft = half(FxNoise(p * 3.3 + 17.0) * 0.6 + FxNoise(p * 8.9 + 4.0) * 0.4);
        half tip = half(smoothstep(0.54, 0.74, tuft));
        lush *= 1.0 + ((tuft - 0.5) * 0.9 + tip * 0.3) * close + rough * 0.8 * middle;
    }
    albedo = lerp(rock, lush, moss) * half(_GroundCave.z);
}

#endif
