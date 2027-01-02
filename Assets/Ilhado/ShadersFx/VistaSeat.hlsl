#ifndef ILHADO_VISTA_SEAT
#define ILHADO_VISTA_SEAT

float4 _VistaTrees;

float3 VistaSeat(float3 positionWS, float4 seat)
{
    if (seat.w <= 0.0) return positionWS;
    float away = distance(seat.xyz, _WorldSpaceCameraPos) / (seat.w * max(_VistaTrees.x, 0.01));
    return lerp(seat.xyz, positionWS, smoothstep(0.86, 0.95, away));
}

#endif
