Shader "Ilhado/GeodeShard"
{
    Properties
    {
        _Tint ("Cor", Color) = (1, 1, 1, 1)
        _Glow ("Brilho", Float) = 1.4
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Geode.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                float _Glow;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.normalWS = half3(TransformObjectToWorldNormal(v.normalOS));
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.color = v.color;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 normalWS = normalize(i.normalWS);
                half3 viewWS = half3(GetWorldSpaceNormalizeViewDir(i.positionWS));
                half3 tone = i.color.rgb * _Tint.rgb;
                half facing = saturate(dot(normalWS, viewWS));
                half power = half(_Glow) * i.color.a;
                half3 lit = FxLit(i.positionWS, normalWS, tone, i.positionCS) * 0.6;
                half3 glow = GeodeHeat(tone, power * (0.35 + 0.75 * facing)) + (tone * 0.5 + 0.5) * (pow(1.0 - facing, 3.0) * 0.4 * i.color.a);
                glow += half3(1.0, 0.93, 1.0) * (GeodeGlints(normalWS, viewWS, GetMainLight().direction) * 0.9);
                return half4(GeodeFog(lit, glow, i.positionCS), 1.0);
            }
            ENDHLSL
        }
    }
}
