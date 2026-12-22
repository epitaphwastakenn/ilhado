#ifndef ILHADO_WEATHER_COMMON
#define ILHADO_WEATHER_COMMON

#include "FxCommon.hlsl"
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/GlobalSamplers.hlsl"
#include "WeatherMirror.hlsl"
#include "WeatherRings.hlsl"

TEXTURE2D(_WxRoof);
TEXTURE2D(_WxNoise);
float4 _WxRoofArea;
float4 _WxWind;
float4 _WxDrift;
float4 _WxLens;
float4 _WxSkyShape;
float4 _WxSkyTone;
float4 _WxAir;
float4 _WxAirTint;

#define WX_EMPTY -900.0

float WxRoof(float2 place)
{
    float2 uv = (place - _WxRoofArea.xy) * _WxRoofArea.z;
    float2 inside = step(0.001, uv) * step(uv, 0.999);
    float height = SAMPLE_TEXTURE2D_LOD(_WxRoof, sampler_PointClamp, uv, 0).r;
    return inside.x * inside.y * _WxRoofArea.w > 0.5 ? height : -1000.0;
}

#define WX_CABINS 4
float4x4 _WxCabins[WX_CABINS];
float _WxCabinCount;

bool WxInCabin(float3 p)
{
    int count = (int)_WxCabinCount;
    for (int k = 0; k < count; k++)
    {
        float3 q = abs(mul(_WxCabins[k], float4(p, 1.0)).xyz);
        if (max(q.x, max(q.y, q.z)) < 1.0) return true;
    }
    return false;
}

#define WX_BODIES 24
float4 _WxBodies[WX_BODIES];
float _WxBodyCount;

float WxBare(float3 p)
{
    int count = (int)_WxBodyCount;
    float near = 0.0;
    for (int k = 0; k < count; k++)
    {
        float2 gap = p.xz - _WxBodies[k].xz;
        near = max(near, step(dot(gap, gap), _WxBodies[k].w * _WxBodies[k].w) * step(_WxBodies[k].y - 0.3, p.y));
    }
    return near > 0.5 ? step(WxRoof(p.xz) + 0.22, p.y) : 0.0;
}

float4 WxNoise(float2 uv)
{
    return SAMPLE_TEXTURE2D_LOD(_WxNoise, sampler_LinearRepeat, uv, 0);
}

float4 WxNoise(float2 uv, float texels)
{
    return SAMPLE_TEXTURE2D_LOD(_WxNoise, sampler_TrilinearRepeat, uv, log2(max(1.0, texels)));
}

bool WxStudio()
{
    return _WorldSpaceCameraPos.y < -200.0;
}

float4 WxScreen(float2 corner, float depth)
{
    return WxStudio() ? float4(2.0, 2.0, 2.0, 1.0) : float4(corner, depth, 1.0);
}

float3 WxRay(float2 uv)
{
    float3 near = ComputeWorldSpacePosition(uv, UNITY_NEAR_CLIP_VALUE, UNITY_MATRIX_I_VP);
    return normalize(near - _WorldSpaceCameraPos.xyz);
}

bool WxFar(float raw)
{
    #if UNITY_REVERSED_Z
    return raw <= 0.0000001;
    #else
    return raw >= 0.9999999;
    #endif
}

float WxDither(float2 pixel)
{
    return frac(52.9829189 * frac(dot(pixel, float2(0.06711056, 0.00583715))));
}

float WxPixel(float dist)
{
    return dist * 2.0 / (abs(UNITY_MATRIX_P._m11) * _ScaledScreenParams.y);
}

half3 WxLight(float3 position, float sunShare, float lampShare)
{
    half3 light = SampleSH(half3(0.0, 1.0, 0.0)) * 0.6 + SampleSH(half3(0.0, -0.4, 0.0)) * 0.4;
    Light sun = GetMainLight();
    light += sun.color * half(sunShare);
    #if defined(_ADDITIONAL_LIGHTS)
    float4 clip = TransformWorldToHClip(position);
    if (clip.w > 0.3 && lampShare > 0.0)
    {
        float2 ndc = clip.xy / clip.w;
        if (all(abs(ndc) < 1.05))
        {
            InputData inputData = (InputData)0;
            inputData.positionWS = position;
            inputData.normalizedScreenSpaceUV = saturate(float2(ndc.x * 0.5 + 0.5, 0.5 - ndc.y * 0.5));
            uint count = GetAdditionalLightsCount();
            LIGHT_LOOP_BEGIN(count)
                Light lamp = GetAdditionalLight(lightIndex, position, half4(1.0, 1.0, 1.0, 1.0));
                light += lamp.color * half(min(lamp.distanceAttenuation, 2.5) * lamp.shadowAttenuation * lampShare);
            LIGHT_LOOP_END
        }
    }
    #endif
    return light;
}

#endif
