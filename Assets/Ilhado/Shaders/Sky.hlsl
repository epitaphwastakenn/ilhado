#ifndef ILHADO_SKY
#define ILHADO_SKY

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

float4 _SkySun;
float4 _SkyMoon;
float4 _SkyMood;
float4 _SkyDrift;
float4 _SkyHorizon;
float4 _SkyDusk;
float4 _SkyGlow;
float4 _SkyWispLook;
float4 _SkyStarLook;
float4 _SkySunLook;
float4 _SkyDuskLook;
float4 _SkyMoonLook;

float SkyHash(float3 p)
{
    p = frac(p * 0.1031);
    p += dot(p, p.zyx + 31.32);
    return frac((p.x + p.y) * p.z);
}

float SkyNoise(float2 p)
{
    float2 cell = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = SkyHash(float3(cell, 7.0));
    float b = SkyHash(float3(cell + float2(1.0, 0.0), 7.0));
    float c = SkyHash(float3(cell + float2(0.0, 1.0), 7.0));
    float d = SkyHash(float3(cell + float2(1.0, 1.0), 7.0));
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

float SkyFractal(float2 p)
{
    float sum = SkyNoise(p) * 0.5;
    sum += SkyNoise(p * 2.07 + 11.3) * 0.25;
    sum += SkyNoise(p * 4.31 + 5.9) * 0.125;
    sum += SkyNoise(p * 8.7 + 23.1) * 0.0625;
    return sum / 0.9375;
}

float SkyDepthScale(float c)
{
    float x = 1.0 - c;
    return 0.25 * exp(-0.00287 + x * (0.459 + x * (3.83 + x * (-6.80 + x * 5.25))));
}

float3 SkyScatter(float3 ray, float3 toSun, float3 tint, float thickness, float exposure)
{
    ray.y = max(ray.y, 0.0);
    ray = normalize(ray);
    const float outer = 1.025;
    const float lift = 0.0001;
    const float invDepth = 160.0;
    float rayleigh = 0.0025 * pow(max(thickness, 0.0), 2.5);
    float3 wave = lerp(float3(0.5, 0.42, 0.325), float3(0.8, 0.72, 0.625), 1.0 - tint);
    float3 squared = wave * wave;
    float3 inverse = 1.0 / (squared * squared);
    float reach = sqrt(outer * outer + ray.y * ray.y - 1.0) - ray.y;
    float start = exp(-lift * invDepth) * SkyDepthScale(ray.y);
    float stride = reach * 0.5;
    float scaled = stride * 40.0;
    float3 spot = float3(0.0, 1.0 + lift, 0.0) + ray * stride * 0.5;
    float3 front = 0.0;
    for (int i = 0; i < 2; i++)
    {
        float height = length(spot);
        float depth = exp(invDepth * (1.0 - height));
        float light = dot(toSun, spot) / height;
        float view = dot(ray, spot) / height;
        float scatter = start + depth * (SkyDepthScale(light) - SkyDepthScale(view));
        front += exp(-clamp(scatter, 0.0, 50.0) * (inverse * rayleigh * 12.566371 + 0.012566371)) * (depth * scaled);
        spot += ray * stride;
    }
    float cosine = dot(toSun, ray);
    return exposure * front * (inverse * rayleigh * 20.0) * (0.75 + 0.75 * cosine * cosine);
}

float SkyToward(float3 ray, float3 aim)
{
    float2 a = ray.xz / max(length(ray.xz), 0.0001);
    float2 b = aim.xz / max(length(aim.xz), 0.0001);
    return dot(a, b) * 0.5 + 0.5;
}

float3 SkyColors(float3 color, float3 ray)
{
    float rise = max(ray.y, 0.0);
    color = max(lerp(dot(color, float3(0.2126, 0.7152, 0.0722)), color, 1.0 + _SkyWispLook.w * smoothstep(0.04, 0.32, rise)), 0.0);
    float dusk = _SkyMood.y;
    float toward = SkyToward(ray, _SkySun.xyz);
    float near = toward * toward * toward;
    float3 ember = _SkyDusk.rgb;
    float3 rose = lerp(ember, float3(0.72, 0.2, 0.34), 0.72);
    float3 violet = float3(0.2, 0.15, 0.4);
    float3 band = ember * (exp(-rise * 8.5) * (0.26 + near) * _SkyDuskLook.x);
    band += rose * (exp(-pow((rise - 0.13) / 0.13, 2.0)) * (0.42 + 0.58 * near) * _SkyDuskLook.y);
    band += violet * (exp(-pow((rise - 0.36) / 0.26, 2.0)) * _SkyDuskLook.z);
    color = lerp(color, color * _SkyMoonLook.w, exp(-pow((1.0 - rise) / 0.75, 2.0)) * (1.0 - _SkyMood.x));
    return lerp(color, color * _SkyDuskLook.w + band, dusk);
}

float SkyStars(float3 ray, float night)
{
    float3 grid = ray * 176.0;
    float3 cell = floor(grid);
    float roll = SkyHash(cell + 0.5);
    float shine = 0.0;
    if (roll > _SkyStarLook.x)
    {
        float3 seat = (float3(SkyHash(cell + 3.1), SkyHash(cell + 7.7), SkyHash(cell + 13.3)) - 0.5) * 0.45;
        float size = lerp(0.3, 0.55, SkyHash(cell + 21.9));
        float body = 1.0 - smoothstep(size * 0.35, size, length(frac(grid) - 0.5 - seat));
        float power = SkyHash(cell + 31.7);
        float blink = 0.74 + 0.26 * sin(_SkyDrift.w * (1.2 + 2.6 * power) + roll * 900.0);
        shine = body * blink * lerp(_SkyStarLook.z, 1.0, power * power * power) * _SkyStarLook.y;
    }
    return shine * night * smoothstep(0.02, 0.2, ray.y);
}

float3 SkyMilk(float3 ray)
{
    const float3 pole = float3(0.42, 0.52, -0.744);
    float across = dot(ray, pole);
    float2 along = float2(atan2(dot(ray, float3(0.87, 0.0, 0.493)), dot(ray, float3(0.256, 0.854, 0.45))), across);
    float cloud = SkyFractal(float2(along.x * 3.1, along.y * 6.4) + 4.0);
    float dust = SkyFractal(float2(along.x * 5.3, along.y * 13.0) + 19.0);
    float body = exp(-pow(across / 0.2, 2.0)) * smoothstep(0.28, 0.75, cloud) * (1.0 - 0.75 * smoothstep(0.45, 0.72, dust) * exp(-pow(across / 0.09, 2.0)));
    return lerp(float3(0.36, 0.42, 0.72), float3(0.72, 0.56, 0.66), cloud) * (body * smoothstep(0.02, 0.3, ray.y));
}

float4 SkyMoonDisc(float3 ray, out float halo)
{
    float3 moon = _SkyMoon.xyz;
    float facing = dot(ray, moon);
    halo = (pow(saturate(facing), 900.0) * 0.5 + pow(saturate(facing), 90.0) * 0.1) * _SkyMoonLook.y;
    if (facing < 0.9) return 0.0;
    float3 side = normalize(cross(moon, float3(0.0, 1.0, 0.0)));
    float3 up = cross(side, moon);
    float2 disc = float2(dot(ray, side), dot(ray, up)) / _SkyMoonLook.z;
    float reach = length(disc);
    float edge = 1.0 - smoothstep(0.94, 1.0, reach);
    if (edge <= 0.0) return 0.0;
    float3 bulge = float3(disc, sqrt(saturate(1.0 - reach * reach)));
    float3 lamp = float3(sin(_SkyDrift.z), 0.0, cos(_SkyDrift.z));
    float lit = smoothstep(-0.04, 0.2, dot(bulge, lamp));
    float seas = smoothstep(0.5, 0.62, SkyFractal(disc * 1.5 + 3.7));
    float pits = smoothstep(0.66, 0.74, SkyNoise(disc * 5.2 + 9.1));
    float3 color = float3(0.96, 0.95, 0.9) * (1.0 - 0.3 * seas - 0.12 * pits);
    return float4(color * (0.035 + lit * _SkyMoonLook.x), edge);
}

float3 SkyWisps(float3 color, float3 ray)
{
    float2 p = ray.xz / (max(ray.y, 0.0) + 0.24) * 1.1 + _SkyDrift.xy;
    float bend = SkyNoise(p * 0.7 + 3.0);
    float body = SkyFractal(float2(p.x * 1.1 + bend, p.y * 3.4 + p.x * 0.7 + bend * 1.3));
    float broad = SkyNoise(p * 0.55 + 17.0);
    float veil = smoothstep(_SkyWispLook.x, _SkyWispLook.y, body * 0.62 + broad * 0.38 + (_SkyMood.z - 0.5) * 0.3);
    veil *= smoothstep(0.03, 0.26, ray.y) * _SkyWispLook.z;
    float near = SkyToward(ray, _SkySun.xyz);
    float3 lit = lerp(_SkyGlow.rgb, _SkyDusk.rgb * (0.55 + 0.9 * near * near), _SkyMood.y);
    return lerp(color, max(lit, color), veil * (1.0 - _SkyMood.x * 0.93));
}

float3 SkyFinish(float3 color, float3 ray)
{
    color = SkyColors(color, ray);
    float night = _SkyMood.x;
    float halo;
    float4 moon = SkyMoonDisc(ray, halo);
    float hidden = moon.a * _SkyMoon.w;
    if (night > 0.01)
    {
        float stars = SkyStars(ray, night) * (1.0 - hidden);
        color += float3(0.86, 0.92, 1.0) * stars;
        if (_SkyMood.w > 1.5) color += SkyMilk(ray) * (_SkyStarLook.w * night * (1.0 - hidden));
    }
    color += float3(0.5, 0.6, 0.95) * (halo * _SkyMoon.w * 0.22 * (0.3 + 0.7 * saturate(cos(_SkyDrift.z) * 0.5 + 0.5)));
    color = lerp(color, moon.rgb + color * 0.2, hidden);
    float facing = saturate(dot(ray, _SkySun.xyz));
    float disc = smoothstep(0.99935, 0.99962, facing);
    float corona = pow(facing, 420.0) * _SkySunLook.x + pow(facing, 60.0) * _SkySunLook.y + pow(facing, 9.0) * _SkySunLook.z;
    float3 heat = lerp(float3(1.0, 0.9, 0.68), _SkyDusk.rgb, _SkyMood.y);
    color = SkyWisps(color, ray);
    color += heat * (corona * _SkySun.w);
    color = lerp(color, heat * _SkySunLook.w, disc * saturate(_SkySun.w * 1.6) * smoothstep(-0.012, 0.004, ray.y));
    float haze = exp(-max(ray.y, 0.0) * _SkyHorizon.w);
    float3 rim = _SkyHorizon.rgb + _SkyHorizon.rgb * heat * (pow(facing, 5.0) * 0.45 * _SkySun.w * smoothstep(-0.05, 0.0, ray.y));
    return lerp(color, rim, haze);
}

#endif
