Shader "Ilhado/VolcanoLava"
{
    Properties
    {
        [HDR] _Hot ("Quente", Color) = (9.5, 2.3, 0.22, 1)
        [HDR] _Warm ("Morno", Color) = (3.1, 0.34, 0.03, 1)
        _Crust ("Crosta", Color) = (0.075, 0.062, 0.058, 1)
        _Scale ("Tamanho das placas", Float) = 0.42
        _Pace ("Correnteza", Float) = 1.3
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+3" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        HLSLINCLUDE
        #include "FxCommon.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _Hot;
            half4 _Warm;
            half4 _Crust;
            float _Scale;
            float _Pace;
        CBUFFER_END

        float4 _VolcanoState;

        struct Attributes
        {
            float3 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float4 place : TEXCOORD0;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            float3 normalWS : TEXCOORD1;
            float4 place : TEXCOORD2;
        };

        Varyings Vert(Attributes v)
        {
            Varyings o;
            float3 p = TransformObjectToWorld(v.positionOS);
            float front = v.place.w > 0.5 ? _VolcanoState.x * v.place.z : 100000.0;
            float head = v.place.w > 0.5 ? smoothstep(-1.0, 9.0, front - v.place.y) : 1.0;
            float lift = v.place.w > 0.5 ? saturate(1.0 - abs(v.place.x)) : 0.0;
            float swell = sqrt(lift) * lerp(0.0, lerp(1.05, 0.62, _VolcanoState.y), head);
            swell += v.place.w > 0.5 ? exp(-pow((front - v.place.y - 3.5) / 3.0, 2.0)) * sqrt(lift) * 0.55 * (1.0 - _VolcanoState.y) : 0.0;
            p.y += swell - (1.0 - head) * 1.4 - _VolcanoState.z * 2.2;
            o.positionWS = p;
            o.positionCS = TransformWorldToHClip(p);
            o.normalWS = TransformObjectToWorldNormal(v.normalOS);
            o.place = v.place;
            return o;
        }

        float2 Swirl(float2 p)
        {
            return float2(FxNoise(p * 0.37 + 3.1), FxNoise(p * 0.37 + 17.7)) - 0.5;
        }

        float Plates(float2 p, out float second)
        {
            float2 cell = floor(p);
            float2 f = frac(p);
            float first = 8.0;
            second = 8.0;
            for (int y = -1; y <= 1; y++)
            {
                for (int x = -1; x <= 1; x++)
                {
                    float2 corner = float2(x, y);
                    float2 seed = float2(FxHash(cell + corner), FxHash(cell + corner + 41.3));
                    float gap = length(corner + seed - f);
                    second = gap < first ? first : min(second, gap);
                    first = min(first, gap);
                }
            }
            return second - first;
        }

        void Trim(Varyings i)
        {
            if (i.place.w < 0.5) return;
            float rough = (FxNoise(i.positionWS.xz * 0.9) - 0.5) * 2.6 + (FxNoise(i.positionWS.xz * 2.7) - 0.5) * 0.9;
            clip(min(_VolcanoState.x * i.place.z - i.place.y + rough, (1.0 - abs(i.place.x)) * 5.0 + rough * 0.55));
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"

            half4 Frag(Varyings i) : SV_Target
            {
                Trim(i);
                float cool = _VolcanoState.y;
                float time = _VolcanoState.w * _Pace;
                float river = i.place.w;
                float middle = 1.0 - abs(i.place.x);
                float2 flow = river > 0.5 ? float2(i.place.x * 5.0, i.place.y - time * lerp(0.35, 1.0, smoothstep(0.0, 0.7, middle))) : i.positionWS.xz + float2(sin(time * 0.05), cos(time * 0.04)) * 6.0;
                float2 p = flow * _Scale;
                p += Swirl(p * 1.7 + time * 0.03) * 0.9;
                float blur = saturate(max(length(ddx(p)), length(ddy(p))) * 1.5 - 0.12);
                float other;
                float edge = Plates(p, other);
                float broad = FxFractal(p * 0.35 + 5.0);
                float skin = saturate(broad * 1.5 - 0.45);
                float aged = river > 0.5 ? saturate(i.place.y / max(1.0, i.place.z)) : 0.0;
                float open = river > 0.5 ? smoothstep(0.02, 0.75, middle) * lerp(1.0, 0.8, aged) : 0.9;
                float crack = 1.0 - smoothstep(0.03, lerp(0.12, 0.62, open * (1.0 - skin * 0.55)), edge);
                float fineOther;
                float fine = blur < 0.6 ? Plates(p * 2.7 + 9.0, fineOther) : 0.4;
                float thin = (1.0 - smoothstep(0.0, 0.16, fine)) * 0.4 * (1.0 - saturate(blur * 1.7));
                float heat = saturate(max(crack, thin * open) + (1.0 - skin) * open * 0.4);
                heat = lerp(heat, saturate(open * (0.78 - skin * 0.3)), blur);
                float beat = 0.88 + 0.12 * sin(time * 0.8 + broad * 12.0);
                heat *= beat * saturate(1.0 - cool * 1.05);
                heat = max(heat, (1.0 - smoothstep(0.0, 0.06, edge)) * saturate(1.6 - cool * 1.5) * 0.55 * (1.0 - blur));
                float2 bump = float2(FxFractal(p * 1.3 + float2(0.22, 0.0)) - FxFractal(p * 1.3 - float2(0.22, 0.0)), FxFractal(p * 1.3 + float2(0.0, 0.22)) - FxFractal(p * 1.3 - float2(0.0, 0.22)));
                float3 normal = normalize(i.normalWS + float3(bump.x, 0.0, bump.y) * (3.2 * (1.0 - blur)));
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.positionWS + i.normalWS * 0.55));
                half3 view = half3(normalize(_WorldSpaceCameraPos - i.positionWS));
                half3 light = SampleSH(half3(normal)) + sun.color * (saturate(dot(normal, sun.direction)) * sun.shadowAttenuation);
                half grain = half(lerp(0.65 + 0.9 * FxNoise(p * 6.0), 1.1, saturate(blur * 2.0)));
                half3 crust = _Crust.rgb * (grain + half(0.5 * smoothstep(0.1, 0.5, edge) * (1.0 - blur)));
                half3 color = crust * light;
                color += sun.color * (sun.shadowAttenuation * half(0.05 * pow(saturate(dot(normal, normalize(view + sun.direction))), 26.0)));
                half3 glow = lerp(_Warm.rgb * half(heat * 2.2), _Hot.rgb, half(smoothstep(0.36, 1.0, heat))) * half(heat);
                color = color * half(1.0 - heat * 0.8) + glow;
                return half4(BlendDistanceFog(color, i.positionCS), 1.0);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment DepthFrag

            half4 DepthFrag(Varyings i) : SV_Target
            {
                Trim(i);
                return i.positionCS.z;
            }
            ENDHLSL
        }
    }
}
