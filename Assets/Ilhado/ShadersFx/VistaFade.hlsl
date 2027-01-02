#ifndef ILHADO_VISTA_FADE
#define ILHADO_VISTA_FADE

float VistaGrain(float2 pixel)
{
    return frac(52.9829189 * frac(dot(floor(pixel), float2(0.06711056, 0.00583715))));
}

void VistaDither(float4 positionCS)
{
    #if defined(LOD_FADE_CROSSFADE)
    float lodGrain = VistaGrain(positionCS.xy);
    clip(unity_LODFade.x > 0.0 ? unity_LODFade.x - lodGrain : unity_LODFade.x + lodGrain);
    #endif
    #if defined(_VISTA_FADE)
    uint packed = asuint(unity_RenderingLayer.y);
    if ((packed & 512u) == 0u) return;
    float grain = VistaGrain(positionCS.xy);
    float share = float(packed & 255u) / 255.0;
    clip((packed & 256u) != 0u ? share - 1.0 + grain : share - grain);
    #endif
}

#endif
