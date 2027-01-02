#ifndef ILHADO_GRASS
#define ILHADO_GRASS

#define UNITY_INDIRECT_DRAW_ARGS IndirectDrawIndexedArgs
#include "UnityIndirect.cginc"
#include "FxLit.hlsl"
#include "BurnMap.hlsl"
#include "PlantWind.hlsl"
#include "PlantShove.hlsl"
#include "Lume.hlsl"

struct Tuft
{
    float3 position;
    float yaw;
    float size;
    float tone;
    float2 slope;
};

struct GrassPlot
{
    float4 tip;
    float4 glow;
    float4 born;
};

StructuredBuffer<Tuft> _Tufts;
StructuredBuffer<GrassPlot> _GrassPlots;
float _GrassPage;
float4 _GrassReach;
float4 _GrassLight;
float4 _GrassTip;
float4 _GrassLook;
float4 _GrassTipDead;
float4 _GrassFar;
float4 _GrassFarShape;
float4 _GroundLook;

TEXTURE2D(_BaseMap);
SAMPLER(sampler_BaseMap);
TEXTURE2D(_GroundColors);
SAMPLER(sampler_GroundColors);
float4 _GroundColorsArea;

CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    half4 _Char;
CBUFFER_END

struct GrassInput
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
    float3 leanOS : TEXCOORD1;
    uint id : SV_InstanceID;
};

struct GrassVaryings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    half4 normalWS : TEXCOORD1;
    half4 color : TEXCOORD2;
    half3 glow : TEXCOORD3;
};

half3 GrassGround(float3 root, float away, half broad)
{
    half3 ground = SAMPLE_TEXTURE2D_LOD(_GroundColors, sampler_GroundColors, (root.xz - _GroundColorsArea.xy) * _GroundColorsArea.z, 0).rgb;
    #if defined(_GRASS_FAR)
    half grass = saturate((ground.g - max(ground.r, ground.b) - 0.01) * 9.0);
    ground *= 1.0 + broad * 0.26 * half(lerp(0.45, 1.0, saturate(1.0 - away / 130.0)) * _GroundLook.x);
    ground *= lerp(half3(1.0, 1.0, 1.0), lerp(half3(1.12, 1.03, 0.8), half3(0.86, 0.98, 1.02), saturate(broad * 1.7 + 0.5)), grass * half(_GroundLook.y));
    #endif
    return ground;
}

half3 GrassGlow(float4 glow, float3 root, float tone, float along, float grow, float burnt, float dots, half3 color)
{
    half pulse = half(0.85 + 0.15 * sin(_LumeMood.z * 0.9 + tone * 9.0) + 0.45 * smoothstep(0.72, 1.0, sin(dot(root.xz, float2(0.021, 0.013)) - _LumeMood.z * 0.23)));
    half power = half(glow.a * _LumeMood.x * saturate(grow)) * pulse * (1.0 + 1.6 * LumeWake(root)) * (1.0 - saturate(burnt * 3.0));
    return half3(glow.rgb) * (power * lerp(half(along * along * along), 3.4, half(dots))) + color * LumeAt(root + float3(0.0, 0.4, 0.0)) * (0.55 + 0.45 * along);
}

GrassVaryings GrassVert(GrassInput v)
{
    GrassVaryings o = (GrassVaryings)0;
    InitIndirectDrawArgs(0);
    uint index = GetIndirectInstanceID_Base(v.id);
    Tuft tuft = _Tufts[index];
    GrassPlot plot = _GrassPlots[index / (uint)_GrassPage];
    float3 root = tuft.position;
    float away = distance(root, _WorldSpaceCameraPos);
    float grow = saturate((_GrassFar.w - plot.born.x) * 0.7);
    half broad = 0.0;
    float yaw = tuft.yaw;
    float size = abs(tuft.size);
    #if defined(_GRASS_FAR)
    float4 look = tuft.size < 0.0 ? _GrassTipDead : _GrassTip;
    float tone = frac(tuft.tone * 5.3);
    float last = _GrassFar.y * lerp(_GrassFarShape.x, 1.0, tuft.tone);
    float enter = _GrassFar.x * lerp(0.5, 0.66, frac(tuft.tone * 7.31));
    grow *= (1.0 - smoothstep(last * _GrassFarShape.y, last, away)) * smoothstep(enter, enter + _GrassFar.x * 0.3, away) * (1.0 - v.uv.y * smoothstep(80.0, 104.0, away));
    float code = floor(yaw / 8.0);
    yaw -= code * 8.0;
    broad = half(code / 200.0 - 0.5);
    float travel = saturate((away - _GrassFar.x) / max(1.0, _GrassFar.y - _GrassFar.x));
    float3 local = v.positionOS.xyz * size;
    local.xz *= 1.0 + _GrassFarShape.z * travel;
    float settle = lerp(_GrassFarShape.w, 1.0, smoothstep(0.0, 0.92, travel));
    float side01 = 0.24 * (1.0 - settle);
    #else
    float4 look = plot.tip;
    float tone = tuft.tone;
    float last = _GrassReach.y * lerp(0.8, 1.0, frac(tuft.tone * 7.31));
    grow *= (1.0 - smoothstep(last * 0.68, last, away)) * smoothstep(0.35, 1.5, away);
    float3 local = lerp(v.positionOS.xyz, v.leanOS, smoothstep(_GrassReach.z, _GrassReach.w, away)) * size;
    local.xz *= 1.0 + _GrassLook.x * saturate((away - 5.0) / 26.0);
    float settle = _GrassFarShape.w * smoothstep(_GrassReach.x * 0.4, _GrassReach.y, away);
    float side01 = 0.24 * (1.0 - settle);
    #endif
    UNITY_BRANCH
    if (grow <= 0.001) return o;
    half4 burn = SampleBurn(root.xz);
    grow *= 1.0 - smoothstep(0.35, 0.85, burn.r);
    float s, c;
    sincos(yaw, s, c);
    local.y *= grow;
    local.xz *= saturate(grow * 1.6);
    float3 offset = float3(local.x * c + local.z * s, local.y, local.z * c - local.x * s);
    offset.y += dot(tuft.slope, offset.xz);
    float3 position = root + offset;
    float rise = max(local.y, 0.0);
    UNITY_BRANCH
    if (away < 140.0) position = lerp(PlantShove(PlantBend(position, root, rise, 1.0), root, rise, 1.1), position, smoothstep(70.0, 140.0, away));
    float along = saturate(v.positionOS.y);
    float3 up = normalize(float3(-tuft.slope.x, 1.0, -tuft.slope.y));
    float3 side = float3(v.normalOS.x * c + v.normalOS.z * s, 0.0, v.normalOS.z * c - v.normalOS.x * s);
    half3 ground = GrassGround(root, away, broad);
    half own = half(look.a) * half(0.7 + 0.6 * tone);
    half3 tip = lerp(ground * half3(_GrassLight.rgb), half3(look.rgb), saturate(own));
    half3 color = lerp(lerp(ground * _GrassLook.y, half3(look.rgb) * 0.5, saturate(own * own)), tip, along);
    color *= 1.0 + _GrassLook.w * (1.0 - settle) * (frac(tuft.tone * 3.7) - 0.5);
    color = lerp(ground, color, saturate(grow * 1.3) * (1.0 - settle));
    if (v.uv.x > 0.0005) color = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, v.uv, 0).rgb;
    color = lerp(color, _Char.rgb, saturate(burn.r * 3.0));
    half3 glow = 0.0;
    UNITY_BRANCH
    if (plot.glow.a > 0.0) glow = GrassGlow(plot.glow, root, tone, along, grow * (1.0 - settle), burn.r, step(0.0005, v.uv.x), color);
    o.glow = glow;
    o.positionWS = position;
    half shade = 1.0;
    #if defined(_GRASS_FAR)
    shade = SunShade(root + float3(0.0, 0.25, 0.0));
    #endif
    o.normalWS = half4(normalize(up + side * side01), shade);
    o.positionCS = TransformWorldToHClip(position);
    o.color = half4(color, saturate((color.g - max(color.r * 0.9, color.b)) * 8.0) * along * _GrassLook.z * (1.0 - settle));
    return o;
}

half3 GrassFarLit(float3 positionWS, half3 normalWS, half3 albedo, float4 positionCS, half leaf, half shade)
{
    half3 light = SampleSH(normalWS);
    Light sun = GetMainLight();
    light += sun.color * (sun.distanceAttenuation * shade * saturate(dot(normalWS, sun.direction)));
    UNITY_BRANCH
    if (leaf > 0.01 && _SkyMood.w > 1.5) light += sun.color * half3(1.0, 0.94, 0.5) * FxThrough(positionWS, normalWS, sun.direction, leaf, shade);
    #if defined(_ADDITIONAL_LIGHTS)
    InputData inputData = (InputData)0;
    inputData.positionWS = positionWS;
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(positionCS);
    uint count = GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(count)
        Light lamp = GetAdditionalLight(lightIndex, positionWS, half4(1.0, 1.0, 1.0, 1.0), true);
        light += lamp.color * (lamp.distanceAttenuation * lamp.shadowAttenuation * saturate(dot(normalWS, lamp.direction)));
    LIGHT_LOOP_END
    #endif
    light += LampFar(positionWS, normalWS);
    return albedo * light * 0.96;
}

half4 GrassFrag(GrassVaryings i) : SV_Target
{
    #if defined(_GRASS_FAR)
    half3 color = GrassFarLit(i.positionWS, normalize(i.normalWS.xyz), i.color.rgb, i.positionCS, i.color.a, i.normalWS.w) + i.glow;
    #else
    half3 color = FxLitLeaf(i.positionWS, normalize(i.normalWS.xyz), i.color.rgb, i.positionCS, i.color.a) + i.glow;
    #endif
    return half4(FxOpaqueFog(color, i.positionCS), 1.0);
}

#endif
