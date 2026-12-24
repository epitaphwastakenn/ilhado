#ifndef ILHADO_TORNADO_MARCH
#define ILHADO_TORNADO_MARCH

#define TN_CLOUD 0.56
#define TN_SINK 16.0

struct TnPoint
{
    float density;
    float open;
    float2 slope;
    float2 bulge;
    float dirt;
    float deck;
    float ground;
    float body;
    float rim;
    float veil;
    float reach;
    float pace;
};

float TnWaist(float h)
{
    float k = saturate(h / _TnShape.w);
    float t = _TnShape.x;
    float thin = lerp(1.0, 0.26, _TnShape.z * (1.0 - smoothstep(0.45, 0.9, k)));
    float bell = saturate((k - 0.44) / 0.4);
    float pulse = 1.0 + (0.075 * sin(k * 10.5 - t * 0.83) + 0.045 * sin(k * 23.0 - t * 1.31 + 1.1)) * smoothstep(0.03, 0.2, k);
    return ((14.5 + 10.0 * k + 36.0 * k * k) * thin * pulse + 72.0 * bell * bell * bell) * _TnShape.y;
}

float2 TnSpine(float h)
{
    float k = saturate(h / _TnShape.w);
    float t = _TnShape.x;
    float loose = 15.0 * smoothstep(0.3, 0.55, k) * (1.0 - smoothstep(0.6, 0.86, k));
    return TnAxis(h) + float2(sin(k * 8.2 - t * 0.33 + _TnLean.w), cos(k * 7.1 - t * 0.27 + _TnLean.w)) * loose;
}

TnPoint TnLook(float3 q, float pixel)
{
    TnPoint o;
    float h = q.y;
    float t = _TnShape.x;
    float2 gap = q.xz - TnSpine(h);
    float r = max(length(gap), 0.05);
    float span = r / _TnShape.y;
    float turn = atan2(gap.y, gap.x) * TN_TURN;
    float taper = TnTaper(h);
    float wide = TnWaist(h);
    float body = max(wide * taper, 0.02);
    float k = saturate(h / _TnShape.w);
    float climb = 1.705 * atan(1.746 * k + 0.1984) + lerp(0.065, 0.1592, smoothstep(0.42, 0.66, k)) * log(max(r, 4.0) / max(wide, 4.0));
    float lod = log2(max(1.0, pixel * 81.5 / max(r, 4.0)));
    float rim = r / body;
    o.density = 0.0;
    o.open = 0.5;
    o.slope = float2(0.0, 0.0);
    o.veil = 1.0;
    o.dirt = 0.0;
    if (rim < 1.5)
    {
        float a = turn + t * 0.1;
        float b = turn + t * 0.155;
        float4 broad = TN_PUFFS(float2(a * 2.0 - climb * 1.3 + 0.13, a + climb * 2.3 - t * 0.05), lod + 1.3);
        float4 strand = TN_NOISE(float2(b - climb * 0.8, b * 4.0 + climb * 5.6 - t * 0.12), lod + 2.4);
        float4 fine = strand;
        if (_TnEye.y < 0.75)
        {
            float c = turn + t * 0.23;
            fine = TN_NOISE(float2(c * 2.0 - climb * 1.7 + 0.37, c * 9.0 + climb * 12.4 - t * 0.3), lod + 3.6);
        }
        float lump = broad.z * 0.46 + strand.r * 0.34 + fine.r * 0.2;
        float shell = saturate((0.7 + 0.62 * lump - rim) * (body / (0.24 * body + 1.2)));
        shell = shell * shell * (3.0 - 2.0 * shell);
        float fray = smoothstep(0.52, 0.86, strand.a * 0.6 + fine.a * 0.4) * smoothstep(1.5, 1.0, rim) * 0.1;
        float hollow = smoothstep(0.2, 0.55, rim);
        float solid = max(shell * hollow * (0.42 + 1.0 * lump), fray * step(0.8, rim)) * smoothstep(0.02, 0.2, taper);
        o.density = solid * (7.0 / (body + 3.0)) * smoothstep(-3.0, 1.5, h) * (1.0 - smoothstep(0.86, 0.97, k));
        o.open = saturate(0.5 + (broad.w - 0.5) * 0.65 + (strand.r - 0.5) * 0.58 + (fine.r - 0.5) * 0.34);
        o.slope = float2(broad.x * 2.0 + broad.y - 1.5, broad.y * 2.3 - broad.x * 1.3 - 0.5) * 0.62;
        o.veil = 1.0 - shell;
        o.dirt = 0.92 * (1.0 - smoothstep(0.0, 105.0, h - (strand.r - 0.5) * 80.0));
    }
    o.body = body;
    o.rim = rim;
    o.deck = 0.0;
    o.ground = 0.0;
    o.bulge = float2(0.0, 0.0);
    o.reach = (r - body * 1.5) * 0.72;
    o.pace = max(max(0.074 * body, 0.7), min((r - body * 1.5) * 0.4, 4.5));

    if (k > TN_CLOUD)
    {
        float s, c;
        sincos(t * -0.045, s, c);
        float2 flat = float2(gap.x * c - gap.y * s, gap.x * s + gap.y * c) / _TnShape.y;
        float4 mass = TN_NOISE(flat / 290.0 + 0.21, log2(max(1.0, pixel * 1.77)));
        float4 tuft = TN_PUFFS(flat / 118.0 + (mass.xz - 0.5) * 0.35, log2(max(1.0, pixel * 4.3)) + 0.7);
        float ragged = mass.g * 0.58 + tuft.z * 0.42;
        float floorAt = _TnShape.w * (0.735 + 0.12 * smoothstep(70.0, 210.0, span)) - (ragged - 0.42) * 62.0 * smoothstep(20.0, 80.0, span);
        float veil = smoothstep(0.0, 17.0, h - floorAt);
        float cover = 1.0 - smoothstep(95.0, 262.0, span + (0.5 - ragged) * 130.0);
        float cloud = veil * cover * 0.26 * _TnBase.w;
        float share = cloud / max(cloud + o.density, 0.0001);
        o.open = lerp(o.open, saturate(ragged * 0.75 + tuft.w * 0.45 - 0.12), share);
        o.slope = lerp(o.slope, (tuft.xy - 0.5) * 1.2, share);
        o.deck = max(share, smoothstep(TN_CLOUD, 0.75, k) * 0.94);
        o.density += cloud * (1.0 - smoothstep(0.93, 1.0, k));
        o.reach = min(o.reach, 5.0);
        o.pace = clamp(o.pace, 2.4, 6.0);
    }

    float bowl = _TnDirt.w * _TnBase.w * _TnBase.w;
    if (h < 40.0 && span < 118.0 && bowl > 0.02)
    {
        float d = turn + t * 0.13;
        float e = turn + t * 0.2;
        float aside = (span - 23.0) / 26.0;
        float tall = (h + 9.0) / 30.0;
        float ring = length(float2(aside, tall));
        float roll = atan2(tall, aside) * TN_TURN;
        float inner = 0.24 * log(max(ring, 0.1));
        float4 gust = TN_NOISE(float2(d * 2.0 + inner + 0.3, 0.37 + inner + t * 0.006), lod);
        float4 puff = TN_PUFFS(float2(d * 3.0 + roll * 1.3 + inner * 1.9, d * -1.0 + roll * 2.3 + inner * 1.2 + t * 0.05), lod + 1.4);
        float4 bit = float4(0.5, 0.5, 0.46, 0.5);
        if (_TnEye.y < 0.75) bit = TN_PUFFS(float2(e * 6.0 + roll * 2.6 - inner * 3.0 + 0.4, e * -3.0 + roll * 4.6 + inner * 3.4 + t * 0.12), lod + 2.5);
        float heap = puff.z * 0.68 + bit.z * 0.32;
        float girth = (0.42 + 0.95 * gust.r) * sqrt(bowl);
        float dust = saturate((girth * (0.5 + 0.9 * heap) - ring) / 0.34);
        dust = dust * dust * (3.0 - 2.0 * dust) * (0.12 + 1.05 * heap * heap) * 0.5 * (1.0 - smoothstep(30.0, 62.0, span) * 0.7);
        float sheet = saturate(1.0 - h / (3.0 + 7.0 * gust.r)) * (1.0 - smoothstep(30.0, 90.0, span + (0.5 - puff.z) * 40.0)) * 0.05 * bowl;
        dust = max(dust, sheet) * smoothstep(-TN_SINK, 1.0, h) * smoothstep(3.0, 13.0, span);
        float share = dust / max(dust + o.density, 0.0001);
        o.open = lerp(o.open, saturate(0.5 + (puff.w - 0.5) * 1.05 + (bit.w - 0.5) * 0.6), share);
        o.slope = lerp(o.slope, float2(puff.x * 3.0 - puff.y - 1.0, puff.x * 1.1 + puff.y * 2.1 - 1.6) * 0.42 + (bit.xy - 0.5) * 0.6, share);
        o.dirt = max(o.dirt, share);
        o.rim = lerp(o.rim, max(o.rim, 1.0), share);
        o.veil = lerp(o.veil, 1.0 - smoothstep(0.0, 0.16, dust), share);
        o.ground = share;
        o.bulge = float2(aside, max(tall, 0.0)) / max(ring, 0.05);
        o.density += dust;
        o.pace = lerp(o.pace, clamp(0.052 * span, 1.0, 3.0), share);
        float lid = 11.0 + 23.0 * step(span, 62.0);
        o.reach = min(o.reach, max(r - 108.0 * _TnShape.y, h - 5.0 > lid ? 5.0 : 0.0));
    }
    else if (k <= TN_CLOUD) o.reach = min(o.reach, max(h - 38.0, r - 108.0 * _TnShape.y));
    return o;
}

float3 TnShade(TnPoint o, float3 q, float3 ray, float3 sunWay, float3 sun, float3 sky, float apart)
{
    float h = q.y;
    float k = saturate(h / _TnShape.w);
    float2 gap = q.xz - TnSpine(h);
    float r = max(length(gap), 0.05);
    float2 away = gap / r;
    float round = lerp(o.body, 42.0 * _TnShape.y, o.ground);
    float side = dot(gap, sunWay.xz) / max(round, 1.0);
    float level = max(dot(sunWay.xz, sunWay.xz), 0.05);
    float through = (sqrt(max(side * side + level * max(1.0 - r * r / (round * round), 0.0), 0.0)) - side) / level;
    float3 across = float3(-away.y, 0.0, away.x) * o.slope.x * 1.5;
    float3 wall = float3(away.x, 0.12 + o.slope.y * 1.5, away.y);
    float2 rolled = o.bulge + float2(-o.bulge.y, o.bulge.x) * o.slope.y * 1.5;
    float3 mound = float3(away.x * rolled.x, rolled.y, away.y * rolled.x);
    float3 normal = normalize(lerp(wall, mound, o.ground) + across);
    float lit = exp(-1.35 * max(through, 0.0)) * (0.35 + 0.95 * saturate(dot(normal, sunWay) * 0.6 + 0.4));
    float3 back = normalize(float3(-0.6 * sunWay.x - sunWay.z, 0.35, sunWay.x - 0.6 * sunWay.z));
    float fill = saturate(dot(normal, back) * 0.65 + 0.35);
    float shade = 1.0 - saturate(lit * 1.6);
    float crease = lerp(lerp(0.3, 0.36, shade), lerp(1.2, 1.4, shade), smoothstep(0.18, 0.85, o.open));
    float deep = lerp(0.5, 1.0, smoothstep(0.35, 0.95, o.rim));
    float3 tint = lerp(_TnBody.rgb, _TnDirt.rgb, o.dirt);
    float3 light = sky * (0.74 + 0.1 * o.ground + 0.36 * normal.y) * lerp(1.0, 0.72, smoothstep(0.2, 0.6, k)) + sun * lit * 1.25;
    light += sky * (0.75 * fill * fill * shade * apart);
    float facing = saturate(dot(ray, sunWay));
    light += sun * (facing * facing * facing * facing * 0.55 * o.veil * o.veil);
    float3 shaded = tint * light * crease * deep;
    shaded += _TnGlow.rgb * (_TnGlow.w * exp(-max(h, 0.0) / 24.0) * smoothstep(0.55, 0.2, o.open) * 0.6);
    float spread = r / _TnShape.y;
    float3 cloud = _TnCloud.rgb * (0.3 + 0.7 * o.open) * lerp(0.62, 1.1, smoothstep(30.0, 210.0, spread));
    float3 bolt = lerp(float3(0.62, 0.76, 1.0), _TnBody.rgb / max(max(_TnBody.r, _TnBody.g), max(_TnBody.b, 0.01)), 0.3);
    float3 seat = float3(cos(_TnEye.z) * 34.0 * _TnShape.y, _TnEye.w, sin(_TnEye.z) * 34.0 * _TnShape.y);
    float3 gapTo = float3(gap.x, h, gap.y) - seat;
    float bright = _TnCloud.w * (exp(-dot(gapTo, gapTo) / 1700.0) + 0.16 * exp(-dot(gapTo, gapTo) / 9000.0)) * (0.12 + 0.6 * o.open * o.open);
    return lerp(shaded, cloud, o.deck) + bolt * bright;
}

float4 TnMarch(float3 eye, float3 ray, float limit, float dither, float pixelRate, float detail, float3 sunWay, float3 sun, float3 sky, out float middle)
{
    middle = 0.0;
    float3 from = eye - _TnBase.xyz;
    float wide = 325.0 * _TnShape.y;
    float a = dot(ray.xz, ray.xz);
    float b = dot(from.xz, ray.xz);
    float c = dot(from.xz, from.xz) - wide * wide;
    float inside = b * b - a * c;
    if (inside <= 0.0) return float4(0.0, 0.0, 0.0, 0.0);
    float root = sqrt(inside);
    float near = (-b - root) / max(a, 0.000001);
    float far = (-b + root) / max(a, 0.000001);
    float slope = abs(ray.y) < 0.0001 ? 0.0001 : ray.y;
    float low = (-TN_SINK - from.y) / slope;
    float high = (_TnShape.w - from.y) / slope;
    near = max(max(near, min(low, high)), _TnEye.x);
    far = min(min(far, max(low, high)), limit);
    if (far <= near) return float4(0.0, 0.0, 0.0, 0.0);
    float along = near;
    float3 color = float3(0.0, 0.0, 0.0);
    float clear = 1.0;
    float weight = 0.0;
    float knee = _TnShape.w * TN_CLOUD;
    float last = 0.0;
    float walked = 0.0;
    float3 tone = float3(0.0, 0.0, 0.0);
    for (int i = 0; i < TN_STEPS; i++)
    {
        float3 q = from + ray * along;
        TnPoint o = TnLook(q, along * pixelRate);
        o.density *= lerp(0.15 + 0.85 * smoothstep(1.0, 24.0, along), 0.06 + 0.94 * smoothstep(4.0, 80.0, along), o.ground);
        float pace = max(o.pace, along * 0.0065) * detail * (1.0 + 0.022 * float(i));
        bool dense = o.density > 0.0005;
        if (dense) tone = TnShade(o, q, ray, sunWay, sun, sky, smoothstep(30.0, 100.0, along));
        if (dense || last > 0.0)
        {
            float take = 1.0 - exp(-0.5 * (last + o.density) * min(walked, 2.0 * pace));
            color += tone * (take * clear);
            weight += take * clear;
            middle += along * take * clear;
            clear *= 1.0 - take;
            if (clear < 0.03 + 0.04 * _TnEye.y) break;
        }
        if (dense)
        {
            if (last <= 0.0) pace *= 0.3 + 0.7 * dither;
            pace *= 1.0 + 0.3 * (1.0 - clear) + 0.5 * saturate(1.0 - o.density * pace * 25.0);
        }
        else
        {
            float free = o.reach;
            if (q.y < knee && ray.y > 0.0) free = min(free, (knee - q.y) / ray.y + 2.0);
            pace = max(pace * lerp(0.6, 1.0, dither), free);
        }
        last = dense ? o.density : 0.0;
        pace = min(pace, max(far - along, 0.05));
        walked = pace;
        along += pace;
        if (along > far) break;
    }
    middle = weight > 0.001 ? middle / weight : far;
    float solid = saturate((1.0 - clear) * 1.035);
    float power = _TnBody.w;
    return float4(color * power, solid * power);
}

#endif
