Shader "Ilhado/OrbitalBeam"
{
    Properties
    {
        [HDR] _CoreColor ("Nucleo", Color) = (5, 5.6, 6.6, 1)
        [HDR] _InnerColor ("Brilho interno", Color) = (0.08, 0.2, 0.55, 1)
        [HDR] _ShellColor ("Casca", Color) = (0.28, 0.55, 1.55, 1)
        [HDR] _HaloColor ("Halo", Color) = (0.035, 0.1, 0.4, 1)
        [HDR] _CageColor ("Arcos", Color) = (3, 4, 6.4, 1)
        _Foot ("Base e altura", Vector) = (0, 0, 0, 1600)
        _Up ("Eixo", Vector) = (0, 1, 0, 0)
        _Radii ("Nucleo, casca, halo, limite", Vector) = (1.45, 3.7, 15, 62)
        _Reach ("Cresce com a distancia, teto, brilho longe", Vector) = (0.0045, 4.4, 0.9, 0)
        _Span ("Ponta, cauda, brilho da ponta, suavidade", Vector) = (0, 5000, 0, 6)
        _Cage ("Raio, passo, giro, forca", Vector) = (1.42, 38, 0.42, 1)
        _Streak ("Escala, velocidade, forca, giro", Vector) = (0.03, 9, 1, 1.2)
        _Mix ("Nuvem, fio grosso, fio fino, borda", Vector) = (0, 2.2, 3.8, 0.35)
        _Band ("Faixa: forca, passo, giro, corte", Vector) = (0.7, 42, 1.6, 0.72)
        _Floor ("Fundo da casca", Float) = 0
        _InnerReach ("Alcance do brilho interno", Float) = 0.62
        _Flare ("Base aberta", Float) = 0.24
        _Power ("Potencia", Float) = 1
        _Cover ("Cobertura", Range(0, 1)) = 0.92
        _FogShare ("Neblina", Range(0, 1)) = 0.06
        _Cloud ("Altura das nuvens", Float) = 420
        _CloudCut ("Some atras das nuvens", Range(0, 1)) = 0.4
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+40" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Front

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Orbital.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _CoreColor;
                float4 _InnerColor;
                float4 _ShellColor;
                float4 _HaloColor;
                float4 _CageColor;
                float4 _Foot;
                float4 _Up;
                float4 _Radii;
                float4 _Reach;
                float4 _Span;
                float4 _Cage;
                float4 _Streak;
                float4 _Mix;
                float4 _Band;
                float _Floor;
                float _InnerReach;
                float _Flare;
                float _Power;
                float _Cover;
                float _FogShare;
                float _Cloud;
                float _CloudCut;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = OrbitalFar(TransformWorldToHClip(o.positionWS));
                return o;
            }

            float Plasma(float3 spot, float grow, float time)
            {
                float3 way = spot - _Foot.xyz;
                float height = way.y / grow;
                float s;
                float c;
                sincos(height * 0.045 - time * _Streak.w, s, c);
                float2 side = way.xz / max(0.001, length(way.xz));
                side = float2(c * side.x - s * side.y, s * side.x + c * side.y);
                float broad = FxNoise3(float3(side * 1.9, height * _Streak.x + time * _Streak.y));
                float fine = FxNoise3(float3(side * 4.7 + 9.0, height * _Streak.x * 2.2 + time * _Streak.y * 1.6));
                float ridge = 1.0 - abs(broad * 2.0 - 1.0);
                float thread = 1.0 - abs(fine * 2.0 - 1.0);
                ridge *= ridge;
                thread *= thread * thread;
                float ribbon = abs(frac(atan2(side.y, side.x) * 0.31830988 + height / _Band.y + time * _Band.z) - 0.5) * 2.0;
                ribbon = smoothstep(_Band.w, 1.0, ribbon) * _Band.x * (0.4 + 1.2 * broad);
                return _Floor + _Mix.x * broad * broad + ridge * ridge * _Mix.y + thread * thread * _Mix.z + ribbon;
            }

            float Arc(float3 spot, float grow, float time)
            {
                float3 way = spot - _Foot.xyz;
                float height = way.y / grow;
                float turn = atan2(way.z, way.x) * 0.15915494;
                float jitter = (FxNoise(float2(height * 0.22 - time * 9.0, 3.0)) - 0.5) * 0.16 + (FxNoise(float2(height * 0.9 + time * 23.0, 17.0)) - 0.5) * 0.05;
                float first = abs(frac(turn + jitter + height / _Cage.y + time * _Cage.z) - 0.5) * 2.0;
                float second = abs(frac(turn * 2.0 - jitter * 1.6 - height / (_Cage.y * 1.35) + time * _Cage.z * 1.7) - 0.5) * 2.0;
                float lit = smoothstep(0.26, 0.52, FxNoise(float2(height * 0.055 + time * 4.3, 41.0)));
                float dim = smoothstep(0.34, 0.6, FxNoise(float2(height * 0.08 - time * 5.1, 73.0)));
                float bolt = smoothstep(0.965, 0.998, first) + smoothstep(0.86, 0.99, first) * 0.16;
                float twin = smoothstep(0.955, 0.997, second) + smoothstep(0.84, 0.99, second) * 0.13;
                return bolt * lit * 1.5 + twin * dim;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 eye = _WorldSpaceCameraPos;
                float3 ray = normalize(i.positionWS - eye);
                OrbitalAxis hit = FindAxis(eye, ray, _Foot.xyz, _Up.xyz, _Foot.w);
                float grow = 1.0 + min(hit.along * _Reach.x, _Reach.y);
                float limit = _Radii.w * grow;
                clip(limit - hit.gap);
                float time = _Time.y;
                float scene = OrbitalScene(i.positionCS, ray);
                float open = 1.0 + _Flare * exp(-hit.height / (_Radii.y * 0.8 * grow));
                float wobble = 0.94 + 0.12 * FxNoise(float2(hit.height * 0.07 / grow + time * 21.0, time * 3.0));
                float core = _Radii.x * grow * open * wobble;
                float shell = _Radii.y * grow * open;
                float halo = _Radii.z * grow;
                float slantGain = min(2.2, 1.0 / max(hit.slant, 0.45));

                float coreMask = smoothstep(core * 1.18, core * 0.5, hit.gap) * OrbitalSeen(scene, hit.along, core);
                float innerFall = hit.gap / (shell * _InnerReach);
                float innerMask = exp(-1.9 * innerFall * innerFall) * OrbitalSeen(scene, hit.along, shell);
                float haloFall = hit.gap / halo;
                float haloEdge = saturate(1.0 - hit.gap / limit);
                float haloMask = haloEdge * haloEdge / (1.0 + haloFall * haloFall) * OrbitalSeen(scene, hit.along, halo);

                float surface = 0.0;
                float arcs = 0.0;
                float side = max(hit.slant, 0.08);
                UNITY_BRANCH
                if (_Streak.z > 0.01)
                {
                    float chord = sqrt(max(0.0, shell * shell - hit.gap * hit.gap)) / side;
                    float front = hit.along - chord;
                    float back = hit.along + chord;
                    float inside = smoothstep(shell, shell * 0.94, hit.gap);
                    float limb = 0.3 + _Mix.w * pow(saturate(hit.gap / shell), 3.5);
                    float ahead = Plasma(eye + ray * max(0.0, front), grow, time) * step(front, scene) * step(0.0, front);
                    float behind = Plasma(eye + ray * back, grow, time) * step(back, scene) * (1.0 - coreMask) * 0.6;
                    surface = (ahead + behind) * inside * limb * _Streak.z;
                }
                UNITY_BRANCH
                if (_Cage.w > 0.01 && grow < 4.0)
                {
                    float cage = shell * _Cage.x;
                    float chord = sqrt(max(0.0, cage * cage - hit.gap * hit.gap)) / side;
                    float front = hit.along - chord;
                    float back = hit.along + chord;
                    float inside = smoothstep(cage, cage * 0.985, hit.gap);
                    float ahead = Arc(eye + ray * max(0.0, front), grow, time) * step(front, scene) * step(0.0, front);
                    float behind = Arc(eye + ray * back, grow, time) * step(back, scene) * (1.0 - coreMask) * 0.6;
                    arcs = (ahead + behind) * inside * _Cage.w * (1.0 - smoothstep(2.4, 4.0, grow)) * saturate(hit.height / (grow * 5.0));
                }

                float soft = max(0.5, _Span.w * grow);
                float shown = smoothstep(_Span.x - soft, _Span.x + soft, hit.height) * (1.0 - smoothstep(_Span.y - soft, _Span.y + soft, hit.height));
                float tip = (exp(-abs(hit.height - _Span.x) / 26.0) + exp(-abs(hit.height - _Span.y) / 26.0)) * _Span.z;
                float above = lerp(1.0, 1.0 - _CloudCut, smoothstep(_Cloud - 30.0, _Cloud + 40.0, hit.height));
                float top = 1.0 - smoothstep(_Foot.w * 0.5, _Foot.w * 0.98, hit.height);
                float amount = shown * top * above * _Power * (1.0 + tip);
                amount *= 1.0 + _Reach.z * saturate((grow - 1.0) * 0.6);
                amount *= lerp(1.0, FxFogShare(hit.along), _FogShare);

                float3 color = _CoreColor.rgb * coreMask;
                color += _InnerColor.rgb * (innerMask * slantGain * (1.0 - coreMask * 0.8));
                color += _ShellColor.rgb * (surface * (1.0 - coreMask * 0.85));
                color += _HaloColor.rgb * (haloMask * slantGain);
                color += _CageColor.rgb * arcs;
                float cover = saturate(coreMask + innerMask * 0.5 + saturate(surface) * 0.35 + saturate(arcs) * 0.4) * _Cover;
                return half4(color * amount, saturate(cover * saturate(amount)));
            }
            ENDHLSL
        }
    }
}
