Shader "Ilhado/LumeStrand"
{
    Properties
    {
        _BaseMap ("Paleta", 2D) = "white" {}
        _Clear ("Cobertura de frente", Range(0, 1)) = 0.6
        _Edge ("Cobertura de lado", Range(0, 1)) = 0.95
        _Power ("Queda da borda", Float) = 1.3
        _Shine ("Luz propria", Float) = 0.8
        _Lit ("Luz do lugar", Float) = 0.5
        _Glint ("Reflexo", Float) = 0.4
        _Rim ("Luz da borda", Float) = 0.4
        _Hot ("Brilho do branco", Float) = 1.9
        _Flow ("Luz que desce", Float) = 0.9
        _FlowSpan ("Ondas de luz por fio", Float) = 1.6
        _FlowSpeed ("Velocidade da luz", Float) = 0.55
        _TipFade ("Some na ponta", Range(0, 1)) = 0.16
        _FogShare ("Neblina", Range(0, 1)) = 0.8
        _Count ("Nos por fio", Float) = 10
        _Waves ("Babados", Float) = 0
        _WaveSpeed ("Velocidade do babado", Float) = 2.2
        _Twist ("Torcao", Float) = 0
        _Thick ("Grossura", Float) = 1
        _Mood ("Brilho, furia, presenca, clarao", Vector) = (1, 0, 1, 0)
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 0
        [Enum(Off, 0, On, 1)] _ZWrite ("ZWrite", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-12" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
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

            #define LUME_NODES 240

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            float4 _Nodes[LUME_NODES];

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float _Clear;
                float _Edge;
                float _Power;
                float _Shine;
                float _Lit;
                float _Glint;
                float _Rim;
                float _Hot;
                float _Flow;
                float _FlowSpan;
                float _FlowSpeed;
                float _TipFade;
                float _FogShare;
                float _Count;
                float _Waves;
                float _WaveSpeed;
                float _Twist;
                float _Thick;
                float4 _Mood;
                float _Cull;
                float _ZWrite;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 strand : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
                float4 data : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                int count = int(round(_Count));
                int first = int(round(v.strand.x)) * count;
                float t = saturate(v.positionOS.y);
                float x = t * (count - 1);
                int k = min(int(floor(x)), count - 2);
                float f = x - k;
                float4 p0 = _Nodes[first + max(k - 1, 0)];
                float4 p1 = _Nodes[first + k];
                float4 p2 = _Nodes[first + k + 1];
                float4 p3 = _Nodes[first + min(k + 2, count - 1)];
                float3 a = 2.0 * p1.xyz;
                float3 b = p2.xyz - p0.xyz;
                float3 c = 2.0 * p0.xyz - 5.0 * p1.xyz + 4.0 * p2.xyz - p3.xyz;
                float3 d = 3.0 * p1.xyz - p0.xyz - 3.0 * p2.xyz + p3.xyz;
                float3 center = 0.5 * (a + b * f + c * f * f + d * f * f * f);
                float3 along = normalize(b + 2.0 * c * f + 3.0 * d * f * f + float3(0.0, -0.0001, 0.0));
                float3 root = _Nodes[first].xyz;
                float3 outward = normalize(float3(root.x, 0.0, root.z) + float3(0.0001, 0.0, 0.0));
                float3 front = outward - along * dot(outward, along);
                front = dot(front, front) < 0.0004 ? cross(along, float3(outward.z, 0.0, -outward.x)) : front;
                front = normalize(front);
                float3 side = cross(front, along);
                float wide = lerp(p1.w, p2.w, f) * _Thick;
                float2 plain = float2(v.positionOS.x, v.positionOS.z);
                if (_Waves > 0.0)
                {
                    plain.y = v.positionOS.z * sin(6.2831853 * _Waves * t - _Time.y * _WaveSpeed + v.strand.y + (v.positionOS.x > 0.0 ? 0.0 : 2.3));
                    float turn = _Twist * t * (0.75 + 0.25 * sin(_Time.y * 0.37 + v.strand.y)) + v.strand.y;
                    float s = sin(turn);
                    float q = cos(turn);
                    plain = float2(plain.x * q - plain.y * s, plain.x * s + plain.y * q);
                }
                float3 local = center + side * (plain.x * wide) + front * (plain.y * wide);
                o.positionWS = TransformObjectToWorld(local);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.uv = v.uv;
                o.data = float4(t, v.strand.y, v.strand.z, lerp(p1.w, p2.w, f));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half t = half(i.data.x);
                half presence = half(_Mood.z);
                half veil = LumeVeilNoise(i.positionWS * 0.5, 1.6);
                clip(presence * 1.16 - 0.08 - veil);
                half3 view = half3(normalize(_WorldSpaceCameraPos - i.positionWS));
                half3 normal = LumeNormal(i.positionWS, view);
                half rim = pow(1.0 - saturate(dot(normal, view)), half(_Power));
                half3 tint = LumeFury(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb, half(_Mood.y));
                half light = half(_Mood.x);
                half run = 0.5 + 0.5 * sin(6.2831853 * (t * _FlowSpan - _Time.y * _FlowSpeed) + i.data.y);
                run = run * run * run * run;
                half fade = _TipFade > 0.001 ? saturate((1.0 - t) / half(_TipFade)) : 1.0;
                half cover = saturate(lerp(half(_Clear), half(_Edge), rim)) * fade;
                half3 body = tint * (LumeAir(normal) * half(_Lit) + half(_Shine) * light * LumePale(tint, half(_Hot)));
                half3 glow = tint * ((rim * half(_Rim) + run * half(_Flow) * (0.5 + half(i.data.z))) * light * fade);
                glow += lerp(tint, half3(1.0, 1.0, 1.0), 0.5) * (LumeGlint(normal, view) * half(_Glint) * fade);
                glow += half3(1.0, 1.0, 1.0) * (half(_Mood.w) * 0.3 * fade);
                half4 lit = FxFog(body * cover, cover, glow, i.positionCS.w);
                half4 bare = half4(body * cover + glow, cover);
                return lerp(bare, lit, half(_FogShare));
            }
            ENDHLSL
        }
    }
}
