#ifndef ILHADO_WATER_SKY
#define ILHADO_WATER_SKY

#include "Sky.hlsl"
#include "../ShadersFx/WeatherMirror.hlsl"

float4 _SeaSkyTint;
float4 _SeaSkyShape;
float4 _SeaSkyGround;

float SkyScale(float c)
{
    float x = 1.0 - c;
    return 0.25 * exp(-0.00287 + x * (0.459 + x * (3.83 + x * (-6.80 + x * 5.25))));
}

float3 SkyLook(float3 ray, float3 sunDirection)
{
    ray.y = max(ray.y, 0.015);
    ray = normalize(ray);
    const float outer = 1.025;
    const float lift = 0.0001;
    const float invDepth = 160.0;
    float rayleigh = 0.0025 * pow(max(_SeaSkyShape.y, 0.0), 2.5);
    float3 wave = lerp(float3(0.5, 0.42, 0.325), float3(0.8, 0.72, 0.625), 1.0 - _SeaSkyTint.rgb);
    float3 squared = wave * wave;
    float3 inverse = 1.0 / (squared * squared);
    float reach = sqrt(outer * outer + ray.y * ray.y - 1.0) - ray.y;
    float start = exp(-lift * invDepth) * SkyScale(ray.y);
    float stride = reach * 0.5;
    float scaled = stride * 40.0;
    float3 samplePoint = float3(0.0, 1.0 + lift, 0.0) + ray * stride * 0.5;
    float3 front = 0.0;
    for (int i = 0; i < 2; i++)
    {
        float height = length(samplePoint);
        float depth = exp(invDepth * (1.0 - height));
        float light = dot(sunDirection, samplePoint) / height;
        float view = dot(ray, samplePoint) / height;
        float scatter = start + depth * (SkyScale(light) - SkyScale(view));
        front += exp(-clamp(scatter, 0.0, 50.0) * (inverse * rayleigh * 12.566371 + 0.012566371)) * (depth * scaled);
        samplePoint += ray * stride;
    }
    float3 glow = front * (inverse * rayleigh * 20.0);
    float cosine = dot(sunDirection, -ray);
    return _SeaSkyShape.x * glow * (0.75 + 0.75 * cosine * cosine);
}

float3 SkyMirrorClear(float3 ray, float3 sunDirection)
{
    float3 color = SkyLook(ray, sunDirection);
    if (_SkyMood.w < 0.5) return color;
    color = SkyWisps(SkyColors(color, ray), ray);
    float facing = saturate(dot(ray, _SkySun.xyz));
    float3 heat = lerp(float3(1.0, 0.9, 0.68), _SkyDusk.rgb, _SkyMood.y);
    color += heat * ((pow(facing, 60.0) * _SkySunLook.y + pow(facing, 9.0) * _SkySunLook.z) * _SkySun.w);
    return lerp(color, _SkyHorizon.rgb, exp(-max(ray.y, 0.0) * _SkyHorizon.w));
}

float3 SkyMirror(float3 ray, float3 sunDirection)
{
    float cover = saturate(_WxSkyLow.a * 1.15);
    if (cover > 0.999) return WxMirror(ray);
    return lerp(SkyMirrorClear(ray, sunDirection), WxMirror(ray), cover);
}

#endif
