#ifndef ILHADO_BURN_MAP
#define ILHADO_BURN_MAP

TEXTURE2D(_BurnMap);
SAMPLER(sampler_BurnMap);
float4 _BurnMapArea;

half4 SampleBurn(float2 position)
{
    if (_BurnMapArea.w < 0.5) return 0.0;
    return SAMPLE_TEXTURE2D_LOD(_BurnMap, sampler_BurnMap, (position - _BurnMapArea.xy) * _BurnMapArea.z, 0.0);
}

#endif
