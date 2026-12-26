#ifndef ILHADO_GRASS
#define ILHADO_GRASS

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

StructuredBuffer<Tuft> _Tufts;
float _TuftStart;
float4 _GrassReach;
float4 _GrassLight;
float4 _GrassTip;
float4 _GrassLook;
float4 _GrassGlow;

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
    uint id : SV_InstanceID;
};

struct GrassVaryings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    half3 normalWS : TEXCOORD1;
    half4 color : TEXCOORD2;
    half3 glow : TEXCOORD3;
};

GrassVaryings GrassVert(GrassInput v)
{
    GrassVaryings o;
    Tuft tuft = _Tufts[v.id + (uint)_TuftStart];
    float3 root = tuft.position;
    float away = distance(root, _WorldSpaceCameraPos);
    float edge = frac(tuft.tone * 7.31);
    float grow = 1.0 - smoothstep(lerp(_GrassReach.x, _GrassReach.y, edge * 0.7), _GrassReach.y, away);
    grow *= smoothstep(0.35, 1.5, away);
    half4 burn = SampleBurn(root.xz);
    grow *= 1.0 - smoothstep(0.35, 0.85, burn.r);
    float s, c;
    sincos(tuft.yaw, s, c);
    float3 local = v.positionOS.xyz * tuft.size;
    local.xz *= 1.0 + _GrassLook.x * saturate((away - 5.0) / 26.0);
    local.y *= grow;
    local.xz *= saturate(grow * 1.6);
    float3 offset = float3(local.x * c + local.z * s, local.y, local.z * c - local.x * s);
    offset.y += dot(tuft.slope, offset.xz);
    float3 position = root + offset;
    float rise = max(local.y, 0.0);
    position = PlantShove(PlantBend(position, root, rise, 1.0), root, rise, 1.1);
    float along = saturate(v.positionOS.y);
    float3 up = normalize(float3(-tuft.slope.x, 1.0, -tuft.slope.y));
    float3 side = float3(v.normalOS.x * c + v.normalOS.z * s, 0.0, v.normalOS.z * c - v.normalOS.x * s);
    half3 ground = SAMPLE_TEXTURE2D_LOD(_GroundColors, sampler_GroundColors, (root.xz - _GroundColorsArea.xy) * _GroundColorsArea.z, 0).rgb;
    half own = half(_GrassTip.a) * half(0.7 + 0.6 * tuft.tone);
    half3 tip = lerp(ground * half3(_GrassLight.rgb), half3(_GrassTip.rgb), saturate(own));
    half3 color = lerp(lerp(ground * _GrassLook.y, half3(_GrassTip.rgb) * 0.5, saturate(own * own)), tip, along);
    color = lerp(ground, color, saturate(grow * 1.3) * (1.0 - 0.6 * smoothstep(_GrassReach.x * 0.4, _GrassReach.y, away)));
    color *= 1.0 + _GrassLook.w * (frac(tuft.tone * 3.7) - 0.5);
    if (v.uv.x > 0.0005) color = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, v.uv, 0).rgb;
    color = lerp(color, _Char.rgb, saturate(burn.r * 3.0));
    half3 glow = 0.0;
    UNITY_BRANCH
    if (_GrassGlow.a > 0.0)
    {
        half pulse = half(0.85 + 0.15 * sin(_LumeMood.z * 0.9 + tuft.tone * 9.0) + 0.45 * smoothstep(0.72, 1.0, sin(dot(root.xz, float2(0.021, 0.013)) - _LumeMood.z * 0.23)));
        half power = half(_GrassGlow.a * _LumeMood.x * saturate(grow)) * pulse * (1.0 + 1.6 * LumeWake(root)) * (1.0 - saturate(burn.r * 3.0));
        half dots = half(step(0.0005, v.uv.x));
        glow = half3(_GrassGlow.rgb) * (power * lerp(half(along * along * along), 3.4, dots)) + color * LumeAt(root + float3(0.0, 0.4, 0.0)) * (0.55 + 0.45 * along);
    }
    o.glow = glow;
    o.positionWS = position;
    o.normalWS = half3(normalize(up + side * 0.24));
    o.positionCS = TransformWorldToHClip(position);
    o.color = half4(color, saturate((color.g - max(color.r * 0.9, color.b)) * 8.0) * along * _GrassLook.z);
    return o;
}

half4 GrassFrag(GrassVaryings i) : SV_Target
{
    half3 color = FxLitLeaf(i.positionWS, normalize(i.normalWS), i.color.rgb, i.positionCS, i.color.a) + i.glow;
    return half4(FxOpaqueFog(color, i.positionCS), 1.0);
}

#endif
