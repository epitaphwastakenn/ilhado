Shader "Ilhado/FxSwirl"
{
    Properties
    {
        [HDR] _Hot ("Dentro", Color) = (5.4, 3.8, 7.6, 1)
        [HDR] _Cold ("Fora", Color) = (0.7, 0.14, 1.9, 1)
        _Strength ("Forca", Float) = 1
        _Speed ("Velocidade", Float) = 1.6
        _Twist ("Espiral", Float) = 3.6
        _Softness ("Suavidade", Float) = 0.12
        _Hides ("Esfera na frente", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+13" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One, Zero One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Hot;
                float4 _Cold;
                float _Strength;
                float _Speed;
                float _Twist;
                float _Softness;
                float _Hides;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionOS : TEXCOORD1;
                float3 eyeOS : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.positionOS = v.positionOS.xyz;
                o.eyeOS = TransformWorldToObject(_WorldSpaceCameraPos);
                o.uv = v.uv;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float seen = 1.0;
                if (_Hides > 0.5)
                {
                    float3 way = i.positionOS - i.eyeOS;
                    float reach = length(way);
                    way /= max(0.0001, reach);
                    float along = dot(-i.eyeOS, way);
                    float miss = length(i.eyeOS + way * along);
                    seen = reach > along ? smoothstep(0.98, 1.05, miss) : 1.0;
                }
                float out01 = saturate(i.uv.y);
                float angle = atan2(i.positionOS.z, i.positionOS.x);
                float turn = angle + out01 * _Twist + _Time.y * _Speed;
                float2 way2 = float2(cos(turn), sin(turn));
                float cloud = FxNoise3(float3(way2 * 2.1, out01 * 5.0)) * 0.6 + FxNoise3(float3(way2 * 5.3, out01 * 13.0 + 4.0)) * 0.4;
                float thread = FxNoise3(float3(way2 * 1.4, out01 * 34.0));
                float body = smoothstep(0.0, 0.1, out01) * pow(1.0 - out01, 1.5);
                float mask = body * saturate(cloud * 1.7 - 0.35) * (0.55 + 0.9 * thread);
                float lit = 0.72 + 0.42 * sin(angle + 0.8);
                float3 color = lerp(_Hot.rgb, _Cold.rgb, smoothstep(0.0, 0.6, out01)) * (mask * lit * _Strength * seen);
                if (_Softness > 0.0001) color *= FxSoft(i.positionCS, _Softness);
                return half4(color * FxFogShare(i.positionCS.w), 0.0);
            }
            ENDHLSL
        }
    }
}
