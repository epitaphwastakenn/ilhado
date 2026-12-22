Shader "Ilhado/Sky"
{
    Properties
    {
        _SunSize ("Tamanho do sol", Range(0, 1)) = 0.06
        _AtmosphereThickness ("Espessura do ar", Range(0, 5)) = 0.9
        _SkyTint ("Cor do ceu", Color) = (0.5, 0.62, 0.85, 1)
        _GroundColor ("Cor abaixo do horizonte", Color) = (0.38, 0.42, 0.45, 1)
        _Exposure ("Exposicao", Range(0, 8)) = 1.25
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex SkyVert
            #pragma fragment SkyFrag
            #include "Sky.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _SunSize;
                float _AtmosphereThickness;
                half4 _SkyTint;
                half4 _GroundColor;
                float _Exposure;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 ray : TEXCOORD0;
            };

            Varyings SkyVert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.ray = mul((float3x3)GetObjectToWorldMatrix(), input.positionOS.xyz);
                return output;
            }

            float4 SkyFrag(Varyings input) : SV_Target
            {
                float3 ray = normalize(input.ray);
                float3 toSun = _MainLightPosition.xyz;
                float3 tint = pow(max(_SkyTint.rgb, 0.0), 1.0 / 2.2);
                float3 sky = SkyScatter(ray, toSun, tint, _AtmosphereThickness, _Exposure);
                if (_SkyMood.w > 0.5) return float4(SkyFinish(sky, ray), 1.0);
                float3 ground = _GroundColor.rgb * _Exposure;
                float3 color = lerp(sky, ground, saturate(-ray.y / 0.02));
                if (ray.y > 0.0)
                {
                    float spot = 1.0 - smoothstep(0.0, _SunSize, length(toSun - ray));
                    float3 light = _MainLightColor.rgb / clamp(length(_MainLightColor.rgb), 0.25, 1.0);
                    color += light * (27.0 * spot * spot * saturate(_Exposure));
                }
                return float4(lerp(color, unity_FogColor.rgb, exp(-max(ray.y, 0.0) * 13.0)), 1.0);
            }
            ENDHLSL
        }
    }
}
