Shader "Ilhado/CavernVeilCore"
{
    Properties
    {
        _Deep ("Fundo", Color) = (0.012, 0.03, 0.34, 1)
        [HDR] _Body ("Corpo", Color) = (0.035, 0.2, 1.15, 1)
        [HDR] _Pale ("Quina", Color) = (0.36, 0.78, 1.35, 1)
        [HDR] _Blush ("Reflexo rosado", Color) = (0.75, 0.45, 1.2, 1)
        _Shape ("Contorno, rosado, miolo, borda", Vector) = (2.2, 0.8, 1.1, 0.7)
        _Power ("Forca", Float) = 1
        _Cover ("Cobertura", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }

        HLSLINCLUDE
        #pragma target 3.5
        #include "CavernVeil.hlsl"
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex VeilVert
            #pragma fragment Frag

            float4 Frag(VeilVaryings i) : SV_Target
            {
                float range = max(length(i.away), 0.001);
                float3 ray = i.away / range;
                float rim;
                float glint;
                float3 color = VeilGlow(i, VeilFace(i), ray, rim, glint) * _CavernVeilMood.rgb;
                float3 gap = (i.inside - float3(0.0, 63.0, 3.0)) * float3(1.0, 0.62, 1.0);
                float heart = exp(-dot(gap, gap) / 420.0);
                float calm = step(i.soft.x * i.soft.x + i.soft.y * i.soft.y + i.soft.z * i.soft.z, 0.25);
                color *= lerp(lerp(0.5, 1.12, heart), 1.0, calm);
                color += (_Body.rgb * i.color.a * 0.8 + _Pale.rgb * (heart * 0.08 * (1.0 - calm))) * _CavernVeilMood.rgb;
                float clear = exp(-dot(CavernThickness(_WorldSpaceCameraPos.y, ray.y, range), 1.0));
                return float4(color * lerp(1.0, 1.0 / max(clear, 0.12), _CavernVeilMood.w), 1.0);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull Back

            HLSLPROGRAM
            #pragma vertex VeilVert
            #pragma fragment Frag

            float4 Frag(VeilVaryings i) : SV_Target
            {
                return i.positionCS.z;
            }
            ENDHLSL
        }
    }
}
