Shader "Ilhado/PieceWater"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-110" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "PieceWater"
            Tags { "LightMode" = "UniversalForward" }
            Blend Off
            ZWrite On
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex PieceVertex
            #pragma fragment PieceFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "WaterUnity.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings PieceVertex(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                return output;
            }

            float4 PieceFragment(Varyings input) : SV_Target
            {
                float3 position = input.positionWS;
                float3 toEye = _WorldSpaceCameraPos.xyz - position;
                float dist = max(length(toEye), 0.001);
                float3 view = toEye / dist;
                float2 uv = GetNormalizedScreenSpaceUV(input.positionCS);
                float3 up = normalize(input.normalWS);
                float fall = smoothstep(0.35, 0.8, 1.0 - abs(up.y));
                float3 side = normalize(cross(float3(0.0, 1.0, 0.0), up) + float3(1e-4, 0.0, 0.0));
                float3 down = normalize(cross(up, side));
                float along = dot(position, side);
                float2 flat = position.xz * 6.0;
                float2 sheet = float2(along * 5.0, position.y * 1.2 + _SeaClock.y * 2.6);
                float sparkle;
                float2 ripple = SeaRipples(lerp(flat, sheet, fall), lerp(0.42, 0.75, fall), sparkle);
                float churn;
                ripple += SeaRingSlope(position.xz, churn) * (1.0 - fall);
                float3 level = normalize(float3(-ripple.x, 1.0, -ripple.y));
                float3 drop = normalize(up + side * ripple.x + down * ripple.y);
                float3 normal = normalize(lerp(level, drop, fall));

                float raw = EnvRawDepth(uv);
                float3 floorPoint = EnvPosition(uv, raw);
                float path = max(distance(floorPoint, _WorldSpaceCameraPos.xyz) - dist, 0.0);
                float below = max(dot(position - floorPoint, up), 0.0);
                float2 bend = EnvViewDirection(float3(normal.x, 0.0, normal.z)).xy * (0.05 * saturate(path * 3.0) / (1.0 + dist * 0.06));
                float2 bentUv = clamp(uv + bend, 0.002, 0.998);
                float3 bentPoint = EnvPosition(bentUv, EnvRawDepth(bentUv));
                if (distance(bentPoint, _WorldSpaceCameraPos.xyz) - dist <= 0.0) bentUv = uv;

                float shadow = EnvShadow(position);
                float3 lampSoft, lampSpark;
                EnvLamps(position, normal, view, uv, 120.0, lampSoft, lampSpark);
                float3 light = SeaLight(shadow) + lampSoft * 0.4;
                float3 scene = EnvColor(bentUv);
                bool hollow = _CavernAir.x > 0.5;
                float deep = below * 3.5 + fall * 0.8;
                float thick = path * 3.0 + fall * 0.9;
                float3 water = scene * SeaTransmit(thick * 0.55, deep) + (hollow ? CavernDepths(position, deep, thick, _SeaFreshDeep.rgb * light, _SeaFreshShallow.rgb * light) : SeaScatter(deep, thick, light, 1.0));

                float facing = saturate(dot(normal, view));
                float fresnel = hollow ? min(0.03 + 0.97 * pow(1.0 - facing, 4.2), 0.86) : min(0.02 + 0.98 * pow(1.0 - facing, 5.0), _SeaLook.z);
                float3 ray = reflect(-view, normal);
                ray.y = abs(ray.y) + 0.01;
                ray = normalize(ray);
                float3 mirrored = hollow ? CavernMirror(position, ray, 2.5) : SkyMirror(ray, _SeaSunDirection.xyz);
                float3 color = lerp(water, mirrored, fresnel * (1.0 - fall * 0.5));
                color += lampSpark * 1.4;

                float froth = fall * saturate(sparkle * 1.5 - 0.35) + (1.0 - fall) * saturate(sparkle * 2.0 - 1.45) * 0.4 + churn * 0.55 * (1.0 - fall);
                color = lerp(color, (_SeaFreshShallow.rgb * 1.4 + 0.22) * light, saturate(froth) * 0.6);
                float film = lerp(smoothstep(0.0, 0.02, below), 1.0, fall);
                color = lerp(EnvColor(uv), color, film);

                [branch] if (hollow)
                {
                    float4 air = CavernBreath(_WorldSpaceCameraPos, -view, dist, position);
                    color = color * air.a + air.rgb;
                }
                color = BlendDistanceFog(color, input.positionCS);
                return float4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
