#ifndef ILHADO_CAVE
#define ILHADO_CAVE

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"
#include "MoleHole.hlsl"

TEXTURE3D(_CellMap);

CBUFFER_START(UnityPerMaterial)
    float4 _CellOrigin;
    float4 _CellCount;
    half4 _LayerLight;
    half4 _LayerDark;
    half4 _Dust;
    float _LayerSize;
    half _LayerSeam;
    float _FacetSize;
    float _FacetBevel;
    half _FacetFlat;
    half _FacetTilt;
    half _FacetTone;
    half _FacetEdge;
    half _FacetShade;
    half _DustLevel;
    half _DustSoft;
    half _MaskSoft;
    half _MaskRough;
CBUFFER_END

half4 _CaveAmbient;

struct CaveInput
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    half4 color : COLOR;
    float4 light : TEXCOORD0;
    float4 earth : TEXCOORD1;
    float2 dust : TEXCOORD2;
};

struct CaveVaryings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    half3 normalWS : TEXCOORD1;
    half4 color : TEXCOORD2;
    half4 light : TEXCOORD3;
    half4 earth : TEXCOORD4;
    half2 dust : TEXCOORD5;
};

float3 CaveRoll(int3 cell)
{
    uint h = uint(cell.x) * 0x85EBCA77u ^ uint(cell.y) * 0x9E3779B1u ^ uint(cell.z) * 0xC2B2AE3Du;
    h ^= h >> 15;
    h *= 0x2C1B3C6Du;
    h ^= h >> 12;
    h *= 0x297A2D39u;
    h ^= h >> 15;
    return float3(h & 1023u, (h >> 10) & 1023u, (h >> 20) & 1023u) / 1023.0;
}

float CaveNoise(float2 p)
{
    int2 cell = int2(floor(p));
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = CaveRoll(int3(cell, 3)).x;
    float b = CaveRoll(int3(cell + int2(1, 0), 3)).x;
    float c = CaveRoll(int3(cell + int2(0, 1), 3)).x;
    float d = CaveRoll(int3(cell + int2(1, 1), 3)).x;
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

half3 CavePlane(int3 cell, half3 smoothWS, float3 roll)
{
    half3 plane = smoothWS;
    int3 at = cell - int3(_CellOrigin.xyz);
    if (_CellCount.w > 0.5 && all(at >= 0) && all(at < int3(_CellCount.xyz)))
    {
        half4 texel = half4(LOAD_TEXTURE3D(_CellMap, at));
        if (texel.a > 0.5)
        {
            half3 mean = normalize(texel.rgb * 2.0 - 1.0);
            plane = lerp(smoothWS, mean, _FacetFlat * saturate(dot(mean, smoothWS) * 2.0 - 0.5));
        }
    }
    half3 tilt = half3(roll * 2.0 - 1.0);
    tilt -= plane * dot(tilt, plane);
    return normalize(plane + tilt * _FacetTilt);
}

half CaveFacet(float3 positionWS, half strength, half3 smoothWS, out half3 facetWS, inout half3 albedo)
{
    float3 p = positionWS / _FacetSize;
    int3 base = int3(floor(p - 0.5));
    int3 first = base;
    int3 second = base;
    float near = 100.0;
    float next = 100.0;
    [unroll] for (int k = 0; k < 8; k++)
    {
        int3 cell = base + int3(k & 1, (k >> 1) & 1, k >> 2);
        float3 away = p - (float3(cell) + 0.22 + 0.56 * CaveRoll(cell));
        float squared = dot(away, away);
        if (squared < near)
        {
            next = near;
            second = first;
            near = squared;
            first = cell;
        }
        else if (squared < next)
        {
            next = squared;
            second = cell;
        }
    }
    float edge = sqrt(next) - sqrt(near);
    float width = max(_FacetBevel, fwidth(edge) * 1.5);
    half inner = half(smoothstep(0.0, width, edge));
    float3 rollA = CaveRoll(first + 17);
    float3 rollB = CaveRoll(second + 17);
    half3 planeA = CavePlane(first, smoothWS, rollA);
    half3 planeB = CavePlane(second, smoothWS, rollB);
    half amount = saturate(strength);
    facetWS = normalize(lerp(smoothWS, lerp(planeA + planeB, planeA * 2.0, inner) * 0.5, amount));
    half tone = half(lerp((rollA.y + rollB.y) * 0.5, rollA.y, inner)) - 0.5;
    half seam = half(1.0 - smoothstep(0.0, width * 2.2, edge));
    half crack = seam * half(step(0.62, CaveRoll(first + second).z));
    albedo *= 1.0 + strength * (tone * _FacetTone + (1.0 - inner) * _FacetEdge - crack * _FacetShade);
    return half(lerp((rollA.x + rollB.x) * 0.5, rollA.x, inner));
}

half3 CaveLayers(float3 positionWS)
{
    float wobble = (CaveNoise(positionWS.xz * 0.11) - 0.5) * 2.6 + (CaveNoise(positionWS.xz * 0.47 + 9.0) - 0.5) * 0.5;
    float height = (positionWS.y + wobble) / _LayerSize;
    int index = int(floor(height));
    float inside = frac(height);
    float here = CaveRoll(int3(index, 7, 1)).x;
    float above = CaveRoll(int3(index + 1, 7, 1)).x;
    float soft = max(0.1, fwidth(height) * 1.5);
    half band = half(lerp(here, above, smoothstep(1.0 - soft, 1.0, inside)));
    half seam = half(1.0 - smoothstep(0.0, soft * 0.7, abs(inside - (1.0 - soft * 0.5))));
    return lerp(_LayerDark.rgb, _LayerLight.rgb, band) * (1.0 - seam * _LayerSeam);
}

CaveVaryings CaveVert(CaveInput v)
{
    CaveVaryings o;
    o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
    o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
    o.positionCS = TransformWorldToHClip(o.positionWS);
    o.color = half4(half3(SRGBToLinear(float3(v.color.rgb))), v.color.a);
    o.light = half4(v.light);
    o.earth = half4(half3(SRGBToLinear(v.earth.rgb)), half(v.earth.w));
    o.dust = half2(v.dust);
    return o;
}

half4 CaveFrag(CaveVaryings i) : SV_Target
{
    half molten = 0.0;
    half scald = 1.0;
    UNITY_BRANCH
    if (_MoleHoleCount > 0.5)
    {
        float heat;
        float hole = MoleHole(i.positionWS, heat);
        clip(hole);
        molten = half(heat);
        scald = half(lerp(0.42, 1.0, saturate(hole * 1.1 + 0.05)));
    }
    half3 smoothWS = normalize(i.normalWS);
    half3 facetWS = smoothWS;
    half3 rock = i.color.rgb;
    half roll = 0.5;
    UNITY_BRANCH
    if (i.light.z > 0.01) roll = CaveFacet(i.positionWS, i.light.z, smoothWS, facetWS, rock);
    UNITY_BRANCH
    if (i.light.w > 0.01) rock *= lerp(half3(1.0, 1.0, 1.0), CaveLayers(i.positionWS), saturate(i.light.w));
    half dust = smoothstep(_DustLevel - _DustSoft, _DustLevel + _DustSoft, facetWS.y + (roll - 0.5) * 0.2) * saturate(i.dust.x);
    rock = lerp(rock, _Dust.rgb * (0.94 + 0.12 * roll), dust);
    half mask = saturate(i.earth.w);
    half ragged = mask + (roll - 0.5) * _MaskRough * 4.0 * mask * (1.0 - mask);
    half stone = mask > 0.995 ? half(1.0) : smoothstep(0.5 - _MaskSoft, 0.5 + _MaskSoft, ragged);
    stone = lerp(stone, mask, saturate(i.dust.y));
    half3 sunWS = half3(_MainLightPosition.xyz);
    half lit = dot(facetWS, sunWS);
    half cap = max(dot(smoothWS, sunWS), half(0.0)) * 2.5 + 0.02;
    if (lit > cap) facetWS = normalize(facetWS - sunWS * (lit - cap));
    half3 normalWS = normalize(lerp(smoothWS, facetWS, stone));

    InputData inputData = (InputData)0;
    inputData.positionWS = i.positionWS;
    inputData.positionCS = i.positionCS;
    inputData.normalWS = normalWS;
    inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.positionWS);
    inputData.shadowCoord = MainLightShadowsAvailable() ? TransformWorldToShadowCoord(i.positionWS, false) : float4(0.0, 0.0, 0.0, 0.0);
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
    inputData.shadowMask = half4(1.0, 1.0, 1.0, 1.0);
    inputData.preExposureMultiplier = GetPreExposureMultiplier();
    half3 outside = SampleSH(normalWS);
    half3 inside = _CaveAmbient.rgb * i.light.y;
    inputData.bakedGI = lerp(inside, outside, saturate(i.light.x));

    SurfaceData surface = (SurfaceData)0;
    surface.albedo = lerp(i.earth.rgb, rock, stone) * scald;
    surface.occlusion = i.color.a;
    surface.alpha = 1.0;
    half4 color = half4(UniversalFragmentPBR(inputData, surface, false, false, false, false, true, false, false));
    color.rgb += MoleEmber(molten * (0.75 + 0.5 * roll));
    return half4(BlendDistanceFog(color.rgb, i.positionCS), 1.0);
}

float3 _LightDirection;
float3 _LightPosition;

struct CaveShade
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
};

CaveShade CaveShadowVert(CaveInput v)
{
    CaveShade o;
    float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
    float3 normalWS = TransformObjectToWorldNormal(v.normalOS);
    #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
    float3 direction = normalize(_LightPosition - positionWS);
    #else
    float3 direction = _LightDirection;
    #endif
    o.positionWS = positionWS;
    o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, direction)));
    return o;
}

half4 CaveShadowFrag(CaveShade i) : SV_Target
{
    MoleCut(i.positionWS);
    return 0.0;
}

half4 CaveDepthFrag(CaveVaryings i) : SV_Target
{
    MoleCut(i.positionWS);
    return i.positionCS.z;
}

half4 CaveNormalsFrag(CaveVaryings i) : SV_Target
{
    MoleCut(i.positionWS);
    return half4(half3(PackNormalWSToTexture(normalize(i.normalWS))), 0.0);
}

#endif
