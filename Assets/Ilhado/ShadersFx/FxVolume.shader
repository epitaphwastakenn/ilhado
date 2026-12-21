Shader "Ilhado/FxVolume"
{
    Properties
    {
        _MapA ("Direita, Cima, Tras, Alfa", 2D) = "white" {}
        _MapB ("Esquerda, Baixo, Frente, Brilho", 2D) = "white" {}
        _Ramp ("Rampa de fogo", 2D) = "white" {}
        _Albedo ("Cor da fumaca", Color) = (0.2, 0.19, 0.18, 1)
        _GlowGain ("Brilho", Float) = 1
        _GlowCover ("Cobertura do brilho", Float) = 1.6
        _SunGain ("Sol", Float) = 1
        _AmbientGain ("Ambiente", Float) = 1
        _FireGain ("Luz do fogo", Float) = 1
        _Softness ("Suavidade no chao", Float) = 0.8
        _NearFrom ("Some perto de", Float) = 0.3
        _NearTo ("Inteiro a partir de", Float) = 1.4
        _Contrast ("Contraste", Float) = 1.15
        _GroundPlane ("Plano do chao", Vector) = (0, 1, 0, 0)
        _GroundSoft ("Suavidade na altura", Float) = 0
        _Flat ("Luz uniforme", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            TEXTURE2D(_MapA);
            SAMPLER(sampler_MapA);
            TEXTURE2D(_MapB);
            SAMPLER(sampler_MapB);
            TEXTURE2D(_Ramp);
            SAMPLER(sampler_Ramp);

            CBUFFER_START(UnityPerMaterial)
                float4 _MapA_ST;
                float4 _MapB_ST;
                float4 _Ramp_ST;
                half4 _Albedo;
                float _GlowGain;
                float _GlowCover;
                float _SunGain;
                float _AmbientGain;
                float _FireGain;
                float _Softness;
                float _NearFrom;
                float _NearTo;
                float _Contrast;
                float4 _GroundPlane;
                float _GroundSoft;
                float _Flat;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                float4 tangentOS : TANGENT;
                float4 uv : TEXCOORD0;
                float4 life : TEXCOORD1;
                float4 custom : TEXCOORD2;
                float3 center : TEXCOORD3;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float4 uv : TEXCOORD0;
                half4 custom : TEXCOORD1;
                half4 right : TEXCOORD2;
                half3 left : TEXCOORD3;
                half3 up : TEXCOORD4;
                half3 down : TEXCOORD5;
                half3 front : TEXCOORD6;
                half3 back : TEXCOORD7;
                float height : TEXCOORD8;
            };

            void AddLight(inout Varyings o, half3 side, half3 light)
            {
                half3 share = side * side;
                o.right.rgb += side.x > 0.0 ? light * share.x : 0.0;
                o.left += side.x > 0.0 ? 0.0 : light * share.x;
                o.up += side.y > 0.0 ? light * share.y : 0.0;
                o.down += side.y > 0.0 ? 0.0 : light * share.y;
                o.front += side.z > 0.0 ? light * share.z : 0.0;
                o.back += side.z > 0.0 ? 0.0 : light * share.z;
            }

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0;
                float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
                float3 center = TransformObjectToWorld(v.center);
                o.positionCS = TransformWorldToHClip(positionWS);
                o.height = _GroundSoft > 0.001 ? (dot(_GroundPlane.xyz, positionWS) - _GroundPlane.w) / _GroundSoft : 1.0;
                o.color = v.color;
                o.uv = v.uv;
                o.custom = half4(v.custom);
                o.right.a = half(v.life.x);
                half3 normal = SafeNormalize(half3(TransformObjectToWorldNormal(v.normalOS, false)));
                half3 tangent = SafeNormalize(half3(TransformObjectToWorldDir(v.tangentOS.xyz, false)));
                half3 bitangent = cross(normal, tangent) * half(v.tangentOS.w);
                half3 ambient = half(_AmbientGain);
                o.right.rgb = SampleSH(tangent) * ambient;
                o.left = SampleSH(-tangent) * ambient;
                o.up = SampleSH(bitangent) * ambient;
                o.down = SampleSH(-bitangent) * ambient;
                o.front = SampleSH(normal) * ambient;
                o.back = SampleSH(-normal) * ambient;
                Light sun = GetMainLight();
                half shadow = 1.0;
                #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
                shadow = SampleMainLightRealtimeShadow(TransformWorldToShadowCoord(center + float3(0.0, 0.6, 0.0), true), true);
                #endif
                half3 basis = half3(dot(sun.direction, tangent), dot(sun.direction, bitangent), dot(sun.direction, normal));
                AddLight(o, basis, sun.color * (shadow * half(_SunGain)));
                int lights = (int)_FxLightCount;
                for (int i = 0; i < lights; i++)
                {
                    float3 offset = _FxLightPositions[i].xyz - center;
                    float square = dot(offset, offset) + 0.6;
                    float window = saturate(1.0 - square * _FxLightPositions[i].w);
                    half3 light = half3(_FxLightColors[i].rgb) * half(window * window / square * _FireGain * v.custom.z);
                    half3 direction = half3(offset * rsqrt(square));
                    AddLight(o, half3(dot(direction, tangent), dot(direction, bitangent), dot(direction, normal)), light);
                    half3 wrap = light * 0.12;
                    o.right.rgb += wrap;
                    o.left += wrap;
                    o.up += wrap;
                    o.down += wrap;
                    o.front += wrap;
                    o.back += wrap;
                }
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half blend = i.right.a;
                half4 a = lerp(SAMPLE_TEXTURE2D(_MapA, sampler_MapA, i.uv.xy), SAMPLE_TEXTURE2D(_MapA, sampler_MapA, i.uv.zw), blend);
                half4 b = lerp(SAMPLE_TEXTURE2D(_MapB, sampler_MapB, i.uv.xy), SAMPLE_TEXTURE2D(_MapB, sampler_MapB, i.uv.zw), blend);
                half low = half(smoothstep(-0.12, 1.0, i.height));
                half fade = FxSoft(i.positionCS, _Softness) * FxNear(i.positionCS.w, _NearFrom, _NearTo) * low;
                half density = saturate((a.a - i.custom.y) / max(0.05, 1.0 - i.custom.y));
                half alpha = density * i.color.a * fade;
                half3 light = i.right.rgb * a.r + i.left * b.r + i.up * a.g + i.down * b.g + i.back * a.b + i.front * b.b;
                half3 even = (i.right.rgb + i.left + i.up + i.down + i.back + i.front) * 0.21;
                light = lerp(light, even, half(_Flat));
                light = pow(max(light, 0.0001), half(_Contrast));
                half glow = b.a * b.a * half(1.6 * _GlowGain) * i.custom.x * i.color.a;
                glow *= glow / (glow + 0.13);
                half4 ramp = SAMPLE_TEXTURE2D(_Ramp, sampler_Ramp, float2(saturate(glow * 0.625) * 0.99 + 0.005, 0.5));
                half3 fire = ramp.rgb * (ramp.a * 12.0) * fade;
                half cover = saturate(glow * half(_GlowCover)) * fade;
                half total = 1.0 - (1.0 - alpha) * (1.0 - cover);
                half3 smoke = _Albedo.rgb * i.color.rgb * light * (alpha * (1.0 - cover * 0.6));
                return FxFog(smoke, total, fire, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
