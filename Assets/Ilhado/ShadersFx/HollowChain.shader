Shader "Ilhado/HollowChain"
{
    Properties
    {
        _Metal ("Metal", Color) = (0.17, 0.22, 0.31, 1)
        [HDR] _Glow ("Brilho", Color) = (0.16, 1.15, 1.7, 1)
        _Step ("Passo dos elos", Float) = 0.86
        _From ("De", Vector) = (0, 0, 0, 0)
        _To ("Ate", Vector) = (0, 0, 1, 0)
        _Reach ("Quanto saiu", Range(0, 1)) = 1
        _Sag ("Barriga", Float) = 0
        _Wave ("Onda", Float) = 0
        _Heat ("Aceso", Range(0, 2)) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+30" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Metal;
                float4 _Glow;
                float4 _From;
                float4 _To;
                float _Step;
                float _Reach;
                float _Sag;
                float _Wave;
                float _Heat;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 link : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 flow : TEXCOORD2;
            };

            float3 Course(float d, float full, float3 axis, float3 right, float3 up)
            {
                float s = saturate(d / full);
                float arch = 4.0 * s * (1.0 - s);
                float ripple = _Wave * arch;
                return _From.xyz + axis * d - float3(0.0, _Sag * arch, 0.0) + right * (sin(d * 0.9 - _Time.y * 19.0) * ripple) + up * (cos(d * 1.1 - _Time.y * 16.0) * ripple * 0.6);
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 along = _To.xyz - _From.xyz;
                float full = max(0.05, length(along));
                float3 axis = along / full;
                float3 hint = abs(axis.y) > 0.95 ? float3(1.0, 0.0, 0.0) : float3(0.0, 1.0, 0.0);
                float3 right = normalize(cross(hint, axis));
                float3 up = cross(axis, right);
                float drawn = full * _Reach;
                float d = (v.link.x + 0.5) * _Step;
                float shown = step(d, drawn);
                float3 center = Course(d, full, axis, right, up);
                float3 ahead = normalize(Course(d + 0.3, full, axis, right, up) - Course(d - 0.3, full, axis, right, up));
                float3 side = normalize(cross(up, ahead));
                float3 top = cross(ahead, side);
                float3 positionWS = center + (side * v.positionOS.x + top * v.positionOS.y + ahead * v.positionOS.z) * shown;
                o.positionCS = TransformWorldToHClip(positionWS);
                o.positionWS = positionWS;
                o.normalWS = side * v.normalOS.x + top * v.normalOS.y + ahead * v.normalOS.z;
                o.flow = float2(d, drawn - d);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 normal = normalize(i.normalWS);
                float3 view = normalize(_WorldSpaceCameraPos - i.positionWS);
                float rim = pow(1.0 - saturate(dot(normal, view)), 2.6);
                half3 place = SampleSH(half3(normal)) + GetMainLight().color * half(saturate(dot(normal, GetMainLight().direction)));
                float pulse = pow(saturate(0.5 + 0.5 * sin(i.flow.x * 1.1 + _Time.y * 21.0)), 4.0);
                float tip = exp(-i.flow.y * 0.45);
                float3 glow = _Glow.rgb * (0.07 + rim * 1.35 + pulse * 0.5 + tip * 0.5) * _Heat;
                return FxFog(half3(_Metal.rgb) * (place + 0.25), 1.0, half3(glow), i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
