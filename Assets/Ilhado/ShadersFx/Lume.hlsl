#ifndef ILHADO_LUME
#define ILHADO_LUME

TEXTURE2D(_LumeMap);

float4 _LumeArea;
float4 _LumeMood;
float4 _LumeTones[16];

half3 LumeAt(float3 positionWS)
{
    if (_LumeArea.w < 0.5) return 0.0;
    float4 spot = SAMPLE_TEXTURE2D_LOD(_LumeMap, sampler_LinearClamp, (positionWS.xz - _LumeArea.xy) * _LumeArea.z, 0);
    float rise = max(0.0, abs(positionWS.y - spot.a) - 0.7);
    return half3(spot.rgb) * half(exp2(-rise * 0.42) * _LumeMood.y);
}

half3 LumeGround(float3 positionWS, half3 normalWS, half3 albedo)
{
    if (_LumeArea.w < 0.5) return 0.0;
    half3 pool = LumeAt(positionWS);
    return (albedo * 0.86 + 0.045) * pool * saturate(0.45 + 0.55 * normalWS.y);
}

#ifdef ILHADO_PLANT_WIND
half LumeWake(float3 positionWS)
{
    int count = (int)_PlantPressCount;
    float wake = 0.0;
    for (int i = 0; i < count; i++)
    {
        float4 foot = _PlantPress[i];
        float gap = length(positionWS.xz - foot.xz);
        wake = max(wake, saturate(1.0 - gap / 6.5) * saturate(1.4 - abs(positionWS.y - foot.y) / 12.0));
    }
    return half(wake * wake * (3.0 - 2.0 * wake));
}
#endif

half3 LumeTone(float index)
{
    return half3(_LumeTones[(int)clamp(index, 0.0, 15.0)].rgb);
}

#endif
