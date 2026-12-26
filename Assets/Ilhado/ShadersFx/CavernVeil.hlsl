#ifndef ILHADO_CAVERN_VEIL
#define ILHADO_CAVERN_VEIL

#include "FxCommon.hlsl"
#include "CavernAir.hlsl"

CBUFFER_START(UnityPerMaterial)
    float4 _Deep;
    float4 _Body;
    float4 _Pale;
    float4 _Blush;
    float4 _Shape;
    float _Power;
    float _Cover;
CBUFFER_END

float4 _CavernVeilMood;

struct VeilInput
{
    float4 positionOS : POSITION;
    float4 color : COLOR;
    float4 drift : TEXCOORD0;
};

struct VeilVaryings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    float3 away : TEXCOORD1;
    float3 inside : TEXCOORD2;
    float4 color : TEXCOORD3;
    float3 soft : TEXCOORD4;
};

VeilVaryings VeilVert(VeilInput v)
{
    VeilVaryings o;
    float3 p = v.positionOS.xyz;
    o.inside = p;
    float t = _CavernAirShape.w;
    if (v.drift.w > 0.0)
    {
        float turn = v.drift.x * v.drift.y * t;
        float s = sin(turn);
        float c = cos(turn);
        p.xz = float2(p.x * c - p.z * s, p.x * s + p.z * c);
        p.y += sin(t * 0.31 + v.drift.z) * v.drift.w;
    }
    o.positionWS = TransformObjectToWorld(p);
    o.away = o.positionWS - _WorldSpaceCameraPos;
    o.positionCS = TransformWorldToHClip(o.positionWS);
    o.color = v.color;
    o.soft = v.drift.w > 0.0 ? 0.0 : TransformObjectToWorldNormal(v.drift.xyz + float3(0.0, 0.0001, 0.0));
    return o;
}

float3 VeilFace(VeilVaryings i)
{
    float3 face = cross(ddy(i.away), ddx(i.away));
    face *= rsqrt(max(dot(face, face), 1e-20));
    face = dot(face, i.away) > 0.0 ? -face : face;
    float3 soft = dot(i.soft, face) < 0.0 ? -i.soft : i.soft;
    return normalize(face * 0.55 + soft * 0.45 + face * step(dot(i.soft, i.soft), 0.25));
}

float VeilStir(float3 p, float3 ray)
{
    float t = _CavernAirShape.w;
    float sum = 0.0;
    float weight = 0.62;
    for (int k = 0; k < 3; k++)
    {
        float3 q = (p + ray * (3.0 + 5.5 * k)) * float3(0.085, 0.038, 0.085) + float3(0.0, -t * 0.021, k * 5.3);
        float cloud = FxNoise3(q + FxNoise3(q * 2.1 + t * 0.017) * 1.3);
        sum += pow(saturate(1.0 - abs(cloud - 0.5) * 3.4), 2.2) * weight;
        weight *= 0.62;
    }
    return sum;
}

float3 VeilGlow(VeilVaryings i, float3 normal, float3 ray, out float rim, out float glint)
{
    float facing = saturate(-dot(normal, ray));
    rim = pow(1.0 - facing, _Shape.x);
    float3 bounce = reflect(ray, normal);
    glint = pow(saturate(dot(bounce, normalize(float3(0.22, 0.94, 0.26)))), 10.0) + 0.6 * pow(saturate(dot(bounce, normalize(float3(-0.72, 0.42, -0.5)))), 14.0) + 0.5 * pow(saturate(dot(bounce, normalize(float3(0.8, 0.3, -0.2)))), 16.0);
    float stir = VeilStir(i.inside, ray);
    float rise = i.color.b;
    float top = 0.5 + 0.5 * normal.y;
    float light = saturate(0.02 + 0.58 * i.color.g + 0.36 * top + 0.32 * stir - 0.1 * (1.0 - facing));
    float3 body = lerp(_Deep.rgb, _Body.rgb, light * light * (3.0 - 2.0 * light));
    float hue = dot(normal, float3(0.62, 0.35, 0.7)) + rise * 1.4;
    float blush = smoothstep(0.55, 1.0, sin(hue * 4.4 + 0.6)) * _Shape.y;
    float3 color = body + lerp(_Body.rgb, _Blush.rgb, blush) * (stir * _Shape.z * (0.35 + 0.65 * i.color.g));
    color += _Pale.rgb * (rim * _Shape.w + glint * 0.8 + i.color.r * 0.7);
    return color * _Power;
}
#endif
