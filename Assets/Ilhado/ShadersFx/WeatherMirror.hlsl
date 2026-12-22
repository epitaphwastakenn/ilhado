#ifndef ILHADO_WEATHER_MIRROR
#define ILHADO_WEATHER_MIRROR

float4 _WxSkyLow;
float4 _WxSkyHigh;
float4 _WxFlash;

float3 WxSpark(float3 ray)
{
    float3 way = _WxFlash.xyz;
    way.y = max(way.y, 140.0);
    float near = saturate(dot(ray, normalize(way)));
    float broad = near * near;
    broad *= broad;
    return float3(0.6, 0.74, 1.0) * (_WxFlash.w * (broad * broad * 1.15 + broad * 0.22 + 0.07));
}

float3 WxMirror(float3 ray)
{
    float rise = smoothstep(0.02, 0.62, ray.y);
    return lerp(_WxSkyLow.rgb, lerp(_WxSkyLow.rgb, _WxSkyHigh.rgb, 0.8), rise) + WxSpark(ray) * 0.7;
}

#endif
