Shader "Ilhado/HeliRotor"
{
    Properties
    {
        _Blade ("Cor da pa", Color) = (0.13, 0.15, 0.2, 1)
        _Tip ("Cor da ponta", Color) = (0.98, 0.82, 0.16, 1)
        _Blades ("Pas", Float) = 4
        _Presence ("Presenca", Range(0, 1)) = 1
        _Inner ("Raio interno", Range(0, 1)) = 0.13
        _TipShare ("Faixa da ponta", Range(0, 1)) = 0.9
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+1" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Blade;
                half4 _Tip;
                float _Blades;
                float _Presence;
                float _Inner;
                float _TipShare;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 light : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(world);
                o.uv = v.uv;
                Light sun = GetMainLight();
                o.light = SampleSH(half3(0.0, 1.0, 0.0)) + sun.color * (0.55 * saturate(sun.direction.y + 0.15));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float radius = length(i.uv);
                clip(1.0 - radius);
                float blur = max(fwidth(radius), 0.002);
                float angle = atan2(i.uv.y, i.uv.x) * 0.15915494 * _Blades;
                float share = frac(angle);
                float smear = exp(-share * 3.6);
                float crisp = smoothstep(0.0, 0.03, share) * smear;
                float thin = saturate(0.34 / max(radius, 0.05));
                float body = smoothstep(_Inner, _Inner + 0.05, radius) * (1.0 - smoothstep(1.0 - blur * 2.0, 1.0, radius));
                float alpha = body * (0.075 + 0.05 * thin + crisp * (0.24 + 0.2 * thin));
                float tip = smoothstep(_TipShare - 0.004, _TipShare + 0.004, radius);
                half3 color = lerp(_Blade.rgb, _Tip.rgb, half(tip));
                alpha = lerp(alpha, alpha * 0.8 + body * 0.03, tip);
                return half4(color * i.light, saturate(alpha) * _Presence * FxFogShare(i.positionCS.w));
            }
            ENDHLSL
        }
    }
}
