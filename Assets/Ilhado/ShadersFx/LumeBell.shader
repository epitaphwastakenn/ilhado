Shader "Ilhado/LumeBell"
{
    Properties
    {
        _BaseMap ("Paleta", 2D) = "white" {}
        _Clear ("Cobertura de frente", Range(0, 1)) = 0.4
        _Edge ("Cobertura de lado", Range(0, 1)) = 0.95
        _Power ("Queda da borda", Float) = 1.6
        _Shine ("Luz propria", Float) = 0.5
        _Lit ("Luz do lugar", Float) = 0.6
        _Glint ("Reflexo", Float) = 0.7
        _Rim ("Luz da borda", Float) = 0.6
        _Wave ("Luz da batida", Float) = 0.8
        _Lip ("Luz da barra", Float) = 0
        _Hot ("Brilho do branco", Float) = 1.9
        _Round ("Superficie lisa", Range(0, 1)) = 0
        _Ember ("Luz de dentro", Float) = 1
        _EmberReach ("Alcance da luz de dentro", Float) = 2.4
        [HDR] _EmberTint ("Cor da luz de dentro", Color) = (1.5, 0.92, 0.42, 1)
        _FogShare ("Neblina", Range(0, 1)) = 0.8
        _Top ("Topo", Float) = 7
        _Low ("Borda", Float) = -0.3
        _Grain ("Tamanho do veu", Float) = 0.55
        _Squeeze ("Aperto", Vector) = (0, 0, 0, 0)
        _Shear ("Arrasto", Vector) = (0, 0, 0, 0)
        _Mood ("Brilho, furia, presenca, clarao", Vector) = (1, 0, 1, 0)
        _Beat ("Batida e forca", Vector) = (0, 0, 0, 0)
        _Heart ("Coracao no mundo", Vector) = (0, 0, 0, 0)
        _Ripple0 ("Onda 0", Vector) = (0, 0, 0, 9)
        _Ripple1 ("Onda 1", Vector) = (0, 0, 0, 9)
        _Ripple2 ("Onda 2", Vector) = (0, 0, 0, 9)
        _Ripple3 ("Onda 3", Vector) = (0, 0, 0, 9)
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
        [Enum(Off, 0, On, 1)] _ZWrite ("ZWrite", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-10" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite [_ZWrite]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "LumeJelly.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float _Clear;
                float _Edge;
                float _Power;
                float _Shine;
                float _Lit;
                float _Glint;
                float _Rim;
                float _Wave;
                float _Lip;
                float _Hot;
                float _Round;
                float _Ember;
                float _EmberReach;
                float4 _EmberTint;
                float _FogShare;
                float _Top;
                float _Low;
                float _Grain;
                float4 _Squeeze;
                float4 _Shear;
                float4 _Mood;
                float4 _Beat;
                float4 _Heart;
                float4 _Ripple0;
                float4 _Ripple1;
                float4 _Ripple2;
                float4 _Ripple3;
                float _Cull;
                float _ZWrite;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
                float4 data : TEXCOORD2;
                float3 positionOS : TEXCOORD3;
            };

            float Tight(float t)
            {
                float4 near = saturate(1.0 - abs(t * 3.0 - float4(0.0, 1.0, 2.0, 3.0)));
                return dot(near, _Squeeze);
            }

            float3 Bend(float3 p, out float t)
            {
                float tall = _Top - _Low;
                float size = tall / 7.3;
                t = saturate((_Top - p.y) / tall);
                float wave = smoothstep(0.04, 1.0, t);
                float c = Tight(t);
                float open = max(0.0, -c);
                float shut = max(0.0, c);
                float round01 = 1.0 - 0.33 * c * wave - 0.07 * shut * wave * wave * wave * wave;
                float3 q;
                q.xz = p.xz * round01 + _Shear.xz * (wave * wave);
                q.y = p.y + size * (0.55 * c * (1.0 - t) + 1.5 * open * wave * wave * wave - 0.3 * shut * wave) + _Shear.y * wave * wave;
                return q;
            }

            float Ring(float3 p, float4 ripple, float size, inout float light)
            {
                float d = distance(p, ripple.xyz);
                float front = ripple.w * 8.5 * size;
                float gone = exp(-ripple.w * 3.4) * step(ripple.w, 2.0);
                float band = exp(-LumeSquare((d - front) / (0.62 * size))) * gone;
                light += band;
                return band * sin(ripple.w * 21.0 - d * 2.4 / size) + 0.8 * exp(-d * d / (0.9 * size * size)) * exp(-ripple.w * 9.0) * step(ripple.w, 2.0) * -1.2;
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float t;
                float3 p = v.positionOS.xyz;
                float size = (_Top - _Low) / 7.3;
                float light = 0.0;
                float push = Ring(p, _Ripple0, size, light) + Ring(p, _Ripple1, size, light) + Ring(p, _Ripple2, size, light) + Ring(p, _Ripple3, size, light);
                float3 q = Bend(p, t);
                float3 away = normalize(p - float3(0.0, lerp(_Low, _Top, 0.32), 0.0) + float3(0.0, 0.0001, 0.0));
                float drift = sin(_Time.y * 1.3 + p.x * 1.1 / size + p.y * 0.8 / size) + sin(_Time.y * 1.7 - p.z * 1.2 / size + p.y * 0.5 / size);
                q += away * ((push * 0.2 + drift * 0.035 * t) * size);
                o.positionWS = TransformObjectToWorld(q);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.uv = v.uv;
                o.data = float4(t, saturate(light), 0.0, 0.0);
                o.positionOS = p / size;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half presence = half(_Mood.z);
                half veil = LumeVeilNoise(i.positionOS + float3(0.0, -_Time.y * 0.25, 0.0), _Grain * 2.0);
                half gate = presence * 1.16 - 0.08 - veil;
                clip(gate);
                half fringe = saturate(1.0 - gate * 9.0) * step(presence, 0.995);
                half3 view = half3(normalize(_WorldSpaceCameraPos - i.positionWS));
                half3 normal = LumeNormal(i.positionWS, view);
                if (_Round > 0.5)
                {
                    normal = half3(normalize(TransformObjectToWorldDir(i.positionOS)));
                    normal = dot(normal, view) < 0.0 ? -normal : normal;
                }
                half facing = saturate(dot(normal, view));
                half rim = pow(1.0 - facing, half(_Power));
                half3 tint = LumeFury(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb, half(_Mood.y));
                half t = half(i.data.x);
                half band = half(exp(-LumeSquare((t - half(_Beat.x)) * 6.5))) * half(_Beat.y);
                half ripple = half(i.data.y);
                half breath = 0.82 + 0.18 * sin(_Time.y * 1.1 + i.positionOS.y * 0.9 + i.positionOS.x * 0.4);
                half light = half(_Mood.x);
                half cover = saturate(lerp(half(_Clear), half(_Edge), rim) + ripple * 0.25 + fringe);
                half glint = LumeGlint(normal, view) * half(_Glint);
                half3 body = tint * (LumeAir(normal) * half(_Lit) + half(_Shine) * light * breath * LumePale(tint, half(_Hot)));
                half through = LumeThrough(i.positionWS, view, _Heart.xyz, half(_EmberReach)) * half(_Heart.w * _Ember);
                half lip = smoothstep(0.9, 1.0, t);
                half3 glow = tint * ((rim * half(_Rim) + band * half(_Wave) + lip * half(_Lip)) * light);
                glow += _EmberTint.rgb * (through * (0.35 + 0.65 * tint));
                glow += lerp(tint, half3(1.0, 1.0, 1.0), 0.55) * (glint * (0.25 + 0.75 * light) + ripple * 1.1 + fringe * 2.2);
                glow += half3(1.0, 1.0, 1.0) * (half(_Mood.w) * (0.25 + 0.5 * rim));
                half4 lit = FxFog(body * cover, cover, glow, i.positionCS.w);
                half4 bare = half4(body * cover + glow, cover);
                return lerp(bare, lit, half(_FogShare));
            }
            ENDHLSL
        }
    }
}
