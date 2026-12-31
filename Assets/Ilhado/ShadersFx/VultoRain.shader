Shader "Ilhado/VultoRain"
{
    Properties
    {
        _Tint ("Cor da agua", Color) = (0.72, 0.78, 0.86, 1)
        _Strength ("Forca", Range(0, 1)) = 0.9
        _Near ("Some depois de", Vector) = (26, 46, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+45" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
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
                half _Strength;
                float4 _Near;
            CBUFFER_END

            float4 _VultoKey;
            float4 _VultoRim;
            float4 _VultoAxis;
            float4 _VultoSpin;
            float4 _VultoFeet;
            float4 _VultoGlow;
            float4 _VultoClock;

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
                half alpha : TEXCOORD1;
                half lit : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float now = _VultoClock.y > 0.5 ? _VultoClock.x : _Time.y;
                float3 axis = _VultoAxis.xyz;
                float3 ahead = _VultoSpin.xyz;
                float3 side = cross(axis, ahead);
                float radius = _VultoRim.w;
                float3 rim = _VultoRim.xyz - axis * 0.05;
                float3 head;
                float size;
                float width;
                float alpha;
                if (v.seed.w < 0.5)
                {
                    float angle = v.seed.x * 6.2831853;
                    float share = sqrt(v.seed.y) * 0.99;
                    float3 land = rim + (side * sin(angle) + ahead * cos(angle)) * (share * radius) + axis * (0.205 * (1.0 - share * share));
                    float tall = 1.5 + 0.7 * v.seed.z;
                    float t = frac(now * (3.4 + v.seed.x) / tall + v.seed.z * 7.0);
                    head = land + float3(0.0, tall * (1.0 - t), 0.0);
                    size = min(0.09 + 0.05 * v.seed.y, tall * (1.0 - t) + 0.004);
                    width = 0.0016;
                    alpha = smoothstep(0.0, 0.55, t) * 0.75;
                }
                else if (v.seed.w > 1.5)
                {
                    float clock = now * (5.0 + 3.0 * v.seed.y) + v.seed.z * 11.0;
                    float round = floor(clock);
                    float t = clock - round;
                    float angle = FxHash(float2(round, v.seed.x * 91.0)) * 6.2831853;
                    float share = sqrt(FxHash(float2(v.seed.x * 57.0, round))) * 0.96;
                    head = rim + (side * sin(angle) + ahead * cos(angle)) * (share * radius) + axis * (0.207 * (1.0 - share * share) + 0.02 * t * (2.0 - t));
                    size = 0.007;
                    width = 0.006;
                    alpha = (1.0 - t) * 0.6;
                }
                else
                {
                    float index = floor(v.seed.x * 16.0);
                    float odd = fmod(index, 2.0);
                    float angle = (index + 1.0) * 0.39269908;
                    float3 tip = rim + (side * sin(angle) + ahead * cos(angle)) * (radius * lerp(1.012, 0.95, 1.0 - odd));
                    float period = 0.85 + 1.1 * v.seed.y;
                    float t = frac(now / period + v.seed.z) * period;
                    float hang = 0.3 * period;
                    float fall = max(0.0, t - hang);
                    float drop = 4.6 * fall * fall;
                    float low = tip.y - _VultoFeet.y - 0.02;
                    head = tip - float3(0.0, 0.004 + min(drop, low), 0.0);
                    size = 0.006 + min(0.07, 9.2 * fall * 0.016);
                    width = 0.0034;
                    alpha = smoothstep(0.0, hang, t) * step(drop, low);
                }
                float depth = max(0.05, -TransformWorldToView(head).z);
                float lens = abs(UNITY_MATRIX_P._m11);
                float pixel = 2.0 * depth / (lens * _ScreenParams.y);
                float shown = max(width, pixel * 0.9);
                float3 across = normalize(cross(float3(0.0, 1.0, 0.0), _WorldSpaceCameraPos - head));
                float3 spot = head + across * (v.corner.x * shown * 0.5) + float3(0.0, v.corner.y * max(size, pixel), 0.0);
                o.positionCS = TransformWorldToHClip(spot);
                o.corner = v.corner;
                float3 toGlow = _VultoGlow.xyz - spot;
                o.lit = half(_VultoClock.y > 0.5 ? min(1.6, _VultoGlow.w * _VultoClock.z / (dot(toGlow, toGlow) + 0.5)) : 0.0);
                float reach = depth * 1.7320508 / lens;
                alpha *= clamp(width / shown, 0.45, 1.0) * (1.0 - smoothstep(_Near.x, _Near.y, reach));
                o.alpha = half(alpha) * _Strength * half(saturate(_VultoFeet.w)) * FxFogShare(o.positionCS.w);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half soft = saturate((1.0 - abs(i.corner.x)) * 3.0) * saturate(i.corner.y * 6.0) * saturate((1.0 - i.corner.y) * 1.6);
                half level = half(_VultoKey.w);
                return half4(_Tint.rgb * ((0.12 + 0.75 * level) * saturate(level * 4.0) + i.lit), i.alpha * soft);
            }
            ENDHLSL
        }
    }
}
