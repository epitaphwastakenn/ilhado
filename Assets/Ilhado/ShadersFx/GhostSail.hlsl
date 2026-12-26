#ifndef ILHADO_GHOST_SAIL
#define ILHADO_GHOST_SAIL

#include "FxLit.hlsl"

TEXTURE2D(_BaseMap);
SAMPLER(sampler_BaseMap);

CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    half4 _BaseColor;
    half4 _Spirit;
    float4 _Wind;
    float4 _Axis;
CBUFFER_END

float3 _LightDirection;
float3 _LightPosition;

struct SailInput
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
};

struct SailVaryings
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    half3 normalWS : TEXCOORD2;
    float4 spot : TEXCOORD3;
};

float3 SailBlow(float3 p, out float loose)
{
    float3 axis = _Axis.xyz;
    loose = saturate(-p.y / max(0.5, _Axis.w));
    float time = _Time.y + _Wind.w;
    float along = dot(p, axis);
    p += axis * (along * (_Wind.x - 1.0) * loose);
    float across = dot(p, float3(axis.z, 0.0, axis.x));
    float ripple = sin(p.y * 1.5 + across * 0.7 + time * 4.6) * 0.6 + sin(p.y * 2.9 - across * 1.3 + time * 7.3) * 0.28 + sin(across * 2.1 + time * 5.7) * 0.3 * loose;
    p += axis * (ripple * _Wind.y * loose);
    p.y += abs(ripple) * _Wind.y * loose * 0.25;
    return p;
}

SailVaryings SailVert(SailInput v)
{
    SailVaryings o;
    float loose;
    float3 p = SailBlow(v.positionOS.xyz, loose);
    o.positionWS = TransformObjectToWorld(p);
    o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
    o.positionCS = TransformWorldToHClip(o.positionWS);
    o.uv = v.uv;
    o.spot = float4(v.positionOS.xyz, loose);
    return o;
}

float SailThread(float3 spot)
{
    return FxNoise3(spot * 1.35 + 4.0) * 0.62 + FxNoise3(spot * 3.7 + 11.0) * 0.38;
}

void SailTear(float3 spot)
{
    if (_Wind.z > 0.001) clip(SailThread(spot) - _Wind.z * 1.05);
}

half4 SailFrag(SailVaryings i, bool front : SV_IsFrontFace) : SV_Target
{
    float thread = SailThread(i.spot.xyz);
    if (_Wind.z > 0.001) clip(thread - _Wind.z * 1.05);
    half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
    float3 face = cross(ddy(i.positionWS), ddx(i.positionWS));
    half3 normal = normalize(half3(normalize(face + 1e-6)) + normalize(i.normalWS) * (dot(face, float3(i.normalWS)) < 0.0 ? -0.6 : 0.6));
    if (dot(normal, half3(_WorldSpaceCameraPos - i.positionWS)) < 0.0) normal = -normal;
    float weave = FxNoise(float2(dot(i.spot.xz, float2(1.0, 1.0)) * 9.0, i.spot.y * 1.3)) - 0.5;
    albedo *= half(1.0 + weave * 0.16);
    half3 color = FxLit(i.positionWS, normal, albedo, i.positionCS);
    Light sun = GetMainLight();
    color += albedo * sun.color * (saturate(dot(-normal, sun.direction)) * 0.42);
    float2 strand = float2(dot(i.spot.xz, float2(0.8, 0.6)) * 1.15, i.spot.y * 0.2 + _Time.y * 0.24);
    float climb = FxNoise(strand + FxNoise(i.spot.xy * 0.7 + 3.0) * 0.9) * 0.7 + FxNoise(strand * 2.7 + 9.0) * 0.3;
    half vein = half(pow(saturate(1.0 - abs(climb - 0.5) * 9.0), 2.0) * smoothstep(0.05, 0.5, i.spot.w));
    half hem = half(smoothstep(0.55, 1.05, i.spot.w));
    half3 spirit = _Spirit.rgb * (_Spirit.a * (0.035 + 0.42 * vein + 0.3 * hem));
    if (_Wind.z > 0.001) spirit += _Spirit.rgb * half(smoothstep(0.16, 0.0, thread - _Wind.z * 1.05)) * 2.6;
    color = FxOpaqueFog(color, i.positionCS);
    return half4(color + spirit * lerp(FxFogShare(i.positionCS.w), 1.0, 0.3), 1.0);
}

SailVaryings SailShadowVert(SailInput v)
{
    SailVaryings o;
    float loose;
    float3 p = SailBlow(v.positionOS.xyz, loose);
    o.positionWS = TransformObjectToWorld(p);
    o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
    #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
    float3 direction = normalize(_LightPosition - o.positionWS);
    #else
    float3 direction = _LightDirection;
    #endif
    o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(o.positionWS, o.normalWS, direction)));
    o.uv = v.uv;
    o.spot = float4(v.positionOS.xyz, loose);
    return o;
}

half4 SailShadowFrag(SailVaryings i) : SV_Target
{
    SailTear(i.spot.xyz);
    return 0.0;
}

half4 SailDepthFrag(SailVaryings i) : SV_Target
{
    SailTear(i.spot.xyz);
    return i.positionCS.z;
}

#endif
