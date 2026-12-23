#ifndef ILHADO_TORNADO_MARCH
#define ILHADO_TORNADO_MARCH

struct TnPoint
{
    float density;
    float open;
    float2 slope;
    float dirt;
    float radius;
    float reach;
    float rim;
    float loose;
};

TnPoint TnLook(float3 q, float pixel)
{
    TnPoint o;
    float h = q.y;
    float t = _TnShape.x;
    float2 gap = q.xz - TnAxis(h);
    float r = max(length(gap), 0.05);
    float turn = atan2(gap.y, gap.x) * TN_TURN;
    float taper = TnTaper(h);
    float wide = TnRadius(h);
    float body = max(wide * taper, 0.02);
    float k = saturate(h / _TnShape.w);
    float high = smoothstep(0.52, 0.84, k);
    float girth = lerp(max(wide, 6.0), max(r, 6.0), high);
    float rise = 2.3 * log(1.0 + max(h, 0.0) / 95.0) + 0.48 * log(girth / 15.0);
    float tile = 2.09 * girth;
    float lod = log2(max(1.0, pixel * 512.0 / tile));
    float4 broad = TN_PUFFS(float2(turn * 2.0 + t * 0.22 - rise * 1.3, rise * 1.25 - t * 0.05), lod);
    float4 fine = TN_PUFFS(float2(turn * 5.0 + t * lerp(0.95, 0.4, high) - rise * 3.4 + 0.31, rise * 3.3 - t * 0.2 + 0.57), lod + 1.3);
    float4 strand = TN_NOISE(float2(turn + t * 0.27 - rise * 0.9, rise * 5.2 - t * 0.16), lod + 2.7);
    float lumps = 0.68 + 0.3 * broad.z + 0.24 * (fine.z - 0.5) + 0.2 * (strand.r - 0.5);
    float edge = 0.11 * body + 0.7;
    float shell = saturate((body * lumps - r) / edge) * smoothstep(0.02, 0.2, taper);
    float hollow = smoothstep(0.24, 0.56, r / body);
    float fade = 1.0 - smoothstep(110.0, 300.0, r / _TnShape.y);
    float top = 1.0 - smoothstep(0.93, 1.0, k);
    o.density = shell * hollow * fade * top * (6.4 / (body + 3.0)) * smoothstep(-2.0, 1.0, h);
    o.open = broad.w * 0.4 + fine.w * 0.32 + strand.a * 0.28;
    o.slope = (broad.xy - 0.5) * 1.5 + (fine.xy - 0.5) * 1.1;
    o.radius = body;
    o.rim = r / body;
    o.dirt = 0.0;
    o.reach = (r - body * 1.12) * 0.72;
    float bowl = _TnDirt.w * _TnBase.w * _TnBase.w;
    if (h < 52.0 && bowl > 0.02)
    {
        float span = r / _TnShape.y;
        float curl = log(max(span, 6.0));
        float4 puff = TN_PUFFS(float2(turn * 3.0 + t * 0.36 + curl * 2.1 - h * 0.011, curl * 1.5 + h * 0.034 - t * 0.06), lod - 0.4);
        float4 bit = TN_PUFFS(float2(turn * 7.0 + t * 1.02 + curl * 4.6 - h * 0.03, curl * 3.6 + h * 0.085 - t * 0.2), lod + 0.8);
        float4 grit = TN_PUFFS(float2(turn * 17.0 + t * 2.9 + curl * 9.0 - h * 0.07, curl * 9.0 + h * 0.23 - t * 0.5), lod + 2.1);
        float lump = puff.z * 0.62 + bit.z * 0.28 + grit.z * 0.1;
        float crown = 25.0 * exp(-pow(abs(span - 19.0) / 15.0, 2.0)) + 11.0 * exp(-span * span / 3000.0);
        float roof = crown * bowl;
        float gaps = smoothstep(0.26, 0.6, puff.z * 0.5 + bit.z * 0.35 + grit.z * 0.15);
        float dust = gaps * saturate((lump * 2.2 - 0.62 - h / max(roof, 0.5)) * 2.2) * (1.0 - smoothstep(44.0, 84.0, span + (puff.z - 0.5) * 34.0));
        dust *= smoothstep(-3.0, 0.4, h) * 0.3 * smoothstep(3.0, 14.0, span) * (0.07 + 0.93 * smoothstep(42.0, 19.0, span));
        float share = dust / max(dust + o.density, 0.0001);
        o.open = lerp(o.open, puff.w * 0.36 + bit.w * 0.36 + grit.w * 0.28, share);
        o.slope = lerp(o.slope, (puff.xy - 0.5) * 1.3 + (bit.xy - 0.5) * 1.1 + (grit.xy - 0.5) * 0.7, share);
        o.dirt = share;
        o.density += dust;
    }
    float thin = max(r / _TnShape.y - 9.0, 19.0);
    float lid = 1.6 * (25.0 * exp(-pow((thin - 19.0) / 15.0, 2.0)) + 11.0 * exp(-thin * thin / 3000.0));
    o.reach = min(o.reach, max(max(h - 50.0, r - 100.0 * _TnShape.y), h - 9.0 > lid ? 9.0 : 0.0));
    o.loose = h < 52.0 ? smoothstep(32.0, 60.0, r / _TnShape.y) : 0.0;
    return o;
}

float3 TnShade(TnPoint o, float3 q, float3 sunWay, float3 sun, float3 sky)
{
    float h = q.y;
    float2 gap = q.xz - TnAxis(h);
    float2 away = gap / max(length(gap), 0.05);
    float lean = clamp((TnRadius(h + 3.0) - TnRadius(h - 3.0)) / 6.0, 0.0, 4.0) * (1.0 - o.dirt);
    float3 outward = normalize(float3(away.x, 0.5 * o.dirt - lean, away.y));
    float3 across = float3(-away.y, 0.0, away.x);
    float3 upward = cross(across, outward);
    float3 normal = normalize(outward + across * o.slope.x * 1.7 + upward * o.slope.y * 1.7);
    float lit = saturate(dot(normal, sunWay) * 0.62 + 0.38);
    float k = saturate(h / _TnShape.w);
    float cavity = lerp(0.2, 0.12, o.dirt) + lerp(1.1, 1.75, o.dirt) * smoothstep(0.26, 0.82, o.open);
    float inner = smoothstep(0.35, 0.95, o.rim);
    float3 tint = lerp(_TnBody.rgb, _TnCloud.rgb, smoothstep(0.5, 0.95, k));
    tint = lerp(tint, _TnDirt.rgb, max(o.dirt, 0.75 * (1.0 - smoothstep(4.0, 90.0, h))));
    float3 light = sky * (0.62 + 0.38 * normal.y) + sun * (lit * lit);
    light *= lerp(1.0, 0.55, smoothstep(0.55, 1.0, k) * saturate(lean));
    light *= lerp(1.0, 0.6 + 0.6 * smoothstep(1.0, 27.0, h), o.dirt);
    float ember = _TnGlow.w * exp(-h / 26.0) * (1.0 - smoothstep(0.25, 0.7, o.open));
    float3 shaded = tint * light * cavity * lerp(0.42, 1.0, inner);
    float3 deck = _TnCloud.rgb * (0.62 + 0.62 * o.open);
    float spread = length(gap) / _TnShape.y;
    float3 bolt = lerp(float3(0.62, 0.76, 1.0), _TnBody.rgb / max(max(_TnBody.r, _TnBody.g), max(_TnBody.b, 0.01)), 0.45);
    float3 spark = bolt * (_TnCloud.w * smoothstep(0.3, 0.62, k) * (1.0 - smoothstep(0.7, 0.9, k)) * exp(-spread * spread / 3600.0) * (0.03 + 0.5 * o.open * o.open));
    return lerp(shaded, deck, smoothstep(0.56, 0.9, k)) + _TnGlow.rgb * ember + spark;
}

float4 TnMarch(float3 eye, float3 ray, float limit, float dither, float pixelRate, float detail, float3 sunWay, float3 sun, float3 sky, out float middle)
{
    middle = 0.0;
    float3 from = eye - _TnBase.xyz;
    float wide = 330.0 * _TnShape.y;
    float a = dot(ray.xz, ray.xz);
    float b = dot(from.xz, ray.xz);
    float c = dot(from.xz, from.xz) - wide * wide;
    float inside = b * b - a * c;
    if (inside <= 0.0) return float4(0.0, 0.0, 0.0, 0.0);
    float root = sqrt(inside);
    float near = (-b - root) / max(a, 0.000001);
    float far = (-b + root) / max(a, 0.000001);
    float slope = abs(ray.y) < 0.0001 ? 0.0001 : ray.y;
    float low = (-3.0 - from.y) / slope;
    float high = (_TnShape.w - from.y) / slope;
    near = max(max(near, min(low, high)), _TnEye.x);
    far = min(min(far, max(low, high)), limit);
    if (far <= near) return float4(0.0, 0.0, 0.0, 0.0);
    float along = near;
    float3 color = float3(0.0, 0.0, 0.0);
    float clear = 1.0;
    float weight = 0.0;
    float knee = _TnShape.w * 0.56;
    bool first = true;
    for (int i = 0; i < TN_STEPS; i++)
    {
        float3 q = from + ray * along;
        TnPoint o = TnLook(q, along * pixelRate);
        float pace = max(0.085 * o.radius, 0.7 + along * 0.0055) * detail * (1.0 + 2.5 * o.loose);
        if (q.y > knee) pace = clamp(pace, 3.0, 11.0);
        if (o.density > 0.0005)
        {
            if (first)
            {
                pace *= 0.35 + 0.65 * dither;
                first = false;
            }
            float take = 1.0 - exp(-o.density * pace);
            float3 shade = TnShade(o, q, sunWay, sun, sky);
            color += shade * (take * clear);
            weight += take * clear;
            middle += along * take * clear;
            clear *= 1.0 - take;
            if (clear < 0.02) break;
        }
        else
        {
            float free = o.reach;
            if (q.y > knee) free = min(free, 12.0);
            else if (ray.y > 0.0) free = min(free, (knee - q.y) / ray.y + 5.0);
            pace = max(pace * lerp(0.7, 1.0, dither), free);
        }
        along += pace;
        if (along > far) break;
    }
    middle = weight > 0.001 ? middle / weight : far;
    float solid = saturate((1.0 - clear) * 1.03);
    float power = _TnBody.w;
    return float4(color * power, solid * power);
}

#endif
