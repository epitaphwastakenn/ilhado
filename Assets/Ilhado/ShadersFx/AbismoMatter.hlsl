#ifndef ILHADO_ABISMO_MATTER
#define ILHADO_ABISMO_MATTER

#include "FxLit.hlsl"
#include "VistaFade.hlsl"

CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    half4 _BaseColor;
    half4 _Damp;
    half4 _Warm;
    half _Depth;
    half _Tone;
    half _Hue;
    half _Stain;
    half _Foot;
CBUFFER_END

TEXTURE2D(_BaseMap);
SAMPLER(sampler_BaseMap);
TEXTURE2D_ARRAY(_Detail);
SAMPLER(sampler_Detail);

static const float matterSpan[25] = { 4.0, 4.0, 6.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 6.0, 4.8, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0 };

struct MatterInput
{
    float4 positionOS : POSITION;
    #if defined(MATTER_PACKED)
    float4 normalOS : NORMAL;
    #else
    float3 normalOS : NORMAL;
    float2 plan : TEXCOORD1;
    #endif
    float2 uv : TEXCOORD0;
    float4 trait : COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct MatterVaryings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    half4 normalWS : TEXCOORD1;
    float4 plan : TEXCOORD2;
    half3 color : TEXCOORD3;
    nointerpolation half2 trait : TEXCOORD4;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct MatterFlat
{
    float4 positionCS : SV_POSITION;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

#if defined(MATTER_PACKED)
float2 MatterPlan(float3 place, float4 facing, uint4 trait, out half tone, out half weather)
{
    float angle = (float(trait.a) * 255.0 + floor(facing.w * 127.0 + 127.5)) * (6.28318530718 / 65280.0);
    float3 across = float3(cos(angle), 0.0, sin(angle));
    bool flat = (trait.b & 1u) != 0u;
    float3 along = flat ? float3(-across.z, 0.0, across.x) : normalize(cross(facing.xyz, across));
    float2 plan = float2(dot(place, across), dot(place, along));
    if ((trait.b & 2u) != 0u) plan = float2(plan.y, -plan.x);
    tone = half(trait.g / 255.0);
    weather = half((trait.b >> 2) / 63.0);
    if (trait.r == 16u || trait.r == 17u)
    {
        plan.y -= tone * 0.5;
        tone = 0.502;
    }
    else if (trait.g != 128u) plan += float2((float(trait.g) - 92.0) * 0.0973, frac((float(trait.g) - 92.0) * 0.618) * 4.0);
    return plan;
}
#endif

MatterVaryings MatterVert(MatterInput v)
{
    MatterVaryings o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_TRANSFER_INSTANCE_ID(v, o);
    o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
    o.positionCS = TransformWorldToHClip(o.positionWS);
    half3 normal = half3(TransformObjectToWorldNormal(v.normalOS.xyz));
    o.normalWS = half4(normal, v.positionOS.y);
    half layer = half(floor(v.trait.r * 255.0 + 0.5));
    #if defined(MATTER_PACKED)
    half tone;
    half weather;
    float2 plan = MatterPlan(v.positionOS.xyz, v.normalOS, uint4(v.trait * 255.0 + 0.5), tone, weather);
    #else
    float2 plan = v.plan;
    half tone = v.trait.g;
    half weather = v.trait.b;
    #endif
    o.plan = float4(plan / matterSpan[(int)layer], plan / 23.0);
    o.color = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, v.uv, 0).rgb * _BaseColor.rgb * half(1.0 + (tone - 0.5) * 0.62);
    o.trait = half2(layer, weather);
    return o;
}

half4 MatterFrag(MatterVaryings i) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    VistaDither(i.positionCS);
    half3 face = normalize(i.normalWS.xyz);
    half4 detail = SAMPLE_TEXTURE2D_ARRAY(_Detail, sampler_Detail, i.plan.xy, i.trait.x);
    half blotch = SAMPLE_TEXTURE2D_ARRAY(_Detail, sampler_Detail, i.plan.zw, 0).a;
    half2 lean = (detail.rg * 2.0 - 1.0) * _Depth;
    float3 across = ddx(i.positionWS);
    float3 along = ddy(i.positionWS);
    float2 planX = ddx(i.plan.zw);
    float2 planY = ddy(i.plan.zw);
    float3 sideX = cross(along, float3(face));
    float3 sideY = cross(float3(face), across);
    float3 right = sideX * planX.x + sideY * planY.x;
    float3 above = sideX * planX.y + sideY * planY.y;
    float most = max(max(dot(right, right), dot(above, above)), 1e-24);
    half3 normal = normalize(face + half3((right * lean.x + above * lean.y) * rsqrt(most)));
    half tone = 1.0 + (detail.b * 2.0 - 1.0) * _Tone;
    half hue = (detail.a - 0.5) * _Hue;
    half3 color = i.color * tone * (1.0 + hue * _Warm.rgb);
    half stain = smoothstep(0.42, 0.78, blotch) * _Stain;
    half foot = saturate(1.0 - abs(i.normalWS.w + 0.1 - blotch * 0.9) * 1.1) * saturate(1.0 - abs(face.y) * 2.0) * _Foot;
    color *= lerp(half3(1.0, 1.0, 1.0), _Damp.rgb, saturate(stain + foot) * i.trait.y);
    return half4(FxOpaqueFog(FxLit(i.positionWS, normal, color, i.positionCS), i.positionCS), 1.0);
}

float3 _LightDirection;
float3 _LightPosition;

float4 MatterShadowVert(MatterInput v) : SV_POSITION
{
    UNITY_SETUP_INSTANCE_ID(v);
    float3 positionWS = ShadeShrink(TransformObjectToWorld(v.positionOS.xyz));
    float3 normalWS = TransformObjectToWorldNormal(v.normalOS.xyz);
    #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
    float3 direction = normalize(_LightPosition - positionWS);
    #else
    float3 direction = _LightDirection;
    #endif
    return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, direction)));
}

half4 MatterShadowFrag(float4 positionCS : SV_POSITION) : SV_Target
{
    return 0.0;
}

MatterFlat MatterDepthVert(MatterInput v)
{
    MatterFlat o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_TRANSFER_INSTANCE_ID(v, o);
    o.positionCS = TransformWorldToHClip(TransformObjectToWorld(v.positionOS.xyz));
    return o;
}

half4 MatterDepthFrag(MatterFlat i) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    VistaDither(i.positionCS);
    return i.positionCS.z;
}

#endif
