Shader "Ilhado/BorealSky"
{
    Properties
    {
        [HDR] _Low ("Verde", Color) = (0.1, 1.25, 0.6, 1)
        [HDR] _Mid ("Azul", Color) = (0.08, 0.5, 1.05, 1)
        [HDR] _High ("Rosa", Color) = (0.85, 0.16, 0.95, 1)
        _Night ("Cor do escuro", Color) = (0.008, 0.016, 0.042, 1)
        _Veil ("Escuro", Range(0, 1)) = 0
        _Aurora ("Aurora", Float) = 0
        _Eye ("Centro: x, z, giro, aperto", Vector) = (0, 0, 0, 0)
        _Stars ("Estrelas", Float) = 1
        _Steps ("Passos", Range(6, 28)) = 18
        _Speed ("Velocidade", Float) = 0.05
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-421" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Low;
                float4 _Mid;
                float4 _High;
                float4 _Night;
                float4 _Eye;
                float _Veil;
                float _Aurora;
                float _Stars;
                float _Steps;
                float _Speed;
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

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.ray = v.positionOS.xyz;
                o.positionCS = TransformWorldToHClip(_WorldSpaceCameraPos + v.positionOS.xyz * 800.0);
                #if UNITY_REVERSED_Z
                o.positionCS.z = 0.0;
                #else
                o.positionCS.z = o.positionCS.w;
                #endif
                return o;
            }

            float Curtain(float2 p, float t)
            {
                float2 warp = float2(FxNoise(p * 0.55 + float2(t, 0.0)), FxNoise(p * 0.55 + float2(7.1, -t))) * 2.0 - 1.0;
                float2 q = p + warp * 1.35;
                float band = FxNoise(float2(q.x * 0.62 + q.y * 0.18 + t * 0.6, q.y * 0.12 - t * 0.3));
                float ridge = 1.0 - abs(band * 2.0 - 1.0);
                ridge = pow(saturate(ridge), 7.5);
                float ray = 0.35 + 1.1 * FxNoise(float2(q.y * 3.4 + t * 3.0, q.x * 0.9));
                float patchy = smoothstep(0.25, 0.7, FxNoise(p * 0.3 + 13.0 - t * 0.4));
                return ridge * ray * patchy;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 ray = normalize(i.ray);
                clip(ray.y + 0.02);
                float veil = _Veil * lerp(0.72, 1.0, smoothstep(-0.02, 0.35, ray.y));
                float3 color = _Night.rgb * veil;
                float alpha = veil;
                float up = smoothstep(0.06, 0.26, ray.y);
                if (_Aurora > 0.002 && ray.y > 0.02)
                {
                    float t = _Time.y * _Speed;
                    float grain = frac(52.9829189 * frac(dot(i.positionCS.xy, float2(0.06711056, 0.00583715))));
                    int steps = (int)_Steps;
                    float3 sum = 0.0;
                    float s;
                    float c;
                    sincos(_Eye.z, s, c);
                    for (int k = 0; k < steps; k++)
                    {
                        float h = (k + grain) / steps;
                        float height = 1.0 + h * h * 0.95;
                        float2 p = ray.xz * (height / (ray.y + 0.14)) * 2.2;
                        p = float2(c * p.x - s * p.y, s * p.x + c * p.y);
                        float glow = Curtain(p + _Eye.xy, t);
                        float3 tint = lerp(_Low.rgb, _Mid.rgb, smoothstep(0.1, 0.45, h));
                        tint = lerp(tint, _High.rgb, smoothstep(0.4, 0.9, h));
                        sum += tint * glow * exp(-h * 2.4) * smoothstep(0.0, 0.08, h + 0.02);
                    }
                    sum *= 6.5 / steps * _Aurora * up;
                    color += sum;
                    alpha = saturate(alpha + dot(sum, float3(0.3, 0.3, 0.3)) * 0.55);
                }
                if (_Stars * _Veil > 0.01)
                {
                    float3 grid = ray * 130.0;
                    float3 cell = floor(grid);
                    float roll = FxHash3(cell + 0.5);
                    if (roll > 0.985)
                    {
                        float3 seat = (float3(FxHash3(cell + 3.1), FxHash3(cell + 7.7), FxHash3(cell + 13.3)) - 0.5) * 0.45;
                        float shine = 1.0 - smoothstep(0.1, 0.34, length(frac(grid) - 0.5 - seat));
                        color += float3(0.8, 0.95, 1.0) * (shine * up * _Stars * _Veil * _Veil * (0.4 + 0.6 * sin(_Time.y * 2.0 + roll * 900.0)));
                    }
                }
                return half4(color, saturate(alpha));
            }
            ENDHLSL
        }
    }
}
