#ifndef ILHADO_TORNADO
#define ILHADO_TORNADO

float4 _TnBase;
float4 _TnShape;
float4 _TnLean;
float4 _TnBody;
float4 _TnDirt;
float4 _TnCloud;
float4 _TnGlow;
float4 _TnEye;

#define TN_TURN 0.15915494

float TnTaper(float h)
{
    float tip = lerp(_TnShape.w, -90.0, _TnBase.w);
    return smoothstep(tip - 4.0, tip + 86.0, h);
}

float TnRadius(float h)
{
    float k = saturate(h / _TnShape.w);
    float body = 15.0 + 16.0 * k + 74.0 * k * k;
    float thin = lerp(1.0, 0.26, _TnShape.z * (1.0 - smoothstep(0.45, 0.9, k)));
    float flare = saturate((k - 0.58) / 0.42);
    flare = flare * flare * (0.55 + 0.45 * flare);
    return (body * thin + 225.0 * flare) * _TnShape.y;
}

float2 TnAxis(float h)
{
    float k = saturate(h / _TnShape.w);
    float sway = _TnLean.z * smoothstep(0.0, 0.3, k) * (1.0 - 0.55 * smoothstep(0.7, 1.0, k)) * (1.0 + 1.6 * _TnShape.z);
    float t = _TnShape.x;
    return _TnLean.xy * (k * k) + float2(sin(k * 5.6 - t * 0.52 + _TnLean.w), sin(k * 4.3 - t * 0.41 + _TnLean.w * 1.7)) * sway;
}

float TnSpin(float r)
{
    return 0.34 / (1.0 + r * 0.021);
}

#endif
