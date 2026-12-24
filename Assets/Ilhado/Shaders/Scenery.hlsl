#ifndef ILHADO_SCENERY
#define ILHADO_SCENERY

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

float4 _ContactShape;
float4 _ContactTint;
float4 _ContactReach;
float4 _SceneryStep;
float4 _SceneryFine;
TEXTURE2D_X_FLOAT(_SceneryDepth);

float SceneryFull(float2 uv)
{
    return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
}

float SceneryEye(float2 uv)
{
    return SAMPLE_TEXTURE2D_X_LOD(_SceneryDepth, sampler_PointClamp, uv, 0).r;
}

float4 DepthFrag(Varyings input) : SV_Target
{
    return LinearEyeDepth(LOAD_TEXTURE2D_X_LOD(_CameraDepthTexture, uint2(input.positionCS.xy) * (uint)_SceneryStep.x, 0).r, _ZBufferParams);
}

float SceneryClear(float eye)
{
    float f = unity_FogParams.x * max(eye - _ProjectionParams.y, 0.0);
    return saturate(exp2(-f * f));
}

float SceneryNoise(float2 pixel)
{
    return frac(52.9829189 * frac(dot(floor(pixel), float2(0.06711056, 0.00583715))));
}

float3 SceneryView(float2 uv, float eye)
{
    float2 ndc = uv * 2.0 - 1.0;
    return float3(ndc * eye / float2(UNITY_MATRIX_P._m00, abs(UNITY_MATRIX_P._m11)), eye);
}

float3 SceneryNormal(float2 uv, float3 center)
{
    float2 texel = _SceneryStep.xy;
    float2 right = uv + float2(texel.x, 0.0);
    float2 left = uv - float2(texel.x, 0.0);
    float2 up = uv + float2(0.0, texel.y);
    float2 down = uv - float2(0.0, texel.y);
    float3 ahead = SceneryView(right, SceneryEye(right)) - center;
    float3 behind = center - SceneryView(left, SceneryEye(left));
    float3 above = SceneryView(up, SceneryEye(up)) - center;
    float3 below = center - SceneryView(down, SceneryEye(down));
    float3 across = abs(ahead.z) < abs(behind.z) ? ahead : behind;
    float3 along = abs(above.z) < abs(below.z) ? above : below;
    float3 normal = normalize(cross(across, along));
    return dot(normal, center) > 0.0 ? -normal : normal;
}

float ContactRing(float2 uv, float3 center, float3 normal, float radius, float spin, int count)
{
    float reach = radius * abs(UNITY_MATRIX_P._m11) * 0.5 / center.z;
    float2 stretch = float2(_SceneryStep.x / _SceneryStep.y, 1.0) * min(reach, 0.22);
    if (stretch.y < _SceneryStep.y * 1.5) return 0.0;
    float shade = 0.0;
    float bias = 0.02 + center.z * 0.0016;
    [loop] for (int i = 0; i < count; i++)
    {
        float along = (i + 0.5) / count;
        float angle = (along * 3.0 + spin) * 6.2831853;
        float2 spot = uv + float2(cos(angle), sin(angle)) * stretch * along;
        if (any(spot != saturate(spot))) continue;
        float3 gap = SceneryView(spot, SceneryEye(spot)) - center;
        float square = dot(gap, gap);
        float fall = saturate(1.0 - square / (radius * radius));
        shade += fall * saturate((dot(gap, normal) - bias) / sqrt(square + 0.0004));
    }
    return shade / count;
}

float4 ContactFrag(Varyings input) : SV_Target
{
    float2 uv = input.texcoord;
    float eye = SceneryEye(uv);
    if (eye > _ContactReach.y) return 1.0;
    float3 center = SceneryView(uv, eye);
    float3 normal = SceneryNormal(uv, center);
    float spin = SceneryNoise(input.positionCS.xy);
    int count = (int)_ContactShape.w;
    float shade = ContactRing(uv, center, normal, _ContactShape.x, spin, count);
    if (_ContactShape.y > 0.0) shade = max(shade, ContactRing(uv, center, normal, _ContactShape.y, frac(spin + 0.37), count) * 0.82);
    float value = pow(saturate(1.0 - shade * _ContactShape.z), 1.35);
    float fade = SceneryClear(eye) * (1.0 - smoothstep(_ContactReach.x, _ContactReach.y, eye));
    return lerp(1.0, value, fade);
}

float4 ContactBlurFrag(Varyings input) : SV_Target
{
    float2 uv = input.texcoord;
    float eye = SceneryEye(uv);
    float sum = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, uv, 0).r;
    float total = 1.0;
    float slack = 0.05 + eye * 0.012;
    [loop] for (int i = -3; i <= 3; i++)
    {
        if (i == 0) continue;
        float2 spot = uv + _SceneryStep.zw * i;
        float near = saturate(1.0 - abs(SceneryEye(spot) - eye) / slack) * exp(-i * i * 0.12);
        sum += SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, spot, 0).r * near;
        total += near;
    }
    return sum / total;
}

float4 ContactApplyFrag(Varyings input) : SV_Target
{
    float2 uv = input.texcoord;
    float value;
    if (_SceneryFine.x > 0.5)
    {
        value = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, uv, 0).r;
    }
    else
    {
        float eye = SceneryFull(uv);
        if (eye > _ContactReach.y) return 1.0;
        float2 middle = (floor(uv / _SceneryStep.xy - 0.5) + 1.0) * _SceneryStep.xy;
        float4 eyes = GATHER_RED_TEXTURE2D_X(_SceneryDepth, sampler_PointClamp, middle);
        float4 shades = GATHER_RED_TEXTURE2D_X(_BlitTexture, sampler_PointClamp, middle);
        float2 share = saturate(uv / _SceneryStep.xy - (floor(uv / _SceneryStep.xy - 0.5) + 0.5));
        float4 blend = float4((1.0 - share.x) * share.y, share.x * share.y, share.x * (1.0 - share.y), (1.0 - share.x) * (1.0 - share.y));
        float4 weight = (blend + 0.001) / (0.02 + abs(eyes - eye) / eye);
        value = dot(shades, weight) / dot(weight, 1.0);
    }
    return float4(lerp(_ContactTint.rgb, 1.0, value), 1.0);
}

float4 RayBlurFrag(Varyings input) : SV_Target
{
    float2 uv = input.texcoord;
    float eye = SceneryEye(uv);
    float4 sum = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, uv, 0);
    float total = 1.0;
    float slack = 0.4 + eye * 0.12;
    [loop] for (int i = -4; i <= 4; i++)
    {
        if (i == 0) continue;
        float2 spot = uv + _SceneryStep.zw * i;
        float near = saturate(1.0 - abs(min(SceneryEye(spot), 400.0) - min(eye, 400.0)) / slack) * exp(-i * i * 0.075);
        sum += SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, spot, 0) * near;
        total += near;
    }
    return sum / total;
}

float4 RayApplyFrag(Varyings input) : SV_Target
{
    float2 uv = input.texcoord;
    float eye = min(SceneryFull(uv), 400.0);
    float2 grid = uv / _SceneryStep.zw - 0.5;
    float2 cell = floor(grid);
    float2 share = grid - cell;
    float3 sum = 0.0;
    float total = 0.0;
    [loop] for (int k = 0; k < 4; k++)
    {
        float2 corner = float2(k & 1, k >> 1);
        float2 spot = (cell + corner + 0.5) * _SceneryStep.zw;
        float2 blend = lerp(1.0 - share, share, corner);
        float weight = (blend.x * blend.y + 0.001) / (0.05 + abs(min(SceneryEye(spot), 400.0) - eye) / eye);
        sum += SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, spot, 0).rgb * weight;
        total += weight;
    }
    return float4(sum / total, 1.0);
}

#endif
