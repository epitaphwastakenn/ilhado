Shader "Ilhado/HollowGhost"
{
    Properties
    {
        [HDR] _Rim ("Contorno", Color) = (0.22, 1.25, 1.7, 1)
        [HDR] _Spark ("Batida", Color) = (1.1, 2.1, 2.5, 1)
        [HDR] _Trim ("Ouro", Color) = (1.5, 0.95, 0.3, 1)
        _Film ("Pelicula", Range(0, 1)) = 0.1
        _Show ("Aparece", Range(0, 1)) = 1
        _Break ("Quebra", Range(0, 1)) = 0
        _HitPoint ("Onde bateu", Vector) = (0, 0, 0, 0)
        _HitAge ("Idade da batida", Float) = 9
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+14" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Rim;
                float4 _Spark;
                float4 _Trim;
                float4 _HitPoint;
                float _Film;
                float _Show;
                float _Break;
                float _HitAge;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float4 shard : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 local : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 outward = normalize(v.shard.xyz + float3(0.0, 0.0001, 0.0));
                float flown = _Break * (0.35 + 0.9 * v.shard.w);
                float3 position = v.positionOS.xyz + outward * flown - float3(0.0, 0.6 * _Break * _Break * v.shard.w, 0.0);
                o.positionWS = TransformObjectToWorld(position);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.local = float4(v.positionOS.xyz, v.uv.x);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 view = normalize(_WorldSpaceCameraPos - i.positionWS);
                float facing = saturate(dot(normalize(i.normalWS), view));
                float rim = pow(1.0 - facing, 2.8);
                float near = smoothstep(0.45, 1.35, length(_WorldSpaceCameraPos - i.positionWS));
                float sheen = 0.5 + 0.5 * sin(i.local.y * 34.0 - _Time.y * 6.0);
                float age = _HitAge;
                float reach = length(i.positionWS - _HitPoint.xyz);
                float wave = exp(-abs(reach - age * 2.1) * 24.0) * saturate(1.0 - age * 2.0);
                float spot = exp(-reach * reach * 70.0) * saturate(1.0 - age * 3.0);
                float grain = FxNoise3(i.local.xyz * 9.0);
                float whole = smoothstep(0.0, 0.12, _Show * 1.12 - grain);
                float3 light = lerp(_Rim.rgb, _Trim.rgb, i.local.w) * (rim + _Film * (0.6 + 0.4 * sheen) + i.local.w * 0.5) + _Spark.rgb * (wave * 0.8 + spot);
                half fade = half(whole * saturate(1.0 - _Break * 1.1) * near);
                half cover = half(saturate(rim * 0.45 + _Film + wave * 0.4)) * fade;
                return FxFog(half3(0.0, 0.0, 0.0), cover, half3(light) * fade, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
