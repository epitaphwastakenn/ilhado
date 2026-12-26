#ifndef ILHADO_EARTH_SEA
#define ILHADO_EARTH_SEA

#include "FxLit.hlsl"

TEXTURE2D(_BaseMap);
SAMPLER(sampler_BaseMap);

CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    half4 _BaseColor;
    half4 _Soil;
    half4 _SoilDeep;
    half4 _Foam;
    half4 _FoamPale;
    float _FoamPower;
CBUFFER_END

float4 _GroundLook;

struct SeaInput
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
    float4 stir : TEXCOORD1;
};

struct SeaVaryings
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    half3 normalWS : TEXCOORD2;
    float4 stir : TEXCOORD3;
};

SeaVaryings SeaVert(SeaInput v)
{
    SeaVaryings o;
    o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
    o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
    o.positionCS = TransformWorldToHClip(o.positionWS);
    o.uv = v.uv;
    o.stir = v.stir;
    return o;
}

half4 SeaFrag(SeaVaryings i) : SV_Target
{
    float2 p = i.positionWS.xz;
    float churn = i.stir.x;
    float lather = i.stir.y;
    float raised = i.stir.z;
    half3 field = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
    float broad = FxNoise(p * 0.62 + 5.0);
    float grain = FxNoise(p * 2.3 + 5.0);
    float fine = FxNoise(p * 7.1 + 11.0);
    field *= half(1.0 + (broad - 0.5) * 0.26 * _GroundLook.x + (grain - 0.5) * 0.15 * _GroundLook.x);
    float mix01 = saturate((churn - 0.3 + (broad * 0.6 + grain * 0.4 - 0.5) * 0.42) * 7.0);
    float3 face = normalize(cross(ddy(i.positionWS), ddx(i.positionWS)) + float3(0.0, 1e-5, 0.0));
    if (face.y < 0.0) face = -face;
    half3 normal = normalize(lerp(normalize(i.normalWS), half3(face), half(0.25 + 0.6 * mix01)));
    float facet = FxHash(floor(face.xz * 23.0));
    half3 soil = lerp(_SoilDeep.rgb, _Soil.rgb, half(saturate(0.32 + 0.5 * raised + (grain - 0.5) * 0.7 + (facet - 0.5) * 0.35)));
    soil = lerp(soil, field * 0.5, 0.22);
    soil *= half(0.86 + 0.28 * fine);
    half3 albedo = lerp(field, soil, half(mix01));
    half3 color = FxLit(i.positionWS, normal, albedo, i.positionCS);
    float drift = _Time.y * 0.55;
    float lace = FxNoise(p * 1.45 + float2(drift, -drift * 0.7)) * 0.62 + FxNoise(p * 3.6 - float2(drift * 1.3, drift)) * 0.38;
    float body = lather + (lace - 0.5) * 1.05 - 0.52;
    float blur = max(fwidth(body), 0.025);
    half cover = half(smoothstep(-blur, blur, body));
    half core = half(smoothstep(0.2, 0.34, body));
    half rim = half(1.0 - smoothstep(0.02, 0.13, abs(body)));
    half3 foam = lerp(_Foam.rgb, _FoamPale.rgb, saturate(core * 0.75 + rim * 0.5));
    half3 bright = FxLit(i.positionWS, normal, foam * 0.5, i.positionCS) + foam * half(_FoamPower * (0.42 + 0.58 * lace));
    color = FxOpaqueFog(lerp(color, bright, cover * 0.94), i.positionCS);
    return half4(color, 1.0);
}

half4 SeaDepthFrag(SeaVaryings i) : SV_Target
{
    return i.positionCS.z;
}

#endif
