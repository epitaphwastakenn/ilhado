#ifndef ILHADO_FX_FLORA
#define ILHADO_FX_FLORA

#include "FxLit.hlsl"
#include "VistaFade.hlsl"
#include "BurnMap.hlsl"
#include "PlantWind.hlsl"
#include "PlantShove.hlsl"

TEXTURE2D(_BaseMap);
SAMPLER(sampler_BaseMap);

CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    half4 _BaseColor;
    half4 _Char;
    float _Sink;
    float _Burn;
    float _Blaze;
    float _Keep;
    float4 _Root;
    float _Sway;
CBUFFER_END

float _PlantTrees;
float _PlantReach;

struct FloraInput
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
    half4 color : COLOR;
    float4 coat : TEXCOORD1;
    float4 grain : TEXCOORD2;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct FloraVaryings
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    half3 normalWS : TEXCOORD2;
    half4 burn : TEXCOORD3;
    float4 coat : TEXCOORD4;
    float4 grain : TEXCOORD5;
    float3 spot : TEXCOORD6;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

half3 FloraBark(half3 albedo, float4 grain)
{
    float power = grain.w;
    float3 step3 = fwidth(grain.xyz);
    float close = saturate(1.35 - max(step3.x, max(step3.y, step3.z)) * 1.1);
    float fibre = FxNoise3(grain.xyz) * 0.6 + FxNoise3(grain.xyz * float3(2.3, 2.9, 2.3) + 7.0) * 0.4;
    if (power < 0.0) return albedo * half(1.0 + power * smoothstep(0.6, 0.67, fibre) * close);
    float streak = smoothstep(0.3, 0.7, fibre) * 2.0 - 1.0;
    half3 tone = albedo * half(1.0 + power * streak * close);
    return tone * lerp(half3(0.97, 0.99, 1.03), half3(1.05, 1.0, 0.94), half(saturate(streak * 0.5 + 0.5)) * half(close));
}

half FloraCoat(inout half3 albedo, float4 coat, float3 spot)
{
    float broad = FxNoise3(spot * 3.1 + 11.0);
    float middle = FxNoise3(spot * 8.3 + 3.0);
    float fine = FxNoise3(spot * 23.0 + 17.0);
    float noise = saturate((broad * 0.64 + middle * 0.28 + fine * 0.08 - 0.5) * 1.9 + 0.5);
    float level = coat.z * 1.2 - 0.1 - noise;
    float soft = max(coat.w, fwidth(level));
    half cover = half(smoothstep(-soft, soft, level));
    half3 tone = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, coat.xy, 0).rgb * _BaseColor.rgb;
    half depth = half(saturate(level * 1.6));
    tone *= half(0.8 + 0.12 * middle + 0.1 * fine) + 0.14 * depth;
    albedo = lerp(albedo * lerp(1.0, 0.86, cover), tone, cover);
    return cover;
}

float3 FloraSway(float3 positionWS, float3 positionOS, half bound)
{
    if (_Sway > 0.0)
    {
        if (_PlantTrees < 0.5 && _PlantShoveShape.w < 0.5 && _PlantWhirl.w < 0.004) return positionWS;
        float4x4 place = GetObjectToWorldMatrix();
        float3 root = float3(place._m03, place._m13, place._m23);
        float rise = max(positionWS.y - root.y, 0.0);
        positionWS = PlantShove(positionWS, root, rise, 0.24);
        if (_PlantTrees < 0.5) return positionWS;
        float3 bent = PlantBend(positionWS, root, rise, _Sway);
        float t = _PlantWind.z;
        float3 flutter = float3(sin(positionOS.y * 1.7 + positionOS.z * 1.3 + t * 2.3), 0.6 * sin(positionOS.x * 1.9 + t * 1.9), cos(positionOS.y * 1.4 + positionOS.x + t * 2.0));
        return bent + flutter * (_PlantLook.w * _PlantWind.w * saturate(rise * 0.4 - 0.5));
    }
    float rise = (1.0 - bound) * 2.0;
    return rise > 0.002 ? PlantShove(PlantBend(positionWS, positionWS, rise, 0.8), positionWS, rise, 0.5) : positionWS;
}

float FloraSink(float3 positionWS, half4 low)
{
    if (low.a > 0.5 || _PlantReach <= 0.0) return 0.0;
    float last = max(14.0, low.b * 510.0 * _PlantReach - 42.0);
    return (low.g * 0.72 + 0.04) * smoothstep(last * 0.5, last, distance(positionWS, _WorldSpaceCameraPos));
}

float3 FloraPosition(float3 positionOS, half4 low, out half4 burn)
{
    float3 positionWS = FloraSway(TransformObjectToWorld(positionOS), positionOS, low.r);
    #if defined(FLORA_TREE)
    burn = 0.0;
    #else
    burn = SampleBurn(positionWS.xz);
    positionWS.y -= burn.a * _Sink + FloraSink(positionWS, low);
    #endif
    return positionWS;
}

half FloraBurnt(float3 positionWS, half4 burn, out half blaze)
{
    #if defined(FLORA_TREE)
    float rise = saturate((positionWS.y - _Root.y) / max(0.1, _Root.w));
    float noise = FxNoise3(positionWS * 2.1) * 0.5 + FxNoise3(positionWS * 5.9 + 5.0) * 0.3 + FxNoise3(positionWS * 13.7 + 9.0) * 0.2;
    float climb = lerp(0.3, 0.9, _Blaze);
    float ragged = lerp(0.85, 0.42, _Blaze);
    float front = _Burn * (0.6 + climb + ragged) - rise * climb - noise * ragged;
    blaze = half(smoothstep(0.535, 0.6, front) * _Blaze);
    clip(0.6 - front);
    float charred = smoothstep(-0.02, 0.44, front) * _Blaze;
    float coal = smoothstep(0.46, 0.78, FxNoise3(positionWS * 1.9 + float3(0.0, -_Time.y * 0.9, 0.0)) * 0.6 + noise * 0.4);
    blaze = max(blaze, half(coal * charred * charred * 0.62));
    return half(charred);
    #else
    blaze = 0.0;
    if (max(burn.r, max(burn.a, burn.g)) < 0.004) return 0.0;
    float noise = FxNoise3(positionWS * 4.3) * 0.45 + FxNoise3(positionWS * 11.0 + 5.0) * 0.35 + FxNoise3(positionWS * 27.0 + 9.0) * 0.2;
    float gone = burn.a * 1.25 - 0.14 - noise * 0.52;
    clip(0.22 - gone * (1.0 - _Keep));
    float vein = 1.0 - smoothstep(0.0, 0.3, abs(FxNoise3(positionWS * 4.7 + 3.0) - 0.5) * 2.0);
    blaze = burn.g * half(smoothstep(-0.02, 0.21, gone) * lerp(1.0, vein * 0.85, _Keep));
    return max(burn.r * half(0.55 + 0.45 * noise), half(smoothstep(-0.42, 0.06, gone)));
    #endif
}

float3 _LightDirection;
float3 _LightPosition;

FloraVaryings FloraVert(FloraInput v)
{
    FloraVaryings o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_TRANSFER_INSTANCE_ID(v, o);
    o.positionWS = FloraPosition(v.positionOS.xyz, v.color, o.burn);
    o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
    o.positionCS = TransformWorldToHClip(o.positionWS);
    o.uv = v.uv;
    o.coat = v.coat;
    o.grain = v.grain;
    o.spot = v.positionOS.xyz;
    return o;
}

half4 FloraFrag(FloraVaryings i, bool outside : SV_IsFrontFace) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    VistaDither(i.positionCS);
    half blaze;
    half burnt = FloraBurnt(i.positionWS, i.burn, blaze);
    half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
    half bare = 1.0;
    UNITY_BRANCH
    if (i.grain.w > 2.0) albedo = FloraBark(albedo, float4(i.grain.xyz, i.grain.w - 4.0));
    UNITY_BRANCH
    if (i.coat.z > 1.5) bare = 1.0 - FloraCoat(albedo, float4(i.coat.xy, i.coat.z - 2.0, i.coat.w), i.spot);
    half dry = saturate(burnt * 2.2);
    half3 toasted = dot(albedo, half3(0.35, 0.5, 0.15)) * half3(1.25, 0.72, 0.28);
    albedo = lerp(albedo, toasted, dry * 0.85);
    albedo = lerp(albedo, _Char.rgb, saturate(burnt * 1.7 - 0.7));
    #if defined(FLORA_TREE)
    if (!outside) albedo = lerp(albedo * 0.4, _Char.rgb, saturate(burnt * 2.0));
    #endif
    half leaf = saturate((albedo.g - max(albedo.r, albedo.b)) * 9.0) * (1.0 - dry) * bare;
    half3 color = FxLitLeaf(i.positionWS, normalize(outside ? i.normalWS : -i.normalWS), albedo, i.positionCS, leaf);
    if (blaze > 0.01)
    {
        half flicker = half(0.62 + 0.5 * FxNoise(float2(i.positionWS.x * 3.0 + i.positionWS.z * 3.7, i.positionWS.y * 3.0 - _Time.y * 4.0)));
        color += FxEmber(blaze * flicker * 0.66);
    }
    return half4(FxOpaqueFog(color, i.positionCS), 1.0);
}

FloraVaryings FloraShadowVert(FloraInput v)
{
    FloraVaryings o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_TRANSFER_INSTANCE_ID(v, o);
    o.positionWS = ShadeShrink(FloraPosition(v.positionOS.xyz, v.color, o.burn));
    o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
    #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
    float3 direction = normalize(_LightPosition - o.positionWS);
    #else
    float3 direction = _LightDirection;
    #endif
    o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(o.positionWS, o.normalWS, direction)));
    o.uv = v.uv;
    o.coat = 0.0;
    o.grain = 0.0;
    o.spot = 0.0;
    return o;
}

half4 FloraShadowFrag(FloraVaryings i) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    half blaze;
    FloraBurnt(i.positionWS, i.burn, blaze);
    return 0.0;
}

half4 FloraDepthFrag(FloraVaryings i) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    VistaDither(i.positionCS);
    half blaze;
    FloraBurnt(i.positionWS, i.burn, blaze);
    return i.positionCS.z;
}

#endif
