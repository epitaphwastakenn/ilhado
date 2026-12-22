#ifndef ILHADO_WEATHER_RINGS
#define ILHADO_WEATHER_RINGS

float4 _WxWet;
float4 _WxTravel;

float WxHash(float2 p)
{
    float3 q = frac(float3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

float2 WxRings(float2 p)
{
    float2 sum = 0.0;
    for (int k = 0; k < 2; k++)
    {
        float2 grid = p * (k == 0 ? 1.7 : 2.9) + k * 7.3;
        float2 cell = floor(grid);
        float turn = _WxTravel.y * (k == 0 ? 1.25 : 1.6) + WxHash(cell + k * 13.0) * 9.0;
        float beat = floor(turn);
        float age = turn - beat;
        float roll = frac(beat * 0.137) * 57.0;
        float2 seat = 0.34 + 0.32 * float2(WxHash(cell + roll), WxHash(cell + roll * 1.7 + 5.0));
        float2 away = frac(grid) - seat;
        float d = length(away);
        float band = d - age * 0.33;
        float hull = exp(-band * band * 900.0) * (1.0 - age) * (1.0 - age);
        sum += away / max(d, 0.02) * (hull * sin(band * 70.0));
    }
    return sum;
}

#endif
