Shader "Ilhado/OrbitalGround"
{
    Properties
    {
        [HDR] _BeamColor ("Luz do feixe", Color) = (0.55, 1, 1.8, 1)
        [HDR] _AimColor ("Mira", Color) = (2.6, 0.22, 0.12, 1)
        _Char ("Vidro queimado", Color) = (0.022, 0.02, 0.024, 1)
        _Circle ("Centro e raio da malha", Vector) = (0, 0, 0, 46)
        _Pool ("Raio, calor, borda, fervura", Vector) = (0, 0, 6, 1)
        _Crack ("Alcance, calor", Vector) = (0, 0, 0, 0)
        _Beam ("Ponto, raio, forca", Vector) = (0, 0, 5, 0)
        _Wave ("Raio, largura, forca", Vector) = (0, 4, 0, 0)
        _Aim ("Avanco, presenca, raio", Vector) = (0, 0, 10, 0)
        _Sea ("Nivel do mar", Float) = -1000
        _Seed ("Semente", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-70" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Offset -2, -2
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "FxLit.hlsl"
            #include "Orbital.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BeamColor;
                float4 _AimColor;
                float4 _Char;
                float4 _Circle;
                float4 _Pool;
                float4 _Crack;
                float4 _Beam;
                float4 _Wave;
                float4 _Aim;
                float _Sea;
                float _Seed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.uv = v.uv;
                return o;
            }

            float Line(float distance, float width, float blur)
            {
                return 1.0 - smoothstep(width - blur, width + blur, abs(distance));
            }

            float Split(float2 p, float lanes, float reach, float width, float salt)
            {
                float r = max(0.05, length(p));
                float lane = atan2(p.y, p.x) * 0.15915494 * lanes;
                float id = floor(lane);
                id -= lanes * floor(id / lanes);
                float dice = FxHash(float2(id + salt, _Seed));
                float luck = FxHash(float2(id * 1.7 + salt, _Seed + 5.0));
                float off = abs(frac(lane) - 0.5 - (dice - 0.5) * 0.55) / lanes * 6.2831853 * r;
                float seat = _Pool.x * 0.8;
                float wide = width * saturate(1.0 - (r - seat) / max(0.1, (reach - seat) * (0.3 + 0.7 * luck)));
                return smoothstep(wide, wide * 0.2, off) * step(0.012, wide);
            }

            float Reticle(float2 p, float r, float eye)
            {
                float size = _Aim.z;
                float blur = max(fwidth(r) * 0.8, 0.02);
                float thin = max(0.11, eye * 0.0028);
                float grow = _Aim.x;
                float turn = atan2(p.y, p.x) * 0.15915494;
                float spin = _Time.y * 0.12 + grow * grow * 1.4;
                float outer = Line(r - size, thin * 1.7, blur);
                float dash = step(0.36, frac((turn + spin) * 12.0));
                float middle = Line(r - size * 0.84, thin, blur) * dash;
                float close = lerp(size * 0.7, size * 0.12, smoothstep(0.0, 0.94, grow));
                float inner = Line(r - close, thin * 1.4, blur) * step(0.18, abs(frac((turn - spin * 1.3) * 3.0) - 0.5) * 2.0);
                float spoke = abs(frac((turn - spin * 1.3) * 3.0) - 0.5) / 3.0 * 6.2831853 * r;
                float arrow = r - close - thin * 5.0;
                float chevron = step(0.0, arrow) * step(arrow, size * 0.16) * Line(spoke - max(0.0, arrow) * 0.55, thin * 1.2, blur);
                float bead = 1.0 - smoothstep(thin * 2.0, thin * 2.0 + blur * 2.0, r);
                return saturate(max(max(outer, middle * 0.75), max(max(inner, chevron), bead)));
            }

            half4 Frag(Varyings i) : SV_Target
            {
                clip(0.5 - i.uv.x);
                float2 world = i.positionWS.xz;
                float2 p = world - _Circle.xz;
                float r = length(p);
                float size = _Circle.w;
                clip(size - r);
                float eye = i.positionCS.w;
                float time = _Time.y;
                float rim = 1.0 - smoothstep(size * 0.72, size, r);
                float rough = FxFractal(world * 0.42 + _Seed);
                float fine = FxNoise(world * 2.3 + 11.0);
                float3 glow = 0.0;
                float cover = 0.0;
                float molten = 0.0;
                float3 albedo = _Char.rgb * (0.7 + 0.8 * fine);
                float3 normal = normalize(cross(ddy(i.positionWS), ddx(i.positionWS)));

                UNITY_BRANCH
                if (_Pool.x > 0.02)
                {
                    float body = _Pool.x - r + (rough - 0.5) * 4.2 + (fine - 0.5) * 1.1;
                    float dry = smoothstep(_Sea + 0.06, _Sea + 0.3, i.positionWS.y);
                    float melt = smoothstep(0.0, 0.7, body) * dry;
                    float burnt = smoothstep(-_Pool.z, 0.2, body + (fine - 0.5) * 2.2) * dry;
                    float2 flow = float2(FxNoise(world * 0.31 + time * 0.16), FxNoise(world * 0.31 + 40.0 - time * 0.13)) * 2.1;
                    float2 cells = OrbitalCells(world * 0.62 + flow * _Pool.w * 0.5, time * 0.55 * _Pool.w);
                    float plate = smoothstep(0.03, 0.34, cells.y - cells.x);
                    float boil = FxNoise(world * 1.3 + float2(time * 1.7, -time * 1.3)) * 0.6 + FxNoise(world * 3.1 - float2(time * 2.9, time * 2.1)) * 0.4;
                    float heat = _Pool.y;
                    float seam = heat * 0.52 + heat * heat * 0.42;
                    float slab = heat * heat * (0.42 + 0.72 * boil * _Pool.w) * (1.15 - 0.55 * smoothstep(0.0, 0.8, cells.x));
                    float value = lerp(seam, slab, plate) * melt;
                    glow += FxHeat(value) * step(0.012, value);
                    molten = melt * saturate(heat * 1.6);
                    float lip = smoothstep(0.55, 0.0, abs(body)) * heat * heat * dry;
                    glow += FxHeat(lip * 0.42) * step(0.02, lip);
                    cover = burnt * 0.97;
                    float2 bent = p + (float2(FxNoise(world * 0.33 + 3.0), FxNoise(world * 0.33 + 57.0)) - 0.5) * 3.6 + (float2(FxNoise(world * 1.5 + 21.0), FxNoise(world * 1.5 + 83.0)) - 0.5) * 0.75;
                    float split = max(Split(bent, 11.0, _Crack.x, 0.5, 1.0), Split(bent, 23.0, _Crack.x * 0.72, 0.28, 60.0));
                    float burnRim = max(Split(bent, 11.0, _Crack.x * 1.04, 1.35, 1.0), Split(bent, 23.0, _Crack.x * 0.76, 0.8, 60.0));
                    float pulse = 0.66 + 0.34 * sin(r * 0.8 - time * 4.0);
                    split *= dry;
                    burnRim *= dry;
                    float vein = split * _Crack.y * pulse * (1.0 - melt);
                    glow += FxHeat(vein * 0.7) * step(0.02, vein);
                    cover = max(cover, burnRim * _Crack.z * 0.8 * (1.0 - melt));
                }

                float2 toward = world - _Beam.xy;
                float away = length(toward);
                float shine = _Beam.w / (1.0 + away * away / (_Beam.z * _Beam.z));
                float hoop = frac(away * 0.095 - time * 2.4);
                hoop = pow(hoop, 9.0) * exp(-away / 8.5) * _Beam.w;
                hoop *= smoothstep(0.2, 0.75, rough);
                glow += _BeamColor.rgb * (shine * (0.7 + 0.5 * fine) * (1.0 - 0.82 * molten) + hoop * 0.7) * rim;
                float wave = (r - _Wave.x + (rough - 0.5) * 3.0) / max(0.1, _Wave.y);
                wave = exp(-wave * wave) * _Wave.z * rim;
                glow += _BeamColor.rgb * wave;

                float aim = 0.0;
                UNITY_BRANCH
                if (_Aim.y > 0.001 && r < _Aim.z * 1.2)
                {
                    aim = Reticle(p, r, eye) * _Aim.y;
                    aim = max(aim, _Aim.y * 0.1 * step(r, _Aim.z) * (0.6 + 0.4 * _Aim.x));
                    glow += _AimColor.rgb * aim;
                    cover = max(cover, aim * 0.5);
                }
                float total = saturate(cover * rim);
                clip(max(total, dot(glow, 0.33)) - 0.004);
                half3 color = FxLit(i.positionWS, half3(normal.y < 0.0 ? -normal : normal), half3(albedo), i.positionCS) * half(total);
                return FxFog(color, half(total), half3(glow), eye);
            }
            ENDHLSL
        }
    }
}
