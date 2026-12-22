Shader "Ilhado/WeatherWall"
{
    Properties
    {
        _LowTint ("Base", Color) = (0.6, 0.36, 0.19, 1)
        _HighTint ("Topo", Color) = (0.84, 0.64, 0.45, 1)
        _Grow ("Presenca", Range(0, 1)) = 1
        _Bulge ("Volume", Float) = 46
        _Tile ("Tamanho dos gomos", Float) = 330
        _Deep ("Sombra", Float) = 0.8
        _Lift ("Luz", Float) = 1.05
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-60" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "WeatherCommon.hlsl"

            TEXTURE2D(_WxPuffs);

            CBUFFER_START(UnityPerMaterial)
                half4 _LowTint;
                half4 _HighTint;
                float _Grow;
                float _Bulge;
                float _Tile;
                float _Deep;
                float _Lift;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
                float2 place : TEXCOORD2;
                float3 forward : TEXCOORD3;
            };

            float4 Puff(float2 place, float tile, float2 drift, float pixel)
            {
                return SAMPLE_TEXTURE2D_LOD(_WxPuffs, sampler_TrilinearRepeat, place / tile + drift, log2(max(1.0, pixel * 512.0 / tile)));
            }

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(positionOS);
                o.forward = TransformObjectToWorldDir(float3(0.0, 0.0, 1.0));
                float3 right = TransformObjectToWorldDir(float3(1.0, 0.0, 0.0));
                float tall = length(float3(UNITY_MATRIX_M._m01, UNITY_MATRIX_M._m11, UNITY_MATRIX_M._m21));
                float height = positionOS.y;
                o.place = float2(dot(world, right), height * tall);
                float lump = Puff(o.place, _Tile, float2(0.0, -_WxTravel.y * 0.012), 14.0).b;
                float profile = sin(saturate(height * 0.92 + 0.08) * 3.14159);
                world += o.forward * (profile * _Bulge * 0.6 + (lump - 0.5) * _Bulge - positionOS.x * positionOS.x * 260.0);
                world.y -= (1.0 - _Grow) * tall * 0.9;
                o.positionWS = world;
                o.positionCS = TransformWorldToHClip(world);
                o.uv = float2(positionOS.x + 0.5, height);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float time = _WxTravel.y;
                float dist = distance(i.positionWS, _WorldSpaceCameraPos.xyz);
                float pixel = WxPixel(dist);
                float4 broad = Puff(i.place, _Tile, float2(0.0, -time * 0.012), pixel);
                float4 fine = Puff(i.place, _Tile * 0.364, float2(0.3 + time * 0.004, 0.6 - time * 0.045), pixel);
                float2 lean = (broad.xy - 0.5) * 1.5 + (fine.xy - 0.5) * 0.9;
                float3 forward = normalize(i.forward);
                float3 right = float3(forward.z, 0.0, -forward.x);
                float3 normal = normalize(right * lean.x + float3(0.0, lean.y, 0.0) + forward * sqrt(max(0.05, 1.0 - dot(lean, lean))));
                Light sun = GetMainLight();
                float lit = saturate(dot(normal, sun.direction) * 0.7 + 0.3);
                float height = i.uv.y * 1.25;
                float open = broad.a * 0.6 + fine.a * 0.4;
                float shade = saturate(lit * 0.6 + open * 0.42 + saturate(normal.y) * 0.16 - 0.12 + height * 0.1);
                float crest = Puff(float2(i.place.x, 0.0), _Tile * 1.57, float2(0.0, 0.36 - time * 0.009), pixel).b;
                float lumps = (crest - 0.55) * 0.7 + (broad.b - 0.55) * 0.34 + (fine.b - 0.5) * 0.36 + (WxNoise(float2(i.place.x * 0.00083, 0.37)).r - 0.5) * 0.42;
                float limit = 0.9 + 0.27 * tanh(lumps * 1.7);
                float top = smoothstep(limit + 0.02, limit - 0.05, height);
                float sides = smoothstep(0.0, 0.06, i.uv.x) * smoothstep(1.0, 0.94, i.uv.x);
                float alpha = saturate(top * sides * smoothstep(10.0, 90.0, dist) * _Grow * 1.1) * FxSoft(i.positionCS, 9.0);
                float3 tint = lerp(_LowTint.rgb * _Deep, _HighTint.rgb * _Lift, shade);
                float3 light = SampleSH(half3(normal)) * 0.85 + sun.color * (0.16 + 0.62 * lit);
                float3 color = tint * light + WxSpark(-normalize(_WorldSpaceCameraPos.xyz - i.positionWS)) * 0.4;
                color = lerp(unity_FogColor.rgb, color, FxFogShare(i.positionCS.w * 0.42));
                clip(alpha - 0.004);
                return half4(color * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
