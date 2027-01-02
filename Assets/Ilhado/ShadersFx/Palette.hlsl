#ifndef ILHADO_PALETTE
#define ILHADO_PALETTE

#include "FxLit.hlsl"
#include "VistaFade.hlsl"

TEXTURE2D(_BaseMap);
SAMPLER(sampler_BaseMap);
TEXTURE2D(_EmissionMap);
SAMPLER(sampler_EmissionMap);

CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    half4 _BaseColor;
    half4 _EmissionColor;
    float _Cull;
CBUFFER_END

struct PaletteInput
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct PaletteVaryings
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    half3 normalWS : TEXCOORD2;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct PaletteFlat
{
    float4 positionCS : SV_POSITION;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

float3 _LightDirection;
float3 _LightPosition;

PaletteVaryings PaletteVert(PaletteInput v)
{
    PaletteVaryings o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_TRANSFER_INSTANCE_ID(v, o);
    o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
    o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
    o.positionCS = TransformWorldToHClip(o.positionWS);
    o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
    return o;
}

half4 PaletteFrag(PaletteVaryings i) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    VistaDither(i.positionCS);
    half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
    half3 color = FxLit(i.positionWS, normalize(i.normalWS), albedo, i.positionCS);
    #if defined(_EMISSION)
    color += SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, i.uv).rgb * _EmissionColor.rgb;
    #endif
    return half4(FxOpaqueFog(color, i.positionCS), 1.0);
}

PaletteFlat PaletteShadowVert(PaletteInput v)
{
    PaletteFlat o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_TRANSFER_INSTANCE_ID(v, o);
    float3 positionWS = ShadeShrink(TransformObjectToWorld(v.positionOS.xyz));
    float3 normalWS = TransformObjectToWorldNormal(v.normalOS);
    #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
    float3 direction = normalize(_LightPosition - positionWS);
    #else
    float3 direction = _LightDirection;
    #endif
    o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, direction)));
    return o;
}

half4 PaletteShadowFrag(PaletteFlat i) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    VistaDither(i.positionCS);
    return 0.0;
}

PaletteFlat PaletteDepthVert(PaletteInput v)
{
    PaletteFlat o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_TRANSFER_INSTANCE_ID(v, o);
    o.positionCS = TransformWorldToHClip(TransformObjectToWorld(v.positionOS.xyz));
    return o;
}

half4 PaletteDepthFrag(PaletteFlat i) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    VistaDither(i.positionCS);
    return i.positionCS.z;
}

#endif
