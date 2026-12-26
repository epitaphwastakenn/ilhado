Shader "Ilhado/FxVoid"
{
    Properties
    {
        [HDR] _Glow ("Coroa", Color) = (1.5, 0.7, 3.4, 1)
        [HDR] _Hot ("Anel de luz", Color) = (4.2, 3, 6.4, 1)
        _Deep ("Miolo", Color) = (0.006, 0.002, 0.016, 1)
        _Strength ("Forca", Float) = 1
        _Bend ("Curva a luz", Float) = 0.5
        _Softness ("Suavidade", Float) = 0.25
        _Cull ("Lado", Float) = 1
        _ZTest ("Teste de fundo", Float) = 8
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+12" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha, Zero One
            ZWrite Off
            ZTest [_ZTest]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Glow;
                float4 _Hot;
                float4 _Deep;
                float _Strength;
                float _Bend;
                float _Softness;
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

            half4 Frag(Varyings i) : SV_Target
            {
                float4x4 place = GetObjectToWorldMatrix();
                float3 center = float3(place._m03, place._m13, place._m23);
                float core = length(float3(place._m00, place._m10, place._m20)) * 0.25;
                float3 ray = normalize(i.positionWS - _WorldSpaceCameraPos);
                float along = dot(center - _WorldSpaceCameraPos, ray);
                float3 miss = (_WorldSpaceCameraPos + ray * along - center) / max(0.0001, core);
                float b = length(miss);
                clip(2.0 - b);
                float ahead = dot(ray, -UNITY_MATRIX_V[2].xyz);
                float2 screen = GetNormalizedScreenSpaceUV(i.positionCS);
                float seen = 1.0;
                if (_Softness > 0.0001)
                {
                    float front = (along - sqrt(saturate(1.0 - b * b)) * core) * ahead;
                    float scene = LinearEyeDepth(SampleSceneDepth(screen), _ZBufferParams);
                    seen = saturate((scene - front) / _Softness);
                }
                float3 drift = miss * 2.3 + float3(0.0, _Time.y * 1.7, _Time.y * 0.9);
                float quiver = (FxNoise3(drift) - 0.5) * 0.1;
                float edge = b + quiver;
                float aa = clamp(fwidth(b) * 1.3, 0.01, 0.12);
                float body = 1.0 - smoothstep(1.0 - aa, 1.0 + aa, edge);
                float outside = saturate(2.0 - b);
                float halo = exp(-max(0.0, edge - 1.0) * 4.2) * outside * outside;
                float photon = exp(-pow((edge - 1.045) / 0.055, 2.0));
                float streak = 0.55 + 0.9 * FxNoise3(float3(miss * 3.4) - float3(_Time.y * 1.3, 0.0, _Time.y * 2.1));
                float3 glow = (_Glow.rgb * (halo * streak * 0.62) + _Hot.rgb * photon * (0.55 + 0.6 * streak)) * _Strength;
                float inside = saturate(b);
                float2 sky = mul((float3x3)UNITY_MATRIX_V, miss).xy * 3.4 + float2(_Time.y * 0.22, _Time.y * -0.13);
                float2 cell = floor(sky);
                float seed = FxHash(cell);
                float2 spark = frac(sky) - 0.5 - (float2(FxHash(cell + 17.3), FxHash(cell + 41.7)) - 0.5) * 0.62;
                float twinkle = 0.55 + 0.45 * sin(_Time.y * (2.0 + seed * 5.0) + seed * 40.0);
                float3 stars = lerp(_Glow.rgb, _Hot.rgb, 0.45) * (exp(-dot(spark, spark) * 190.0) * step(0.58, seed) * twinkle * 0.34 * (1.0 - inside * 0.7));
                float3 deep = _Deep.rgb + _Glow.rgb * (pow(inside, 9.0) * 0.2 * _Strength) + stars * _Strength;
                float lens = 0.0;
                float3 behind = 0.0;
                if (_Bend > 0.001)
                {
                    float4 spot = TransformWorldToHClip(center);
                    float2 middle = spot.xy / max(0.0001, spot.w) * float2(0.5, 0.5 * _ProjectionParams.x) + 0.5;
                    float pull = saturate(2.0 - b);
                    pull = pull * pull * _Bend * saturate(_Strength);
                    behind = SampleSceneColor(clamp(screen + (middle - screen) * pull, 0.002, 0.998));
                    lens = saturate(outside * 5.0);
                }
                float open = (1.0 - body) * lens;
                float shell = lerp(1.0, smoothstep(0.7, 1.0, b) * 0.6, body);
                float3 color = behind * open + deep * body + glow * shell;
                float alpha = saturate(body + open);
                return half4(color * seen, alpha * seen);
            }
            ENDHLSL
        }
    }
}
