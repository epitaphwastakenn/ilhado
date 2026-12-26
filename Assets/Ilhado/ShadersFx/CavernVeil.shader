Shader "Ilhado/CavernVeil"
{
    Properties
    {
        _Deep ("Fundo", Color) = (0.02, 0.05, 0.36, 1)
        [HDR] _Body ("Corpo", Color) = (0.03, 0.17, 0.92, 1)
        [HDR] _Pale ("Quina", Color) = (0.4, 0.82, 1.35, 1)
        [HDR] _Blush ("Reflexo rosado", Color) = (0.5, 0.27, 1.0, 1)
        _Shape ("Contorno, rosado, miolo, borda", Vector) = (2.4, 0.7, 0.9, 0.55)
        _Power ("Forca", Float) = 1
        _Cover ("Cobertura", Range(0, 1)) = 0.62
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-60" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }

        HLSLINCLUDE
        #pragma target 3.5
        #include "CavernVeil.hlsl"

        float4 VeilShow(VeilVaryings i, float cover)
        {
            float range = max(length(i.away), 0.001);
            float3 ray = i.away / range;
            float3 normal = VeilFace(i);
            float rim;
            float glint;
            float3 color = VeilGlow(i, normal, ray, rim, glint) * _CavernVeilMood.rgb;
            float alpha = saturate(cover * lerp(0.3, 1.0, smoothstep(-0.02, 0.4, i.color.b)) + rim * 0.55 + glint * 0.3 + i.color.r * 0.35);
            float4 air = CavernBreath(_WorldSpaceCameraPos, ray, range, i.positionWS);
            float pierce = lerp(air.a, 1.0, _CavernVeilMood.w);
            return float4(color * pierce + air.rgb * 0.62, 1.0) * alpha;
        }
        ENDHLSL

        Pass
        {
            Name "Avesso"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Front

            HLSLPROGRAM
            #pragma vertex VeilVert
            #pragma fragment Frag

            float4 Frag(VeilVaryings i) : SV_Target
            {
                return VeilShow(i, _Cover * 0.8) * float4(0.62, 0.62, 0.72, 1.0);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Frente"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex VeilVert
            #pragma fragment Frag

            float4 Frag(VeilVaryings i) : SV_Target
            {
                return VeilShow(i, _Cover * lerp(1.0, 0.72, i.color.g));
            }
            ENDHLSL
        }
    }
}
