#ifndef ILHADO_PLANT_WIND
#define ILHADO_PLANT_WIND

#define PLANT_PRESS_LIMIT 8

float4 _PlantWind;
float4 _PlantPress[PLANT_PRESS_LIMIT];
float _PlantPressCount;
float4 _PlantLook;
float4 _PlantWash;

float PlantWave(float2 p)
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

float3 PlantBend(float3 position, float3 root, float rise, float give)
{
    if (_PlantWind.w <= 0.0 && _PlantPressCount < 0.5 && _PlantWash.w <= 0.0) return position;
    float2 way = _PlantWind.xy;
    float power = _PlantWind.w;
    float2 roll = root.xz * 0.075 - way * (_PlantWind.z * 0.42);
    float gust = PlantWave(roll) * 0.7 + PlantWave(roll * 2.7 + 9.0) * 0.3;
    float shiver = sin(_PlantWind.z * 5.2 + root.x * 1.9 + root.z * 2.3) * 0.5 + sin(_PlantWind.z * 3.1 + root.x * 0.7 - root.z * 1.1) * 0.5;
    float lean = (_PlantLook.x + _PlantLook.y * gust * gust + shiver * _PlantLook.z * (0.4 + gust)) * power;
    float reach = rise * rise / (rise + 0.22);
    float2 shift = way * (lean * reach * give) + float2(way.y, -way.x) * (shiver * 0.06 * power * reach * give);
    float down = 0.0;
    if (give > 0.5)
    {
        int count = (int)_PlantPressCount;
        for (int i = 0; i < count; i++)
        {
            float4 foot = _PlantPress[i];
            float2 away = root.xz - foot.xz;
            float gap = length(away);
            float press = saturate(1.35 - gap / max(foot.w, 0.01)) * saturate(1.5 - abs(root.y - foot.y));
            press = saturate(press);
            shift += away / max(gap, 0.05) * (press * 0.9 * reach);
            down = max(down, press);
        }
    }
    if (_PlantWash.w > 0.0)
    {
        float2 away = root.xz - _PlantWash.xz;
        float gap = length(away);
        float blow = _PlantWash.w * saturate(1.0 - gap / 14.0) * smoothstep(0.0, 2.5, gap) * saturate(2.0 - abs(root.y - _PlantWash.y) * 0.4);
        float beat = 0.74 + 0.26 * sin(_Time.y * 19.0 - gap * 2.3 + root.x * 0.7);
        shift += away / max(gap, 0.05) * (blow * beat * 1.25 * reach * give);
    }
    position.xz += shift;
    position.y -= dot(shift, shift) / (2.0 * max(rise, 0.12)) + down * rise * 0.62;
    return position;
}

#endif
