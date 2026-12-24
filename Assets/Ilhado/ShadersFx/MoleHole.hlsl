#ifndef ILHADO_MOLE_HOLE
#define ILHADO_MOLE_HOLE

float4 _MoleHoles[4];
float4 _MoleAxes[4];
float4 _MoleHeats;
float _MoleHoleCount;

float MoleRagged(float3 p)
{
    float3 q = p * 1.9;
    float wave = sin(q.x * 1.7 + 1.3 * sin(q.y * 1.3 + 0.7)) + sin(q.y * 2.1 + 1.1 * sin(q.z * 1.9 + 2.1)) + sin(q.z * 1.6 + 1.2 * sin(q.x * 1.5 + 4.2));
    float fine = sin(p.x * 9.1 + p.y * 3.3) * sin(p.y * 8.3 - p.z * 4.1) * sin(p.z * 9.7 + p.x * 2.9);
    return wave * 0.075 + fine * 0.1;
}

float MoleHole(float3 positionWS, out float heat)
{
    float nearest = 100.0;
    heat = 0.0;
    int count = min(4, (int)_MoleHoleCount);
    for (int i = 0; i < count; i++)
    {
        float3 way = positionWS - _MoleHoles[i].xyz;
        float along = dot(way, _MoleAxes[i].xyz);
        float outside = length(way - _MoleAxes[i].xyz * along) - _MoleHoles[i].w;
        if (outside > 3.0 || abs(along) > _MoleAxes[i].w + 1.0) continue;
        float edge = max(outside + MoleRagged(positionWS), abs(along) - _MoleAxes[i].w);
        if (edge >= nearest) continue;
        nearest = edge;
        heat = _MoleHeats[i] * exp(-max(0.0, edge) * 5.0);
    }
    return nearest;
}

void MoleCut(float3 positionWS)
{
    if (_MoleHoleCount < 0.5) return;
    float heat;
    clip(MoleHole(positionWS, heat));
}

half3 MoleEmber(half value)
{
    half3 color = half3(0.14, 0.01, 0.001) * saturate(value / 0.12);
    color = lerp(color, half3(1.0, 0.1, 0.008), saturate((value - 0.12) / 0.2));
    color = lerp(color, half3(2.2, 0.4, 0.035), saturate((value - 0.32) / 0.24));
    color = lerp(color, half3(3.1, 0.78, 0.09), saturate((value - 0.56) / 0.24));
    return lerp(color, half3(6.6, 3.5, 1.35), saturate((value - 0.8) / 0.5));
}

#endif
