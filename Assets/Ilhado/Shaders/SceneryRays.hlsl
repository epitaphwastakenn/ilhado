#ifndef ILHADO_SCENERY_RAYS
#define ILHADO_SCENERY_RAYS

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

float4 _RayShape;
float4 _RayAir;

float RayPhase(float toward, float narrow)
{
    float square = narrow * narrow;
    return (1.0 - square) / pow(max(1.0 + square - 2.0 * narrow * toward, 0.001), 1.5) * 0.0795775;
}

float4 RayFrag(Varyings input) : SV_Target
{
    float2 uv = input.texcoord;
    float raw = SampleSceneDepth(uv);
#if !UNITY_REVERSED_Z
    raw = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, raw);
#endif
    float3 origin = _WorldSpaceCameraPos;
    float3 path = ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP) - origin;
    float far = length(path);
    float3 ray = path / max(far, 0.0001);
    float reach = min(far, _RayShape.x);
    if (ray.y < -0.0001 && origin.y > _RayAir.x) reach = min(reach, (origin.y - _RayAir.x) / -ray.y);
    int count = (int)_RayShape.y;
    float stride = reach / count;
    float start = SceneryNoise(input.positionCS.xy);
    float3 toSun = _MainLightPosition.xyz;
    float toward = dot(ray, toSun);
    float phase = RayPhase(toward, 0.74) * 0.8 + RayPhase(toward, 0.25) * 0.35;
    float sum = 0.0;
    [loop] for (int i = 0; i < count; i++)
    {
        float t = (i + start) * stride;
        float3 spot = origin + ray * t;
        float lit = SampleMainLightRealtimeShadow(TransformWorldToShadowCoord(spot, false), false);
        lit = lerp(lit, 1.0, GetMainLightShadowFade(spot));
        float air = _RayAir.y + _RayAir.z * exp(-max(spot.y - _RayAir.x, 0.0) * _RayAir.w);
        sum += lit * air * exp(-t * 0.012);
    }
    float haze = 1.0 - exp(-sum * stride * _RayShape.z);
    haze *= lerp(1.0, 0.4, smoothstep(500.0, 1100.0, far));
    return float4(_MainLightColor.rgb * (haze * phase * _RayShape.w), 1.0);
}

#endif
