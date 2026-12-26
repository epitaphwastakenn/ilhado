Shader "Ilhado/LumeFloor"
{
    Properties
    {
        _Kind ("0 rosacea, 1 teia, 2 bracos, 3 juizo", Float) = 0
        _Own ("Usa a propria malha", Float) = 0
        _Center ("Centro e raio", Vector) = (0, 0, 0, 14)
        _Tall ("Altura coberta", Float) = 5
        _Level ("Forca", Float) = 1
        _Shade ("Sombra", Range(0, 1)) = 0
        _Turn ("Giro", Float) = 0
        _Flash ("Clarao", Float) = 0
        [HDR] _InkA ("Cor de fora", Color) = (0.32, 0.22, 0.95, 1)
        [HDR] _InkB ("Cor do meio", Color) = (0.12, 0.55, 0.95, 1)
        [HDR] _InkC ("Cor de dentro", Color) = (0.95, 0.7, 0.3, 1)
        _Safe ("Sombra segura", Vector) = (0, 0, 0, 0)
        _Reach ("De, ate, meia largura, sentido", Vector) = (6, 27, 0.7, 1)
        _Arm0 ("Braco 0", Vector) = (0, 0, 0, 0)
        _Arm1 ("Braco 1", Vector) = (0, 0, 0, 0)
        _Arm2 ("Braco 2", Vector) = (0, 0, 0, 0)
        _Arm3 ("Braco 3", Vector) = (0, 0, 0, 0)
        _Arm4 ("Braco 4", Vector) = (0, 0, 0, 0)
        _Arm5 ("Braco 5", Vector) = (0, 0, 0, 0)
        _FogShare ("Neblina", Range(0, 1)) = 0.85
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 1
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 8
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-60" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest [_ZTest]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Kind;
                float _Own;
                float4 _Center;
                float _Tall;
                float _Level;
                float _Shade;
                float _Turn;
                float _Flash;
                float4 _InkA;
                float4 _InkB;
                float4 _InkC;
                float4 _Safe;
                float4 _Reach;
                float4 _Arm0;
                float4 _Arm1;
                float4 _Arm2;
                float4 _Arm3;
                float4 _Arm4;
                float4 _Arm5;
                float _FogShare;
                float _Cull;
                float _ZTest;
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
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }

            float Petal(float2 q, float count, float near, float far, float fat, float soft)
            {
                float r = length(q);
                float a = atan2(q.x, q.y) / 6.2831853 * count;
                float u = abs(frac(a) - 0.5) * 2.0;
                float s = saturate((r - near) / (far - near));
                float wide = fat * sqrt(saturate(1.0 - s * s * s * s)) * smoothstep(0.0, 0.14, s);
                return smoothstep(wide + soft, wide - soft, u) * step(near, r) * step(r, far);
            }

            float Caustic(float2 q, float time)
            {
                float a = 1.0 - abs(FxNoise(q + float2(time * 0.31, -time * 0.22)) * 2.0 - 1.0);
                float b = 1.0 - abs(FxNoise(q * 1.7 + float2(-time * 0.27, time * 0.35) + 11.0) * 2.0 - 1.0);
                float c = a * b;
                return c * c * 2.4;
            }

            float Pane(float2 q, float count, float near, float far, float when, float level)
            {
                float body = Petal(q, count, near, far, 0.8, 0.1);
                float edge = body * (1.0 - body) * 4.0;
                float lit = smoothstep(when, when + 0.16, level);
                return edge * 0.35 + body * lit;
            }

            float3 Rose(float2 q, float time)
            {
                float2 warp = float2(FxNoise(q * 4.6 + time * 0.33), FxNoise(q * 4.6 + 9.1 - time * 0.29)) - 0.5;
                q += warp * 0.085;
                float r = length(q);
                float s = sin(_Turn);
                float c = cos(_Turn);
                q = float2(q.x * c - q.y * s, q.x * s + q.y * c);
                float outer = Petal(q, 12.0, 0.5, 0.97, 0.78, 0.16);
                float inner = Petal(q, 6.0, 0.16, 0.44, 0.74, 0.18);
                float a = frac(atan2(q.x, q.y) / 6.2831853 * 12.0 + 0.5) - 0.5;
                float2 eye = float2(a * 0.5236 * 0.485, r - 0.485);
                float dots = smoothstep(0.03, 0.013, length(eye));
                float heart = smoothstep(0.13, 0.08, r);
                float open = 1.0 - _Shade;
                float3 light = lerp(_InkB.rgb, _InkA.rgb, saturate((r - 0.55) * 2.6)) * outer;
                light += _InkB.rgb * (inner * 1.1 * open);
                light += lerp(_InkC.rgb, float3(1.0, 1.0, 1.0), 0.2) * (dots * 1.5);
                light += _InkC.rgb * (heart * 1.4 * open);
                float edge = outer * (1.0 - outer) * 4.0 + inner * (1.0 - inner) * 4.0 * open;
                light += lerp(_InkB.rgb, float3(1.0, 1.0, 1.0), 0.35) * (edge * 0.38);
                return light * (0.4 + 1.5 * Caustic(q * 8.5, time));
            }

            float Spark(float2 q, float jump, float seed)
            {
                float2 bend = float2(FxNoise(q * 1.9 + jump + seed), FxNoise(q * 1.9 - jump + seed + 31.0)) - 0.5;
                bend += (float2(FxNoise(q * 5.3 - jump * 1.7), FxNoise(q * 5.3 + 47.0 + jump * 1.3)) - 0.5) * 0.42;
                bend += (float2(FxNoise(q * 14.0 + jump * 3.1), FxNoise(q * 14.0 + 19.0 - jump * 2.3)) - 0.5) * 0.16;
                float2 way = q + bend * 1.15;
                float ridge = abs(FxNoise(way * 1.15 + seed) - 0.5);
                float torn = smoothstep(0.34, 0.56, FxNoise(q * 0.9 + jump * 0.8 + seed * 2.0));
                return 0.0065 / (ridge + 0.0045) * torn;
            }

            float Web(float2 p, float time)
            {
                float2 q = p * 0.17;
                float slow = time * 0.06;
                float a = Spark(q + slow, floor(time * 7.0) * 0.43, 3.0);
                float b = Spark(q * 1.6 - slow, floor(time * 7.0 + 0.5) * 0.59, 17.0);
                return a + 0.55 * b;
            }

            float2 Spoke(float2 p, float4 arm)
            {
                float2 way = float2(sin(arm.x), cos(arm.x));
                float along = dot(p, way);
                float aside = way.y * p.x - way.x * p.y;
                float far = lerp(_Reach.x, _Reach.y, saturate(_Level));
                float body = smoothstep(_Reach.x - 0.4, _Reach.x + 0.6, along) * smoothstep(far + 0.3, far - 0.6, along);
                float gap = smoothstep(arm.z + 0.35, arm.z - 0.35, abs(along - arm.y));
                float wide = _Reach.z;
                float core = smoothstep(wide, wide * 0.5, abs(aside));
                float rim = smoothstep(0.16, 0.05, abs(abs(aside) - wide));
                float ahead = aside * _Reach.w / max(1.0, along);
                float tail = saturate(1.0 - ahead / 0.34) * step(0.0, ahead) * step(0.0, along);
                float arch = rim * gap * step(0.5, frac(along * 1.4));
                return float2((core * 0.8 + rim) * (1.0 - gap) + arch * 0.55, tail * tail * (1.0 - gap)) * (body * arm.w);
            }

            float2 Hub(float2 p, float time)
            {
                float hub = _Reach.x;
                float r = length(p);
                float fill = smoothstep(hub, hub - 0.5, r);
                float swirl = 0.5 + 0.5 * sin(atan2(p.x, p.y) * 5.0 * _Reach.w - r * 1.5 + time * 6.0);
                float cloud = FxNoise(p * 0.9 + float2(time * 0.6, -time * 0.5));
                float rim = smoothstep(0.34, 0.06, abs(r - hub + 0.18));
                return float2(rim, fill * (0.14 + 1.1 * swirl * swirl * cloud * smoothstep(0.3, hub, r)));
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 world = i.positionWS;
                float eye = i.positionCS.w;
                float slope = 1.0;
                if (_Own < 0.5)
                {
                    float2 uv = GetNormalizedScreenSpaceUV(i.positionCS);
                    float raw = SampleSceneDepth(uv);
                    world = ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP);
                    eye = LinearEyeDepth(raw, _ZBufferParams);
                    float3 facet = cross(ddy(world), ddx(world));
                    slope = smoothstep(0.2, 0.62, abs(facet.y) / max(0.000001, length(facet)));
                }
                float2 p = world.xz - _Center.xz;
                float r = length(p) / _Center.w;
                float lift = abs(world.y - _Center.y);
                clip(min(1.0 - r, _Tall - lift));
                float time = _Time.y;
                float fade = smoothstep(1.0, 0.94, r) * smoothstep(_Tall, _Tall * 0.55, lift) * slope;
                float3 light = float3(0.0, 0.0, 0.0);
                float dark = 0.0;
                UNITY_BRANCH
                if (_Kind < 0.5)
                {
                    float2 q = p / _Center.w;
                    light = Rose(q, time) * _Level;
                    float wobble = r + (FxNoise(q * 6.0 + time * 0.4) - 0.5) * 0.05;
                    float strands = 0.5 + 0.5 * sin(atan2(q.x, q.y) * 24.0 + FxNoise(q * 5.0 + time * 0.3) * 5.0);
                    dark = _Shade * max(smoothstep(0.46, 0.3, wobble), 0.55 * strands * smoothstep(0.6, 0.38, wobble));
                    light *= 1.0 - dark;
                }
                else if (_Kind < 1.5)
                {
                    float web = Web(p, time);
                    float level = saturate(_Level);
                    float born = smoothstep(level * 1.5 + 0.02, level * 1.5 - 0.3, r);
                    float beat = 0.5 + 0.5 * sin(time * 7.0 - r * 9.0);
                    light = lerp(_InkA.rgb, _InkB.rgb, saturate(web * 0.8)) * (web * (0.25 + 0.75 * level * level) * born);
                    light += _InkA.rgb * (0.05 + 0.1 * beat * level) * born;
                    light += lerp(_InkB.rgb, float3(1.0, 1.0, 1.0), 0.45) * (_Flash * (0.05 + web * 0.9 + 3.4 * smoothstep(0.45, 1.3, web)));
                    light += _InkB.rgb * (smoothstep(0.955, 0.975, r) * 0.7 * level);
                    dark = 0.32 * level * born;
                }
                else if (_Kind < 2.5)
                {
                    float2 sum = Spoke(p, _Arm0) + Spoke(p, _Arm1) + Spoke(p, _Arm2) + Spoke(p, _Arm3) + Spoke(p, _Arm4) + Spoke(p, _Arm5);
                    light = _InkB.rgb * min(sum.x, 1.6) + _InkA.rgb * (min(sum.y, 1.0) * 0.55);
                    float2 hub = Hub(p, time) * _Arm0.w;
                    light += _InkB.rgb * (hub.x * 0.9) + _InkA.rgb * hub.y;
                    dark = max(0.25 * saturate(sum.x), 0.45 * saturate(hub.y * 4.0));
                }
                else
                {
                    float level = saturate(_Level);
                    float shelter = smoothstep(_Safe.w * 1.08, _Safe.w * 0.86, distance(world.xz, _Safe.xz)) * _Safe.y;
                    float2 q = p / _Center.w;
                    float bleach = smoothstep(0.7, 1.0, level);
                    float3 glass = Pane(q, 32.0, 0.76, 0.945, 0.0, level) * _InkA.rgb;
                    glass += Pane(q, 24.0, 0.53, 0.75, 0.17, level) * lerp(_InkA.rgb, _InkB.rgb, 0.6);
                    glass += Pane(q, 16.0, 0.3, 0.52, 0.34, level) * _InkB.rgb;
                    glass += Pane(q, 8.0, 0.09, 0.29, 0.5, level) * _InkC.rgb;
                    glass += smoothstep(0.075, 0.06, r) * smoothstep(0.62, 0.7, level) * _InkC.rgb;
                    float pour = 0.55 + 0.9 * Caustic(q * 15.0, time);
                    light = glass * pour * (1.0 + 0.7 * bleach) + _InkC.rgb * (bleach * bleach * (0.35 + 0.45 * pour));
                    light += float3(1.0, 1.0, 1.0) * (_Flash * 1.7);
                    light += _InkB.rgb * (smoothstep(0.955, 0.975, r) * 0.9);
                    light *= 1.0 - shelter;
                    dark = max(0.45 * (1.0 - level), shelter * 0.6);
                }
                light *= fade;
                dark *= fade;
                float clear = lerp(1.0, FxFogShare(eye), _FogShare);
                return half4(half3(light * clear), half(saturate(dark) * clear));
            }
            ENDHLSL
        }
    }
}
