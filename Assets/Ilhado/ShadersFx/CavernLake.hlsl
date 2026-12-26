#ifndef ILHADO_CAVERN_LAKE
#define ILHADO_CAVERN_LAKE

#include "CavernAir.hlsl"

float4 _CavernVeilBody;
float4 _CavernVeilSize;

float3 CavernVeilMirror(float3 position, float3 ray, float blur)
{
    float2 way = _CavernLight.xz - position.xz;
    float flat = max(dot(ray.xz, ray.xz), 0.0001);
    float along = dot(way, ray.xz) / flat;
    if (along <= 0.0) return 0.0;
    float miss = abs(way.x * ray.z - way.y * ray.x) / sqrt(flat);
    float rise = position.y + ray.y * along;
    float tall = saturate(rise / _CavernVeilSize.y);
    float reach = lerp(_CavernVeilSize.x, _CavernVeilSize.x * 0.36, pow(tall, 0.8));
    float soft = blur * (1.0 + along * 0.012);
    float body = smoothstep(reach + soft, reach - soft, miss) * smoothstep(_CavernVeilSize.y + soft, _CavernVeilSize.y - soft, rise);
    float halo = exp(-max(miss - reach, 0.0) / (_CavernVeilSize.x * 1.3)) * exp(-max(rise - _CavernVeilSize.y, 0.0) / 40.0);
    float core = smoothstep(reach, 0.0, miss);
    return _CavernVeilBody.rgb * (body * (0.55 + 0.7 * core) + halo * 0.1);
}

float3 CavernMirror(float3 position, float3 ray, float blur)
{
    float range = min(520.0, (_CavernVeilSize.z - position.y) / max(ray.y, 0.05));
    float4 air = CavernBreath(position, ray, range, position + ray * range);
    return air.rgb + _CavernHazeHigh.rgb * air.a + CavernVeilMirror(position, ray, blur);
}

float3 CavernDepths(float3 position, float below, float path, float3 deep, float3 shallow)
{
    float2 way = position.xz - _CavernLight.xz;
    float near = 1.0 / (1.0 + dot(way, way) / (_CavernVeilSize.w * _CavernVeilSize.w));
    float body = 1.0 - exp(-below * 0.17);
    float3 color = lerp(shallow, deep, body);
    color += _CavernVeilBody.rgb * float3(0.6, 1.0, 0.75) * (near * (0.05 + 0.11 * body));
    return color * (1.0 - exp(-path * 0.32));
}

#endif
