Shader "Ilhado/WeatherSky"
{
    Properties
    {
        _Scale ("Tamanho das nuvens", Float) = 0.065
        _Warp ("Torcao", Float) = 0.05
        _Relief ("Relevo", Float) = 0.44
        _Band ("Clareia no horizonte", Range(0, 1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-300" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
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
            #include "WeatherCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Scale;
                float _Warp;
                float _Relief;
                float _Band;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = WxScreen(positionOS.xy * 2.0 - 1.0, UNITY_RAW_FAR_CLIP_VALUE);
                return o;
            }

            float3 BowHue(float t)
            {
                float red = saturate(smoothstep(0.44, 0.66, t) + 0.45 * smoothstep(0.2, 0.06, t));
                float green = saturate(smoothstep(0.26, 0.48, t) * smoothstep(0.9, 0.62, t));
                float blue = smoothstep(0.5, 0.3, t);
                return float3(red, green * 0.95, blue) * 0.95 + 0.12;
            }

            float4 Bow(float3 ray)
            {
                float shown = _WxSkyTone.w * smoothstep(-0.01, 0.09, ray.y);
                if (shown < 0.003) return 0.0;
                float angle = degrees(acos(clamp(dot(ray, -_MainLightPosition.xyz), -1.0, 1.0)));
                float one = (angle - 38.4) / 4.6;
                float two = (56.0 - angle) / 5.4;
                float bright = smoothstep(0.0, 0.3, one) * smoothstep(1.0, 0.74, one) * 0.42;
                float faint = smoothstep(0.0, 0.3, two) * smoothstep(1.0, 0.7, two) * 0.12;
                return float4((BowHue(saturate(one)) * bright + BowHue(saturate(two)) * faint) * _WxSkyShape.w, bright + faint) * shown;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 ray = WxRay(GetNormalizedScreenSpaceUV(i.positionCS));
                float up = max(ray.y, 0.0);
                float cover = _WxSkyLow.a;
                float2 plane = ray.xz / (up + 0.13) * _Scale;
                float2 flow = _WxTravel.xz * 0.00055;
                float4 broad = WxNoise(plane - flow);
                float2 bend = (broad.xz - 0.5) * _Warp;
                float2 one = plane * 2.3 - flow * 2.1 + bend;
                float2 two = plane * 6.1 - flow * 3.6 + bend * 2.2;
                float middle = WxNoise(one).g;
                float fine = WxNoise(two).g;
                float body = broad.r * 0.42 + middle * 0.38 + fine * 0.2;
                float relief = saturate(0.5 + (middle - WxNoise(one + 0.012).g) * 1.6 + (fine - WxNoise(two + 0.02).g) * 0.7);
                float lit = smoothstep(0.28, 0.5, body) * 0.55 + smoothstep(0.48, 0.7, body) * 0.45;
                float under = smoothstep(0.035, -0.012, ray.y);
                lit = lerp(saturate(lit * 0.78 + relief * _Relief - _Relief * 0.25), 0.5, under);
                float3 dark = _WxSkyHigh.rgb * _WxSkyTone.x;
                float3 light = lerp(_WxSkyHigh.rgb, _WxSkyLow.rgb, _WxSkyTone.y);
                float3 cloud = lerp(_WxSkyHigh.rgb, lerp(dark, light, lit), saturate(_WxSkyHigh.a));
                cloud = lerp(cloud, _WxSkyLow.rgb, max(smoothstep(0.24, 0.0, up) * _Band, under));
                cloud += WxSpark(ray) * (0.55 + lit * 0.9);
                float2 heading = ray.xz * rsqrt(max(dot(ray.xz, ray.xz), 0.00001));
                float side = 0.5 + 0.5 * dot(heading, _WxDrift.zw) * saturate(1.0 - up * up * 1.4);
                float share = smoothstep(side * 0.6, side * 0.6 + 0.4, cover * 1.35 + (lit - 0.5) * 0.35 * (1.0 - cover));
                float depth = _WxSkyShape.x * _WxSkyTone.z / max(ray.y, 0.004);
                float haze = (1.0 - exp(-depth * depth)) * saturate(max(cover * 1.6, _WxSkyShape.y * 2.0));
                share *= 1.0 - _WxSkyShape.z * smoothstep(0.02, 0.5, up);
                float alpha = 1.0 - (1.0 - share) * (1.0 - haze);
                float3 color = lerp(cloud, unity_FogColor.rgb, haze);
                float4 bow = Bow(ray);
                return half4(color * alpha * (1.0 - bow.a) + bow.rgb, 1.0 - (1.0 - alpha) * (1.0 - bow.a));
            }
            ENDHLSL
        }
    }
}
