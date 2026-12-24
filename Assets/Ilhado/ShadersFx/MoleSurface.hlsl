#ifndef ILHADO_MOLE_SURFACE
#define ILHADO_MOLE_SURFACE

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"
#include "MoleHole.hlsl"

struct MoleInput
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    half4 color : COLOR;
    float2 uv : TEXCOORD0;
};

struct MoleVaryings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    float3 positionOS : TEXCOORD1;
    half3 normalWS : TEXCOORD2;
    half4 color : TEXCOORD3;
    float2 uv : TEXCOORD4;
};

float MoleHash(float3 p)
{
    p = frac(p * 0.1031);
    p += dot(p, p.zyx + 31.32);
    return frac((p.x + p.y) * p.z);
}

float3 MoleHash3(float3 p) { return float3(MoleHash(p), MoleHash(p + 19.7), MoleHash(p + 47.3)); }

float MoleNoise(float3 p)
{
    float3 cell = floor(p);
    float3 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = lerp(MoleHash(cell), MoleHash(cell + float3(1.0, 0.0, 0.0)), f.x);
    float b = lerp(MoleHash(cell + float3(0.0, 1.0, 0.0)), MoleHash(cell + float3(1.0, 1.0, 0.0)), f.x);
    float c = lerp(MoleHash(cell + float3(0.0, 0.0, 1.0)), MoleHash(cell + float3(1.0, 0.0, 1.0)), f.x);
    float d = lerp(MoleHash(cell + float3(0.0, 1.0, 1.0)), MoleHash(cell + float3(1.0, 1.0, 1.0)), f.x);
    return lerp(lerp(a, b, f.y), lerp(c, d, f.y), f.z);
}

float MoleCells(float3 p, out float tone, out float other)
{
    int3 base = int3(floor(p - 0.5));
    float near = 100.0;
    float next = 100.0;
    float3 first = 0.0;
    float3 second = 0.0;
    float3 firstSpot = 0.0;
    float3 secondSpot = 1.0;
    [unroll] for (int k = 0; k < 8; k++)
    {
        float3 cell = float3(base + int3(k & 1, (k >> 1) & 1, k >> 2));
        float3 spot = cell + 0.2 + 0.6 * MoleHash3(cell);
        float3 away = p - spot;
        float squared = dot(away, away);
        if (squared < near)
        {
            next = near;
            second = first;
            secondSpot = firstSpot;
            near = squared;
            first = cell;
            firstSpot = spot;
        }
        else if (squared < next)
        {
            next = squared;
            second = cell;
            secondSpot = spot;
        }
    }
    tone = MoleHash(first + second + 3.1);
    other = MoleHash(first * second * 0.37 + first + second + 9.0);
    float3 way = secondSpot - firstSpot;
    return abs(dot((firstSpot + secondSpot) * 0.5 - p, way)) / max(0.001, length(way)) * 2.0;
}

MoleVaryings MoleVert(MoleInput v)
{
    MoleVaryings o;
    o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
    o.positionOS = v.positionOS.xyz;
    o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
    o.positionCS = TransformWorldToHClip(o.positionWS);
    o.color = v.color;
    o.uv = v.uv;
    return o;
}

half3 MoleLit(MoleVaryings i, half3 normalWS, half3 albedo, half metal, half smooth, half occlusion, half3 ambient)
{
    InputData inputData = (InputData)0;
    inputData.positionWS = i.positionWS;
    inputData.positionCS = i.positionCS;
    inputData.normalWS = normalWS;
    inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.positionWS);
    inputData.shadowCoord = MainLightShadowsAvailable() ? TransformWorldToShadowCoord(i.positionWS, false) : float4(0.0, 0.0, 0.0, 0.0);
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
    inputData.shadowMask = half4(1.0, 1.0, 1.0, 1.0);
    inputData.preExposureMultiplier = GetPreExposureMultiplier();
    inputData.bakedGI = ambient;
    SurfaceData surface = (SurfaceData)0;
    surface.albedo = albedo;
    surface.metallic = metal;
    surface.smoothness = smooth;
    surface.occlusion = occlusion;
    surface.alpha = 1.0;
    return UniversalFragmentPBR(inputData, surface, false, false, false, false, true, false, false).rgb;
}

float3 _LightDirection;
float3 _LightPosition;

float4 MoleShadowVert(MoleInput v) : SV_POSITION
{
    float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
    float3 normalWS = TransformObjectToWorldNormal(v.normalOS);
    #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
    float3 direction = normalize(_LightPosition - positionWS);
    #else
    float3 direction = _LightDirection;
    #endif
    return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, direction)));
}

half4 MoleShadowFrag() : SV_Target { return 0.0; }

half4 MoleDepthFrag(MoleVaryings i) : SV_Target { return i.positionCS.z; }

half4 MoleNormalsFrag(MoleVaryings i) : SV_Target { return half4(half3(PackNormalWSToTexture(normalize(i.normalWS))), 0.0); }

#endif
