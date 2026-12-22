#ifndef ILHADO_FX_COMMON
#define ILHADO_FX_COMMON

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

#define FX_LIGHT_LIMIT 8

float4 _FxLightPositions[FX_LIGHT_LIMIT];
float4 _FxLightColors[FX_LIGHT_LIMIT];
float _FxLightCount;
float4 _FxWind;

float FxHash(float2 p)
{
    float3 q = frac(float3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

float FxHash3(float3 p)
{
    p = frac(p * 0.1031);
    p += dot(p, p.zyx + 31.32);
    return frac((p.x + p.y) * p.z);
}

float FxNoise(float2 p)
{
    float2 cell = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = FxHash(cell);
    float b = FxHash(cell + float2(1.0, 0.0));
    float c = FxHash(cell + float2(0.0, 1.0));
    float d = FxHash(cell + float2(1.0, 1.0));
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

float FxNoise3(float3 p)
{
    float3 cell = floor(p);
    float3 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = lerp(FxHash3(cell), FxHash3(cell + float3(1.0, 0.0, 0.0)), f.x);
    float b = lerp(FxHash3(cell + float3(0.0, 1.0, 0.0)), FxHash3(cell + float3(1.0, 1.0, 0.0)), f.x);
    float c = lerp(FxHash3(cell + float3(0.0, 0.0, 1.0)), FxHash3(cell + float3(1.0, 0.0, 1.0)), f.x);
    float d = lerp(FxHash3(cell + float3(0.0, 1.0, 1.0)), FxHash3(cell + float3(1.0, 1.0, 1.0)), f.x);
    return lerp(lerp(a, b, f.y), lerp(c, d, f.y), f.z);
}

float FxFractal(float2 p)
{
    float sum = FxNoise(p) * 0.5;
    sum += FxNoise(p * 2.03 + 17.1) * 0.25;
    sum += FxNoise(p * 4.11 + 5.3) * 0.125;
    return sum / 0.875;
}

half FxFogShare(float eyeDepth)
{
    if (!DistanceFogAvailable()) return 1.0;
    return half(DistanceFogOcclusionFactor(eyeDepth - _ProjectionParams.y));
}

half4 FxFog(half3 color, half alpha, half3 glow, float eyeDepth)
{
    half clear = FxFogShare(eyeDepth);
    half3 lit = color * clear + half3(unity_FogColor.rgb) * ((1.0 - clear) * alpha);
    return half4(lit + glow * lerp(clear, 1.0, 0.35), alpha);
}

half FxSoft(float4 positionCS, float softness)
{
    float2 uv = GetNormalizedScreenSpaceUV(positionCS);
    float scene = LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
    return half(saturate((scene - positionCS.w) / max(0.001, softness)));
}

half FxSoftAhead(float4 positionCS, float softness, float ahead)
{
    float2 uv = GetNormalizedScreenSpaceUV(positionCS);
    float scene = LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
    return half(saturate((scene - positionCS.w + ahead) / max(0.001, softness)));
}

float4 FxAhead(float3 positionWS, float ahead)
{
    float4 clip = TransformWorldToHClip(positionWS);
    float3 way = _WorldSpaceCameraPos - positionWS;
    float range = max(0.001, length(way));
    float4 nearer = TransformWorldToHClip(positionWS + way * (min(ahead, range * 0.4) / range));
    clip.z = nearer.z / max(0.0001, nearer.w) * clip.w;
    return clip;
}

half3 FxHeat(half value)
{
    half3 color = half3(0.1, 0.012, 0.002) * saturate(value / 0.1);
    color = lerp(color, half3(0.85, 0.11, 0.01), saturate((value - 0.1) / 0.18));
    color = lerp(color, half3(2.4, 0.6, 0.05), saturate((value - 0.28) / 0.22));
    color = lerp(color, half3(4.6, 1.9, 0.28), saturate((value - 0.5) / 0.25));
    color = lerp(color, half3(7.5, 4.8, 1.7), saturate((value - 0.75) / 0.25));
    return lerp(color, half3(11.5, 9.5, 5.6), saturate((value - 1.0) / 0.6));
}

half3 FxSoul(half value)
{
    half3 color = half3(0.03, 0.004, 0.07) * saturate(value / 0.1);
    color = lerp(color, half3(0.3, 0.03, 0.75), saturate((value - 0.1) / 0.18));
    color = lerp(color, half3(0.95, 0.16, 2.3), saturate((value - 0.28) / 0.22));
    color = lerp(color, half3(2.4, 0.75, 4.6), saturate((value - 0.5) / 0.25));
    color = lerp(color, half3(5.2, 2.9, 7.6), saturate((value - 0.75) / 0.25));
    return lerp(color, half3(9.5, 7.6, 11.0), saturate((value - 1.0) / 0.6));
}

half FxNear(float eyeDepth, float from, float to)
{
    return half(smoothstep(from, to, eyeDepth));
}

#endif
