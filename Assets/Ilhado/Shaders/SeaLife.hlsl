#ifndef ILHADO_SEA_LIFE
#define ILHADO_SEA_LIFE

#include "WaterUnity.hlsl"

TEXTURE2D(_BaseMap);

CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    float _Sway;
    float _Swim;
    float _Lift;
    float _Glow;
CBUFFER_END

float4 _SeaDiver;
float4 _SeaLifeReach;

struct LifeVertex
{
    float3 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

float3 LifeRoot()
{
    float4x4 toWorld = GetObjectToWorldMatrix();
    return float3(toWorld._m03, toWorld._m13, toWorld._m23);
}

float LifeHash(float2 p)
{
    return frac(sin(dot(floor(p * 8.0), float2(12.9898, 78.233))) * 43758.5453);
}

float2 LifeSurge(float3 root, float height)
{
    float4 map = SeaMapAt(root.xz);
    float2 bend = 0.0;
    for (int i = 0; i < 3; i++)
    {
        float2 k = _SeaSwell[i].xy;
        bend += normalize(k) * (_SeaSwell[i].z * cos(dot(k, root.xz) + _SeaSwell[i].w - height * 1.1));
    }
    bend *= 1.9 * map.z;
    float t = _SeaClock.x;
    bend += 0.13 * float2(sin(t * 0.83 + root.x * 0.7 + height * 1.7), cos(t * 0.71 + root.z * 0.8 + height * 1.4));
    return bend;
}

float3 LifePosition(LifeVertex input, uint id)
{
    float3 local = input.positionOS;
    if (_Swim > 0.0)
    {
        float along = saturate(0.45 - local.z);
        local.x += sin(local.z * 7.5 + _SeaClock.x * 11.0 + id * 2.399) * along * along * 0.16 * _Swim;
    }
    float3 root = LifeRoot();
    float grow = smoothstep(_SeaLifeReach.y, _SeaLifeReach.x, distance(root.xz, _WorldSpaceCameraPos.xz));
    float3 position = TransformObjectToWorld(local * grow);
    if (_Sway > 0.0)
    {
        float height = max(position.y - root.y, 0.0);
        float2 bend = LifeSurge(root, height);
        float3 away = position - _SeaDiver.xyz;
        float reach = length(away);
        bend += away.xz / max(reach, 0.1) * (saturate(1.0 - reach / 1.5) * _SeaDiver.w * 1.3);
        float2 shift = bend * (_Sway * height * height / (height + 0.55));
        position.xz += shift;
        position.y -= dot(shift, shift) / (2.0 * max(height, 0.25));
    }
    return position;
}

#endif
