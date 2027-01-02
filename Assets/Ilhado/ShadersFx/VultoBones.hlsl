#ifndef ILHADO_VULTO_BONES
#define ILHADO_VULTO_BONES

float4x4 _VultoBones[17];
float _VultoBoned;

void VultoBend(inout float3 position, inout float3 normal, float4 joints, float4 shares)
{
    if (_VultoBoned < 0.5) return;
    uint4 index = uint4(joints + 0.5);
    float4x4 bend = _VultoBones[index.x] * shares.x + _VultoBones[index.y] * shares.y + _VultoBones[index.z] * shares.z + _VultoBones[index.w] * shares.w;
    position = mul(bend, float4(position, 1.0)).xyz;
    normal = normalize(mul((float3x3)bend, normal));
}

void VultoTurn(inout float3 way, float4 joints, float4 shares)
{
    if (_VultoBoned < 0.5) return;
    uint4 index = uint4(joints + 0.5);
    float4x4 bend = _VultoBones[index.x] * shares.x + _VultoBones[index.y] * shares.y + _VultoBones[index.z] * shares.z + _VultoBones[index.w] * shares.w;
    way = mul((float3x3)bend, way);
}

#endif
