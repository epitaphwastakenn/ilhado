#ifndef ILHADO_WATER_DEPTHS
#define ILHADO_WATER_DEPTHS

float4 _SeaMurk;
float4 _SeaMurkShape;

float3 SeaSunBelow()
{
    float3 bent = refract(-_SeaSunDirection.xyz, float3(0.0, 1.0, 0.0), 0.75);
    return normalize(float3(-bent.x, max(-bent.y, 0.4), -bent.z));
}

float SeaDaylight(float depth)
{
    return exp(-max(depth, 0.0) * _SeaMurkShape.y);
}

float3 SeaGloom(float3 ray, float depth)
{
    float3 light = _SeaAmbient.rgb * 0.8 + _SeaSun.rgb * saturate(_SeaSunDirection.y * 1.3 + 0.05) * 0.75;
    float3 tint = lerp(_SeaMurk.rgb, _SeaDeep.rgb * 1.6, 1.0 - exp(-max(depth, 0.0) * 0.12));
    float tilt = lerp(0.3, 0.78, smoothstep(-0.8, 0.0, ray.y)) + 0.7 * smoothstep(-0.05, 1.0, ray.y);
    float sun = pow(saturate(dot(ray, SeaSunBelow())), 6.0) * saturate(_SeaSunDirection.y * 3.0);
    return tint * light * (tilt + sun * 0.9) * SeaDaylight(depth);
}

float3 SeaVeil(float3 color, float3 ray, float dist, float depth)
{
    float3 kept = exp(-_SeaAbsorb.rgb * dist * _SeaMurkShape.z);
    float fill = 1.0 - exp(-dist * _SeaMurkShape.x);
    return color * kept + SeaGloom(ray, depth) * fill;
}

float SeaShafts(float3 origin, float3 ray, float reach, float noise)
{
    float3 sun = SeaSunBelow();
    float2 slide = sun.xz / sun.y;
    float far = min(reach, 26.0);
    float stride = far / 16.0;
    float sum = 0.0;
    [loop] for (int i = 0; i < 16; i++)
    {
        float t = (i + noise) * stride;
        float3 p = origin + ray * t;
        float depth = SEA_LEVEL - p.y;
        if (depth < 0.0) break;
        float2 q = p.xz + slide * depth;
        float a = SAMPLE_TEXTURE2D_LOD(_SeaFoam, sampler_LinearRepeat, q * 0.043 + _SeaWind.xy * 0.006, 2.5).b;
        float b = SAMPLE_TEXTURE2D_LOD(_SeaFoam, sampler_LinearRepeat, float2(q.y, -q.x) * 0.031 - _SeaWind.zw * 0.008, 2.5).a;
        sum += pow(saturate(a * 2.3 + b * 1.25 - 0.78), 1.4) * exp(-depth * 0.17) * exp(-t * 0.07);
    }
    float toward = 0.3 + 0.7 * pow(saturate(dot(ray, sun) * 0.5 + 0.5), 3.0);
    return sum * stride * toward * saturate(_SeaSunDirection.y * 2.5);
}

float3 SeaBeams(float3 origin, float3 ray, float reach, float noise)
{
    float3 tint = _SeaMurk.rgb * 1.5 + 0.1;
    return _SeaSun.rgb * tint * (SeaShafts(origin, ray, reach, noise) * 0.16 * SeaDaylight((SEA_LEVEL - origin.y) * 0.5));
}

float3 SeaSubmerged(float2 uv, float3 origin, float3 ray, float noise)
{
    float depth = SEA_LEVEL - origin.y;
    float raw = EnvRawDepth(uv);
    float3 target = EnvPosition(uv, raw);
    float dist = distance(target, origin);
    float2 wobble = float2(sin(uv.y * 21.0 + _SeaClock.y * 1.9), cos(uv.x * 17.0 + _SeaClock.y * 1.6)) * 0.0016 * saturate(dist * 0.12);
    float3 color = EnvColor(clamp(uv + wobble, 0.001, 0.999));
    float below = SEA_LEVEL - target.y;
    if (below > 0.0)
    {
        float3 sun = SeaSunBelow();
        float caustic = SeaCaustics(target.xz + sun.xz / sun.y * below, saturate(below * 0.12) * 1.6 + dist * 0.03);
        float strength = saturate(below * 1.5) * exp(-below * 0.12) * saturate(_SeaSunDirection.y * 3.0) * EnvShadow(target);
        color *= SeaDaylight(below) * (0.72 + caustic * strength * _SeaMurkShape.w * saturate(SeaLuma(_SeaSun.rgb)));
    }
    float path = ray.y > 0.001 ? min(dist, (depth + 0.4) / ray.y) : dist;
    color = SeaVeil(color, ray, path, depth);
    float3 beams = 0.0;
    [branch] if (ray.y <= 0.06 || (depth + 0.9) / max(ray.y, 0.001) >= dist) beams = SeaBeams(origin, ray, path, noise);
    return color + beams;
}

float3 SeaCeiling(SeaSurfaceInput i, float noise)
{
    float3 toEye = _WorldSpaceCameraPos.xyz - i.position;
    float dist = length(toEye);
    float3 view = toEye / dist;
    float2 p = i.position.xz;
    float4 map = SeaMapAt(p);
    float fade = SwellFade(dist);
    SeaPoint sea = SeaAt(p, map, fade);
    float e = 0.1 + dist * 0.005;
    float2 slope = float2(SeaHeight(p + float2(e, 0.0), fade), SeaHeight(p + float2(0.0, e), fade));
    slope = (slope - sea.height) / e;
    float sparkle;
    float churn;
    float2 ripple = SeaRipples(p, 0.3, sparkle) / (1.0 + dist * 0.05) + SeaRingSlope(p, churn);
    float3 normal = normalize(float3(slope.x + ripple.x, -1.0, slope.y + ripple.y));
    float3 ray = -view;
    float inside = saturate(dot(view, normal));
    float sine = 1.33 * 1.33 * (1.0 - inside * inside);
    float window = smoothstep(1.06, 0.9, sine);
    float outside = sqrt(saturate(1.0 - sine));
    float mirror = lerp(1.0, 0.02 + 0.98 * pow(1.0 - outside, 5.0), window);
    float depth = SEA_LEVEL - _WorldSpaceCameraPos.y;
    float2 bend = EnvViewDirection(float3(normal.x, 0.0, normal.z)).xy * 0.16;
    float3 above = EnvColor(clamp(i.uv + bend, 0.002, 0.998));
    float3 out3 = refract(ray, normal, 1.33);
    float sun = dot(out3, out3) > 0.5 ? saturate(dot(out3, _SeaSunDirection.xyz)) : 0.0;
    above = above * 1.9 + _SeaSun.rgb * (0.1 + pow(sun, 24.0) * 1.0 + pow(sun, 400.0) * 10.0);
    float3 bounce = reflect(ray, normal);
    bounce.y = -abs(bounce.y);
    float3 inner = SeaGloom(bounce, depth * 0.4) * 1.05;
    float drop = max(-map.y, 0.3);
    float fall = drop / max(-bounce.y, 0.05);
    float eye;
    float2 spot = EnvProject(i.position + bounce * fall, eye);
    float2 rim = smoothstep(0.0, 0.3, spot) * smoothstep(0.0, 0.3, 1.0 - spot);
    float seen = eye > 0.0 ? rim.x * rim.y * exp(-fall * 0.09) : 0.0;
    float3 kept = exp(-_SeaAbsorb.rgb * min(fall, 12.0) * 0.8) * SeaDaylight(depth);
    float3 bed = float3(0.33, 0.31, 0.24) * (_SeaAmbient.rgb + _SeaSun.rgb * saturate(_SeaSunDirection.y + 0.1) * 0.6) * kept + inner * 0.45;
    inner = lerp(inner, bed, exp(-fall * 0.12) * 0.75);
    inner = lerp(inner, EnvColor(saturate(spot)) * kept + SeaGloom(bounce, depth * 0.4) * 0.47, seen * 0.75);
    float3 color = lerp(above, inner, mirror);
    float glow = saturate(0.35 + dot(ripple + slope, float2(1.3, 1.1)) * 2.4);
    color += _SeaMurk.rgb * _SeaSun.rgb * glow * 0.22 * saturate(_SeaSunDirection.y * 2.0) * mirror;
    float4 lace = SAMPLE_TEXTURE2D(_SeaFoam, sampler_LinearRepeat, p * 0.19 + _SeaWind.xy * 0.012);
    float jag = sea.phase + (lace.g - 0.5) * 0.07;
    float roll = jag > 0.5 ? smoothstep(0.86, 0.96, jag) : exp(-max(jag, 0.0) * 9.0);
    float foam = saturate(smoothstep(0.25, 0.7, roll * sea.broken) + smoothstep(0.0, 0.4, lace.r - 1.0 + exp(-sea.phase * 3.6) * sea.broken));
    float3 cloud = (_SeaAmbient.rgb + _SeaSun.rgb * 0.5) * lerp(_SeaMurk.rgb, 1.0, 0.55);
    color = lerp(color, cloud, foam * 0.75);
    return SeaVeil(color, ray, dist, depth) + SeaBeams(_WorldSpaceCameraPos.xyz, ray, dist, noise);
}

#endif
