Shader "Ilhado/FxGem"
{
    Properties
    {
        _Deep ("Fundo", Color) = (0.1, 0.01, 0.2, 1)
        [HDR] _Glow ("Energia", Color) = (1.9, 0.42, 3.6, 1)
        [HDR] _Rim ("Contorno", Color) = (3.4, 1.7, 4.6, 1)
        _Power ("Forca", Float) = 1
        _Scale ("Escala do desenho", Float) = 26
        _Speed ("Velocidade", Float) = 0.55
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" "RenderPipeline" = "UniversalPipeline" "DisableBatching" = "True" }

        HLSLINCLUDE
        #pragma target 3.5
        #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
        #include "FxCommon.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _Deep;
            float4 _Glow;
            float4 _Rim;
            float _Power;
            float _Scale;
            float _Speed;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            float3 normalWS : TEXCOORD1;
            float3 positionOS : TEXCOORD2;
            float3 viewOS : TEXCOORD3;
        };

        Varyings Vert(Attributes v)
        {
            Varyings o;
            o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.normalWS = TransformObjectToWorldNormal(v.normalOS);
            o.positionOS = v.positionOS.xyz;
            o.viewOS = v.positionOS.xyz - TransformWorldToObject(_WorldSpaceCameraPos);
            return o;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            half4 Frag(Varyings i) : SV_Target
            {
                float3 normal = normalize(i.normalWS);
                float3 view = normalize(_WorldSpaceCameraPos - i.positionWS);
                float facing = saturate(dot(normal, view));
                float3 inward = normalize(i.viewOS);
                float energy = 0.0;
                float weight = 1.0;
                for (int k = 0; k < 4; k++)
                {
                    float3 p = (i.positionOS + inward * (0.006 + 0.011 * k)) * _Scale + float3(0.0, _Time.y * _Speed, k * 7.3);
                    float cloud = FxNoise3(p * 1.7 + FxNoise3(p * 3.1 - _Time.y * _Speed) * 1.6);
                    energy += pow(saturate(1.0 - abs(cloud - 0.5) * 3.2), 3.0) * weight;
                    weight *= 0.72;
                }
                float facet = 0.5 + 0.5 * dot(normal, normalize(float3(0.35, 0.8, -0.45)));
                float rim = pow(1.0 - facing, 2.6);
                float glint = pow(saturate(dot(reflect(-view, normal), normalize(float3(0.4, 0.85, 0.3)))), 24.0);
                float3 color = _Deep.rgb * (0.5 + facet) + _Glow.rgb * (energy * 0.62 + 0.2 + 0.24 * facet) * _Power + _Rim.rgb * (rim * (0.45 + 0.55 * _Power) + glint * 1.6);
                half clear = lerp(1.0, FxFogShare(i.positionCS.w), 0.5);
                return half4(lerp(unity_FogColor.rgb, color, clear), 1.0);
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
            #pragma vertex Vert
            #pragma fragment Frag

            half4 Frag(Varyings i) : SV_Target
            {
                return i.positionCS.z;
            }
            ENDHLSL
        }
    }
}
