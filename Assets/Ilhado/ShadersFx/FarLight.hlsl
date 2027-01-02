#ifndef ILHADO_FAR_LIGHT
#define ILHADO_FAR_LIGHT

TEXTURE2D(_FarShade);
TEXTURE2D(_LampMap);
float4 _FarShadeArea;
float4 _LampMapArea;
float4 _LampMapFade;
float4 _LampMapWall;
float4 _ShadeReach;
float4 _ShadeEye;

float3 ShadeShrink(float3 positionWS)
{
    #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
    return positionWS;
    #else
    float3 low = unity_RendererBounds_Min.xyz;
    float3 high = unity_RendererBounds_Max.xyz;
    float3 size = high - low;
    float middle = size.x + size.y + size.z - max(size.x, max(size.y, size.z)) - min(size.x, min(size.y, size.z));
    if (_ShadeReach.x <= 0.0 || middle <= 0.001) return positionWS;
    float3 center = (low + high) * 0.5;
    float share = distance(center, _ShadeEye.xyz) / max(_ShadeReach.y, middle * _ShadeReach.x);
    return lerp(positionWS, float3(center.x, low.y, center.z), smoothstep(_ShadeReach.z, 1.0, share));
    #endif
}

half SunNear(float3 positionWS)
{
    half shade = 1.0;
    if (!_MAIN_LIGHT_SHADOWS_CASCADE) shade = SampleMainLightRealtimeShadow(TransformWorldToShadowCoord(positionWS, false), false);
    else
    {
        int index = (int)ComputeCascadeIndex(positionWS);
        UNITY_BRANCH
        if (index < 4)
        {
            shade = SampleMainLightRealtimeShadow(float4(mul(_MainLightWorldToShadow[index], float4(positionWS, 1.0)).xyz, 1.0), false);
            float3 center = index == 0 ? _CascadeShadowSplitSpheres0.xyz : index == 1 ? _CascadeShadowSplitSpheres1.xyz : _CascadeShadowSplitSpheres2.xyz;
            float3 offset = positionWS - center;
            float edge = index < 3 ? smoothstep(0.72, 0.98, dot(offset, offset) / max(_CascadeShadowSplitSphereRadii[index], 0.001)) : 0.0;
            UNITY_BRANCH
            if (edge > 0.0 && _CascadeShadowSplitSphereRadii[min(index + 1, 3)] > 0.0) shade = lerp(shade, SampleMainLightRealtimeShadow(float4(mul(_MainLightWorldToShadow[index + 1], float4(positionWS, 1.0)).xyz, 1.0), false), half(edge));
        }
    }
    return shade;
}

half SunFar(float3 positionWS)
{
    float top = SAMPLE_TEXTURE2D_LOD(_FarShade, sampler_LinearClamp, (positionWS.xz - _FarShadeArea.x) * _FarShadeArea.y, 0.0).r;
    return 1.0 - half(saturate((top - positionWS.y) * _FarShadeArea.z) * _FarShadeArea.w) * GetMainLightShadowParams().x;
}

half SunShade(float3 positionWS)
{
    half fade = MainLightShadowsAvailable() ? GetMainLightShadowFade(positionWS) : half(1.0);
    half shade = 1.0;
    UNITY_BRANCH
    if (fade < 1.0) shade = SunNear(positionWS);
    UNITY_BRANCH
    if (fade > 0.0) shade = lerp(shade, _FarShadeArea.w > 0.0 ? SunFar(positionWS) : half(1.0), fade);
    return shade;
}

half3 LampFar(float3 positionWS, half3 normalWS)
{
    half3 light = 0.0;
    half share = 0.0;
    UNITY_BRANCH
    if (_LampMapArea.w > 0.0) share = half(smoothstep(_LampMapFade.x, _LampMapFade.y, distance(positionWS, _WorldSpaceCameraPos)));
    UNITY_BRANCH
    if (share > 0.0)
    {
        float2 uv = (positionWS.xz - _LampMapArea.x) * _LampMapArea.y;
        float4 glow = SAMPLE_TEXTURE2D_LOD(_LampMap, sampler_LinearClamp, uv, 0.0);
        float power = dot(glow.rgb, 1.0);
        UNITY_BRANCH
        if (power > 0.002)
        {
            float drop = glow.a / power - positionWS.y;
            half amount = half(saturate(normalWS.y) * smoothstep(-0.3, 0.9, drop));
            half side = half(saturate(1.0 - abs(normalWS.y) * 1.4));
            UNITY_BRANCH
            if (side > 0.0)
            {
                float right = dot(SAMPLE_TEXTURE2D_LOD(_LampMap, sampler_LinearClamp, uv + float2(_LampMapArea.z, 0.0), 0.0).rgb, 1.0);
                float above = dot(SAMPLE_TEXTURE2D_LOD(_LampMap, sampler_LinearClamp, uv + float2(0.0, _LampMapArea.z), 0.0).rgb, 1.0);
                float2 slope = float2(right, above) - power;
                half facing = half(saturate(dot(slope * rsqrt(max(dot(slope, slope), 1e-9)), float2(normalWS.xz)) * 0.85 + 0.15));
                amount += side * facing * half(_LampMapWall.x * exp2(-drop * drop * _LampMapWall.y));
            }
            light = half3(glow.rgb) * (amount * share);
        }
    }
    return light;
}

#endif
