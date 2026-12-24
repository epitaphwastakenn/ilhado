Shader "Ilhado/BurnScreen"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Tall ("Labareda alta", 2D) = "black" {}
        _Wide ("Labareda larga", 2D) = "black" {}
        _Scene ("Imagem do jogo", 2D) = "black" {}
        _Seen ("Tem imagem do jogo", Range(0, 1)) = 0
        _Crop ("Recorte da imagem", Vector) = (1, 1, 960, 540)
        _Aspect ("Proporcao", Float) = 1.7778
        _Clock ("Relogio", Float) = 0
        _Power ("Forca", Range(0, 1)) = 1
        _Flames ("Labaredas", Range(0, 1)) = 1
        _Pulse ("Pulso", Range(-1, 1)) = 0
        _Burst ("Estouro", Range(0, 1)) = 0
        _Calm ("Mira aberta", Range(0, 1)) = 0
        _Sway ("Balanco", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend One OneMinusSrcAlpha

        Pass
        {
            Name "Burn"
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex BurnVertex
            #pragma fragment BurnFragment
            #include "UnityCG.cginc"

            sampler2D _Tall;
            sampler2D _Wide;
            sampler2D _Scene;
            float _Seen;
            float4 _Crop;
            float _Aspect;
            float _Clock;
            float _Power;
            float _Flames;
            float _Pulse;
            float _Burst;
            float _Calm;
            float4 _Sway;

            #define SAMPLE_BURN(sheet, uv) (sheet == 0 ? tex2Dlod(_Tall, float4(uv, 0.0, 0.0)).rg : tex2Dlod(_Wide, float4(uv, 0.0, 0.0)).rg)
            #include "BurnScreen.hlsl"

            struct Attributes
            {
                float4 position : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Varyings BurnVertex(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.position);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            float4 BurnFragment(Varyings input) : SV_Target
            {
                BurnState state;
                state.aspect = _Aspect;
                state.time = _Clock;
                state.power = _Power;
                state.pulse = _Pulse;
                state.burst = _Burst;
                state.calm = _Calm;
                state.flames = _Flames;
                state.sway = _Sway.xy;
                float2 grid = _Crop.zw;
                float2 uv = (floor(input.uv * _Crop.xy * grid) + 0.5) / (grid * _Crop.xy);
                float2 seen = saturate(uv + BurnWarp(uv, state)) * _Crop.xy;
                float3 scene = tex2Dlod(_Scene, float4((floor(seen * grid) + 0.5) / grid, 0.0, 0.0)).rgb;
                return BurnScreen(uv, state, scene, _Seen) * input.color.a;
            }
            ENDHLSL
        }
    }
}
