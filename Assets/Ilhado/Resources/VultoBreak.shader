Shader "Hidden/Ilhado/VultoBreak"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #pragma target 4.5
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "../ShadersFx/VultoStage.hlsl"

            TEXTURE2D(_BreakImage);
            TEXTURE2D(_BreakDepth);
            float4 _BreakEye;
            float4 _BreakLow;
            float4 _BreakRight;
            float4 _BreakUp;
            float4 _BreakHeart;
            float4 _BreakAxis;
            float4 _BreakTime;
            float4 _BreakPlate;
            float4 _BreakShard;
            float4 _BreakBody;
            float4 _BreakReach;
            float4 _BreakLight;

            struct Attributes
            {
                float3 corner : POSITION;
                float3 kind : NORMAL;
                float4 heart : TEXCOORD0;
                float4 luck : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 tone : TEXCOORD1;
            };

            float3 Ray(float2 uv)
            {
                return _BreakLow.xyz + _BreakRight.xyz * uv.x + _BreakUp.xyz * uv.y;
            }

            float Look(float2 uv)
            {
                return SAMPLE_TEXTURE2D_LOD(_BreakDepth, sampler_PointClamp, uv, 0).r;
            }

            float Deep(float2 uv)
            {
                float2 side = _BreakBody.xy * 0.45;
                float a = Look(uv);
                float b = Look(uv + float2(side.x, side.y));
                float c = Look(uv + float2(-side.x, side.y));
                float d = Look(uv + float2(side.x, -side.y));
                float e = Look(uv + float2(-side.x, -side.y));
                if (_BreakBody.w > 0.5)
                {
                    float most = max(a, max(max(b, c), max(d, e)));
                    return most;
                }
                float near = min(a, min(min(b, c), min(d, e)));
                near = near <= 0.0 ? 12.0 : near;
                near = near < 40.0 ? near : 40.0 + 25.0 * log2(near / 40.0);
                return clamp(near, 0.35, _BreakReach.x);
            }

            float3 Spun(float3 way, float3 axis, float angle)
            {
                float s;
                float c;
                sincos(angle, s, c);
                return way * c + cross(axis, way) * s + axis * dot(axis, way) * (1.0 - c);
            }

            float3 Roll(float2 seed)
            {
                float3 q = frac(sin(float3(dot(seed, float2(127.1, 311.7)), dot(seed, float2(269.5, 183.3)), dot(seed, float2(419.2, 371.9)))) * 43758.5453);
                return q;
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float2 corner = v.corner.xy;
                float2 middle = v.heart.xy;
                float2 plate = v.heart.zw;
                float d = Deep(middle);
                float3 luck = Roll(plate * 17.0 + 3.0);
                float2 off = (plate - _BreakHeart.xy) * float2(_BreakHeart.z, 1.0);
                float crack = _BreakTime.x - (_BreakTime.y * length(off) + _BreakTime.z * luck.x);
                float part = smoothstep(0.0, 1.0, crack * 5.0);
                float s = max(0.0, crack - _BreakTime.w - _BreakPlate.w * luck.y);
                float whole = smoothstep(0.55, 0.75, frac(luck.y * 7.31));
                float own = max(0.0, s - _BreakShard.x - _BreakShard.y * v.luck.x * (1.0 + whole * 0.6) - whole * _BreakLight.w * 1.1);

                float3 axis = _BreakAxis.xyz;
                float3 ray = normalize(Ray(plate));
                float3 side = ray - axis * dot(ray, axis);
                float3 away = side / (length(side) + 0.10);
                float3 push = away * (_BreakPlate.x * s * s + 0.02 * s) + axis * (_BreakPlate.y * s * s);
                float3 stray = (v.luck.yzw - 0.5) * (_BreakShard.w * own * own);

                float3 eye = _BreakEye.xyz;
                float3 hub = eye + Ray(plate) * d;
                float3 heart = eye + Ray(middle) * d;
                float3 local = (Ray(corner) - Ray(middle)) * d;
                float3 face = normalize(Ray(middle));
                float thick = _BreakBody.z * d * smoothstep(0.0, 0.5, s);

                float3 lean = normalize(cross(axis, away) + (luck - 0.5) * 1.6 + 1e-3);
                float tilt = _BreakPlate.z * (luck.z * 0.7 + 0.3) * s * s / (1.0 + 0.5 * s);
                heart = hub + Spun(heart - hub, lean, tilt) * (1.0 - part * _BreakReach.y);
                local = Spun(local, lean, tilt) * (1.0 - part * _BreakReach.y);
                float3 turned = Spun(face, lean, tilt);

                float3 spin = normalize(v.luck.wzy - 0.5 + 1e-3);
                float angle = _BreakShard.z * (0.4 + v.luck.z) * own * own / (1.0 + 0.6 * own);
                local = Spun(local, spin, angle);
                turned = Spun(turned, spin, angle);

                heart += (push + stray) * d;
                float3 front = -GetViewForwardDir();
                float ahead = dot(heart - _WorldSpaceCameraPos, -front);
                float size = lerp(1.0, smoothstep(0.25, 0.8, ahead), saturate(s * 5.0));
                size *= 1.0 - smoothstep(_BreakReach.z * 0.72, _BreakReach.z, s + v.luck.x * 0.25);
                size = d <= 0.0 ? 0.0 : size;
                float3 world = heart + (local + turned * (thick * v.corner.z)) * size;
                o.positionCS = v.kind.z > 0.5 && s < 0.004 ? float4(0.0, 0.0, 0.0, 0.0) : TransformWorldToHClip(world);
                float sunk = 0.6 * (1.0 - smoothstep(0.0, 0.9, s)) * (1.0 - _BreakBody.w);
                float4 below = TransformWorldToHClip(world + normalize(world - _WorldSpaceCameraPos) * sunk);
                o.positionCS.z = below.w > 0.01 && o.positionCS.w > 0.01 ? below.z / below.w * o.positionCS.w : o.positionCS.z;
                o.uv = corner;
                float glint = dot(turned - face, -_BreakLight.xyz);
                half dim = half(exp(-s * s * _BreakReach.w));
                half wall = v.kind.z > 0.5 && v.kind.z < 1.5 ? 1.0 : 0.0;
                half rear = v.kind.z > 1.5 ? 1.0 : 0.0;
                o.tone = half4(clamp(1.0 + glint * _BreakLight.w, 0.25, 2.2), dim * lerp(1.0, _BreakAxis.w, smoothstep(0.0, 1.3, crack)), wall, rear);
                return o;
            }

            half4 Frag(Varyings i, bool front : SV_IsFrontFace) : SV_Target
            {
                if (_BreakBody.w > 0.5) clip(SAMPLE_TEXTURE2D_LOD(_BreakDepth, sampler_PointClamp, i.uv, 0).r - 1e-4);
                half3 color = SAMPLE_TEXTURE2D_LOD(_BreakImage, sampler_LinearClamp, i.uv, 0).rgb;
                half solid = max(i.tone.z, i.tone.w);
                color = color * lerp(i.tone.x, lerp(0.34, 0.12, i.tone.w), solid) * i.tone.y;
                return half4(color, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Depth"
            Tags { "LightMode" = "VultoDepth" }
            ZTest Always
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment DepthFrag
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 DepthFrag(Varyings i) : SV_Target
            {
                float raw = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, i.texcoord, 0).r;
                return LinearEyeDepth(raw, _ZBufferParams);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Hands"
            Tags { "LightMode" = "VultoHands" }
            Cull Off
            ZTest LEqual
            ZWrite On

            HLSLPROGRAM
            #pragma vertex HandVert
            #pragma fragment HandFrag

            struct HandVaryings
            {
                float4 positionCS : SV_POSITION;
                float depth : TEXCOORD0;
            };

            HandVaryings HandVert(float3 positionOS : POSITION)
            {
                HandVaryings o;
                float3 world = TransformObjectToWorld(positionOS);
                o.positionCS = TransformWorldToHClip(world);
                o.depth = -TransformWorldToView(world).z;
                return o;
            }

            float4 HandFrag(HandVaryings i) : SV_Target
            {
                return max(i.depth, 0.05);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
