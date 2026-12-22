Shader "Ilhado/OrbitalShell"
{
    Properties
    {
        [HDR] _Color ("Cor", Color) = (1.2, 2.2, 4, 1)
        _Power ("Forca", Float) = 1
        _Rim ("Borda", Float) = 3
        _Flat ("Disco", Range(0, 1)) = 0
        _Band ("Raio, largura e miolo do anel", Vector) = (0.9, 0.034, 0.12, 0)
        _Softness ("Suavidade", Float) = 4
        _FogShare ("Neblina", Range(0, 1)) = 0.2
        _Rough ("Escala do ruido, forca", Vector) = (7, 0.5, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+36" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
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
            #include "Orbital.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _Band;
                float4 _Rough;
                float _Power;
                float _Rim;
                float _Flat;
                float _Softness;
                float _FogShare;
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
                float3 local : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = OrbitalFar(TransformWorldToHClip(o.positionWS));
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.local = v.positionOS.xyz;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 view = normalize(_WorldSpaceCameraPos - i.positionWS);
                float facing = abs(dot(normalize(i.normalWS), view));
                float around = FxNoise3(i.local * _Rough.x + float3(0.0, _Time.y * 0.7, 0.0));
                float shape = pow(saturate(1.0 - facing), _Rim) + 0.03;
                float r = length(i.local.xz);
                float band = (r - _Band.x) / max(0.001, _Band.y);
                float disc = exp(-band * band) + _Band.z * smoothstep(_Band.x - 0.55, _Band.x, r) * step(r, _Band.x);
                shape = lerp(shape, disc, _Flat);
                shape *= lerp(1.0, 0.35 + 1.3 * around, _Rough.y);
                float fade = FxSoft(i.positionCS, _Softness);
                float hug = (1.0 - fade) * step(0.0001, fade) * (1.0 - _Flat);
                float clear = lerp(1.0, FxFogShare(i.positionCS.w), _FogShare);
                float amount = (shape * fade + hug * 0.7) * _Power * clear;
                return half4(_Color.rgb * amount, 0.0);
            }
            ENDHLSL
        }
    }
}
