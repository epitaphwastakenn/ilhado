#ifndef ILHADO_WATER_MATH
#define ILHADO_WATER_MATH

TEXTURE2D(_SeaMap);
TEXTURE2D(_SeaFoam);
TEXTURE2D(_SeaRipple);

float4 _SeaMapRect;
float4 _SeaDry;
TEXTURE2D(_SeaHull);
float4 _SeaHullRect;
#define SEA_ROOMS 12
float4 _SeaRooms[SEA_ROOMS];
float4 _SeaRoomTurns[SEA_ROOMS];
float _SeaRoomCount;
float4 _SeaSwell[4];
float4 _SeaSurf;
float4 _SeaSurfShape;
float4 _SeaClock;
float4 _SeaWind;

#define SEA_RINGS 24
float4 _SeaRings[SEA_RINGS];
float4 _SeaRingShape;

#define SEA_LEVEL _SeaSurf.w
#define SWELL_SHARP 1.0
#define SWELL_MEAN 0.93

struct SeaPoint
{
    float height;
    float phase;
    float broken;
    float face;
    float swash;
    float energy;
};

float SeaDryGap(float2 p)
{
    float gap = distance(p, _SeaDry.xy) - _SeaDry.z;
    for (int i = 0; i < (int)_SeaRoomCount; i++)
    {
        float2 d = p - _SeaRooms[i].xy;
        float2 turn = _SeaRoomTurns[i].xy;
        float2 side = abs(float2(d.x * turn.x - d.y * turn.y, d.x * turn.y + d.y * turn.x)) - _SeaRooms[i].zw;
        gap = min(gap, max(side.x, side.y));
    }
    return gap;
}

bool SeaInHull(float3 p)
{
    if (_SeaHullRect.z <= 0.0) return false;
    float2 uv = (p.xz - _SeaHullRect.xy) * _SeaHullRect.z;
    if (any(uv <= 0.0) || any(uv >= 1.0)) return false;
    float2 hull = SAMPLE_TEXTURE2D_LOD(_SeaHull, sampler_LinearClamp, uv, 0).xy;
    return hull.x > 0.5 && p.y > SEA_LEVEL - hull.y / hull.x * _SeaHullRect.w;
}

float4 SeaMapAt(float2 p)
{
    return SAMPLE_TEXTURE2D_LOD(_SeaMap, sampler_LinearClamp, (p - _SeaMapRect.xy) * _SeaMapRect.z, 0);
}

float SeaSwell(float2 p)
{
    float sum = 0.0;
    for (int i = 0; i < 4; i++)
    {
        float s = sin(dot(_SeaSwell[i].xy, p) + _SeaSwell[i].w);
        sum += _SeaSwell[i].z * (exp(SWELL_SHARP * (s - 1.0)) * 2.0 - SWELL_MEAN);
    }
    float group = 0.5 + 0.5 * sin(p.x * 0.019 + 1.3 * sin(p.y * 0.011));
    return sum * lerp(0.62, 1.15, group);
}

float SurfWobble(float2 p)
{
    return 0.42 * sin(p.x * 0.0210 + 1.7 * sin(p.y * 0.0130)) + 0.34 * sin(p.y * 0.0270 + 1.4 * sin(p.x * 0.0170) + 2.1);
}

float SurfLobes(float2 p)
{
    return 0.8 + 0.2 * sin(p.x * 0.33 + 2.2 * sin(p.y * 0.21)) * sin(p.y * 0.29 + 1.9 * sin(p.x * 0.17));
}

float SurfSize(float n, float2 p)
{
    return 0.74 + 0.18 * sin(n * 2.4114426) + 0.14 * sin(p.x * 0.047 + n * 1.9 + 1.5 * sin(p.y * 0.036));
}

float SurfBreak(float n, float2 p)
{
    return 12.0 + 3.4 * sin(p.x * 0.071 - n * 2.3 + 1.7 * sin(p.y * 0.052)) + 2.4 * sin(p.y * 0.093 + n * 1.3 + 1.2 * sin(p.x * 0.064));
}

float SurfTravel(float d)
{
    return _SeaSurfShape.x * (sqrt(max(d, 0.0) + 1.5) - 1.2247449);
}

float SwashCurve(float f)
{
    float up = 1.0 - saturate(f / 0.3);
    float down = smoothstep(0.26, 1.0, f);
    return (1.0 - up * up) * (1.0 - down);
}

float SwashLevel(float2 p, float4 map, out float f, out float reach)
{
    float u = _SeaSurf.x + SurfWobble(p);
    f = frac(u);
    float rough = map.z * map.w;
    reach = (_SeaSurf.z * rough + 0.012) * SurfSize(floor(u), p) * SurfLobes(p);
    return reach * SwashCurve(f) - 0.03 * rough;
}

SeaPoint SeaAt(float2 p, float4 map, float swellFade)
{
    SeaPoint o;
    float d = map.x;
    float rough = map.z * map.w;
    float u = _SeaSurf.x + SurfWobble(p) + SurfTravel(d);
    float n = floor(u);
    float f = u - n;
    float steep = lerp(0.9, 0.8, smoothstep(12.0, 34.0, d));
    float back = exp(-f * 3.0) * (1.0 - smoothstep(0.62, 0.95, f));
    float front = smoothstep(steep, 0.995, f);
    float sizeBack = SurfSize(n, p);
    float sizeFront = SurfSize(n + 1.0, p);
    float profile = sizeBack * back + sizeFront * front;
    float shoal = smoothstep(58.0, 13.0, d);
    float bore = lerp(0.24, 1.0, smoothstep(0.0, 10.0, d));
    float amp = _SeaSurf.y * shoal * bore * rough * swellFade;
    float swellShare = map.z * lerp(lerp(0.55, 0.14, map.w), 1.0, smoothstep(6.0, 50.0, d)) * (1.0 + _SeaSurfShape.z * smoothstep(20.0, 160.0, d) + _SeaSurfShape.w * smoothstep(90.0, 300.0, d));
    float reach;
    float level = SwashLevel(p, map, o.swash, reach);
    float beachShare = (1.0 - smoothstep(0.5, 7.0, d)) * swellFade;
    o.height = SEA_LEVEL + SeaSwell(p) * swellShare * swellFade + amp * (profile - 0.24) + level * beachShare;
    float limit = f > 0.5 ? SurfBreak(n + 1.0, p) : SurfBreak(n, p);
    o.broken = smoothstep(limit + 2.5, limit - 2.5, d) * rough;
    o.phase = f;
    o.face = front * smoothstep(1.0, 0.95, f) * sizeFront * shoal * bore * rough;
    o.energy = rough;
    return o;
}

float SeaHeight(float2 p, float swellFade)
{
    return SeaAt(p, SeaMapAt(p), swellFade).height;
}

float3 SeaPlaneAt(float2 p)
{
    const float cell = 0.5;
    float2 base = floor(p / cell) * cell;
    float2 share = (p - base) / cell;
    float a = SeaHeight(base, 1.0);
    float c = SeaHeight(base + cell, 1.0);
    float b = SeaHeight(base + (share.x >= share.y ? float2(cell, 0.0) : float2(0.0, cell)), 1.0);
    float2 slope = share.x >= share.y ? float2(b - a, c - b) : float2(c - b, b - a);
    return float3(a + dot(slope, share), slope / cell);
}

float2 SeaRingSlope(float2 p, out float churn)
{
    float2 slope = 0.0;
    churn = 0.0;
    int count = (int)_SeaRingShape.x;
    [loop] for (int i = 0; i < count; i++)
    {
        float4 ring = _SeaRings[i];
        float2 away = p - ring.xy;
        float reach = length(away);
        float width = 0.24 + ring.z * 0.2;
        float band = reach - 0.15 - ring.z * 1.35;
        if (abs(band) > width * 2.4) continue;
        float fade = ring.w * exp(-ring.z * 1.45);
        float hull = exp(-band * band / (width * width)) * fade;
        slope += away / max(reach, 0.05) * (sin(band * 8.0) * hull * 0.85);
        churn = max(churn, hull * saturate(1.1 - ring.z * 1.2));
    }
    return slope;
}

float SwellFade(float dist)
{
    return 1.0 - smoothstep(110.0, 260.0, dist);
}

#endif
