Shader "Ilhado/WellSky"
{
    Properties
    {
        [NoScaleOffset] _Clouds ("Massa e detalhe das nuvens", 3D) = "" {}
        _Deep ("Mar no fundo", Color) = (0.13, 0.31, 0.52, 1)
        _Shallow ("Mar ao longe", Color) = (0.35, 0.58, 0.81, 1)
        _Haze ("Ar ao longe", Color) = (0.67, 0.81, 0.97, 1)
        _Sunlit ("Luz do sol", Color) = (1, 0.935, 0.835, 1)
        _Shade ("Sombra da nuvem", Color) = (0.635, 0.75, 0.925, 1)
        _Sun ("Direcao do sol", Vector) = (0.32, 0.52, -0.8, 0)
        _Radius ("Raio do vidro", Float) = 4.7
        _Bright ("Brilho", Range(0, 4)) = 1.02
        _Cover ("Quantidade de nuvem", Range(-1, 1)) = -0.31
        _Drops ("Aneis das gotas", Range(0, 1)) = 0.6
        _Break ("Rachadura no centro", Vector) = (0.22, -0.16, 0.68, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #include "FxCommon.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _Deep;
            float4 _Shallow;
            float4 _Haze;
            float4 _Sunlit;
            float4 _Shade;
            float4 _Sun;
            float4 _Break;
            float _Radius;
            float _Bright;
            float _Cover;
            float _Drops;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            float3 middleWS : TEXCOORD1;
        };

        Varyings Vert(Attributes v)
        {
            Varyings o;
            o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.middleWS = TransformObjectToWorld(float3(0.0, 0.0, 0.0));
            return o;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE3D(_Clouds);
            SAMPLER(sampler_Clouds);

            float _WellSteps;
            #define SKY_TOP 20.0
            #define SKY_THICK 62.0
            #define SKY_SCALE 0.0077
            #define SKY_SIGMA 0.5
            #define SKY_DETAIL 0.5

            float Mass(float3 q)
            {
                return SAMPLE_TEXTURE3D_LOD(_Clouds, sampler_Clouds, q, 0).r;
            }

            float Fine(float3 q, float lod)
            {
                return SAMPLE_TEXTURE3D_LOD(_Clouds, sampler_Clouds, q, lod).g;
            }

            float Thick(float3 p, float distant, bool fine)
            {
                float h = (p.y - SKY_TOP) / SKY_THICK;
                if (h <= 0.0 || h >= 1.0) return 0.0;
                float time = _Time.y;
                float3 q = p * SKY_SCALE + float3(time * 0.0034, 0.0, time * 0.0015);
                float wide = Mass(float3(q.x * 0.37 + 0.31, 0.37, q.z * 0.37 + 0.11));
                float value = 2.2 * (wide - 0.74) + 0.30 + _Cover + 0.62 * sqrt(h) - 0.62 * smoothstep(0.86, 1.0, h) - 0.72;
                if (value < -0.75) return 0.0;
                value += (Mass(q * float3(1.0, 0.9, 1.0)) - 0.74) * 1.9;
                if (fine && value > -0.34)
                {
                    float lod = distant * 2.0;
                    float puff = (Fine(q * 3.7 - float3(0.0, time * 0.004, 0.0), lod) - 0.476) * 0.8 + (Fine(q * 9.1 + 0.3, lod) - 0.476) * 0.25;
                    value += SKY_DETAIL * puff * (1.0 - distant);
                }
                return saturate((value - 0.025) * 5.0);
            }

            float Flock(float2 p, float low, float wide)
            {
                float3 q = float3(p.x, 0.21, p.y);
                float value = (Mass(q) - 0.74) * 1.25 + (Fine(q * 2.6, 0.0) - 0.48) * 0.55 + (Fine(q * 6.1 + 0.2, 0.0) - 0.48) * 0.22 + (Mass(q * 0.21 + 0.4) - 0.74) * 1.3;
                return smoothstep(low, low + wide, value);
            }

            float2 Ripple(float2 p)
            {
                float2 push = 0.0;
                for (int i = 0; i < 2; i++)
                {
                    float2 q = p * (0.8 + 0.5 * i) + 13.7 * i;
                    float2 cell = floor(q);
                    float seed = FxHash(cell + 3.1);
                    float clock = _Time.y * (0.24 + 0.16 * seed) + seed * 9.0;
                    float2 spot = 0.3 + 0.4 * float2(FxHash(cell + floor(clock) * 1.7), FxHash(cell.yx + floor(clock) * 2.3));
                    float2 way = q - cell - spot;
                    float range = length(way);
                    float age = frac(clock);
                    float ring = sin((range - age * 0.3) * 70.0) * smoothstep(0.06, 0.0, abs(range - age * 0.3)) * (1.0 - age) * (1.0 - age);
                    push += way / max(range, 0.01) * ring;
                }
                return push;
            }

            float Broken(float value, float seed)
            {
                float cell = floor(value);
                return lerp(FxHash(float2(cell, seed)), FxHash(float2(cell + 1.0, seed)), value - cell);
            }

            float RayCenter(float ray)
            {
                return ray + 0.25 + 0.5 * FxHash(float2(ray - 9.0 * floor(ray / 9.0), 4.7));
            }

            float Crack(float2 p, float width)
            {
                float2 way = p - _Break.xy;
                float range = length(way);
                float rim = _Break.z - length(p);
                if (rim <= 0.0 || range < 0.0001) return 0.0;
                const float unit = TWO_PI / 9.0;
                float turn = atan2(way.y, way.x) / unit;
                float cell = floor(turn);
                float best = 1.0;
                for (int k = -1; k <= 1; k++)
                {
                    float ray = cell + k;
                    float id = ray - 9.0 * floor(ray / 9.0);
                    float seed = FxHash(float2(id, 2.9));
                    float from = RayCenter(ray);
                    float span = max(0.1, RayCenter(ray + 1.0) - from);
                    float side = (turn - from) * unit * range;
                    float bend = (Broken(range * 7.0 + id * 5.3, id) - 0.5) * 0.11 * saturate(range * 6.0);
                    float reach = 0.22 + 1.1 * FxHash(float2(id, 9.1));
                    best = min(best, abs(side + bend) + smoothstep(reach - 0.06, reach, range) * 0.05);
                    float share = (turn - from) / span;
                    if (share <= 0.0 || share >= 1.0) continue;
                    float middle = span * unit * 0.5;
                    float chord = range * cos((share - 0.5) * 2.0 * middle) / max(0.1, cos(middle));
                    for (int j = 0; j < 2; j++)
                    {
                        float arc = 0.09 + 0.13 * j + 0.12 * seed;
                        if (FxHash(float2(id, 1.3 + j)) > 0.35 && arc < reach) best = min(best, abs(chord - arc * (0.9 + 0.2 * share)));
                    }
                }
                float cut = 1.0 - smoothstep(width * 0.4, width * 1.6, best);
                float crush = (1.0 - smoothstep(0.015, 0.055, range)) * (0.4 + 0.6 * FxNoise(way * 90.0));
                return saturate(max(cut * smoothstep(0.0, 0.03, rim), crush));
            }

            float Scratch(float2 p, float width)
            {
                float sum = 0.0;
                for (int i = 0; i < 2; i++)
                {
                    float2 q = p * (0.7 + 0.35 * i) + float2(7.3, 3.1) * i;
                    float2 cell = floor(q);
                    float kept = FxHash(cell + float2(1.0, 5.0));
                    if (kept < 0.45) continue;
                    float turn = FxHash(cell + float2(0.5, 0.0)) * PI;
                    float2 f = q - cell - 0.5 + (float2(FxHash(cell + float2(0.0, 9.0)), FxHash(cell + float2(9.0, 0.0))) - 0.5) * 0.4;
                    float along = f.x * cos(turn) + f.y * sin(turn);
                    float across = f.y * cos(turn) - f.x * sin(turn) + along * along * 0.12;
                    float reach = 0.08 + 0.26 * FxHash(cell + float2(4.0, 2.0));
                    float mark = (1.0 - smoothstep(width * 0.3, width * 0.9, abs(across))) * (1.0 - smoothstep(reach * 0.4, reach, abs(along)));
                    if (kept > 0.7) mark = max(mark, 0.6 * (1.0 - smoothstep(width * 0.3, width * 0.9, abs(across - 0.018))) * (1.0 - smoothstep(reach * 0.2, reach * 0.7, abs(along + 0.04))));
                    sum = max(sum, mark);
                }
                return sum;
            }

            float3 Below(float3 from, float3 ray)
            {
                int steps = _WellSteps < 1.0 ? 38 : (int)_WellSteps;
                bool rich = steps > 30;
                float time = _Time.y;
                float3 sun = normalize(float3(_Sun.x, -_Sun.y, _Sun.z));
                float high = ray.y;
                float slope = max(high, 0.19);
                float level = 1.0 - smoothstep(0.1, 0.75, high);

                float3 mirror = float3(ray.x, -ray.y, ray.z);
                float glint = saturate(dot(mirror, sun));
                float2 floor_ = from.xz + ray.xz * (900.0 / slope);
                float waves = Fine(float3(floor_.x / 160.0 + time * 0.004, time * 0.01, floor_.y / 160.0), 0.0) * 0.5 + Fine(float3(floor_.x / 61.0, time * 0.02, floor_.y / 61.0 + time * 0.005), 0.0) * 0.5;
                float spark = smoothstep(0.42, 0.85, waves);
                float3 color = lerp(_Deep.rgb, _Shallow.rgb, level) + float3(1.0, 0.78, 0.48) * (pow(glint, 10.0) * 0.16 + pow(glint, 40.0) * (0.3 + 6.0 * spark * spark));

                float2 far = (from.xz + ray.xz * (640.0 / slope)) / 340.0 + float2(time * 0.0012, 0.0);
                float2 lee = -sun.xz;
                color *= 1.0 - 0.55 * Flock(far + lee * 0.075, 0.10, 0.30);
                float flock = Flock(far, 0.08, 0.30);
                if (flock > 0.002)
                {
                    float bright = 0.75;
                    if (steps > 20) bright = saturate(0.62 + (Flock(far + lee * 0.016, 0.02, 0.5) - Flock(far - lee * 0.016, 0.02, 0.5)) * 2.6);
                    color = lerp(color, lerp(_Shade.rgb * 0.92, float3(1.02, 0.95, 0.84), bright), flock * 0.94);
                }
                float air = 900.0 / slope / 3600.0;
                color = lerp(color, _Haze.rgb, min(0.93, 1.0 - exp(-air * sqrt(air))));

                float facing = dot(ray, sun);
                float ahead = 0.64 / pow(max(0.05, 1.36 - 1.2 * facing), 1.5);
                float back = 0.96 / pow(max(0.05, 1.04 + 0.4 * facing), 1.5);
                float phase = (ahead + back) * 0.125;
                float3 sunlight = _Sunlit.rgb * ((0.62 + phase * 1.6) * 0.9);
                float stride = SKY_THICK / slope / steps;
                float before = SKY_TOP / slope;
                float last = 0.0;
                float clear = 1.0;
                float3 cloud = 0.0;
                for (int k = 0; k < steps; k++)
                {
                    float at = before + stride;
                    float distant = smoothstep(70.0, 300.0, at) * 0.85;
                    float thick = Thick(from + ray * at, distant, true);
                    if (thick > 0.002 || last > 0.002)
                    {
                        float start = before;
                        float share = (thick + last) * 0.5;
                        float where = before + stride * 0.5;
                        if (last <= 0.002)
                        {
                            float low = before;
                            float top = at;
                            for (int n = 0; n < (rich ? 4 : 3); n++)
                            {
                                float middle = (low + top) * 0.5;
                                if (Thick(from + ray * middle, distant, true) > 0.002) top = middle;
                                else low = middle;
                            }
                            start = top;
                            share = thick * 0.6;
                            where = top + min((at - top) * 0.5, 0.8);
                        }
                        float3 p = from + ray * where;
                        float load = Thick(p + sun * 14.0, distant, false) * (steps > 20 ? 9.0 : 16.0);
                        if (steps > 20) load += Thick(p + sun * 28.0, distant, false) * 14.0;
                        load += rich ? Thick(p + sun * 2.0, distant, true) * 3.0 + Thick(p + sun * 6.0, distant, true) * 5.0 : Thick(p + sun * 4.0, distant, true) * 8.0;
                        load *= SKY_SIGMA;
                        float beam = exp(-load * 0.78) * 0.95 + exp(-load * 0.11) * 0.24;
                        float h = saturate((p.y - SKY_TOP) / SKY_THICK);
                        float3 body = lerp(_Shade.rgb, float3(0.1, 0.2, 0.46), pow(h, 0.7)) * 0.62 + sunlight * beam;
                        float veil = where / 600.0;
                        body = lerp(body, _Haze.rgb, 1.0 - exp(-veil * sqrt(veil)));
                        float cover = 1.0 - exp(-share * SKY_SIGMA * max(at - start, 0.0));
                        cloud += body * (cover * clear);
                        clear *= 1.0 - cover;
                        if (clear < 0.02) break;
                    }
                    last = thick;
                    before = at;
                }
                color = color * clear + cloud;

                float3 mist = float3(from.x + ray.x * (8.0 / slope) + time * 0.5, 5.0, from.z + ray.z * (8.0 / slope) + time * 0.18) / 34.0;
                float wisp = smoothstep(0.62, 0.95, Mass(mist) * 0.7 + Mass(mist * 2.7) * 0.3) * smoothstep(0.12, 0.4, high);
                return lerp(color, float3(0.82, 0.9, 1.0), wisp * 0.15);
            }

            float4 Frag(Varyings i) : SV_Target
            {
                float3 flat = i.positionWS - i.middleWS;
                float3 way = i.positionWS - _WorldSpaceCameraPos;
                float range = max(length(way), 0.01);
                float3 look = way / range;
                float facing = saturate(-look.y);
                float width = max(0.0035, range * 0.0011);
                float2 ripple = Ripple(flat.xz) * _Drops;
                float crack = Crack(flat.xz, width);
                float3 ray = look + float3(ripple.x + crack * 0.7, 0.0, ripple.y - crack * 0.5) * 0.05;
                ray = normalize(float3(ray.x, max(-ray.y, 0.05), ray.z));
                float3 color = Below(float3(flat.x, 0.0, flat.z), ray);

                float gleam = 0.02 + 0.98 * pow(saturate(1.0 - facing), 5.0);
                float2 toward = look.xz / max(length(look.xz), 0.001);
                float along = dot(flat.xz, toward);
                float hit = -along + sqrt(max(0.0, along * along + 39.7 - dot(flat.xz, flat.xz)));
                float2 wall = flat.xz + toward * hit;
                float ribs = abs(frac(atan2(wall.x, wall.y) * (12.0 / TWO_PI)) - 0.5);
                float3 dome = lerp(float3(0.10, 0.15, 0.21), float3(0.32, 0.42, 0.54), smoothstep(0.075, 0.045, ribs));
                color = lerp(color, dome, gleam * 0.7);

                float edge = length(flat.xz);
                float scratch = Scratch(flat.xz, width * 1.4);
                color += float3(0.85, 0.93, 1.0) * (scratch * 0.13 + saturate(dot(ripple, float2(0.7, 0.7))) * 0.3);
                color = lerp(color, float3(1.25, 1.35, 1.45), crack * 0.62);
                float smear = FxFractal(flat.xz * float2(0.9, 3.7) + 21.0);
                color = lerp(color, float3(0.62, 0.72, 0.84), smoothstep(0.6, 0.95, smear) * 0.09);
                color *= 0.62 + 0.38 * smoothstep(_Radius, _Radius - 0.5, edge);
                return float4(clamp(color * _Bright, 0.0, 4.0), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Depth

            half Depth(Varyings i) : SV_Target
            {
                return i.positionCS.z;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Normals

            half4 Normals(Varyings i) : SV_Target
            {
                return half4(0.0, 1.0, 0.0, 0.0);
            }
            ENDHLSL
        }
    }
}
