#ifndef ILHADO_PLANT_SHOVE
#define ILHADO_PLANT_SHOVE

float4 _PlantShove;
float4 _PlantShoveShape;

float3 PlantShove(float3 position, float3 root, float rise, float give)
{
    if (_PlantShoveShape.w < 0.5 || rise < 0.004) return position;
    float2 way = root.xz - _PlantShove.xy;
    float gap = max(0.6, length(way));
    float behind = _PlantShove.z - gap;
    float blow = behind < 0.0 ? exp(-behind * behind * 0.12) : exp(-behind / 26.0) * cos(behind * 0.26);
    blow *= _PlantShoveShape.x / (1.0 + gap / 75.0);
    float hold = saturate(1.0 - gap / max(1.0, _PlantShoveShape.y));
    float gust = 0.62 + 0.38 * sin(gap * 0.7 - _PlantShoveShape.z * 13.0 + root.x * 0.9);
    float push = blow + _PlantShove.w * hold * hold * gust;
    float reach = rise * rise / (rise + 0.22);
    float2 shift = way / gap * (push * reach * give);
    position.xz += shift;
    position.y -= dot(shift, shift) / (2.0 * max(rise, 0.12));
    return position;
}

#endif
