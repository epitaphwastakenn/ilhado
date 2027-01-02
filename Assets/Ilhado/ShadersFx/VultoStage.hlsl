#ifndef ILHADO_VULTO_STAGE
#define ILHADO_VULTO_STAGE

#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

#define VULTO_LIMBS 11
#define VULTO_GLOW_STEPS 6

static half vultoOil = 1.0;

float4 _VultoStage;
float4 _VultoLamp;
float4 _VultoLampTint;
float4 _VultoBack;
float4 _VultoBackTint;
float4 _VultoGlow;
float4 _VultoSpan;
float4 _VultoGate;
float4 _VultoGateFrom;
float4 _VultoGateAlong;
float4 _VultoGaze;
float4 _VultoTune;
float4 _VultoFrom[VULTO_LIMBS];
float4 _VultoTo[VULTO_LIMBS];
float4 _VultoRim;
float4 _VultoAxis;

float VultoGrain(float2 pixel)
{
    return frac(52.9829189 * frac(dot(floor(pixel), float2(0.06711056, 0.00583715)))) - 0.5;
}

float3 VultoDither(float3 color, float2 pixel)
{
    float3 shown = LinearToSRGB(max(color, 0.0));
    return SRGBToLinear(max(shown + VultoGrain(pixel) * (1.4 / 255.0) * saturate(shown * 400.0), 0.0));
}

float VultoLimb(float3 origin, float3 way, float3 a, float3 b, float radius, float reach, float wide)
{
    float3 along = b - a;
    float3 back = origin - a;
    float mixed = dot(way, along);
    float size = max(1e-5, dot(along, along));
    float start = dot(way, back);
    float share = dot(along, back);
    float under = max(1e-5, size - mixed * mixed);
    float t = max(0.0, (mixed * share - size * start) / under);
    float s = saturate((mixed * t + share) / size);
    t = max(0.0, dot(a + along * s - origin, way));
    float away = length(origin + way * t - a - along * s);
    float soft = 0.004 + wide * t;
    return smoothstep(radius - soft, radius + soft, away) + step(reach, t) + 1.0 - smoothstep(0.0, max(0.004, (radius - 0.07) * 1.1), t);
}

float VultoRoof(float3 origin, float3 way, float reach, float wide)
{
    float facing = dot(way, _VultoAxis.xyz);
    float t = dot(_VultoRim.xyz - origin, _VultoAxis.xyz) / (abs(facing) < 0.02 ? 0.02 : facing);
    float3 spot = origin + way * t - _VultoRim.xyz;
    float away = length(spot - _VultoAxis.xyz * dot(spot, _VultoAxis.xyz));
    float soft = 0.015 + wide * max(0.0, t);
    return t <= 0.0 || t >= reach ? 1.0 : smoothstep(_VultoRim.w - soft, _VultoRim.w + soft, away);
}

float VultoShadow(float3 origin, float3 way, float reach, float wide)
{
    float open = 1.0;
    [unroll] for (int k = 0; k < VULTO_LIMBS; k++) open = min(open, VultoLimb(origin, way, _VultoFrom[k].xyz, _VultoTo[k].xyz, _VultoFrom[k].w, reach, wide));
    return saturate(open) * VultoRoof(origin, way, reach, wide);
}

void VultoGlance(inout float3 position, inout float3 normal, float gloss)
{
    if (gloss < 0.9 || dot(_VultoGaze, _VultoGaze) < 1e-8) return;
    float3 middle = float3(position.x < 0.0 ? -0.031 : 0.031, 1.7845, 0.0655);
    float s;
    float c;
    float3 away = position - middle;
    sincos(-_VultoGaze.y, s, c);
    away = float3(away.x, away.y * c - away.z * s, away.y * s + away.z * c);
    normal = float3(normal.x, normal.y * c - normal.z * s, normal.y * s + normal.z * c);
    sincos(_VultoGaze.x, s, c);
    away = float3(away.x * c + away.z * s, away.y, away.z * c - away.x * s);
    normal = float3(normal.x * c + normal.z * s, normal.y, normal.z * c - normal.x * s);
    position = middle + away;
}

float2 VultoGatePlace(float3 spot)
{
    float3 from = spot - _VultoGateFrom.xyz;
    return float2(dot(from, _VultoGateAlong.xyz), from.y);
}

void VultoClip(float3 positionWS)
{
    [branch] if (_VultoGateAlong.w > 0.0)
    {
        float beyond = -(dot(positionWS, _VultoGate.xyz) + _VultoGate.w);
        if (beyond > 0.0)
        {
            float3 way = positionWS - _WorldSpaceCameraPos;
            float before = dot(_WorldSpaceCameraPos, _VultoGate.xyz) + _VultoGate.w;
            float2 place = VultoGatePlace(_WorldSpaceCameraPos + way * (before / max(1e-4, before + beyond)));
            clip(min(min(place.x, _VultoGateFrom.w - place.x), min(place.y, _VultoGateAlong.w - place.y)));
        }
    }
}

half VultoSharp(half3 normal, half3 view, half3 way, half gloss)
{
    half3 mid = normalize(way + view);
    half sharp = exp2(3.0 + gloss * 7.5);
    return pow(saturate(dot(normal, mid)), sharp) * (sharp + 8.0) * 0.04;
}

half4 VultoStaged(float3 positionWS, float3 normalWS, half4 color, half2 look, half canopy, float2 pixel)
{
    half3 normal = half3(normalize(normalWS));
    half3 view = half3(normalize(_WorldSpaceCameraPos - positionWS));
    half gloss = look.x;
    half sheen = look.y;
    half shade = color.a;
    half eye = step(0.9, gloss) * (1.0 - canopy);
    half skin = (1.0 - smoothstep(0.004, 0.02, abs(gloss - 0.34))) * (1.0 - canopy);
    half facing = saturate(dot(normal, view));
    half rim = pow(1.0 - facing, 3.0);
    half cloth = 1.0 - saturate(max(skin, eye) + smoothstep(0.08, 0.3, color.g));
    half3 tint = lerp(half3(color.rgb), dot(half3(color.rgb), half3(0.33, 0.34, 0.33)) * half(_VultoStage.w) * half3(0.90, 0.97, 1.13), cloth);
    float3 from = positionWS + float3(normal) * 0.022;

    float3 to = _VultoLamp.xyz - positionWS;
    float reach = length(to);
    half3 key = half3(to / reach);
    half lit = half(_VultoLamp.w / (reach * reach + 0.15));
    half open = half(VultoShadow(from, key, reach - 0.1, _VultoLampTint.w));
    half lambert = dot(normal, key);
    half wrap = lerp(0.06, 0.24, skin);
    half diffuse = saturate((lambert + wrap) / (1.0 + wrap));
    half3 bleed = lerp(half3(1.0, 1.0, 1.0), half3(1.28, 0.86, 0.74), skin * half(_VultoTune.x) * saturate(1.0 - abs(diffuse - 0.16) * 5.0));
    half3 lamp = half3(_VultoLampTint.rgb) * lit;
    half3 light = lamp * bleed * (diffuse * lerp(1.0, diffuse, 0.5) * open * lerp(1.0, shade, 0.6));
    half3 shine = lamp * (VultoSharp(normal, view, key, gloss) * saturate(lambert * 4.0) * open * lerp(half(_VultoTune.y), half(_VultoTune.z), eye));

    to = _VultoBack.xyz - positionWS;
    reach = length(to);
    half3 behind = half3(to / reach);
    half edge = saturate(dot(normal, behind) + 0.15) * (0.18 + rim * 1.6);
    light += half3(_VultoBackTint.rgb) * (half(_VultoBack.w / (reach * reach + 0.3)) * edge * half(_VultoStage.z));

    light += lerp(half3(0.30, 0.31, 0.34), half3(0.62, 0.64, 0.70), normal.y * 0.5 + 0.5) * (half(_VultoStage.y) * shade);

    [branch] if (_VultoGlow.w > 0.0)
    {
        half3 sum = 0.0;
        half glint = 0.0;
        [loop] for (int k = 0; k < VULTO_GLOW_STEPS; k++)
        {
            float level = ((k + 0.5) / VULTO_GLOW_STEPS * 2.0 - 1.0) * _VultoSpan.w;
            float3 way = _VultoGlow.xyz + float3(0.0, level, 0.0) - positionWS;
            float far2 = dot(way, way) + 0.04;
            half3 dir = half3(way * rsqrt(far2));
            half gate = saturate(-dot(dir, half3(_VultoGate.xyz)));
            half hit = saturate((dot(normal, dir) + wrap) / (1.0 + wrap));
            half passed = half(VultoShadow(from, dir, sqrt(far2), 0.10)) * gate / half(far2);
            sum += passed * hit;
            glint += passed * VultoSharp(normal, view, dir, min(gloss, 0.62)) * saturate(dot(normal, dir) * 4.0);
        }
        half power = half(_VultoGlow.w) / VULTO_GLOW_STEPS;
        light += sum * (power * lerp(1.0, shade, 0.5));
        shine += glint * power * lerp(half(_VultoTune.y), half(_VultoTune.z) * 0.4, eye);
        shine += sum * power * rim * 0.05;
    }

    half3 result = tint * light + shine * vultoOil + light * (sheen * rim * shade * 0.03);
    result = result / (1.0 + max(result.r, max(result.g, result.b)) * half(_VultoTune.w));
    [branch] if (_VultoGateAlong.w > 0.0)
    {
        float beyond = -(dot(positionWS, _VultoGate.xyz) + _VultoGate.w);
        half white = half(1.0 - exp(-max(0.0, beyond) * 3.1));
        result = lerp(result, half3(1.0, 1.0, 1.0), white);
    }
    return half4(VultoDither(result, pixel), 1.0);
}

#endif
