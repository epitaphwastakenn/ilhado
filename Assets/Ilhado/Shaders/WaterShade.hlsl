#ifndef ILHADO_WATER_SHADE
#define ILHADO_WATER_SHADE

float4 _SeaShallow;
float4 _SeaDeep;
float4 _SeaFreshShallow;
float4 _SeaFreshDeep;
float4 _SeaAbsorb;
float4 _SeaFoamTint;
float4 _SeaLook;
float4 _SeaIce;
float4 _SeaSun;
float4 _SeaSunDirection;
float4 _SeaAmbient;
float _SeaQuality;

struct SeaSurfaceInput
{
    float3 position;
    float2 uv;
    float pixel;
};

float SeaLuma(float3 c)
{
    return dot(c, float3(0.2126, 0.7152, 0.0722));
}

float2 SeaRipples(float2 p, float strength, out float sparkle)
{
    float2 a = SAMPLE_TEXTURE2D(_SeaRipple, sampler_LinearRepeat, p * 0.071 + _SeaWind.xy * 0.021).xy * 2.0 - 1.0;
    float2 b = SAMPLE_TEXTURE2D(_SeaRipple, sampler_LinearRepeat, float2(p.y, -p.x) * 0.163 - _SeaWind.zw * 0.037).yx * float2(-2.0, 2.0) - float2(-1.0, 1.0);
    float2 c = SAMPLE_TEXTURE2D(_SeaRipple, sampler_LinearRepeat, p * 0.41 + _SeaWind.zw * 0.09).xy * 2.0 - 1.0;
    sparkle = saturate(dot(a + b + c, float2(0.6, 0.5)) * 0.9 + 0.35);
    return (a * 0.55 + b * 0.42 + c * 0.24) * strength;
}

float SeaCaustics(float2 p, float blur)
{
    float a = SAMPLE_TEXTURE2D_LOD(_SeaFoam, sampler_LinearRepeat, p * 0.19 + _SeaWind.xy * 0.031, blur).b;
    float b = SAMPLE_TEXTURE2D_LOD(_SeaFoam, sampler_LinearRepeat, float2(p.y, -p.x) * 0.157 - _SeaWind.zw * 0.043 + 0.37, blur).b;
    return min(a, b);
}

float3 SeaLight(float shadow)
{
    return _SeaAmbient.rgb + _SeaSun.rgb * (shadow * saturate(_SeaSunDirection.y * 1.15 + 0.06) * 0.62);
}

float3 SeaTransmit(float path, float depth)
{
    return exp(-_SeaAbsorb.rgb * (path + depth * 0.6));
}

float3 SeaScatter(float depth, float path, float3 light, float fresh)
{
    float3 shallow = lerp(_SeaShallow.rgb, _SeaFreshShallow.rgb, fresh);
    float3 deep = lerp(_SeaDeep.rgb, _SeaFreshDeep.rgb, fresh);
    float3 body = lerp(shallow, deep, 1.0 - exp(-max(depth, 0.0) * _SeaAbsorb.w));
    return body * light * (1.0 - exp(-path * _SeaShallow.w));
}

float4 SeaReflect(float3 origin, float3 ray, float noise)
{
    int count = _SeaQuality > 2.5 ? 27 : _SeaQuality > 1.5 ? 17 : 9;
    float growth = _SeaQuality > 2.5 ? 1.22 : _SeaQuality > 1.5 ? 1.36 : 1.7;
    float reach = _SeaQuality > 1.5 ? 0.35 : 0.5;
    float previous = 0.0;
    float t = 0.0;
    float2 uv = 0.0;
    float eye = 0.0;
    bool found = false;
    [loop] for (int i = 0; i < count; i++)
    {
        t = previous + reach * (0.6 + noise * 0.8);
        uv = EnvProject(origin + ray * t, eye);
        if (any(uv < 0.0) || any(uv > 1.0) || eye <= 0.0) break;
        float gap = eye - EnvEye(EnvRawDepth(uv));
        if (gap > 0.0 && gap < reach * 1.6 + 0.6)
        {
            found = true;
            break;
        }
        previous = t;
        reach *= growth;
    }
    if (!found) return 0.0;
    float low = previous;
    float high = t;
    [loop] for (int k = 0; k < 4; k++)
    {
        float middle = (low + high) * 0.5;
        uv = EnvProject(origin + ray * middle, eye);
        if (eye > EnvEye(EnvRawDepth(uv))) high = middle;
        else low = middle;
    }
    uv = EnvProject(origin + ray * high, eye);
    float2 edge = smoothstep(0.0, 0.09, uv) * smoothstep(0.0, 0.09, 1.0 - uv);
    return float4(EnvColor(saturate(uv)), edge.x * edge.y * saturate(1.0 - t / 120.0));
}

float SeaPlates(float2 p, float4 map, float shift, out float rim)
{
    float2 drift = _SeaWind.xy * 0.0035;
    float gap = SAMPLE_TEXTURE2D(_SeaFoam, sampler_LinearRepeat, p * 0.049 + drift).b;
    float patches = SAMPLE_TEXTURE2D(_SeaFoam, sampler_LinearRepeat, float2(p.y, -p.x) * 0.0061 + drift * 0.4).g;
    float calm = 1.0 - map.z * 0.75;
    float near = smoothstep(11.0, 19.0, map.x + (1.0 - map.w) * 14.0) * (1.0 - smoothstep(48.0, 120.0, map.x) * 0.8);
    float cover = saturate((patches - 0.62 + calm * 0.24) * 3.2) * near * _SeaIce.x;
    float limit = lerp(0.03, 0.3, cover) - shift;
    float plate = smoothstep(limit + 0.012, limit - 0.012, gap) * step(0.04, cover);
    rim = plate * smoothstep(limit - 0.075, limit - 0.005, gap);
    return plate;
}

float SeaRagged(float broad, float fine)
{
    return saturate(1.05 - broad * 1.1 - fine * 0.35) * 0.07;
}

float2 SeaSkin(float2 p)
{
    float2 broad = SAMPLE_TEXTURE2D(_SeaFoam, sampler_LinearRepeat, p * 0.53).rg;
    float2 beads = SAMPLE_TEXTURE2D(_SeaFoam, sampler_LinearRepeat, float2(p.y * 0.8 + p.x * 0.6, p.y * 0.6 - p.x * 0.8) * 1.37 + 0.37).rg;
    return broad * 0.58 + beads * 0.42;
}

float4 SeaFroth(float2 p, float cover, float grain, float3 light, float3 sun)
{
    float2 skin = SeaSkin(p);
    float2 lit = SeaSkin(p + _SeaSunDirection.xz * 0.07);
    float bump = dot(skin - lit, float2(0.5, 0.8));
    float body = smoothstep(0.0, 0.36, cover * 1.5 - (1.0 - skin.x) * 0.84);
    float mound = saturate(0.3 + skin.y * 0.55 + grain * 0.34);
    float3 color = _SeaFoamTint.rgb * (light * lerp(0.66, 1.1, mound) + sun * saturate(lerp(0.44, 1.04, mound) + bump * 1.3)) + _SeaAmbient.rgb * (_SeaClock.z * mound * 1.4);
    color = color * 1.3 / (1.0 + color * 0.62);
    return float4(color, body);
}

static const float2 clingRing[8] = { float2(0.26, 0.0), float2(0.0, 0.26), float2(-0.26, 0.0), float2(0.0, -0.26), float2(0.36, 0.36), float2(-0.36, 0.36), float2(-0.36, -0.36), float2(0.36, -0.36) };

float SeaCling(float3 position, float dist)
{
    float best = 0.0;
    [loop] for (int i = 0; i < 8; i++)
    {
        float2 side = clingRing[i];
        float eye;
        float2 uv = EnvProject(position + float3(side.x, 0.1, side.y), eye);
        if (eye <= 0.0 || any(uv < 0.0) || any(uv > 1.0)) continue;
        float3 gap = EnvPosition(uv, EnvRawDepth(uv)) - position;
        if (gap.y < 0.015 || gap.y > 0.9) continue;
        best = max(best, 1.0 - length(gap.xz) / 0.78);
    }
    return saturate(best) * (1.0 - smoothstep(26.0, 42.0, dist));
}

float SeaFacets(float2 p)
{
    float2 facet = SAMPLE_TEXTURE2D_LOD(_SeaRipple, sampler_LinearRepeat, p * 0.83 + _SeaWind.xy * 0.11, 0).xy + SAMPLE_TEXTURE2D_LOD(_SeaRipple, sampler_LinearRepeat, float2(p.y, -p.x) * 0.57 - _SeaWind.zw * 0.13, 0).xy;
    return smoothstep(1.3, 1.62, facet.x + facet.y * 0.35 - 0.17);
}

float SeaStars(float2 p, float dist)
{
    float octave = log2(max(dist * 0.14, 1.0));
    float low = floor(octave);
    float2 q = p * exp2(-low);
    return lerp(SeaFacets(q), SeaFacets(q * 0.5), octave - low);
}

float3 SeaGlint(float3 view, float2 tilt, float dist, float2 p)
{
    float3 halfway = normalize(_SeaSunDirection.xyz + view);
    float2 gap = halfway.xz / max(halfway.y, 0.02) - tilt;
    float spread = lerp(0.0012, 0.017, smoothstep(4.0, 190.0, dist));
    float density = exp(-dot(gap, gap) / (2.0 * spread)) / (6.2832 * spread);
    float wide = exp(-dot(gap, gap) / (9.0 * spread + 0.03)) / (6.2832 * (4.5 * spread + 0.015));
    float star = SeaStars(p, dist);
    float mirror = 0.02 + 0.98 * pow(1.0 - saturate(dot(view, halfway)), 5.0);
    return _SeaSun.rgb * min((density * 0.62 + wide * star * 3.4) * mirror, 9.0) * saturate(_SeaSunDirection.y * 12.0);
}

float3 SeaAbove(SeaSurfaceInput i, float noise)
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
    float calm = lerp(0.42, 1.0, map.z);
    float churn;
    float2 ripple = SeaRipples(p, 0.34 * calm, sparkle) + SeaRingSlope(p, churn);
    [branch] if (_WxWet.y > 0.01 && dist < 46.0) ripple += WxRings(p) * (_WxWet.y * 1.5 * (1.0 - smoothstep(16.0, 46.0, dist)));
    float3 normal = normalize(float3(-slope.x - ripple.x, 1.0, -slope.y - ripple.y));

    float raw = EnvRawDepth(i.uv);
    float3 floorPoint = EnvPosition(i.uv, raw);
    float path = max(distance(floorPoint, _WorldSpaceCameraPos.xyz) - dist, 0.0);
    float below = max(i.position.y - floorPoint.y, 0.0);
    float edgePath = path;
    float edgeBelow = below;

    float2 bend = EnvViewDirection(float3(normal.x, 0.0, normal.z)).xy * (0.09 * saturate(path * 0.4) / (1.0 + dist * 0.06));
    float2 bentUv = clamp(i.uv + bend, 0.002, 0.998);
    float bentRaw = EnvRawDepth(bentUv);
    float3 bentPoint = EnvPosition(bentUv, bentRaw);
    float bentPath = distance(bentPoint, _WorldSpaceCameraPos.xyz) - dist;
    if (bentPath > 0.0 && bentPoint.y < i.position.y + 0.02)
    {
        floorPoint = bentPoint;
        path = bentPath;
        below = max(i.position.y - floorPoint.y, 0.0);
    }
    else bentUv = i.uv;
    float ebb = smoothstep(_SeaSurfShape.y - 54.0, _SeaSurfShape.y - 8.0, length(p));
    path += ebb * 60.0;
    below += ebb * 30.0;

    float shadow = EnvShadow(i.position);
    float3 lampSoft, lampSpark;
    EnvLamps(i.position, normal, view, i.uv, 140.0, lampSoft, lampSpark);
    float fresh = 1.0 - saturate(map.z * 3.0);
    float3 light = SeaLight(shadow) + lampSoft * 0.35;
    float3 scene = EnvColor(bentUv);
    float3 sunSlide = _SeaSunDirection.xyz / max(_SeaSunDirection.y, 0.25);
    float caustic = 0.0;
    [branch] if (_SeaQuality > 0.5) caustic = SeaCaustics(floorPoint.xz + sunSlide.xz * below, saturate(below * 0.25) * 2.0 + dist * 0.02);
    float causticFade = saturate(below * 2.2) * exp(-below * 0.34) * shadow * saturate(_SeaSunDirection.y * 3.0) * saturate(SeaLuma(_SeaSun.rgb));
    scene *= 1.0 + caustic * causticFade * _SeaLook.x;
    bool hollow = _CavernAir.x > 0.5;
    float3 water = scene * SeaTransmit(path * 0.55, below) + (hollow ? CavernDepths(i.position, below, path, _SeaFreshDeep.rgb * light, _SeaFreshShallow.rgb * light) : SeaScatter(below, path, light, fresh));

    water += _SeaShallow.rgb * light * (sea.face * _SeaLook.y * 1.5 * saturate(below * 1.5));
    float lift = saturate((sea.height - SEA_LEVEL) * 1.9 + 0.12);
    float towards = pow(saturate(dot(view, normalize(-_SeaSunDirection.xyz + float3(0.0, 0.35, 0.0)))), 3.0);
    water += _SeaShallow.rgb * _SeaSun.rgb * (towards * lift * shadow * _SeaLook.y * saturate(below * 0.8));

    float3 flatNormal = normalize(lerp(float3(0.0, 1.0, 0.0), normal, lerp(0.5, 0.34, saturate(dist / 90.0))));
    float facing = saturate(dot(flatNormal, view));
    float fresnel = 0.02 + 0.98 * pow(1.0 - facing, 5.0);
    fresnel = min(fresnel, _SeaLook.z);
    float3 ray = reflect(-view, flatNormal);
    ray.y = abs(ray.y) + 0.01 + 0.2 * smoothstep(12.0, 160.0, dist);
    ray = normalize(ray);
    float3 mirrored;
    [branch] if (hollow)
    {
        float3 bounce = reflect(-view, flatNormal);
        bounce.y = abs(bounce.y) + 0.003;
        mirrored = CavernMirror(i.position, normalize(bounce), 2.5);
        fresnel = min(0.03 + 0.97 * pow(1.0 - facing, 4.2), 0.86);
    }
    else mirrored = SkyMirror(ray, _SeaSunDirection.xyz);
    [branch] if (fresnel > 0.045 && _SeaQuality > 0.5)
    {
        float4 hit = SeaReflect(i.position, ray, noise);
        mirrored = lerp(mirrored, hit.rgb, hit.a);
    }
    float3 color = lerp(water, mirrored, fresnel);

    float sunny = lerp(1.0, saturate(_WxFlash.w * 2.0 + 0.08), saturate(_WxSkyLow.a));
    color += SeaGlint(view, -slope - ripple * 1.6, dist, p) * (shadow * _SeaLook.w * saturate(edgeBelow * 5.0) * sunny);

    color += lampSpark * 1.4;

    float2 drift = _SeaWind.xy * 0.012;
    float4 lace = SAMPLE_TEXTURE2D(_SeaFoam, sampler_LinearRepeat, p * 0.19 + drift);
    float4 broadLace = SAMPLE_TEXTURE2D(_SeaFoam, sampler_LinearRepeat, float2(-p.y, p.x) * 0.077 - drift);
    float web = lace.r * 0.6 + broadLace.r * 0.4;
    float grain = lace.g * 0.55 + broadLace.g * 0.45;

    float far = smoothstep(60.0, 160.0, dist);
    float ragged = SeaRagged(broadLace.g, lace.g) * map.z;
    float brim = max(edgeBelow - ragged, 0.0);
    float shore = lerp(brim / lerp(0.16, 0.34, map.z), abs(map.x + 0.4) / 2.2, far);
    float edge = 1.0 - saturate(max(shore, lerp(edgePath / 1.7, 0.0, far)));
    float pulse = 0.5 + 0.5 * sin(edge * 9.0 - _SeaClock.y * 1.7 + grain * 5.0);
    float rush = lerp(1.0, saturate(1.25 - sea.swash * 1.1), sea.energy);
    float fringe = smoothstep(0.055 + 0.05 * grain, 0.0, brim) * lerp(0.5, 0.95, rush);
    float sheet = edge * lerp(0.56, 0.98, rush) * (0.8 + 0.24 * pulse) + (grain - 0.5) * 0.46 + (web - 0.6) * lerp(0.95, 0.5, rush);
    float rim = max(smoothstep(0.4, 0.86, sheet), fringe);
    rim *= lerp(0.3, 1.0, map.z);
    float cling = 0.0;
    [branch] if (dist < 42.0 && _SeaQuality > 0.5) cling = SeaCling(i.position, dist);
    float collar = smoothstep(0.34, 0.8, cling * (0.92 + 0.22 * sin(cling * 7.0 - _SeaClock.y * 2.1 + broadLace.g * 6.0)) + (web - 0.55) * 0.55 + (grain - 0.5) * 0.3);
    rim = max(rim, collar * step(0.01, cling) * lerp(0.45, 1.0, map.z));
    float jag = sea.phase + (grain - 0.5) * 0.07;
    float roll = jag > 0.5 ? smoothstep(0.9, 0.965, jag) : exp(-max(jag, 0.0) * 13.0);
    float crest = smoothstep(0.35, 0.6, roll * (0.72 + grain * 0.62) * sea.broken);
    float lip = smoothstep(0.93, 0.985, jag) * smoothstep(24.0, 13.0, map.x) * sea.energy * (1.0 - sea.broken) * smoothstep(0.42, 0.7, grain);
    float wash = exp(-sea.phase * 3.6) * sea.broken;
    float trail = smoothstep(0.0, 0.34, web - 1.0 + wash * 1.12);
    float cap = smoothstep(0.66, 0.98, (sea.height - SEA_LEVEL) * 2.0 * map.z + grain * 0.42 - 0.12) * web * 0.5 * fade;
    float wake = smoothstep(0.42, 0.72, churn * 0.75 + grain * 0.36);
    float foam = saturate(max(max(max(rim, crest), wake * 0.85), max(max(trail * 0.9, lip), cap)));
    float3 foamSun = _SeaSun.rgb * (shadow * saturate(dot(normal, _SeaSunDirection.xyz) * 0.75 + 0.2));
    float4 froth = SeaFroth(p + drift * 3.0, foam, grain, _SeaAmbient.rgb * 1.05 + lampSoft * 0.6, foamSun);
    float milk = smoothstep(0.0, 0.7, foam) * 0.5;
    color = lerp(color, (_SeaShallow.rgb * 1.6 + 0.16) * light, milk * saturate(1.0 - froth.a));
    color = lerp(color, froth.rgb, froth.a * _SeaFoamTint.a);

    if (_SeaIce.x > 0.0)
    {
        float rimTop, rimSide;
        float2 under = p + view.xz / max(view.y, 0.2) * 0.12;
        float side = SeaPlates(under, map, 0.0, rimSide);
        float top = SeaPlates(p, map, 0.0, rimTop);
        float3 cold = _SeaAmbient.rgb + _SeaSun.rgb * shadow * saturate(dot(normalize(float3(-slope.x, 1.0, -slope.y)), _SeaSunDirection.xyz)) * 0.85;
        color = lerp(color, float3(0.13, 0.34, 0.45) * cold, side * 0.8);
        float3 sheet = lerp(float3(0.5, 0.66, 0.76), float3(0.86, 0.92, 0.97), saturate(rimTop * 0.9 + grain * 0.7 - 0.1));
        color = lerp(color, sheet * cold, top * 0.95);
        edgeBelow += top;
    }

    float film = smoothstep(0.0, 0.016, edgeBelow - ragged + (1.0 - map.z) * 0.002);
    return lerp(EnvColor(i.uv), color, film);
}

float4 SeaSand(float3 position, float3 view, float dist)
{
    float2 p = position.xz;
    float4 map = SeaMapAt(p);
    float f, reach;
    float level = SwashLevel(p, map, f, reach);
    float g = position.y - SEA_LEVEL;
    float4 lace = SAMPLE_TEXTURE2D(_SeaFoam, sampler_LinearRepeat, p * 0.31);
    float grain = SAMPLE_TEXTURE2D(_SeaFoam, sampler_LinearRepeat, p * 0.057).g;
    float top = (_SeaSurf.z * map.z * map.w * 0.92 + 0.03) * SurfLobes(p) + (grain - 0.5) * 0.06;
    float wet = 1.0 - smoothstep(top * 0.62, top + 0.02, g);
    float drained = saturate((g - level) / max(reach * 0.8, 0.02));
    float sheen = wet * (1.0 - drained) * smoothstep(0.2, 0.4, f + step(g, level)) * smoothstep(-0.1, 0.0, g - level);
    float2 ripple = (lace.rg - 0.5) * 0.05 * (1.0 - sheen);
    float3 normal = normalize(float3(ripple.x + 0.02, 1.0, ripple.y));
    float facing = saturate(dot(normal, view));
    float fresnel = (0.03 + 0.75 * pow(1.0 - facing, 4.0)) * saturate(sheen * 0.9 + wet * 0.16) * smoothstep(-0.12, 0.0, g - level);
    float3 ray = reflect(-view, normal);
    float3 mirrored = SkyMirror(ray, _SeaSunDirection.xyz);
    float glint = pow(saturate(dot(normal, normalize(_SeaSunDirection.xyz + view))), 260.0);
    float3 color = mirrored * fresnel + _SeaSun.rgb * glint * sheen * 1.6 * EnvShadow(position);
    float2 drift = _SeaWind.xy * 0.012;
    float2 fine = SAMPLE_TEXTURE2D(_SeaFoam, sampler_LinearRepeat, p * 0.19 + drift).rg;
    float broad = SAMPLE_TEXTURE2D(_SeaFoam, sampler_LinearRepeat, float2(-p.y, p.x) * 0.077 - drift).g;
    float ridge = g - reach + SeaRagged(broad, fine.y) * map.z;
    float mark = exp(-pow(ridge / (ridge > 0.0 ? 0.006 : 0.015), 2.0)) * smoothstep(0.26, 0.4, f) * (1.0 - smoothstep(0.52, 0.98, f));
    float4 froth = SeaFroth(p + drift * 3.0, mark * lerp(0.95, 0.55, smoothstep(0.4, 0.9, f)), broad, _SeaAmbient.rgb, _SeaSun.rgb * (EnvShadow(position) * 0.62));
    float foam = saturate(froth.a * map.z * map.w * 1.2);
    float3 foamLight = froth.rgb;
    wet *= smoothstep(-0.95, -0.1, g);
    float keep = lerp(1.0, 0.58, wet) * (1.0 - fresnel);
    return float4(lerp(color, foamLight, foam * 0.85), keep * (1.0 - foam * 0.85));
}

#endif
