Shader "Ilhado/WellDrops"
{
    Properties
    {
        _Tint ("Cor da gota", Color) = (0.72, 0.88, 1, 1)
        _Glow ("Brilho", Range(0, 6)) = 1.9
        _Radius ("Raio", Float) = 4.4
        _Height ("Altura", Float) = 5.4
        _Dome ("Teto em cupula", Range(0, 1)) = 1
        _Pull ("Puxao para cima", Float) = 2.4
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+30" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha, Zero One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half _Glow;
                float _Radius;
                float _Height;
                float _Dome;
                float _Pull;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 corner : TEXCOORD0;
                float4 seed : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 corner : TEXCOORD0;
                half2 look : TEXCOORD1;
            };

            float2 Vault(float r)
            {
                if (r > 5.0) return float2(lerp(4.85, 4.0, saturate(r - 5.0)), -0.85);
                if (r > 3.6) return float2(lerp(5.4, 4.85, (r - 3.6) / 1.4), -0.393);
                if (r > 2.0) return float2(lerp(5.65, 5.4, (r - 2.0) / 1.6), -0.156);
                return float2(lerp(5.7, 5.65, saturate((r - 0.62) / 1.38)), -0.036);
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float angle = v.seed.x * 6.2831853;
                float share = sqrt(v.seed.y);
                float reach = lerp(share * _Radius, 1.0 + share * (_Radius - 1.0), _Dome);
                float2 vault = Vault(reach);
                float tall = lerp(_Height, vault.x + 0.13, _Dome);
                const float hang = 1.6;
                const float splash = 0.9;
                float fly = sqrt(2.0 * tall / _Pull);
                float period = hang + fly + splash + 2.2 * v.seed.z;
                float time = frac(_Time.y / period + v.seed.w) * period;
                float girth = 0.018 + 0.014 * v.seed.z;
                float3 middle = TransformObjectToWorld(float3(sin(angle) * reach, 0.0, cos(angle) * reach));
                float3 toEye = _WorldSpaceCameraPos - middle;
                float3 side = normalize(cross(float3(0.0, 1.0, 0.0), toEye) + float3(0.0001, 0.0, 0.0));
                float3 place;
                half alpha;
                half kind = 0.0;
                if (time < hang + fly)
                {
                    float grown = smoothstep(0.0, hang, time);
                    float loose = max(0.0, time - hang);
                    float speed = _Pull * loose;
                    float rise = 0.5 * speed * loose;
                    float wide = girth * grown;
                    float stretch = wide * (1.0 + 0.6 * smoothstep(hang * 0.7, hang, time)) + speed * 0.009;
                    place = middle + side * (v.corner.x * wide * (1.0 - 0.35 * saturate(speed * 0.2))) + float3(0.0, rise + wide + v.corner.y * stretch, 0.0);
                    alpha = half(saturate(grown * 1.4) * lerp(1.0 - smoothstep(0.55, 0.98, rise / tall), 1.0, _Dome));
                }
                else
                {
                    float age = saturate((time - hang - fly) / splash);
                    float size = 0.02 + 0.17 * sqrt(age);
                    float2 out_ = float2(sin(angle), cos(angle));
                    float3 along = normalize(float3(out_.x, vault.y, out_.y));
                    place = middle + float3(0.0, tall, 0.0) + along * (v.corner.x * size) + float3(out_.y, 0.0, -out_.x) * (v.corner.y * size);
                    alpha = half((1.0 - age) * (1.0 - age) * 0.7 * step(time, hang + fly + splash) * _Dome);
                    kind = 1.0;
                }
                o.positionCS = TransformWorldToHClip(place);
                o.corner = v.corner;
                o.look = half2(alpha, kind);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float range = length(i.corner);
                half body = half(1.0 - smoothstep(0.72, 1.0, range));
                half rim = half(smoothstep(0.25, 0.85, range));
                half spark = half(1.0 - smoothstep(0.0, 0.32, length(i.corner - float2(-0.3, -0.35))));
                half ring = half(smoothstep(0.7, 0.86, range) * (1.0 - smoothstep(0.86, 1.0, range)) + 0.4 * smoothstep(0.36, 0.46, range) * (1.0 - smoothstep(0.46, 0.58, range)));
                half amount = lerp(body * (0.66 + 0.3 * rim), ring * 0.7, i.look.y) * i.look.x;
                half3 color = _Tint.rgb * (_Glow * (0.42 + 0.6 * saturate(0.5 - i.corner.y * 0.5) + 0.35 * rim)) + half3(2.6, 2.5, 2.3) * (spark * (1.0 - i.look.y));
                return half4(color, amount);
            }
            ENDHLSL
        }
    }
}
