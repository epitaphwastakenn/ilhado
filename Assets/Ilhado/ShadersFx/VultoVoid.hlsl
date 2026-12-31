#ifndef ILHADO_VULTO_VOID
#define ILHADO_VULTO_VOID

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "VultoStage.hlsl"

float4 _VoidFloor;
float4 _VoidBeam;
float4 _VoidSource;
float4 _VoidHalo;
float4 _VoidMist;
float4 _VoidWet;
float4 _VoidSoles[2];

struct Varyings
{
    float4 positionCS : SV_POSITION;
};

Varyings Vert(float3 positionOS : POSITION)
{
    Varyings o;
    o.positionCS = float4(positionOS.xy, UNITY_RAW_FAR_CLIP_VALUE, 1.0);
    return o;
}

float3 Way(float4 positionCS)
{
    float2 uv = GetNormalizedScreenSpaceUV(positionCS);
    float3 far = ComputeWorldSpacePosition(uv, UNITY_RAW_FAR_CLIP_VALUE, UNITY_MATRIX_I_VP);
    return normalize(far - _WorldSpaceCameraPos);
}

float Window(float2 place, float2 size, float2 soft)
{
    float2 low = smoothstep(-soft, soft, place);
    float2 high = smoothstep(-soft, soft, size - place);
    return low.x * low.y * high.x * high.y;
}

bool Cross(float3 origin, float3 way, out float t, out float2 place)
{
    float slope = dot(way, _VultoGate.xyz);
    float before = dot(origin, _VultoGate.xyz) + _VultoGate.w;
    t = -before / (abs(slope) < 1e-5 ? 1e-5 : slope);
    place = VultoGatePlace(origin + way * t);
    return t > 0.0;
}

float Spill(float3 spot)
{
    float light = 0.0;
    float side = dot(spot, _VultoGate.xyz) + _VultoGate.w;
    if (side <= 0.0) return 0.0;
    [loop] for (int k = 0; k < 4; k++)
    {
        float level = ((k + 0.5) / 4.0 * 2.0 - 1.0) * _VultoSpan.w;
        float3 to = _VultoGlow.xyz + float3(0.0, level, 0.0) - spot;
        float far2 = dot(to, to) + 0.02;
        float3 way = to * rsqrt(far2);
        light += saturate(way.y) * saturate(-dot(way, _VultoGate.xyz)) / far2 * VultoShadow(spot, way, sqrt(far2), 0.16);
    }
    return light * 0.25 * _VoidBeam.x;
}

float Wedge(float3 spot)
{
    float3 to = _VoidSource.xyz - spot;
    float reach = length(to);
    float3 way = to / reach;
    float t;
    float2 place;
    if (dot(spot, _VultoGate.xyz) + _VultoGate.w <= 0.0 || !Cross(spot, way, t, place)) return 0.0;
    float soft = 0.012 + t * _VoidSource.w;
    float open = Window(place, float2(_VultoGateFrom.w, _VultoGateAlong.w), float2(soft, soft));
    return open > 0.0 ? open * saturate(way.y) * VultoShadow(spot, way, reach, _VoidSource.w * 0.8) * exp(-t * _VoidBeam.z) * _VoidBeam.y : 0.0;
}

float2 Drop(float2 cell, float2 salt)
{
    return frac(sin(float2(dot(cell + salt, float2(127.1, 311.7)), dot(cell + salt, float2(269.5, 183.3)))) * 43758.5453);
}

float2 Ripples(float3 spot)
{
    float2 bend = 0.0;
    float2 from = spot.xz - _VultoRim.xz;
    float near = 1.0 - smoothstep(_VultoRim.w * 0.9, _VultoRim.w * 2.1, length(from));
    if (near <= 0.0 || _VoidWet.x <= 0.0) return 0.0;
    [unroll] for (int layer = 0; layer < 2; layer++)
    {
        float2 at = spot.xz * (3.1 + layer * 1.3) + layer * 17.3;
        [unroll] for (int k = 0; k < 4; k++)
        {
            float2 id = floor(at - 0.5) + float2(k & 1, k >> 1);
            float2 luck = Drop(id, 3.7 * layer);
            float clock = _VoidWet.y * (0.8 + 0.5 * luck.x) + luck.y * 9.0;
            float age = frac(clock);
            float2 middle = id + 0.25 + 0.5 * Drop(id, floor(clock));
            float2 away = at - middle;
            float far = length(away);
            float ring = (far - age * 0.75) * 26.0;
            bend += away / max(far, 1e-3) * (sin(ring) * exp(-ring * ring * 0.06) * (1.0 - age) * (1.0 - age));
        }
    }
    return bend * (near * _VoidWet.x);
}

float Contact(float3 spot)
{
    float open = 1.0;
    [unroll] for (int k = 0; k < 2; k++)
    {
        float far = length((spot.xz - _VoidSoles[k].xz) / 0.17);
        open *= 1.0 - 0.8 * _VoidSoles[k].w * exp(-far * far);
    }
    return open;
}

float Mist(float3 eye, float3 way, float reach, float2 pixel)
{
    int steps = (int)_VoidMist.y;
    if (_VoidMist.x <= 0.0 || steps < 1) return 0.0;
    float far = min(reach, _VoidMist.z);
    float size = far / steps;
    float sum = 0.0;
    float start = VultoGrain(pixel) + 0.5;
    [loop] for (int k = 0; k < steps; k++)
    {
        float3 spot = eye + way * ((k + start) * size);
        if (dot(spot, _VultoGate.xyz) + _VultoGate.w <= 0.0) break;
        float3 to = _VoidSource.xyz - spot;
        float gap = length(to);
        float3 ray = to / gap;
        float t;
        float2 place;
        if (!Cross(spot, ray, t, place)) continue;
        float soft = 0.02 + t * _VoidSource.w;
        float open = Window(place, float2(_VultoGateFrom.w, _VultoGateAlong.w), float2(soft, soft));
        if (open <= 0.001) continue;
        float ahead = saturate(dot(way, ray));
        sum += open * exp(-t * _VoidMist.w) * (0.35 + ahead * ahead * 0.65) * VultoShadow(spot, ray, gap, _VoidSource.w * 0.6);
    }
    return sum * size * _VoidMist.x;
}

float4 VoidFrag(Varyings i) : SV_Target
{
    float3 way = Way(i.positionCS);
    float3 eye = _WorldSpaceCameraPos;
    float3 color = 0.0;
    float t = way.y < -1e-4 ? (_VoidFloor.x - eye.y) / way.y : -1.0;
    float seen = 0.0;
    float gate;
    float2 place;
    bool crossed = Cross(eye, way, gate, place);
    float2 grain = clamp(fwidth(place) * 0.75, 1e-5, 0.08);
    if (_VultoGateAlong.w > 0.0 && crossed) seen = Window(place, float2(_VultoGateFrom.w, _VultoGateAlong.w), grain);
    [branch] if (t > 0.0 && t < 60.0 && seen < 1.0 && _VultoGlow.w > 0.0)
    {
        float3 spot = eye + way * t;
        float2 wave = Ripples(spot);
        color += (Spill(spot) + Wedge(spot)) * _VoidFloor.y * saturate(1.0 - dot(wave, _VultoGate.xz) * _VoidWet.z) * Contact(spot);
        float3 back = normalize(float3(way.x + wave.x, -way.y, way.z + wave.y));
        float mirror;
        float2 image;
        [branch] if (_VoidFloor.z > 0.0 && Cross(spot, back, mirror, image))
        {
            float soft = 0.02 + mirror * _VoidFloor.w;
            float bend = pow(1.0 - saturate(back.y), 4.0);
            color += Window(image, float2(_VultoGateFrom.w, _VultoGateAlong.w), float2(soft, soft * 2.5)) * _VoidFloor.z * (0.12 + bend) * VultoShadow(spot, back, mirror, _VoidFloor.w);
        }
    }
    [branch] if (_VoidHalo.w > 0.0 && t > 0.0)
    {
        float3 spot = eye + way * t;
        float3 to = _VultoLamp.xyz - spot;
        float reach = length(to);
        float3 dir = to / reach;
        color += _VultoLampTint.rgb * (_VultoLamp.w * _VoidHalo.w * saturate(dir.y) / (reach * reach + 0.3) * VultoShadow(spot, dir, reach - 0.1, _VultoLampTint.w));
    }
    color = lerp(color, 1.0, seen);
    [branch] if (_VultoGlow.w > 0.0 && seen < 1.0) color += Mist(eye, way, t > 0.0 ? t : 60.0, i.positionCS.xy) * _VultoGlow.w * (1.0 - seen);
    return float4(VultoDither(color, i.positionCS.xy), 1.0);
}

float4 HaloFrag(Varyings i) : SV_Target
{
    clip(_VultoGlow.w - 1e-5);
    float3 way = Way(i.positionCS);
    float3 eye = _WorldSpaceCameraPos;
    float3 low = _VultoGlow.xyz - float3(0.0, _VultoSpan.w, 0.0) - eye;
    float tall = _VultoSpan.w * 2.0;
    float slope = way.y;
    float under = max(1e-5, 1.0 - slope * slope);
    float along = saturate((dot(way, low) * slope - low.y) / under / tall);
    float3 spot = low + float3(0.0, along * tall, 0.0);
    float depth = max(0.05, dot(spot, way));
    float away = length(spot - way * depth) / depth;
    float halo = _VoidHalo.x / (1.0 + away * away * _VoidHalo.y) + _VoidHalo.z / (1.0 + away * away * _VoidHalo.y * 0.05);
    float3 color = halo * _VultoGlow.w;
    return float4(VultoDither(color, i.positionCS.xy + 31.0), 1.0);
}

#endif
