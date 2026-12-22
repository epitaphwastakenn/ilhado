Shader "Ilhado/OrbitalSky"
{
    Properties
    {
        [HDR] _LightColor ("Luz do olho", Color) = (0.5, 1.1, 2.4, 1)
        _Tone ("Cor da nuvem", Color) = (0.55, 0.58, 0.7, 1)
        _VeilColor ("Cor do escuro", Color) = (0.012, 0.016, 0.034, 1)
        _Center ("Alvo e altura", Vector) = (0, 0, 0, 420)
        _Storm ("Alcance, giro, corte, olho", Vector) = (600, 0, 0.42, 46)
        _Glow ("Forca, perto, longe, pupila", Vector) = (0, 90, 420, 0)
        _Shock ("Raio, largura, forca, limpa", Vector) = (0, 60, 0, 0)
        _BoltA ("Raio A", Vector) = (0, 0, 120, 0)
        _BoltB ("Raio B", Vector) = (0, 0, 120, 0)
        _Veil ("Escuro", Range(0, 1)) = 0
        _Cloudy ("Nuvens", Range(0, 1)) = 0
        _Scale ("Escala", Float) = 165
        _Layer ("Vao entre camadas", Float) = 46
        _Bands ("Tons", Float) = 5
        _Rim ("Luz longe, piso, borda do olho", Vector) = (0.45, 0.07, 0.45, 0)
        _Seed ("Semente", Float) = 0
        _Detail ("Camadas", Range(1, 3)) = 3
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-420" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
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
            #include "Orbital.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _LightColor;
                float4 _Tone;
                float4 _VeilColor;
                float4 _Center;
                float4 _Storm;
                float4 _Glow;
                float4 _Shock;
                float4 _BoltA;
                float4 _BoltB;
                float4 _Rim;
                float _Veil;
                float _Cloudy;
                float _Scale;
                float _Layer;
                float _Bands;
                float _Seed;
                float _Detail;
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

            float Flash(float2 p, float4 bolt)
            {
                float2 way = (p - bolt.xy) / max(1.0, bolt.z);
                return bolt.w * exp(-dot(way, way));
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 ray = normalize(i.ray);
                clip(ray.y + 0.02);
                float lift = max(ray.y, 0.015);
                float2 from = _WorldSpaceCameraPos.xz - _Center.xz;
                float3 ambient = SampleSH(half3(0.0, 1.0, 0.0));
                float veil = _Veil * lerp(0.62, 1.0, smoothstep(-0.02, 0.4, ray.y));
                float3 color = _VeilColor.rgb * veil;
                float alpha = veil;
                float ridge = smoothstep(0.012, 0.085, ray.y);
                int layers = (int)_Detail;
                for (int k = layers - 1; k >= 0; k--)
                {
                    float range = (_Center.y + _Center.w + k * _Layer - _WorldSpaceCameraPos.y) / lift;
                    float2 p = from + ray.xz * range;
                    float r = length(p);
                    float presence = 1.0 - smoothstep(_Storm.x * 0.42, _Storm.x, r);
                    if (presence <= 0.001) continue;
                    float twist = _Storm.y * (1.0 + 0.22 * k) * 170.0 / (170.0 + r) + 2.1 * log2(1.0 + r / 85.0);
                    float s;
                    float c;
                    sincos(twist, s, c);
                    float2 q = float2(c * p.x - s * p.y, s * p.x + c * p.y);
                    float stretch = 1.0 + 0.35 * k;
                    float2 cell = q / (_Scale * stretch) + k * 17.31 + _Seed;
                    float2 inward = -q / max(r, 1.0);
                    float n = FxFractal(cell);
                    float m = FxFractal(cell + inward * 0.2);
                    float arm = 0.5 + 0.5 * cos(atan2(q.y, q.x) * 3.0);
                    float thick = n * 0.78 + arm * 0.2 * smoothstep(60.0, 240.0, r);
                    float hole = smoothstep(_Storm.w * 0.75, _Storm.w * 1.45, r + (n - 0.5) * _Storm.w * 0.8);
                    float ring = (r - _Shock.x) / max(1.0, _Shock.y);
                    ring = exp(-ring * ring) * _Shock.z;
                    float swept = _Shock.w * (1.0 - smoothstep(_Shock.x * 0.62, _Shock.x, r));
                    float fill = smoothstep(_Storm.z, _Storm.z + 0.2, thick + ring * 0.4 - (1.0 - presence) * 0.35 - swept) * presence * hole * _Cloudy * ridge;
                    fill *= k == 0 ? 0.94 : 0.8;
                    float relief = saturate((n - m) * 3.4 + 0.45);
                    float eye = _Glow.x * (exp(-r / _Glow.y) * 2.2 + exp(-r / _Glow.z) * _Rim.x);
                    float spark = Flash(p, _BoltA) + Flash(p, _BoltB);
                    float shade = 0.4 + 0.95 * relief;
                    float beam = eye * (_Rim.y + 1.5 * relief * relief * (0.4 + 0.8 * relief)) + ring * 1.4 + hole * (1.0 - hole) * 4.0 * _Glow.x * _Rim.z + spark * (0.25 + 1.3 * n);
                    beam = lerp(beam, floor(beam * _Bands + 0.5) / _Bands, 0.45);
                    float3 tone = ambient * _Tone.rgb * shade + _LightColor.rgb * beam;
                    color = lerp(color, tone, fill);
                    alpha = lerp(alpha, 1.0, fill);
                }
                float2 seat = from + ray.xz * ((_Center.y + _Center.w - _WorldSpaceCameraPos.y) / lift);
                float pupil = length(seat) / 34.0;
                color += _LightColor.rgb * (_Glow.w * (exp(-pupil * pupil * 1.6) * 2.4 + exp(-pupil * 1.1) * 0.5)) * ridge;
                return half4(color, saturate(alpha));
            }
            ENDHLSL
        }
    }
}
