#ifndef ILHADO_ABISMO_MATTER
#define ILHADO_ABISMO_MATTER

#include "FxLit.hlsl"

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

static const float matterSpan[16] = { 4.0, 4.0, 6.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 6.0, 4.8, 4.0, 4.0, 4.0, 4.0, 4.0 };

struct MatterInput
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
    float2 plan : TEXCOORD1;
    float4 trait : COLOR;
};

struct MatterVaryings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    half4 normalWS : TEXCOORD1;
    float4 plan : TEXCOORD2;
    half3 color : TEXCOORD3;
    nointerpolation half2 trait : TEXCOORD4;
};

MatterVaryings MatterVert(MatterInput v)
{
    MatterVaryings o;
    o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
    o.positionCS = TransformWorldToHClip(o.positionWS);
    half3 normal = half3(TransformObjectToWorldNormal(v.normalOS));
    o.normalWS = half4(normal, v.positionOS.y);
    half layer = half(floor(v.trait.r * 255.0 + 0.5));
    o.plan = float4(v.plan / matterSpan[(int)layer], v.plan / 23.0);
    o.color = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, v.uv, 0).rgb * _BaseColor.rgb * half(1.0 + (v.trait.g - 0.5) * 0.62);
    o.trait = half2(layer, v.trait.b);
    return o;
}

half4 MatterFrag(MatterVaryings i) : SV_Target
{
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
    float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
    float3 normalWS = TransformObjectToWorldNormal(v.normalOS);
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

float4 MatterDepthVert(MatterInput v) : SV_POSITION
{
    return TransformWorldToHClip(TransformObjectToWorld(v.positionOS.xyz));
}

half4 MatterDepthFrag(float4 positionCS : SV_POSITION) : SV_Target
{
    return positionCS.z;
}

#endif
