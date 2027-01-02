#ifndef ILHADO_CAVERN_FLORA
#define ILHADO_CAVERN_FLORA

#include "FxLit.hlsl"
#include "VistaFade.hlsl"
#include "BurnMap.hlsl"
#include "PlantWind.hlsl"
#include "Lume.hlsl"
#include "VistaSeat.hlsl"

CBUFFER_START(UnityPerMaterial)
    half4 _Char;
    half _Gain;
    half _Bounce;
    half _Shade;
    half _Pierce;
    half _Gem;
    half _Rim;
    half _Glint;
    float _Grain;
    float4 _Fade;
CBUFFER_END

struct CavernInput
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    half4 color : COLOR;
    float4 look : TEXCOORD1;
    #if defined(_VISTA_FAR)
    float4 seat : TEXCOORD3;
    #endif
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct CavernVaryings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    half3 normalWS : TEXCOORD1;
    half4 color : TEXCOORD2;
    half3 glow : TEXCOORD3;
    half3 soak : TEXCOORD4;
    float3 inside : TEXCOORD5;
};

float3 CavernGrow(float3 positionWS, float3 root)
{
    if (_Fade.y <= 0.0) return positionWS;
    float edge = frac(dot(root.xz, float2(0.731, 0.377))) * 0.6;
    float away = distance(root, _WorldSpaceCameraPos);
    return lerp(positionWS, root, smoothstep(lerp(_Fade.x, _Fade.y, edge), _Fade.y, away));
}

float3 CavernSway(float3 positionWS, float3 root, float sway, float breath, float phase)
{
    float t = _LumeMood.z;
    float slow = sin(t * 0.42 + phase);
    float swirl = sin(t * 0.31 + phase * 1.7 + 1.3);
    positionWS.xz += float2(slow + 0.35 * swirl, swirl) * (sway * _LumeMood.w);
    positionWS.y += sin(t * 0.55 + phase * 0.6) * breath * _LumeMood.w;
    if (sway < 0.004) return positionWS;
    int count = (int)_PlantPressCount;
    float reach = min(sway * 8.0, 0.55);
    for (int i = 0; i < count; i++)
    {
        float4 foot = _PlantPress[i];
        float2 away = positionWS.xz - foot.xz;
        float gap = length(away);
        float press = saturate(1.35 - gap / max(foot.w, 0.01)) * saturate(1.9 - abs(positionWS.y - foot.y));
        positionWS.xz += away / max(gap, 0.05) * (press * reach);
        positionWS.y -= press * reach * 0.45;
    }
    return positionWS;
}

CavernVaryings CavernVert(CavernInput v)
{
    CavernVaryings o;
    UNITY_SETUP_INSTANCE_ID(v);
    float4x4 place = GetObjectToWorldMatrix();
    float3 root = float3(place._m03, place._m13, place._m23);
    float3 positionWS = CavernGrow(TransformObjectToWorld(v.positionOS.xyz), root);
    #if defined(_VISTA_FAR)
    positionWS = VistaSeat(positionWS, v.seat);
    #endif
    float phase = dot(root.xz, float2(0.137, 0.211)) + dot(positionWS.xz - root.xz, float2(0.11, 0.083));
    float tone = floor(v.look.w + 0.0001);
    o.positionWS = CavernSway(positionWS, root, v.look.z, v.look.w - tone, phase);
    o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
    o.positionCS = TransformWorldToHClip(o.positionWS);
    o.color = half4(half3(SRGBToLinear(float3(v.color.rgb))), v.color.a);
    half3 lume = LumeTone(tone);
    float t = _LumeMood.z;
    float swell = sin(dot(positionWS.xz, float2(0.021, 0.013)) - t * 0.23);
    half pulse = half(0.9 + 0.1 * sin(t * 0.83 + phase * 2.0) + 0.42 * smoothstep(0.72, 1.0, swell));
    half power = pulse * (1.0 + 0.85 * LumeWake(positionWS));
    o.glow = lume * (half(v.look.x) * _Gain * half(_LumeMood.x) * power);
    o.soak = (lume * 0.82 + 0.18) * (half(v.look.y) * _Bounce * half(_LumeMood.y) * power);
    #if defined(CAVERN_GEM)
    o.inside = v.positionOS.xyz + root * 0.37;
    #else
    o.inside = LumeAt(positionWS);
    #endif
    return o;
}

half3 CavernLight(float3 positionWS, half3 normalWS, half shade, float4 positionCS)
{
    half3 light = SampleSH(normalWS) * lerp(1.0, shade, _Shade);
    Light sun = GetMainLight(TransformWorldToShadowCoord(positionWS, false), true, false);
    light += sun.color * (sun.distanceAttenuation * sun.shadowAttenuation * saturate(dot(normalWS, sun.direction)) * lerp(1.0, shade, 0.5));
    #if defined(_ADDITIONAL_LIGHTS)
    InputData inputData = (InputData)0;
    inputData.positionWS = positionWS;
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(positionCS);
    uint count = GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(count)
        Light lamp = GetAdditionalLight(lightIndex, positionWS, half4(1.0, 1.0, 1.0, 1.0), true);
        light += lamp.color * (lamp.distanceAttenuation * lamp.shadowAttenuation * saturate(dot(normalWS, lamp.direction) * 0.85 + 0.15) * lerp(1.0, shade, 0.4));
    LIGHT_LOOP_END
    #endif
    return light * 0.96;
}

half4 CavernFinish(half3 lit, half3 glow, float4 positionCS)
{
    half clear = FxFogShare(positionCS.w);
    return half4(lit * clear + half3(unity_FogColor.rgb) * (1.0 - clear) + glow * lerp(clear, 1.0, _Pierce), 1.0);
}

half CavernBurnt(float3 positionWS, out half blaze)
{
    half4 burn = SampleBurn(positionWS.xz);
    blaze = 0.0;
    if (max(burn.r, max(burn.a, burn.g)) < 0.004) return 0.0;
    float noise = FxNoise3(positionWS * 4.3) * 0.6 + FxNoise3(positionWS * 11.0 + 5.0) * 0.4;
    float gone = burn.a * 1.25 - 0.14 - noise * 0.52;
    blaze = burn.g * half(smoothstep(-0.02, 0.21, gone));
    return max(burn.r * half(0.55 + 0.45 * noise), half(smoothstep(-0.42, 0.06, gone)));
}

half4 CavernFrag(CavernVaryings i) : SV_Target
{
    VistaDither(i.positionCS);
    half3 normalWS = normalize(i.normalWS);
    half3 albedo = i.color.rgb;
    half3 glow = i.glow;
    #if defined(CAVERN_GEM)
    float3 view = normalize(_WorldSpaceCameraPos - i.positionWS);
    half facing = half(saturate(dot(normalWS, view)));
    half away = half(saturate(1.0 - i.positionCS.w / 70.0));
    half veins = 0.35;
    UNITY_BRANCH
    if (away > 0.02)
    {
        float3 inward = -view * _Grain;
        float a = FxNoise3(i.inside * 1.9 + inward * 0.22);
        float b = FxNoise3(i.inside * 3.7 + inward * 0.55 + a * 1.3 + float3(0.0, -_LumeMood.z * 0.05, 0.0));
        veins = lerp(veins, half(pow(saturate(1.0 - abs(b - 0.5) * 3.1), 2.0) * 0.75 + a * 0.35), away);
    }
    half rim = pow(1.0 - facing, 3.0);
    half3 bounce = half3(reflect(-view, normalWS));
    half spark = pow(saturate(dot(bounce, normalize(half3(0.35, 0.86, -0.36)))), 18.0) + 0.6 * pow(saturate(dot(bounce, normalize(half3(-0.62, 0.35, 0.7)))), 14.0);
    half3 tone = i.soak;
    glow *= 0.5 + 1.1 * veins;
    glow += tone * (rim * _Rim + spark * _Glint * (0.4 + 0.6 * away));
    half3 lit = albedo * (CavernLight(i.positionWS, normalWS, i.color.a, i.positionCS) + LumeAt(i.positionWS) * 0.6);
    return CavernFinish(lit, glow, i.positionCS);
    #else
    half blaze;
    half burnt = CavernBurnt(i.positionWS, blaze);
    albedo = lerp(albedo, _Char.rgb, saturate(burnt * 1.6 - 0.2));
    glow *= 1.0 - saturate(burnt * 2.0);
    half3 lit = albedo * (CavernLight(i.positionWS, normalWS, i.color.a, i.positionCS) + i.soak * (1.0 - burnt) + half3(i.inside) * lerp(1.0, i.color.a, 0.6) * saturate(0.6 + 0.4 * normalWS.y));
    if (blaze > 0.01) glow += FxEmber(blaze * 0.66);
    return CavernFinish(lit, glow, i.positionCS);
    #endif
}

float3 _LightDirection;
float3 _LightPosition;

struct CavernShade
{
    float4 positionCS : SV_POSITION;
};

float3 CavernPlace(CavernInput v)
{
    float4x4 place = GetObjectToWorldMatrix();
    float3 root = float3(place._m03, place._m13, place._m23);
    float3 positionWS = CavernGrow(TransformObjectToWorld(v.positionOS.xyz), root);
    #if defined(_VISTA_FAR)
    positionWS = VistaSeat(positionWS, v.seat);
    #endif
    float phase = dot(root.xz, float2(0.137, 0.211)) + dot(positionWS.xz - root.xz, float2(0.11, 0.083));
    return CavernSway(positionWS, root, v.look.z, frac(v.look.w + 0.0001), phase);
}

CavernShade CavernShadowVert(CavernInput v)
{
    CavernShade o;
    UNITY_SETUP_INSTANCE_ID(v);
    float3 positionWS = CavernPlace(v);
    float3 normalWS = TransformObjectToWorldNormal(v.normalOS);
    #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
    float3 direction = normalize(_LightPosition - positionWS);
    #else
    float3 direction = _LightDirection;
    #endif
    o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, direction)));
    return o;
}

CavernShade CavernDepthVert(CavernInput v)
{
    CavernShade o;
    UNITY_SETUP_INSTANCE_ID(v);
    o.positionCS = TransformWorldToHClip(CavernPlace(v));
    return o;
}

half4 CavernShadowFrag(CavernShade i) : SV_Target
{
    return 0.0;
}

half4 CavernDepthFrag(CavernShade i) : SV_Target
{
    VistaDither(i.positionCS);
    return i.positionCS.z;
}

#endif
