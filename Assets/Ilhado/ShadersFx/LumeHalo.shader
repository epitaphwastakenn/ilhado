Shader "Ilhado/LumeHalo"
{
    Properties
    {
        _Power ("Forca", Float) = 0.34
        _Near ("Some de perto", Float) = 7
        _Mist ("Peso da neblina", Range(0, 1)) = 0.7
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"
            #include "Lume.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Power;
                float _Near;
                float _Mist;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 look : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 color : TEXCOORD1;
                float soft : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 centre = v.positionOS.xyz;
                float3 toEye = _WorldSpaceCameraPos - centre;
                float away = max(length(toEye), 0.01);
                toEye /= away;
                float radius = v.look.x;
                float mist = 1.0 - FxFogShare(away * 0.8);
                float swell = sin(dot(centre.xz, float2(0.021, 0.013)) - _LumeMood.z * 0.23);
                float pulse = 0.9 + 0.1 * sin(_LumeMood.z * 0.83 + v.look.w) + 0.42 * smoothstep(0.72, 1.0, swell);
                float fade = smoothstep(radius + _Near * 0.4, radius * 2.0 + _Near * 2.0, away) * lerp(1.0, saturate(mist * 1.5 + 0.12), _Mist) * exp2(-away * 0.0021);
                float grow = radius * (1.0 + 0.55 * mist);
                float3 side = normalize(cross(float3(0.0, 1.0, 0.0), toEye));
                float3 top = cross(toEye, side);
                float power = v.look.y * pulse * fade * _Power * _LumeMood.x;
                float3 positionWS = centre + (side * v.uv.x + top * v.uv.y) * (power > 0.002 ? grow : 0.0);
                o.positionCS = TransformWorldToHClip(positionWS);
                o.uv = v.uv;
                o.color = LumeTone(v.look.z) * half(power);
                o.soft = radius * 0.7;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half ring = half(saturate(1.0 - dot(i.uv, i.uv)));
                half shape = ring * ring * ring * 0.75;
                half fade = FxSoftAhead(i.positionCS, i.soft, i.soft * 0.6);
                return half4(i.color * (shape * fade), 0.0);
            }
            ENDHLSL
        }
    }
}
