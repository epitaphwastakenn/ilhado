#ifndef ILHADO_VISTA_ARVORE
#define ILHADO_VISTA_ARVORE

#include "FxLit.hlsl"
#include "VistaSeat.hlsl"

TEXTURE2D(_BaseMap);
SAMPLER(sampler_BaseMap);

CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    half4 _BaseColor;
CBUFFER_END

struct VistaInput
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
    float4 seat : TEXCOORD3;
};

struct VistaVaryings
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    half3 normalWS : TEXCOORD2;
};

float3 _LightDirection;

VistaVaryings VistaVert(VistaInput v)
{
    VistaVaryings o;
    o.positionWS = VistaSeat(TransformObjectToWorld(v.positionOS.xyz), v.seat);
    o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
    o.positionCS = TransformWorldToHClip(o.positionWS);
    o.uv = v.uv;
    return o;
}

half4 VistaFrag(VistaVaryings i) : SV_Target
{
    half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
    half leaf = saturate((albedo.g - max(albedo.r, albedo.b)) * 9.0);
    half3 color = FxLitLeaf(i.positionWS, normalize(i.normalWS), albedo, i.positionCS, leaf);
    return half4(FxOpaqueFog(color, i.positionCS), 1.0);
}

VistaVaryings VistaShadowVert(VistaInput v)
{
    VistaVaryings o;
    o.positionWS = VistaSeat(TransformObjectToWorld(v.positionOS.xyz), v.seat);
    o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
    o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(o.positionWS, o.normalWS, _LightDirection)));
    o.uv = v.uv;
    return o;
}

half4 VistaShadowFrag(VistaVaryings i) : SV_Target
{
    return 0.0;
}

half4 VistaDepthFrag(VistaVaryings i) : SV_Target
{
    return i.positionCS.z;
}

#endif
