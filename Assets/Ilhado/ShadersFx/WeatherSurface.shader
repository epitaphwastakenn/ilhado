Shader "Ilhado/WeatherSurface"
{
    Properties
    {
        _SnowTint ("Neve", Color) = (0.82, 0.88, 0.96, 1)
        _SandTint ("Areia", Color) = (0.86, 0.66, 0.38, 1)
        _Soak ("Escurece molhado", Range(0, 1)) = 0.3
        _Pools ("Pocas a partir de", Range(0, 1)) = 0.575
        _Sheen ("Brilho molhado", Float) = 0.7
        _Streams ("Rastros no chao", Float) = 0.72
        _Shimmer ("Tremor do calor", Float) = 1
        _Mirror ("Reflexo do ceu", Float) = 0.72
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-310" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend Off
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "WeatherCommon.hlsl"
            #include "FxLit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            TEXTURE2D_X(_WxSilhouette);

            CBUFFER_START(UnityPerMaterial)
                half4 _SnowTint;
                half4 _SandTint;
                float _Soak;
                float _Pools;
                float _Sheen;
                float _Streams;
                float _Shimmer;
                float _Mirror;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = WxScreen(positionOS.xy * 2.0 - 1.0, UNITY_NEAR_CLIP_VALUE);
                return o;
            }

            float DepthAt(float2 uv)
            {
                return SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0.0).r;
            }

            float3 SceneAt(float2 uv)
            {
                return SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, uv, 0.0).rgb;
            }

            float3 PointAt(float2 uv)
            {
                return ComputeWorldSpacePosition(uv, DepthAt(uv), UNITY_MATRIX_I_VP);
            }

            float3 NormalAt(float2 uv, float3 p)
            {
                float2 texel = 1.0 / _ScaledScreenParams.xy;
                float3 left = p - PointAt(uv - float2(texel.x, 0.0));
                float3 right = PointAt(uv + float2(texel.x, 0.0)) - p;
                float3 down = p - PointAt(uv - float2(0.0, texel.y));
                float3 up = PointAt(uv + float2(0.0, texel.y)) - p;
                bool west = uv.x > texel.x * 1.5 && (uv.x > 1.0 - texel.x * 1.5 || dot(left, left) < dot(right, right));
                bool south = uv.y > texel.y * 1.5 && (uv.y > 1.0 - texel.y * 1.5 || dot(down, down) < dot(up, up));
                float3 h = west ? left : right;
                float3 v = south ? down : up;
                float3 n = cross(v, h);
                n *= rsqrt(max(dot(n, n), 1e-20));
                return dot(n, _WorldSpaceCameraPos.xyz - p) < 0.0 ? -n : n;
            }

            float Exposed(float3 p, float3 n)
            {
                float2 q = p.xz + n.xz * 0.24;
                float reach = p.y + 0.24;
                float sum = step(WxRoof(q + float2(0.17, 0.07)), reach);
                sum += step(WxRoof(q + float2(-0.07, 0.17)), reach);
                sum += step(WxRoof(q + float2(-0.17, -0.07)), reach);
                sum += step(WxRoof(q + float2(0.07, -0.17)), reach);
                float share = sum * 0.25;
                [branch] if (share < 1.0)
                {
                    float across = min(step(WxRoof(q + float2(0.42, 0.0)), reach), step(WxRoof(q - float2(0.42, 0.0)), reach));
                    float along = min(step(WxRoof(q + float2(0.0, 0.42)), reach), step(WxRoof(q - float2(0.0, 0.42)), reach));
                    share = max(share, max(across, along));
                }
                return share;
            }

            float Gap(float3 position, out float2 uv)
            {
                float4 clip = TransformWorldToHClip(position);
                uv = clip.xy / max(clip.w, 0.0001) * 0.5 + 0.5;
                #if UNITY_UV_STARTS_AT_TOP
                uv.y = 1.0 - uv.y;
                #endif
                if (clip.w <= 0.0 || any(uv < 0.0) || any(uv > 1.0)) return -1000.0;
                return clip.w - LinearEyeDepth(DepthAt(uv), _ZBufferParams);
            }

            float4 Trace(float3 origin, float3 ray, float dither)
            {
                float4 found = 0.0;
                float reach = 0.22;
                float before = 0.0;
                float2 uv;
                [loop] for (int k = 0; k < 18; k++)
                {
                    float at = before + reach * (0.84 + dither * 0.32);
                    float gap = Gap(origin + ray * at, uv);
                    if (gap < -999.0) break;
                    if (gap > 0.0 && gap < reach * 1.7 + 0.35)
                    {
                        float low = before;
                        float high = at;
                        [loop] for (int j = 0; j < 5; j++)
                        {
                            float middle = (low + high) * 0.5;
                            if (Gap(origin + ray * middle, uv) > 0.0) high = middle;
                            else low = middle;
                        }
                        Gap(origin + ray * high, uv);
                        float2 rim = smoothstep(0.0, 0.1, uv) * smoothstep(0.0, 0.1, 1.0 - uv);
                        found = float4(SceneAt(uv), rim.x * rim.y * saturate(1.3 - at / 60.0));
                        break;
                    }
                    before = at;
                    reach *= 1.33;
                }
                return found;
            }

            float3 Lamps(float3 p, float3 normal, float3 view, float2 uv, float gloss)
            {
                float3 sum = 0.0;
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = p;
                inputData.normalizedScreenSpaceUV = uv;
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light lamp = GetAdditionalLight(lightIndex, p, half4(1.0, 1.0, 1.0, 1.0), true);
                    float3 middle = normalize(lamp.direction + view);
                    sum += lamp.color * (min(lamp.distanceAttenuation, 1.5) * lamp.shadowAttenuation * pow(saturate(dot(normal, middle)), gloss));
                LIGHT_LOOP_END
                #endif
                return sum;
            }

            float3 Fogged(float3 color, float clear)
            {
                return color * clear + unity_FogColor.rgb * (1.0 - clear);
            }

            float3 Heat(float2 uv, float raw, float3 p, float eye, float heat, float2 pixel)
            {
                float3 ray = WxRay(uv);
                bool open = WxFar(raw);
                float far = open ? 1.0 : smoothstep(14.0, 95.0, eye);
                float low = smoothstep(0.2, 0.0, abs(ray.y + 0.012));
                float power = heat * far * low;
                float time = _Time.y;
                float2 q = float2(uv.x * 22.0, uv.y * 46.0 - time * 1.35);
                float2 wob = float2(WxNoise(q * 0.021 + 0.13).r, WxNoise(q * 0.037 + 0.51).r) - 0.5;
                wob += (float2(WxNoise(q * 0.083 + 0.7).b, WxNoise(q * 0.071).b) - 0.5) * 0.6;
                float2 bent = uv + wob * float2(0.012, 0.019) * (power * _Shimmer);
                float3 color = SceneAt(saturate(bent));
                if (open || ray.y > -0.002) return color;
                float3 n = NormalAt(uv, p);
                float flatness = smoothstep(0.95, 0.992, n.y);
                float graze = smoothstep(0.062, 0.018, -ray.y) * smoothstep(26.0, 70.0, eye);
                float pools = smoothstep(0.42, 0.6, WxNoise(p.xz * 0.0075 + 0.31).r + wob.y * 0.3);
                float mirage = heat * flatness * graze * pools;
                [branch] if (mirage > 0.01)
                {
                    float3 level = normalize(float3(ray.x, 0.0, ray.z));
                    float4 clip = TransformWorldToHClip(_WorldSpaceCameraPos.xyz + level * 200.0);
                    float horizon = clip.y / clip.w * 0.5 + 0.5;
                    #if UNITY_UV_STARTS_AT_TOP
                    horizon = 1.0 - horizon;
                    #endif
                    float2 mirror = float2(uv.x + wob.x * 0.02, horizon - (uv.y - horizon) * 0.85 + wob.y * 0.03);
                    color = lerp(color, SceneAt(saturate(mirror)), saturate(mirage * 0.8));
                }
                return color;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.positionCS);
                float raw = SampleSceneDepth(uv);
                float3 p = ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP);
                float eye = LinearEyeDepth(raw, _ZBufferParams);
                float heat = _WxSkyShape.z;
                [branch] if (heat > 0.01) return half4(Heat(uv, raw, p, eye, heat, i.positionCS.xy), 1.0);
                if (WxFar(raw) || eye > 640.0 || p.y > _WxTravel.w + 178.0) discard;
                float land = smoothstep(0.03, 0.34, p.y - _WxTravel.w);
                if (land <= 0.0) discard;
                float3 n = NormalAt(uv, p);
                float3 view = normalize(_WorldSpaceCameraPos.xyz - p);
                float open = Exposed(p, n) * land;
                if (open <= 0.0 || WxInCabin(p)) discard;
                float clear = FxFogShare(eye);
                float3 color = SampleSceneColor(uv);
                float spread = WxPixel(eye) / max(0.12, dot(n, view)) * 512.0;
                float4 broad = WxNoise(p.xz * 0.047, spread * 0.047);
                float4 fine = WxNoise(p.xz * 0.31 + 0.37, spread * 0.31);
                float wet = _WxWet.x * open * (1.0 - smoothstep(112.0, 160.0, p.y - _WxTravel.w));
                [branch] if (wet > 0.004)
                {
                    float damp = wet * saturate(n.y * 0.5 + 0.62);
                    float luma = dot(color, float3(0.2126, 0.7152, 0.0722));
                    float3 soaked = max(0.0, lerp(luma.xxx, color, 1.0 + 0.08 * damp)) * (1.0 - _Soak * damp);
                    color = lerp(color, soaked, lerp(0.3, 1.0, clear));
                    float close = 1.0 - smoothstep(45.0, 85.0, eye);
                    float flatness = smoothstep(0.972, 0.996, n.y);
                    float leafy = saturate((color.g - max(color.r, color.b)) * 7.0 / max(0.04, luma));
                    float pool = WxNoise(p.xz * 0.083, spread * 0.083).r * 0.74 + fine.r * 0.26;
                    float brim = lerp(_Pools + 0.165, _Pools, _WxWet.x) + leafy * 0.14;
                    float puddle = smoothstep(brim, brim + 0.07, pool) * flatness * smoothstep(0.25, 0.7, _WxWet.x) * open * close;
                    float film = saturate(n.y) * damp * (0.16 + 0.12 * fine.b) * close;
                    float strength = max(puddle, film);
                    [branch] if (strength > 0.01)
                    {
                        float2 ripple = WxRings(p.xz) * (_WxWet.y * (1.0 - smoothstep(12.0, 30.0, eye)));
                        float2 breeze = (WxNoise(p.xz * 0.23 + _WxTravel.xz * 0.05).xy - 0.5) * 0.045;
                        float3 normal = normalize(lerp(n, float3(ripple.x + breeze.x, 1.0, ripple.y + breeze.y), puddle));
                        float facing = saturate(dot(normal, view));
                        float fresnel = 0.035 + 0.965 * pow(1.0 - facing, 5.0);
                        float3 ray = reflect(-view, normal);
                        ray.y = abs(ray.y);
                        float3 mirrored = WxMirror(ray) * _Mirror;
                        [branch] if (puddle > 0.05 && eye < 60.0 && _WxLens.z > 0.6)
                        {
                            float4 hit = Trace(p + float3(0.0, 0.03, 0.0), ray, WxDither(i.positionCS.xy));
                            mirrored = lerp(mirrored, hit.rgb, hit.a);
                        }
                        float share = saturate(puddle * (0.1 + fresnel * 0.86) + film * fresnel * _Sheen) * lerp(0.4, 1.0, clear);
                        color = lerp(color * (1.0 - puddle * 0.24), mirrored, share);
                        color += Lamps(p, normal, view, uv, puddle > 0.3 ? 160.0 : 26.0) * (puddle * 0.9 + film * 0.55) * clear;
                    }
                }
                open *= 1.0 - SAMPLE_TEXTURE2D_X_LOD(_WxSilhouette, sampler_PointClamp, uv, 0.0).r;
                float snow = _WxWet.z * open;
                float dust = _WxWet.w * open;
                float blow = n.y > 0.2 ? _WxDrift.x * open : 0.0;
                [branch] if (max(snow, max(dust, blow)) > 0.004)
                {
                    float3 soft = normalize(n + float3(broad.g - 0.5, 0.75, fine.r - 0.5) * 0.35);
                    float3 light = FxLit(p, half3(soft), half3(1.0, 1.0, 1.0), i.positionCS) * (0.93 + 0.13 * fine.b);
                    float brink = lerp(1.06, 0.5, saturate(_WxWet.z * 1.08));
                    float rim = lerp(0.035, 0.13, smoothstep(0.7, 0.94, n.y));
                    float cap = smoothstep(brink, brink + rim, n.y + (broad.r + fine.g - 1.0) * 0.2) * saturate(snow * 200.0) * open;
                    color = lerp(color, Fogged(light * _SnowTint.rgb, clear), cap * 0.96);
                    brink = lerp(1.08, 0.72, saturate(_WxWet.w));
                    float film = smoothstep(brink, brink + rim * 1.25, n.y + (broad.g * 0.55 + fine.r * 0.45 - 0.5) * 0.42) * saturate(dust * 200.0) * open;
                    color = lerp(color, Fogged(light * _SandTint.rgb, clear), film * 0.72);
                    [branch] if (blow > 0.01)
                    {
                        float2 way = _WxWind.xz / max(0.1, _WxWind.w);
                        float2 lifted = p.xz + view.xz * min(0.4 / max(view.y, 0.12), 2.2) - _WxTravel.xz * 1.1;
                        float along = dot(lifted, way);
                        float across = dot(lifted, float2(-way.y, way.x));
                        across += sin(along * 0.17 + _WxTravel.y * 0.9) * 0.5;
                        float first = WxNoise(float2(along * 0.0135, across * 0.075), spread * 0.05).a;
                        float second = WxNoise(float2(along * 0.034 + 0.31, across * 0.19), spread * 0.12).a;
                        float snake = smoothstep(0.47, 0.8, first * 0.6 + second * 0.4);
                        float near = smoothstep(1.2, 5.0, eye) * (1.0 - smoothstep(60.0, 110.0, eye) * 0.7);
                        float amount = snake * blow * smoothstep(0.72, 0.95, n.y) * near * _Streams;
                        half3 tint = _WxDrift.y > 0.5 ? _SandTint.rgb * 1.08 : _SnowTint.rgb * 1.05;
                        color = lerp(color, Fogged(light * tint, clear), amount);
                    }
                }
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
