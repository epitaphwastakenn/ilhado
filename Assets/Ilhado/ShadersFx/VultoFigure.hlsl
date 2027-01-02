#ifndef ILHADO_VULTO_FIGURE
#define ILHADO_VULTO_FIGURE

#include "FxCommon.hlsl"
#include "VultoBones.hlsl"
#include "VultoStage.hlsl"
#include "VultoWeave.hlsl"

CBUFFER_START(UnityPerMaterial)
    float4 _KeyColor;
    float4 _SkyTint;
    float4 _GroundTint;
    float _Borrow;
    float _Lamps;
    float _Canopy;
    float _Baked;
CBUFFER_END

TEXTURE2D(_Tint);
SAMPLER(sampler_Tint);
TEXTURE2D(_Relief);
SAMPLER(sampler_Relief);

float4 _VultoKey;
float4 _VultoHaze;

struct Attributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float4 look : TEXCOORD0;
    float4 color : TEXCOORD1;
    float4 joints : TEXCOORD2;
    float4 shares : TEXCOORD3;
    float4 tangentOS : TANGENT;
    float2 uv : TEXCOORD4;
};

struct Varyings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    float3 normalWS : TEXCOORD1;
    half4 color : TEXCOORD2;
    half2 look : TEXCOORD3;
    float3 rest : TEXCOORD4;
    half3 restNormal : TEXCOORD5;
    float2 uv : TEXCOORD6;
    float4 tangentWS : TEXCOORD7;
};

Varyings VultoVert(Attributes v)
{
    Varyings o;
    float3 local = v.positionOS.xyz;
    float3 way = v.normalOS;
    float3 along = v.tangentOS.xyz;
    VultoGlance(local, way, v.look.x * (1.0 - _Canopy));
    VultoBend(local, way, v.joints, v.shares);
    VultoTurn(along, v.joints, v.shares);
    o.uv = v.uv;
    o.tangentWS = float4(TransformObjectToWorldDir(along, false), v.tangentOS.w);
    o.positionWS = TransformObjectToWorld(local);
    o.normalWS = TransformObjectToWorldNormal(way);
    float pixel = -2.0 * TransformWorldToView(o.positionWS).z / (abs(UNITY_MATRIX_P._m11) * _ScreenParams.y);
    o.positionWS += o.normalWS * (step(0.0001, v.look.z) * (clamp(pixel * 0.64, v.look.z, max(v.look.z, 0.016)) - v.look.z));
    o.positionCS = TransformWorldToHClip(o.positionWS);
    o.color = half4(v.color);
    o.rest = v.positionOS.xyz;
    o.restNormal = half3(v.normalOS);
    o.look = half2(v.look.xy);
    return o;
}

half VultoCover(float3 positionWS)
{
    float facing = dot(_VultoKey.xyz, _VultoAxis.xyz);
    float reach = dot(_VultoRim.xyz - positionWS, _VultoAxis.xyz) / max(0.02, facing);
    float3 spot = positionWS + _VultoKey.xyz * max(0.0, reach) - _VultoRim.xyz;
    float away = length(spot - _VultoAxis.xyz * dot(spot, _VultoAxis.xyz));
    float soft = 0.02 + max(0.0, reach) * 0.16;
    return half(smoothstep(_VultoRim.w - soft, _VultoRim.w + soft, away));
}

half4 VultoFrag(Varyings i) : SV_Target
{
    VultoClip(i.positionWS);
    [branch] if (_Baked > 0.5)
    {
        half4 tint = SAMPLE_TEXTURE2D(_Tint, sampler_Tint, i.uv);
        float3 relief = SAMPLE_TEXTURE2D(_Relief, sampler_Relief, i.uv).xyz * 2.0 - 1.0;
        i.color *= tint;
        float3 up = normalize(i.normalWS);
        float3 along = normalize(i.tangentWS.xyz - up * dot(i.tangentWS.xyz, up));
        float3 across = cross(up, along) * (i.tangentWS.w < 0.0 ? -1.0 : 1.0);
        i.normalWS = normalize(along * relief.x + across * relief.y + up * relief.z);
    }
    VultoWeave(i.rest, i.restNormal, i.positionWS, half(_Canopy), i.normalWS, i.color, i.look);
    half4 staged = 0.0;
    [branch] if (_VultoStage.x > 0.0) staged = VultoStaged(i.positionWS, i.normalWS, i.color, i.look, half(_Canopy), i.positionCS.xy);
    [branch] if (_VultoStage.x >= 1.0) return staged;
    half3 normal = half3(normalize(i.normalWS));
    half3 view = half3(normalize(_WorldSpaceCameraPos - i.positionWS));
    half3 key = half3(_VultoKey.xyz);
    half level = half(_VultoKey.w);
    half shade = i.color.a;
    half gloss = i.look.x;
    half sheen = i.look.y;
    half open = lerp(VultoCover(i.positionWS), 1.0, half(_Canopy));
    half facing = saturate(dot(normal, view));
    half wrap = saturate((dot(normal, key) + 0.22) / 1.22);
    half3 around = lerp(half3(_GroundTint.rgb), half3(_SkyTint.rgb), normal.y * 0.5 + 0.5) * level;
    half3 scene = SampleSH(normal);
    half tone = dot(scene, half3(0.3, 0.59, 0.11));
    around = lerp(around, lerp(scene, tone * half3(_SkyTint.rgb) / max(0.01, dot(half3(_SkyTint.rgb), half3(0.3, 0.59, 0.11))), 0.94), half(_Borrow));
    half3 light = around * shade + half3(_KeyColor.rgb) * (level * wrap * open * lerp(1.0, shade, 0.5));
    half3 bounce = reflect(-view, normal);
    half3 mid = normalize(key + view);
    half sharp = exp2(2.0 + gloss * 7.0);
    half glint = pow(saturate(dot(normal, mid)), sharp) * (sharp + 8.0) * 0.04 * saturate(dot(normal, key) * 4.0);
    half rim = pow(1.0 - facing, 4.0);
    half fresnel = 0.035 + 0.5 * gloss * rim;
    half3 mirror = lerp(half3(_GroundTint.rgb), half3(_SkyTint.rgb), smoothstep(-0.25, 0.35, bounce.y)) * level;
    float range = i.positionCS.w / abs(UNITY_MATRIX_P._m11);
    half calm = 1.0 - 0.85 * saturate((range - 2.5) / 6.0);
    half thin = half(_Canopy) * step(0.7, gloss) * saturate((range - 1.0) / 2.6);
    gloss = lerp(gloss, 0.1, thin);
    half3 color = i.color.rgb * lerp(1.0, 0.1, thin) * light;
    color += half3(_KeyColor.rgb) * (level * glint * 0.04 * open * calm * vultoOil);
    half wet = step(0.9, gloss) * (1.0 - half(_Canopy)) * calm;
    color += half3(_SkyTint.rgb) * (level * wet * 0.42 * pow(saturate(dot(normal, normalize(view + half3(0.0, 0.62, 0.0) + key * 0.35))), 260.0));
    color += mirror * (fresnel * gloss * shade * shade * 0.8);
    color += half3(_SkyTint.rgb) * (level * sheen * rim * shade * 0.05 * calm);
    #if defined(_ADDITIONAL_LIGHTS)
    InputData inputData = (InputData)0;
    inputData.positionWS = i.positionWS;
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
    uint count = GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(count)
        Light lamp = GetAdditionalLight(lightIndex, i.positionWS, half4(1.0, 1.0, 1.0, 1.0), true);
        color += i.color.rgb * lamp.color * (half(_Lamps) * lamp.distanceAttenuation * lamp.shadowAttenuation * saturate(dot(normal, lamp.direction)));
    LIGHT_LOOP_END
    #endif
    color = BlendDistanceFog(color, i.positionCS);
    half edge = 1.0 - facing;
    color += half3(unity_FogColor.rgb) * (edge * edge * half(_VultoHaze.x) * (1.0 - FxFogShare(i.positionCS.w)));
    color = lerp(color, staged.rgb, half(_VultoStage.x));
    return half4(color, 1.0);
}

half4 VultoDepth(Varyings i) : SV_Target
{
    VultoClip(i.positionWS);
    return i.positionCS.z;
}

#endif
