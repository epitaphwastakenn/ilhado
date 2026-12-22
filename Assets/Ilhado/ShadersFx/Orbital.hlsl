#ifndef ILHADO_ORBITAL
#define ILHADO_ORBITAL

#include "FxCommon.hlsl"

struct OrbitalAxis
{
    float along;
    float height;
    float gap;
    float slant;
};

OrbitalAxis FindAxis(float3 eye, float3 ray, float3 foot, float3 up, float size)
{
    OrbitalAxis o;
    float3 way = eye - foot;
    float lean = dot(ray, up);
    float ahead = dot(ray, way);
    float rise = dot(up, way);
    float slant = max(0.0001, 1.0 - lean * lean);
    float seat = clamp((rise - lean * ahead) / slant, 0.0, size);
    o.along = max(0.0, lean * seat - ahead);
    o.height = clamp(rise + o.along * lean, 0.0, size);
    o.gap = length(way + ray * o.along - up * o.height);
    o.slant = sqrt(slant);
    return o;
}

float OrbitalScene(float4 positionCS, float3 ray)
{
    float raw = SampleSceneDepth(GetNormalizedScreenSpaceUV(positionCS));
    #if UNITY_REVERSED_Z
    if (raw <= 0.0000001) return 1000000.0;
    #else
    if (raw >= 0.9999999) return 1000000.0;
    #endif
    return LinearEyeDepth(raw, _ZBufferParams) / max(0.0001, dot(ray, -UNITY_MATRIX_V[2].xyz));
}

float4 OrbitalFar(float4 positionCS)
{
    #if UNITY_REVERSED_Z
    positionCS.z = max(positionCS.z, 0.0000005 * positionCS.w);
    #else
    positionCS.z = min(positionCS.z, 0.9999995 * positionCS.w);
    #endif
    return positionCS;
}

float OrbitalSeen(float scene, float along, float reach)
{
    return saturate((scene - along + reach) / max(0.01, reach * 2.0));
}

float2 OrbitalCells(float2 p, float drift)
{
    float2 cell = floor(p);
    float2 f = frac(p);
    float nearest = 8.0;
    float second = 8.0;
    for (int y = -1; y <= 1; y++)
    {
        for (int x = -1; x <= 1; x++)
        {
            float2 seat = float2(x, y);
            float2 id = cell + seat;
            float2 jitter = float2(FxHash(id + 3.7), FxHash(id + 19.1));
            jitter = 0.5 + 0.42 * sin(drift + 6.2831853 * jitter);
            float2 offset = seat + jitter - f;
            float square = dot(offset, offset);
            if (square < nearest)
            {
                second = nearest;
                nearest = square;
            }
            else if (square < second)
            {
                second = square;
            }
        }
    }
    return sqrt(float2(nearest, second));
}

#endif
