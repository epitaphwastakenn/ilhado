Shader "Ilhado/WeatherBolt"
{
    Properties
    {
        _Tint ("Cor", Color) = (0.72, 0.84, 1, 1)
        _Width ("Largura", Float) = 0.0052
        _MinPixels ("Pixels minimos", Float) = 1.3
        _Heat ("Brilho", Float) = 16
        _Age ("Idade", Float) = 0
        _Power ("Forca", Float) = 1
        _Seed ("Semente", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-40" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "WeatherCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                float _Width;
                float _MinPixels;
                float _Heat;
                float _Age;
                float _Power;
                float _Seed;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 tangentOS : NORMAL;
                float4 shape : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 data : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS);
                float3 along = TransformObjectToWorldDir(v.tangentOS);
                float3 toEye = _WorldSpaceCameraPos.xyz - world;
                float dist = max(0.01, length(toEye));
                float3 side = normalize(cross(along, toEye / dist) + float3(0.00001, 0.0, 0.0));
                float tall = length(float3(UNITY_MATRIX_M._m01, UNITY_MATRIX_M._m11, UNITY_MATRIX_M._m21));
                float wide = max(_Width * tall * v.shape.y, WxPixel(dist) * _MinPixels * (0.45 + 0.55 * v.shape.y)) * 4.5;
                wide *= lerp(1.0, 0.16, smoothstep(0.93, 1.0, v.shape.z) * step(v.shape.w, 0.5));
                o.positionCS = TransformWorldToHClip(world + side * (v.shape.x * wide));
                o.data = float4(v.shape.x, v.shape.z, v.shape.w, v.shape.y);
                return o;
            }

            float Pulse(float age, float seed)
            {
                float second = 0.09 + seed * 0.05;
                float third = second + 0.1 + frac(seed * 7.3) * 0.09;
                float value = exp(-age * 24.0);
                value += age > second ? 0.85 * exp(-(age - second) * 20.0) : 0.0;
                value += age > third ? 0.6 * exp(-(age - third) * 11.0) : 0.0;
                return value;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float x = abs(i.data.x);
                float reached = step(i.data.y, _Age / 0.045);
                float core = smoothstep(0.3, 0.12, x);
                float glow = exp(-x * x * 9.0) * 0.16 * smoothstep(1.0, 0.7, x);
                float life = Pulse(_Age, _Seed);
                float main = i.data.z < 0.5 ? 1.0 : saturate(1.2 - _Age * 7.0) * 0.7;
                float after = exp(-_Age * 6.0) * 0.12;
                float power = (life + after) * main * reached * _Power * smoothstep(0.05, 0.4, i.data.w + 0.2);
                float clear = lerp(FxFogShare(i.positionCS.w), 1.0, 0.62);
                float3 color = lerp(_Tint.rgb, float3(1.0, 1.0, 1.0), core * 0.7) * ((core + glow) * power * _Heat * clear);
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
