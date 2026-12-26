#ifndef ILHADO_CAVERN_STONE
#define ILHADO_CAVERN_STONE

#include "FxLit.hlsl"
#include "CavernAir.hlsl"

CBUFFER_START(UnityPerMaterial)
    half4 _Moss;
    half4 _Vein;
    half _Layer;
    half _Grain;
    half _Crack;
    half _Rim;
CBUFFER_END

#define CAVERN_HOLES 4
float4 _CavernHoles[CAVERN_HOLES];
float4 _CavernHoleHeat[CAVERN_HOLES];
float4 _CavernHoleCount;

float StoneHole(float3 p, out float heat)
{
    float least = 1000.0;
    heat = 0.0;
    int count = (int)_CavernHoleCount.x;
    [loop] for (int i = 0; i < count; i++)
    {
        float4 hole = _CavernHoles[i];
        if (p.y < hole.y - 60.0 || _CavernHoleHeat[i].x <= 0.0 && hole.w <= 0.01) continue;
        float2 away = p.xz - hole.xz;
        float turn = atan2(away.y, away.x);
        float ragged = (FxNoise(float2(turn * 2.3 + 11.0, i * 7.0)) - 0.5) * 0.5 + (FxNoise(float2(turn * 6.1 + 3.0, i * 3.0)) - 0.5) * 0.24;
        float edge = length(away) - hole.w * (1.0 + ragged);
        float spread = hole.w * 0.45 + _CavernHoleHeat[i].y;
        float crack = smoothstep(0.075, 0.0, abs(FxNoise(p.xz * 0.23 + i * 9.0) * 0.65 + FxNoise(p.xz * 0.71 + 3.0) * 0.35 - 0.5));
        float near = saturate(1.0 - edge / max(spread, 0.1));
        heat = max(heat, _CavernHoleHeat[i].x * near * lerp(crack, 1.0, hole.w > 0.01 ? saturate(1.0 - edge / (hole.w * 0.2 + 1.0)) : 0.0));
        if (hole.w > 0.01) least = min(least, edge);
    }
    return least;
}

struct StoneInput
{
    float4 positionOS : POSITION;
    float4 color : COLOR;
    float4 look : TEXCOORD0;
};

struct StoneVaryings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    float3 away : TEXCOORD1;
    half4 color : TEXCOORD2;
    half4 look : TEXCOORD3;
};

StoneVaryings StoneVert(StoneInput v)
{
    StoneVaryings o;
    o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
    o.away = o.positionWS - _WorldSpaceCameraPos;
    o.positionCS = TransformWorldToHClip(o.positionWS);
    o.color = half4(half3(SRGBToLinear(float3(v.color.rgb))), v.color.a);
    o.look = half4(v.look);
    return o;
}

half3 StoneFace(float3 away)
{
    float3 face = cross(ddy(away), ddx(away));
    face *= rsqrt(max(dot(face, face), 1e-20));
    return half3(dot(face, away) > 0.0 ? -face : face);
}

half StoneLayers(float3 p, out half seam)
{
    float bend = (FxNoise(p.xz * 0.021) - 0.5) * 9.0 + (FxNoise(p.xz * 0.11 + 7.0) - 0.5) * 1.6;
    float height = (p.y + bend) / 2.7;
    float layer = floor(height);
    float inside = height - layer;
    float here = FxHash(float2(layer, 3.0));
    float next = FxHash(float2(layer + 1.0, 3.0));
    float soft = max(0.05, fwidth(height) * 1.2);
    seam = half(1.0 - smoothstep(0.0, soft, min(inside, 1.0 - inside)));
    return half(lerp(here, next, smoothstep(1.0 - soft, 1.0, inside)));
}

half3 StoneWeave(half3 normal)
{
    half3 share = saturate(abs(normal) - 0.28);
    share *= share;
    return share / max(share.x + share.y + share.z, half(1e-4));
}

half StoneSpeck(float3 p, half3 share, float2 scale, float seat)
{
    half sum = 0.0;
    UNITY_BRANCH
    if (share.x > 0.02) sum += share.x * half(FxNoise(p.zy * scale + seat));
    UNITY_BRANCH
    if (share.y > 0.02) sum += share.y * half(FxNoise(p.xz * scale + seat));
    UNITY_BRANCH
    if (share.z > 0.02) sum += share.z * half(FxNoise(p.xy * scale + seat));
    return sum - 0.5;
}

half4 StoneFrag(StoneVaryings i) : SV_Target
{
    float heat = 0.0;
    UNITY_BRANCH
    if (_CavernHoleCount.x > 0.5 && i.positionWS.y > 90.0) clip(StoneHole(i.positionWS, heat));
    half3 normal = StoneFace(i.away);
    float range = length(i.away);
    half close = half(saturate(1.0 - range / 46.0));
    half middle = half(saturate(1.0 - range / 260.0));
    float3 p = i.positionWS;
    half3 rock = i.color.rgb;
    half facet = dot(normal, half3(0.42, 0.55, 0.3));
    half seam;
    half band = StoneLayers(p, seam) - 0.5;
    half upright = saturate(1.0 - abs(normal.y) * 1.25);
    rock *= 1.0 + facet * 0.1 + band * _Layer * upright * i.look.z * lerp(0.55, 1.0, middle) - seam * 0.2 * upright * i.look.z * middle;
    float2 flat = abs(normal.x) > abs(normal.z) ? p.zy : p.xy;
    if (abs(normal.y) > 0.72) flat = p.xz;
    UNITY_BRANCH
    if (middle > 0.01)
    {
        half3 share = StoneWeave(normal);
        half broad = StoneSpeck(p, share, 0.33, 3.0);
        half grain = StoneSpeck(p, share, float2(2.9, 1.5), 5.0);
        half fine = 0.0;
        UNITY_BRANCH
        if (close > 0.01) fine = StoneSpeck(p, share, 9.3, 11.0);
        rock *= 1.0 + _Grain * (broad * 0.42 * middle + grain * 0.3 * middle * middle + fine * 0.24 * close);
    }
    half shade = i.color.a;
    half moss = i.look.x * half(smoothstep(0.52, 0.74, normal.y + (FxNoise(p.xz * 0.6) - 0.5) * 0.4));
    rock = lerp(rock, _Moss.rgb * (0.82 + 0.36 * half(FxNoise(p.xz * 1.7))), moss);
    half3 light = SampleSH(normal) * 1.22;
    Light sun = GetMainLight(TransformWorldToShadowCoord(p, false), true, false);
    half3 toward = half3(CavernSun(p, sun.direction));
    light += sun.color * (sun.shadowAttenuation * saturate(dot(normal, toward)));
    light += half3(CavernShine(p, normal));
    #if defined(_ADDITIONAL_LIGHTS)
    InputData inputData = (InputData)0;
    inputData.positionWS = p;
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
    uint count = GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(count)
        Light lamp = GetAdditionalLight(lightIndex, p, half4(1.0, 1.0, 1.0, 1.0), true);
        light += lamp.color * (lamp.distanceAttenuation * lamp.shadowAttenuation * saturate(dot(normal, lamp.direction)));
    LIGHT_LOOP_END
    #endif
    half3 color = rock * light * (shade * 0.96);
    UNITY_BRANCH
    if (i.look.y > 0.01 && range < 150.0)
    {
        float2 seat = flat * 0.62;
        float2 cell = floor(seat);
        float chance = FxHash(cell + 37.0);
        float2 inside = frac(seat) - 0.5 - (float2(FxHash(cell + 3.0), FxHash(cell + 8.0)) - 0.5) * 0.5;
        float turn = chance * 91.0;
        inside = abs(float2(inside.x * cos(turn) - inside.y * sin(turn), inside.x * sin(turn) + inside.y * cos(turn)));
        half gem = half(step(1.0 - 0.13 * i.look.y, chance) * smoothstep(0.012, -0.012, max(inside.x * 2.1, inside.y * 0.86 + inside.x * 0.9) - lerp(0.08, 0.2, FxHash(cell + 19.0))));
        half beat = half(0.6 + 0.4 * sin(_CavernAirShape.w * 0.7 + chance * 400.0));
        color += _Vein.rgb * i.color.rgb * (gem * beat * half(saturate(2.0 - range / 75.0)) * lerp(2.2, 5.0, half(saturate(dot(normal, -normalize(i.away))))));
    }
    color += FxEmber(half(heat * (0.75 + 0.5 * FxNoise(p.xz * 0.6 + p.y * 0.4))));
    return half4(BlendDistanceFog(color, i.positionCS), 1.0);
}

float3 _LightDirection;
float3 _LightPosition;

float4 StoneShadowVert(StoneInput v) : SV_POSITION
{
    float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
    #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
    float3 direction = normalize(_LightPosition - positionWS);
    #else
    float3 direction = _LightDirection;
    #endif
    return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, direction, direction)));
}

half4 StoneShadowFrag(float4 positionCS : SV_POSITION) : SV_Target
{
    return 0.0;
}

half4 StoneDepthFrag(StoneVaryings i) : SV_Target
{
    float heat;
    if (_CavernHoleCount.x > 0.5 && i.positionWS.y > 90.0) clip(StoneHole(i.positionWS, heat));
    return i.positionCS.z;
}

#endif
