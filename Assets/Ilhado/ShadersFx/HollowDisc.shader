Shader "Ilhado/HollowDisc"
{
    Properties
    {
        [HDR] _Tone ("Cor", Color) = (1.9, 1.05, 0.3, 1)
        [HDR] _Blade ("Lamina", Color) = (1.2, 3.2, 3.8, 1)
        _Rings ("Aneis", Float) = 6
        _Spokes ("Raios", Float) = 48
        _Film ("Pelicula", Range(0, 1)) = 0.12
        _Fill ("Enche", Range(0, 1)) = 0
        _Sweep ("Angulo da lamina", Float) = 0
        _Trail ("Rastro em graus", Float) = 0
        _Turn ("Gira", Float) = 0
        _Streak ("Riscos", Range(0, 1)) = 0
        _Show ("Forca", Range(0, 1)) = 1
        _Seal ("Selo real", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+16" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Tone;
                float4 _Blade;
                float _Rings;
                float _Spokes;
                float _Film;
                float _Fill;
                float _Sweep;
                float _Trail;
                float _Turn;
                float _Streak;
                float _Show;
                float _Seal;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 polar : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 polar : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.polar = v.polar;
                return o;
            }

            float Seal(float r, float turn, float pixel)
            {
                float fill = smoothstep(1.0 - _Fill - 0.02, 1.0 - _Fill + 0.02, r);
                float front = (1.0 - smoothstep(0.0, 0.035 + pixel, abs(r - 1.0 + _Fill))) * step(0.02, _Fill) * step(_Fill, 0.985);
                float saw = abs(frac(turn * 36.0) - 0.5) * 2.0;
                float tall = frac(turn * 18.0) > 0.5 ? 0.1 : 0.062;
                float d = 1.0 - r - tall * pow(max(0.0, 1.0 - saw), 1.35);
                float crown = (1.0 - smoothstep(0.0045, 0.0045 + pixel * 1.6, abs(d))) * step(r, 0.998);
                float inside = d < 0.0 ? 0.42 : 0.0;
                float edge = smoothstep(0.985 - pixel, 0.992, r);
                float band = 1.0 - smoothstep(0.003, 0.003 + pixel * 1.5, abs(abs(r - 0.6) - 0.012));
                float away = abs(frac(turn * 9.0 + 0.5) - 0.5) / 9.0 * 6.2832 * r;
                float reach = saturate((r - 0.2) / 0.66);
                float width = r > 0.2 && r < 0.86 ? min(reach * 14.0, 1.0) * pow(max(0.0, 1.0 - reach), 0.55) * 0.021 : 0.0;
                float sword = width > 0.0 ? 1.0 - smoothstep(0.0, pixel * 1.6 + 0.001, away - width) : 0.0;
                sword = max(sword, abs(r - 0.27) < 0.009 && away < 0.05 ? 1.0 : 0.0);
                return _Film * (0.4 + 0.9 * fill) + crown * 0.75 + inside * (0.3 + 0.4 * fill) + edge * 0.8 + band * 0.4 + sword * (0.16 + 0.34 * fill) + front * 0.3;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float r = i.polar.y;
                float degrees_ = i.polar.x * 360.0;
                float pixel = max(0.0008, fwidth(r));
                float edge = smoothstep(0.965 - pixel, 0.975, r) * step(0.001, _Film);
                float ring = _Film < 0.001 ? 0.0 : 1.0 - smoothstep(0.02, 0.02 + pixel * _Rings * 1.6, abs(frac(r * _Rings + 0.5) - 0.5));
                float spoke = _Film < 0.001 ? 0.0 : 1.0 - smoothstep(0.02, 0.06, abs(frac(i.polar.x * _Spokes + _Time.y * _Turn) - 0.5));
                float fill = smoothstep(1.0 - _Fill - 0.02, 1.0 - _Fill + 0.02, r);
                float body = _Seal > 0.5 ? Seal(r, i.polar.x, pixel) : _Film * (0.35 + 0.9 * fill) + ring * 0.22 + spoke * 0.1 * r + edge * 0.95;
                float streaks = _Streak * (0.25 + 0.75 * FxNoise(float2(i.polar.x * 26.0 - _Time.y * 23.0, r * 9.0))) * smoothstep(0.1, 0.9, r);
                float3 light = _Tone.rgb * (body + streaks);
                float cover = saturate(body * 0.55 + streaks * 0.3);
                if (_Trail > 0.5)
                {
                    float behind = frac((degrees_ - _Sweep) / 360.0) * 360.0;
                    float tail = saturate(1.0 - behind / _Trail);
                    float blade = tail * tail * smoothstep(0.08, 0.3, r) * (1.0 - smoothstep(0.985, 1.0, r));
                    if (_Seal < 0.5) blade *= smoothstep(0.3, 1.0, r) * (0.55 + 0.45 * FxNoise(float2(r * 26.0, 3.0)));
                    float front = smoothstep(0.965, 1.0, 1.0 - behind / 360.0 * 6.0);
                    light += _Blade.rgb * (blade * (0.5 + 0.7 * r) + front * 1.6 * step(0.1, r));
                    cover = saturate(cover + blade * 0.6 + front);
                }
                half fade = half(_Show);
                return FxFog(half3(0.0, 0.0, 0.0), half(cover) * fade, half3(light) * fade, i.positionCS.w);
            }
            ENDHLSL
        }
    }
}
