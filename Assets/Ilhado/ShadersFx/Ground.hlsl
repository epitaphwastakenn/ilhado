#ifndef ILHADO_GROUND
#define ILHADO_GROUND

#include "FxLit.hlsl"
#include "CavernGround.hlsl"

TEXTURE2D(_BaseMap);
SAMPLER(sampler_BaseMap);

CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    half4 _BaseColor;
CBUFFER_END

#include "Lume.hlsl"

float4 _GroundLook;

struct GroundInput
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
};

struct GroundVaryings
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    half3 normalWS : TEXCOORD2;
    float3 away : TEXCOORD3;
};

float3 _LightDirection;
float3 _LightPosition;

GroundVaryings GroundVert(GroundInput v)
{
    GroundVaryings o;
    o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
    o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
    o.positionCS = TransformWorldToHClip(o.positionWS);
    o.uv = v.uv;
    o.away = o.positionWS - _WorldSpaceCameraPos;
    return o;
}

void GroundDress(float3 positionWS, inout half3 albedo, inout half3 normal, out half sparkle)
{
    float2 p = positionWS.xz;
    float away = distance(positionWS, _WorldSpaceCameraPos);
    half close = half(saturate(1.0 - away / 34.0));
    half middle = half(saturate(1.0 - away / 130.0));
    half bright = max(albedo.r, max(albedo.g, albedo.b));
    half grass = saturate((albedo.g - max(albedo.r, albedo.b) - 0.01) * 9.0);
    half snow = saturate((min(albedo.r, albedo.b) - 0.42) * 5.0);
    half sand = saturate((albedo.r - albedo.b - 0.1) * 4.0) * (1.0 - grass) * saturate((bright - 0.24) * 5.0);
    half broad = half(FxNoise(p * 0.21 + 3.0) * 0.6 + FxNoise(p * 0.67 + 17.0) * 0.4) - 0.5;
    half grain = half(FxNoise(p * 2.3 + 5.0)) - 0.5;
    half fine = half(FxNoise(p * 8.7 + 11.0)) - 0.5;
    half change = broad * 0.26 * lerp(0.45, 1.0, middle) + grain * 0.15 * middle + fine * 0.14 * close;
    half gain = half(_GroundLook.x) * (1.0 - 0.55 * snow);
    albedo *= 1.0 + change * gain;
    albedo *= lerp(half3(1.0, 1.0, 1.0), lerp(half3(1.12, 1.03, 0.8), half3(0.86, 0.98, 1.02), saturate(broad * 1.7 + 0.5)), grass * half(_GroundLook.y));
    half spots = half(smoothstep(0.58, 0.78, FxNoise(p * 3.4 + 2.0) * 0.72 + FxNoise(p * 9.1 + 29.0) * 0.28)) * close * grass;
    albedo *= 1.0 - spots * 0.1 * gain;
    half flat01 = saturate((normal.y - 0.86) * 9.0);
    half blown = half(smoothstep(0.38, 0.66, FxNoise(p * 0.085 + 31.0))) * sand * flat01 * close * half(_GroundLook.z);
    float bend = FxNoise(p * 0.21 + 7.0) * 8.0 + FxNoise(p * 0.9) * 1.6;
    float phase = p.x * 7.4 + p.y * 3.1 + bend;
    half ridge = half(cos(phase)) * blown;
    normal = normalize(normal + half3(ridge * 0.1, 0.0, ridge * 0.045));
    albedo *= 1.0 + half(sin(phase)) * blown * 0.028;
    sparkle = 0.0;
    UNITY_BRANCH
    if (snow > 0.05 && close > 0.01)
    {
        float2 crystal = floor(p * 26.0);
        float seed = FxHash(crystal);
        float3 ray = normalize(_WorldSpaceCameraPos - positionWS);
        float glint = frac(seed * 71.3 + dot(ray, float3(9.7, 5.3, 8.1)));
        sparkle = half(step(0.955, seed) * smoothstep(0.82, 0.96, glint)) * snow * close * half(_GroundLook.w);
    }
}

half4 GroundFrag(GroundVaryings i) : SV_Target
{
    half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
    half3 normal = normalize(i.normalWS);
    half sparkle = 0.0;
    UNITY_BRANCH
    if (_GroundCave.x > 0.0) CavernGround(i.positionWS, i.away, albedo, normal);
    else if (_GroundLook.x > 0.0) GroundDress(i.positionWS, albedo, normal, sparkle);
    half3 color = FxLit(i.positionWS, normal, albedo, i.positionCS);
    UNITY_BRANCH
    if (_GroundCave.x > 0.0) color += albedo * half3(CavernShine(i.positionWS, normal));
    color += color * (sparkle * 1.6);
    return half4(FxOpaqueFog(color + LumeGround(i.positionWS, normal, albedo), i.positionCS), 1.0);
}

GroundVaryings GroundShadowVert(GroundInput v)
{
    GroundVaryings o;
    o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
    o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
    #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
    float3 direction = normalize(_LightPosition - o.positionWS);
    #else
    float3 direction = _LightDirection;
    #endif
    o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(o.positionWS, o.normalWS, direction)));
    o.uv = v.uv;
    o.away = 0.0;
    return o;
}

half4 GroundShadowFrag(GroundVaryings i) : SV_Target
{
    return 0.0;
}

half4 GroundDepthFrag(GroundVaryings i) : SV_Target
{
    return i.positionCS.z;
}

#endif
