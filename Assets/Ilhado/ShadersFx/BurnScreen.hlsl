#ifndef ILHADO_BURN_SCREEN
#define ILHADO_BURN_SCREEN

float BurnHash(float2 p)
{
    float3 q = frac(float3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

float BurnNoise(float2 p)
{
    float2 cell = floor(p);
    float2 f = p - cell;
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(BurnHash(cell), BurnHash(cell + float2(1.0, 0.0)), f.x), lerp(BurnHash(cell + float2(0.0, 1.0)), BurnHash(cell + 1.0), f.x), f.y);
}

float BurnFractal(float2 p)
{
    return BurnNoise(p) * 0.54 + BurnNoise(p * 2.03 + 17.1) * 0.3 + BurnNoise(p * 4.11 + 5.3) * 0.16;
}

float3 BurnRamp(float heat)
{
    float3 color = lerp(float3(0.16, 0.012, 0.001), float3(0.66, 0.062, 0.003), smoothstep(0.0, 0.22, heat));
    color = lerp(color, float3(1.0, 0.23, 0.012), smoothstep(0.2, 0.5, heat));
    color = lerp(color, float3(1.0, 0.52, 0.05), smoothstep(0.48, 0.78, heat));
    color = lerp(color, float3(1.0, 0.8, 0.26), smoothstep(0.76, 1.08, heat));
    return lerp(color, float3(1.0, 0.95, 0.68), smoothstep(1.08, 1.55, heat));
}

struct BurnState
{
    float aspect;
    float time;
    float power;
    float pulse;
    float burst;
    float calm;
    float flames;
    float2 sway;
};

float2 BurnTile(float2 local, float frame)
{
    frame = floor(frame);
    float row = floor(frame / 8.0);
    return (float2(frame - row * 8.0, 7.0 - fmod(row, 8.0)) + clamp(local, 0.012, 0.988)) / 8.0;
}

float2 BurnFilm(int sheet, float2 local, float time)
{
    float frame = fmod(time * 30.0, 64.0);
    float next = fmod(floor(frame) + 1.0, 64.0);
    return lerp(SAMPLE_BURN(sheet, BurnTile(local, frame)), SAMPLE_BURN(sheet, BurnTile(local, next)), frac(frame));
}

float BurnRow(float2 p, BurnState s, int sheet, float2 size, float pitch, float seed, float gain, float pace)
{
    float total = 0.0;
    float home = floor(p.x / pitch);
    [loop]
    for (int k = -1; k <= 1; k++)
    {
        float id = home + k;
        float a = BurnHash(float2(id, seed));
        float b = BurnHash(float2(id + 17.0, seed + 3.0));
        float gust = 0.7 + 0.75 * BurnNoise(float2(id * 3.7 + seed, s.time * 1.35 + a * 40.0));
        float2 extent = size * float2(0.85 + 0.35 * a, gust * (0.85 + 0.3 * b));
        float2 local = float2(p.x - (id + 0.5 + (a - 0.5) * 0.6) * pitch, p.y) / extent;
        local.x = (b > 0.5 ? -local.x : local.x) + 0.5;
        if (local.x <= 0.0 || local.x >= 1.0 || local.y <= 0.0 || local.y >= 1.0) continue;
        float glow = BurnFilm(sheet, local, s.time * pace * (0.85 + 0.3 * b) + a * 2.1).x;
        total = max(total, glow * glow * gain) + 0.25 * min(total, glow * glow * gain);
    }
    return total;
}

float BurnBody(float2 q, BurnState s, float scale, float seed, float gain)
{
    float grown = max(0.02, scale * s.power * (1.0 + 0.08 * s.pulse + 0.5 * s.burst) * (1.0 - 0.35 * s.calm));
    float2 bend = float2(BurnNoise(float2(q.x * 5.0 + seed, q.y * 3.4 - s.time * 2.2)), BurnNoise(float2(q.x * 11.0 - seed, q.y * 7.0 - s.time * 3.9))) - 0.5;
    float2 p = q + float2(bend.x * 0.07 + bend.y * 0.03, bend.y * 0.04);
    p.x -= s.sway.x * p.y;
    float side = abs(q.x / s.aspect * 2.0 - 1.0);
    float low = BurnRow(float2(p.x, p.y + 0.05), s, 1, float2(0.95, lerp(0.42, 0.72, side * side)) * grown, 0.36, seed, gain, 0.95);
    bool west = q.x < s.aspect * 0.5;
    float inward = west ? q.x : s.aspect - q.x;
    float lean = west ? 0.0 : 5.0;
    float walls = 0.0;
    [loop]
    for (int k = 0; k < 4; k++)
    {
        float a = BurnHash(float2(k + lean, seed + 7.0));
        float gust = 0.7 + 0.65 * BurnNoise(float2(k * 5.1 + seed + lean, s.time * 1.1 + a * 30.0));
        float root = k * 0.24 - 0.14 + 0.1 * a;
        float2 extent = float2(0.6 * gust, 0.74 + 0.2 * a) * grown;
        float2 local = float2(inward + bend.x * 0.06 - 0.12 * (p.y - root), p.y - root) / extent;
        local.x += 0.5;
        if (local.x <= 0.0 || local.x >= 1.0 || local.y <= 0.0 || local.y >= 1.0) continue;
        float glow = BurnFilm(0, local, s.time * (0.85 + 0.25 * a) + a * 2.1).x;
        glow *= glow * gain * lerp(1.0, smoothstep(0.02, 0.34, local.y), saturate(k * 2.0));
        walls = max(walls, glow) + 0.35 * min(walls, glow);
    }
    return low + walls;
}

float BurnSparks(float2 q, BurnState s, float scale, float speed, float seed, float share)
{
    float2 p = float2(q.x - s.sway.x * q.y * 1.4, q.y);
    p.x += (BurnNoise(float2(q.x * 3.0 + seed, q.y * 2.2 - s.time * 0.8)) - 0.5) * 0.16;
    p = p * scale;
    p.y -= s.time * speed * scale;
    float2 cell = floor(p);
    float2 local = p - cell - 0.5;
    float pick = BurnHash(cell + seed);
    if (pick > share) return 0.0;
    float2 home = (float2(BurnHash(cell + seed + 3.7), BurnHash(cell + seed + 9.1)) - 0.5) * 0.6;
    float2 gap = local - home;
    gap.x += gap.y * (BurnHash(cell + seed + 5.5) - 0.5) * 0.9;
    float size = lerp(0.035, 0.085, BurnHash(cell + seed + 1.3));
    float glint = 0.55 + 0.45 * sin(s.time * lerp(9.0, 23.0, pick / share) + pick * 90.0);
    float body = 1.0 - smoothstep(0.35, 1.0, length(gap / float2(size, size * 2.3)));
    return body * glint;
}

void BurnOver(inout float4 base, float3 color, float alpha)
{
    alpha = saturate(alpha);
    base = float4(color * alpha, alpha) + base * (1.0 - alpha);
}

float2 BurnWarp(float2 uv, BurnState s)
{
    float2 q = float2(uv.x * s.aspect, uv.y);
    float2 rim = abs(uv * 2.0 - 1.0);
    float near = saturate(max(rim.x * rim.x, (1.0 - uv.y) * (1.0 - uv.y)) * 1.15);
    float2 flow = float2(BurnNoise(float2(q.x * 7.0, q.y * 5.0 - s.time * 2.7)), BurnNoise(float2(q.x * 6.0 + 31.0, q.y * 4.0 - s.time * 2.1 + 9.0))) - 0.5;
    flow += 0.5 * (float2(BurnNoise(float2(q.x * 17.0, q.y * 12.0 - s.time * 5.1)), BurnNoise(float2(q.x * 15.0 + 11.0, q.y * 11.0 - s.time * 4.3))) - 0.5);
    return flow * (s.power * (0.3 + 0.7 * s.flames) * lerp(0.0028, 0.021, near) * (1.0 - 0.75 * s.calm * (1.0 - near))) * float2(1.0 / s.aspect, 1.0);
}

float BurnSmoke(float2 q, BurnState s)
{
    float2 p = float2(q.x - s.sway.x * q.y, q.y);
    float roll = BurnFractal(float2(p.x * 1.9 + 3.0, p.y * 1.5 - s.time * 0.55));
    float curl = BurnFractal(float2(p.x * 4.2 + roll * 1.7, p.y * 3.1 - s.time * 0.95 + 7.0));
    return roll * 0.6 + curl * 0.4;
}

float4 BurnScreen(float2 uv, BurnState s, float3 scene, float seen)
{
    float2 q = float2(uv.x * s.aspect, uv.y);
    float2 rim = abs(uv * 2.0 - 1.0);
    float sides = pow(rim.x, 3.2);
    float close = 1.0 - (1.0 - sides) * (1.0 - pow(rim.y, 3.4) * (uv.y > 0.5 ? 1.0 : 0.9));
    float beat = 0.5 + 0.5 * s.pulse;
    float open = (1.0 - 0.45 * s.calm) * (0.6 + 0.4 * s.flames);

    float luma = dot(scene, float3(0.3, 0.55, 0.15));
    float3 baked = lerp(scene, luma.xxx, 0.08) * float3(1.1, 0.88, 0.7) + float3(0.03, 0.006, 0.0);
    float4 result = float4(lerp(scene, baked, 0.85 * s.power) * seen, seen);

    float smoke = BurnSmoke(q, s);
    float veil = smoothstep(0.24, 1.0, close * (0.35 + 1.25 * smoke) + 0.16 * uv.y * smoke);
    float under = saturate(1.15 - uv.y) * 0.5 + 0.35 * sides;
    float3 soot = lerp(float3(0.022, 0.012, 0.009), float3(0.34, 0.062, 0.008), saturate(under * (0.35 + 0.65 * beat) * (1.35 - smoke)));
    BurnOver(result, soot, veil * 0.92 * s.power * open);
    result.rgb += float3(0.34, 0.055, 0.004) * pow(close, 1.8) * s.power * open * (0.25 + 0.75 * beat) * (0.4 + smoke);

    [branch] if (s.flames * s.power > 0.004)
    {
        float back = BurnBody(q, s, 1.25, 3.0, 2.2);
        BurnOver(result, BurnRamp(back * 0.5), smoothstep(0.12, 0.3, back) * 0.94 * s.flames);
        float front = BurnBody(q, s, 0.95, 11.0, 2.8);
        BurnOver(result, BurnRamp(front), smoothstep(0.11, 0.28, front) * 0.98 * s.flames);
        float spark = BurnSparks(q, s, 7.0, 0.62, 2.0, 0.11 * s.power) + BurnSparks(q, s, 12.0, 0.85, 8.0, 0.18 * s.power) + 0.8 * BurnSparks(q, s, 19.0, 0.5, 5.0, 0.16 * s.power);
        BurnOver(result, float3(1.0, 0.56, 0.12), spark * s.flames * (1.0 - 0.6 * s.calm));
    }
    return result;
}

#endif
