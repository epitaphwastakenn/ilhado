#ifndef ILHADO_VULTO_WEAVE
#define ILHADO_VULTO_WEAVE

float VultoTwill(float2 at, float thread)
{
    float2 p = at / thread;
    float rib = sin((p.x + p.y) * 3.14159265);
    float cross = sin((p.x - p.y) * 3.14159265) * 0.30;
    return rib * (0.75 + cross) + (FxNoise(p * float2(0.9, 0.23)) - 0.5) * 0.9;
}

float VultoPlain(float2 at, float thread)
{
    float2 p = at / thread * 3.14159265;
    return sin(p.x) * sin(p.y) + (FxNoise(at / thread * 0.4) - 0.5) * 0.6;
}

float VultoPores(float3 at)
{
    float fine = FxNoise3(at * 1150.0);
    float pit = smoothstep(0.62, 0.90, FxNoise3(at * 720.0 + 9.7));
    float lines = FxNoise3(at * float3(520.0, 230.0, 520.0) + 3.1);
    return fine * 0.45 + lines * 0.55 - pit * 0.55;
}

float3 VultoRelief(float3 position, float3 normal, float height)
{
    float3 along = ddx(position);
    float3 across = ddy(position);
    float3 first = cross(across, normal);
    float3 second = cross(normal, along);
    float whole = dot(along, first);
    float3 slope = sign(whole) * (ddx(height) * first + ddy(height) * second);
    return normalize(max(1e-9, abs(whole)) * normal - slope);
}

void VultoWeave(float3 rest, half3 restNormal, float3 position, half canopy, inout float3 normal, inout half4 color, half2 look)
{
    normal = normalize(normal);
    float pixel = max(length(ddx(rest)), length(ddy(rest)));
    float3 side = abs(restNormal);
    float2 flat = side.z > side.x && side.z > side.y ? rest.xy : side.x > side.y ? rest.zy : rest.xz;
    flat = float2(flat.x * 0.94 + flat.y * 0.05, flat.y);
    float gloss = look.x;
    float skin = (1.0 - smoothstep(0.004, 0.02, abs(gloss - 0.34))) * (1.0 - canopy);
    float wool = (1.0 - smoothstep(0.004, 0.02, abs(gloss - 0.22))) * step(0.4, look.y) * (1.0 - canopy);
    float silk = (1.0 - smoothstep(0.004, 0.02, abs(gloss - 0.55))) * (1.0 - canopy);
    float cotton = (1.0 - smoothstep(0.004, 0.02, abs(gloss - 0.12))) * smoothstep(0.3, 0.5, color.g) * (1.0 - canopy);
    float height = 0.0;
    float tone = 0.0;

    float near = saturate(1.75 - pixel * 1350.0);
    float rib = VultoTwill(flat, 0.0017);
    height += wool * near * rib * 0.00008;
    tone += wool * near * rib * 0.17;
    float slub = FxNoise(flat * float2(900.0, 110.0)) + FxNoise(flat * float2(120.0, 800.0)) - 1.0;
    float middle = saturate(1.6 - pixel * 520.0);
    tone += wool * middle * slub * 0.22;
    height += wool * middle * slub * 0.00008;

    float satin = VultoTwill(float2(flat.x, -flat.y), 0.0019);
    height += silk * near * satin * 0.00009;
    tone += silk * near * satin * 0.20;

    float weft = VultoPlain(flat, 0.00085);
    float close = saturate(1.7 - pixel * 5200.0);
    height += cotton * close * weft * 0.00006;
    tone += cotton * close * weft * 0.05;

    float grain = VultoPores(rest);
    float open = saturate(1.6 - pixel * 1500.0);
    float broad = FxNoise3(rest * 190.0) * 0.6 + FxNoise3(rest * 75.0) * 0.4;
    height += skin * (open * grain * 0.00011 + saturate(1.6 - pixel * 420.0) * broad * 0.00030);
    tone += skin * (open * (grain - 0.35) * 0.17 + (broad - 0.5) * 0.10);

    normal = VultoRelief(position, normal, height);
    color.rgb *= half(max(0.2, 1.0 + tone));
    float oil = saturate(1.0 - abs(rest.x) / 0.030) * smoothstep(1.735, 1.755, rest.y) * smoothstep(0.03, 0.07, rest.z);
    vultoOil = half(lerp(1.0, (0.55 + broad * 0.9 + oil * 0.8) * (1.0 + open * (grain - 0.3) * 0.7), skin));
}

#endif
