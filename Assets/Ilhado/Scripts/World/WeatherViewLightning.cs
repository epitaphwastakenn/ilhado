using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class WeatherView
    {
        struct Flash
        {
            public Vector3 point;
            public float start;
            public float power;
            public float seed;
        }

        struct Rumble
        {
            public Vector3 point;
            public float at;
            public float volume;
            public bool near;
        }

        sealed class Omened
        {
            public Vector3 foot;
            public float height;
            public double at;
            public GameObject spark;
        }

        const float slotSeconds = 2.7f;
        const float soundSpeed = 340f;
        const float cloudHeight = 210f;
        const float flashSeconds = 0.62f;

        readonly List<Flash> flashes = new List<Flash>(8);
        readonly List<Rumble> rumbles = new List<Rumble>(8);
        readonly List<Omened> omens = new List<Omened>(4);
        long lastSlot = long.MinValue;
        bool warmed;

        public int boltCount { get; private set; }
        public int glowCount { get; private set; }

        static float Hash(long slot, int salt)
        {
            uint h = (uint)(slot * 374761393L + salt * 668265263L);
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / 16777216f;
        }

        static float Pulse(float age, float seed)
        {
            if (age < 0f || age > flashSeconds) return 0f;
            float second = 0.09f + seed * 0.05f;
            float third = second + 0.1f + Mathf.Repeat(seed * 7.3f, 1f) * 0.09f;
            float value = Mathf.Exp(-age * 24f);
            if (age > second) value += 0.85f * Mathf.Exp(-(age - second) * 20f);
            if (age > third) value += 0.6f * Mathf.Exp(-(age - third) * 11f);
            return value * Mathf.Clamp01((flashSeconds - age) / 0.15f);
        }

        IEnumerator Warm()
        {
            const float speck = 0.002f;
            warmed = true;
            WeatherLibrary library = WeatherLibrary.instance;
            if (library == null) yield break;
            GameObject[] templates = { library.omen, library.impact, library.bolts.Length > 0 ? library.bolts[0] : null };
            for (int i = 0; i < templates.Length; i++)
            {
                if (templates[i] == null || eye == null) continue;
                Vector3 place = eye.position + eye.forward * 4f;
                GameObject sample = Pools.Spawn(templates[i], place, Quaternion.identity);
                sample.transform.localScale = Vector3.one * speck;
                Light[] lights = sample.GetComponentsInChildren<Light>(true);
                foreach (Light light in lights) light.enabled = false;
                if (sample.TryGetComponent(out LightningBolt bolt)) bolt.Strike(place + Vector3.up * speck, place, speck, 0f);
                yield return null;
                yield return null;
                foreach (Light light in lights) light.enabled = !light.TryGetComponent(out LightFlash _);
                Pools.Despawn(sample);
            }
        }

        void SenseLightning(WeatherNow now, float age, Vector3 position)
        {
            if (!warmed && now.kind == WeatherKind.Storm && system.isLive && eye != null) StartCoroutine(Warm());
            if (now.kind == WeatherKind.Storm && system.isLive && WeatherLook.thick > 0.25f)
            {
                double clock = system.clock;
                long slot = (long)(clock / slotSeconds);
                if (slot != lastSlot)
                {
                    lastSlot = slot;
                    if (Hash(slot, 1) < 0.62f * WeatherLook.thick) Distant(slot);
                }
            }
            float best = 0f;
            float total = 0f;
            float time = Time.time;
            for (int i = flashes.Count - 1; i >= 0; i--)
            {
                Flash flash = flashes[i];
                if (time - flash.start > flashSeconds)
                {
                    flashes.RemoveAt(i);
                    continue;
                }
                float value = Pulse(time - flash.start, flash.seed) * flash.power;
                total += value;
                if (value <= best) continue;
                best = value;
                WeatherLook.flashPoint = flash.point;
            }
            WeatherLook.flash = Mathf.Min(1.6f, total);
        }

        void Distant(long slot)
        {
            float angle = Hash(slot, 2) * Mathf.PI * 2f;
            var way = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
            float ring = Reach() + Mathf.Lerp(-20f, 420f, Hash(slot, 3));
            float sea = Game.terrain != null ? Game.terrain.seaLevel : 0f;
            Vector3 foot = way * ring + Vector3.up * sea;
            Vector3 top = foot + Vector3.up * (cloudHeight * 1.5f) + new Vector3(Hash(slot, 4) - 0.5f, 0f, Hash(slot, 5) - 0.5f) * 160f;
            bool ground = Hash(slot, 6) < 0.45f;
            float power = Mathf.Lerp(0.2f, 0.42f, Hash(slot, 7));
            if (ground) Cast(foot, top, 1.4f, Hash(slot, 8));
            else glowCount++;
            Ignite(ground ? foot + Vector3.up * 90f : Vector3.Lerp(foot, Vector3.zero, Hash(slot, 9) * 0.8f) + Vector3.up * cloudHeight, power, Hash(slot, 8));
        }

        void Ignite(Vector3 point, float power, float seed)
        {
            flashes.Add(new Flash { point = point, start = Time.time, power = power, seed = seed });
            if (eye == null) return;
            float distance = Vector3.Distance(point, eye.position);
            rumbles.Add(new Rumble { point = point, at = Time.time + distance / soundSpeed, volume = Mathf.Clamp(0.5f + power * 0.5f, 0.4f, 1f), near = distance < 150f });
        }

        public void Crackle(Vector3 point, float power)
        {
            Vector3 end = point + Random.onUnitSphere * Random.Range(35f, 70f);
            Cast(end, point, 1.1f, Random.value);
            Ignite(point, power, Random.value);
        }

        void Cast(Vector3 foot, Vector3 top, float power, float roll)
        {
            WeatherLibrary library = WeatherLibrary.instance;
            if (library == null || library.bolts == null || library.bolts.Length == 0) return;
            GameObject template = library.bolts[Mathf.Clamp(Mathf.FloorToInt(roll * library.bolts.Length), 0, library.bolts.Length - 1)];
            if (template == null) return;
            GameObject bolt = Pools.Spawn(template, foot, Quaternion.identity);
            if (bolt != null && bolt.TryGetComponent(out LightningBolt body)) body.Strike(top, foot, power, Mathf.Repeat(roll * 13.7f, 1f));
            boltCount++;
        }

        public void Omen(Vector3 foot, float height, double at)
        {
            WeatherLibrary library = WeatherLibrary.instance;
            var omen = new Omened { foot = foot, height = height, at = at };
            omens.Add(omen);
            if (library == null || library.omen == null || eye == null || (eye.position - foot).sqrMagnitude > 200f * 200f) return;
            omen.spark = Pools.Spawn(library.omen, foot + Vector3.up * (height * 0.8f), Quaternion.identity);
            Sfx.PlayAt(SfxId.ElectricArc, foot + Vector3.up * Mathf.Min(height, 6f), 0.9f, 0.7f, 70f);
        }

        void TickLightning()
        {
            for (int i = omens.Count - 1; i >= 0; i--)
            {
                if (system.clock < omens[i].at) continue;
                Omened omen = omens[i];
                omens.RemoveAt(i);
                if (omen.spark != null) Pools.Despawn(omen.spark);
                Hit(omen);
            }
            for (int i = rumbles.Count - 1; i >= 0; i--)
            {
                if (Time.time < rumbles[i].at) continue;
                Rumble rumble = rumbles[i];
                rumbles.RemoveAt(i);
                Sfx.PlayAt(rumble.near ? SfxId.ThunderNear : SfxId.ThunderFar, rumble.point, rumble.volume * SoundSpace.lull, Random.Range(0.92f, 1.06f));
            }
        }

        void Hit(Omened omen)
        {
            Vector3 crown = omen.foot + Vector3.up * (omen.height * 0.92f);
            Vector3 lean = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)) * 42f;
            Cast(omen.foot + Vector3.up * (omen.height * 0.72f), omen.foot + lean + Vector3.up * cloudHeight, 1f, Random.value);
            Ignite(crown + Vector3.up * 26f, 1f, Random.value);
            WeatherLibrary library = WeatherLibrary.instance;
            if (library != null && library.impact != null) Pools.DespawnAfter(Vfx.Spawn(library.impact, crown, Quaternion.identity), 5f);
            PlayerAgent player = Game.localPlayer;
            if (player == null || player.cameraRig == null) return;
            float distance = Vector3.Distance(player.transform.position, omen.foot);
            if (distance < 90f) player.cameraRig.AddShake(Mathf.Lerp(0.9f, 0.1f, distance / 90f));
        }
    }
}
