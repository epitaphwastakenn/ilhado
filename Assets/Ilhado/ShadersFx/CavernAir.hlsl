#ifndef ILHADO_CAVERN_AIR
#define ILHADO_CAVERN_AIR

#define CAVERN_GLOWS 12

float4 _CavernAir;
float4 _CavernAirShape;
float4 _CavernHazeLow;
float4 _CavernHazeHigh;
float4 _CavernMistTint;
float4 _CavernGlowSpots[CAVERN_GLOWS];
float4 _CavernGlowTints[CAVERN_GLOWS];
float4 _CavernGlowForms[CAVERN_GLOWS];
float4 _CavernGlowCount;
float4 _CavernLight;
float4 _CavernLightTint;

float CavernAirHash(float2 p)
{
    float3 q = frac(float3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

float CavernAirNoise(float2 p)
{
    float2 cell = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = CavernAirHash(cell);
    float b = CavernAirHash(cell + float2(1.0, 0.0));
    float c = CavernAirHash(cell + float2(0.0, 1.0));
    float d = CavernAirHash(cell + float2(1.0, 1.0));
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

float CavernReach(float range)
{
    return range * range / (range + _CavernAirShape.x);
}

float2 CavernThickness(float eyeHeight, float rise, float range)
{
    float open = CavernReach(range);
    float low = exp(-max(eyeHeight - _CavernAirShape.y, -12.0) / _CavernAir.w);
    float climb = rise * range / _CavernAir.w;
    float share = abs(climb) < 0.001 ? 1.0 : (1.0 - exp(-climb)) / climb;
    return float2(_CavernAir.y * open, _CavernAir.z * open * low * min(share, 40.0));
}

float CavernPatch(float3 spot)
{
    float2 p = spot.xz * 0.0105 + float2(_CavernAirShape.w * 0.011, _CavernAirShape.w * -0.007);
    float broad = CavernAirNoise(p) * 0.62 + CavernAirNoise(p * 2.7 + 13.1) * 0.38;
    return lerp(1.0, broad * 2.0, _CavernAirShape.z);
}

float3 CavernGlows(float3 eye, float3 ray, float range)
{
    float3 sum = 0.0;
    int count = (int)_CavernGlowCount.x;
    [loop] for (int i = 0; i < count; i++)
    {
        float4 spot = _CavernGlowSpots[i];
        float3 squash = float3(1.0, _CavernGlowForms[i].x, 1.0);
        float3 way = (spot.xyz - eye) * squash;
        float3 run = ray * squash;
        float pace = length(run);
        float along = dot(way, run) / pace;
        float wide = sqrt(max(dot(way, way) - along * along, 0.0) + spot.w * spot.w);
        float lit = (atan((range * pace - along) / wide) + atan(along / wide)) * spot.w / (wide * pace);
        sum += _CavernGlowTints[i].rgb * (lit * exp(-_CavernAir.y * 0.62 * clamp(along / pace, 0.0, range)));
    }
    return sum;
}

float4 CavernBreath(float3 eye, float3 ray, float range, float3 spot)
{
    float2 thick = CavernThickness(eye.y, ray.y, range);
    thick.y *= CavernPatch(spot);
    float total = thick.x + thick.y;
    float clear = exp(-total);
    float middle = eye.y + ray.y * min(range, 260.0) * 0.55;
    float3 haze = lerp(_CavernHazeLow.rgb, _CavernHazeHigh.rgb, smoothstep(_CavernHazeLow.w, _CavernHazeHigh.w, middle));
    float3 air = lerp(haze, _CavernMistTint.rgb, thick.y / max(total, 0.0001)) * (1.0 - clear);
    return float4(air + CavernGlows(eye, ray, range), clear);
}

float3 CavernShine(float3 positionWS, float3 normalWS)
{
    float3 sum = 0.0;
    int count = (int)_CavernGlowCount.x;
    [loop] for (int i = 0; i < count; i++)
    {
        float4 spot = _CavernGlowSpots[i];
        float3 way = spot.xyz - positionWS;
        float square = dot(way, way);
        float reach = spot.w * _CavernGlowCount.y;
        float facing = dot(normalWS, way) * rsqrt(max(square, 0.01)) * 0.75 + 0.25;
        sum += _CavernGlowTints[i].rgb * (_CavernGlowForms[i].y * max(facing, 0.0) / (1.0 + square / (reach * reach)));
    }
    return sum;
}

float3 CavernSun(float3 positionWS, float3 sunWS)
{
    if (_CavernLight.w <= 0.0) return sunWS;
    float3 way = _CavernLight.xyz - positionWS;
    float flat = max(length(way.xz), 0.01);
    float away = distance(positionWS, _WorldSpaceCameraPos);
    float3 own = normalize(float3(way.x, max(way.y, flat * 0.42), way.z));
    return normalize(lerp(sunWS, own, smoothstep(_CavernLight.w, _CavernLight.w * 2.2, away)));
}

#endif
