using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public sealed partial class CavernLume
    {
        struct Lamp
        {
            public Light light;
            public LampShade shade;
            public int halo;
            public float share;
        }

        const int lampCount = 6;
        const int mothLimit = 32;
        const float lampReach = 34f;
        const float mothReach = 38f;
        const float seekInterval = 0.4f;

        static readonly int mothsId = Shader.PropertyToID("_Moths");
        static readonly int mothLooksId = Shader.PropertyToID("_MothLooks");

        public int moteCount = 420;
        public float lampPower = 2.3f;

        readonly Lamp[] lamps = new Lamp[lampCount];
        readonly int[] nearest = new int[lampCount];
        readonly float[] scores = new float[lampCount];
        readonly Vector4[] moths = new Vector4[mothLimit];
        readonly Vector4[] mothLooks = new Vector4[mothLimit];
        MaterialPropertyBlock mothBlock;
        float seekTimer;
        int mothCount;

        void Glimmer()
        {
            Camera view = Game.pixels != null ? Game.pixels.sourceCamera : null;
            if (view == null || library == null) return;
            Vector3 eye = view.transform.position;
            seekTimer -= Time.deltaTime;
            if (seekTimer <= 0f)
            {
                seekTimer = seekInterval;
                Seek(eye);
                Attend(eye);
            }
            LightLamps(eye);
            DrawMotes(eye);
            DrawMoths(eye);
            Brush();
        }

        void Seek(Vector3 eye)
        {
            for (int i = 0; i < lampCount; i++)
            {
                nearest[i] = -1;
                scores[i] = 0f;
            }
            int found = 0;
            for (int b = 0; b < bright.Count; b++)
            {
                int p = bright[b];
                Pool pool = pools[p];
                if (pool.gone) continue;
                float dx = pool.position.x - eye.x;
                float dz = pool.position.z - eye.z;
                float flat = dx * dx + dz * dz;
                float limit = Mathf.Max(lampReach, mothReach) + pool.radius;
                if (flat > limit * limit) continue;
                for (int h = pool.firstHalo; h < pool.firstHalo + pool.haloCount; h++)
                {
                    Halo halo = halos[h];
                    float away = (halo.position - eye).magnitude;
                    if (halo.radius > 0.45f && away < lampReach + halo.radius)
                    {
                        float score = halo.power * Mathf.Min(halo.radius, 4f) / (4f + away);
                        for (int i = 0; i < lampCount; i++)
                        {
                            if (score <= scores[i]) continue;
                            for (int k = lampCount - 1; k > i; k--)
                            {
                                scores[k] = scores[k - 1];
                                nearest[k] = nearest[k - 1];
                            }
                            scores[i] = score;
                            nearest[i] = h;
                            break;
                        }
                    }
                    if (found >= mothLimit || halo.radius < 0.5f || away > mothReach) continue;
                    int wanted = 1 + (h * 7 + p) % 3;
                    for (int m = 0; m < wanted && found < mothLimit; m++)
                    {
                        float seed = (h * 0.6180340f + m * 0.37f) % 1f;
                        moths[found] = new Vector4(halo.position.x, halo.position.y - halo.radius * 0.25f, halo.position.z, Mathf.Clamp(halo.radius * 0.8f, 0.7f, 3.2f));
                        mothLooks[found] = new Vector4(seed, Mathf.Clamp01((mothReach - away) / 8f), halo.tone, 0f);
                        found++;
                    }
                }
            }
            mothCount = found;
        }

        void LightLamps(Vector3 eye)
        {
            float night = Game.dayNight != null ? Game.dayNight.nightBlend : 0f;
            float gain = lampPower * Mathf.Lerp(0.6f, 1f, night) * (Game.dayNight != null ? 1f - Game.dayNight.indoor : 1f);
            float step = Time.deltaTime * 1.8f;
            for (int i = 0; i < lampCount; i++)
            {
                Lamp lamp = lamps[i];
                if (lamp.light == null)
                {
                    var holder = new GameObject("Lume " + i);
                    holder.transform.SetParent(transform, false);
                    lamp.light = holder.AddComponent<Light>();
                    lamp.light.type = LightType.Point;
                    lamp.light.shadows = LightShadows.None;
                    lamp.light.enabled = false;
                    lamp.shade = LampShade.Of(lamp.light);
                    lamp.shade.wild = true;
                    lamp.shade.enabled = false;
                    lamp.halo = -1;
                }
                bool wanted = false;
                for (int k = 0; k < lampCount && !wanted; k++) wanted = nearest[k] >= 0 && nearest[k] == lamp.halo;
                lamp.share = Mathf.MoveTowards(lamp.share, wanted ? 1f : 0f, step);
                if (!wanted && lamp.share <= 0f) lamp.halo = Unlit();
                float power = 0f;
                if (lamp.halo >= 0)
                {
                    Halo halo = halos[lamp.halo];
                    float away = (halo.position - eye).magnitude;
                    lamp.light.transform.position = halo.position;
                    lamp.light.color = Palette.ColorOf(tones[halo.tone]);
                    power = halo.power * gain * lamp.share * Mathf.Clamp01((lampReach + halo.radius - away) / 9f);
                    lamp.shade.Shine(power, Mathf.Clamp(halo.radius * 2.6f, 4.5f, 15f));
                }
                bool on = power > 0.01f;
                if (lamp.light.enabled != on) lamp.light.enabled = lamp.shade.enabled = on;
                lamps[i] = lamp;
            }
        }

        int Unlit()
        {
            for (int k = 0; k < lampCount; k++)
            {
                if (nearest[k] < 0) continue;
                bool taken = false;
                for (int i = 0; i < lampCount && !taken; i++) taken = lamps[i].light != null && lamps[i].halo == nearest[k];
                if (!taken) return nearest[k];
            }
            return -1;
        }

        void DrawMotes(Vector3 eye)
        {
            if (library.mote == null || library.quad == null) return;
            int count = Mathf.RoundToInt(moteCount * GraphicsOptions.effectScale);
            var look = new RenderParams(library.mote) { layer = Layers.world, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false, lightProbeUsage = LightProbeUsage.Off, worldBounds = new Bounds(eye, new Vector3(60f, 60f, 60f)) };
            Graphics.RenderMeshPrimitives(look, library.quad, 0, count);
        }

        void DrawMoths(Vector3 eye)
        {
            if (mothCount == 0 || library.moth == null || library.mothWings == null) return;
            if (mothBlock == null) mothBlock = new MaterialPropertyBlock();
            mothBlock.SetVectorArray(mothsId, moths);
            mothBlock.SetVectorArray(mothLooksId, mothLooks);
            var look = new RenderParams(library.moth) { layer = Layers.world, matProps = mothBlock, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false, lightProbeUsage = LightProbeUsage.Off, worldBounds = new Bounds(eye, new Vector3(100f, 60f, 100f)) };
            Graphics.RenderMeshPrimitives(look, library.mothWings, 0, mothCount);
        }
    }
}
