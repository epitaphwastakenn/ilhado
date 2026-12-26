using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [DefaultExecutionOrder(-100)]
    [NoAutoStaticsCleanup]
    [DisallowMultipleComponent]
    public class DeadzoneAtmosphere : MonoBehaviour
    {
        [Serializable]
        public struct Lamp
        {
            public Light light;
            public LampShade shade;
            public float intensity;
            public float flicker;
            public float speed;
        }

        static readonly int skyTintId = Shader.PropertyToID("_SkyTint");
        static readonly int skyExposureId = Shader.PropertyToID("_Exposure");
        static readonly int skyGroundId = Shader.PropertyToID("_GroundColor");
        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static readonly int powerId = Shader.PropertyToID("_Power");

        public Biome biome;
        public Volume volume;
        public Volume sickness;
        public ParticleSystem motes;
        public ParticleSystem fog;
        public Lamp[] lamps = new Lamp[0];
        public Renderer[] pulses = new Renderer[0];
        public Renderer[] beams = new Renderer[0];
        public Renderer[] details = new Renderer[0];
        public float detailRange = 230f;
        public Color fogColor = new Color(0.46f, 0.52f, 0.3f);
        public Color lightTint = new Color(0.8f, 0.88f, 0.66f);
        public float fogDensity = 0.026f;
        public float caveDensity = 0.034f;
        public float haloReach = 34f;
        public float lampRange = 70f;
        public float clusterRange = 100f;
        public float clearRange = 330f;

        float nightHaze = 0.17f;
        float nightAmbient = 0.15f;
        float nightLamps = 3f;
        static readonly Color closedLight = new Color(0.075f, 0.081f, 0.093f);
        static readonly Color skyBelow = new Color(0.76f, 0.88f, 1f);
        static readonly Color skyAround = new Color(0.26f, 0.33f, 0.42f);
        static readonly Color skyAbove = new Color(0.035f, 0.05f, 0.08f);
        const float wellReach = 9f;
        readonly List<Renderer> wells = new List<Renderer>();
        bool wellSeen = true;
        DeadzoneSet main;
        float serene;
        float presence;
        float clickTimer;
        float sirenTimer = 40f;
        bool masked;
        SoundLoop drone;
        float droneLevel = 1f;
        const float hushSeconds = 0.2f;
        float hushTimer;
        bool hushed;
        SoundLoop breath;
        SoundLoop gasp;
        float strain;
        float[] shelter = new float[0];
        bool detailed = true;
        MaterialPropertyBlock block;

        sealed class Cluster
        {
            public Vector3 center;
            public float reach;
            public bool yard;
            public bool small;
            public Renderer[] skins;
            public bool shown = true;
        }

        sealed class Chamber
        {
            public DeadzoneSet.Area area;
            public Transform place;
            public bool shown = true;
            public bool furnished = true;
        }

        sealed class Hum
        {
            public SfxId sound;
            public Vector3 point;
            public Transform place;
            public float reach;
            public float volume;
            public int room;
            public float gap;
            public bool picked;
            public SoundLoop loop;
        }

        const int voiceLimit = 5;
        const float voiceStorey = 2.2f;
        const float voiceHold = 1.5f;
        const float voiceSeconds = 0.25f;

        readonly List<Hum> hums = new List<Hum>();
        float voiceTimer;

        public int humCount => hums.Count;
        public int voiceCount { get; private set; }

        static readonly string[] blindHalls = { "turbina", "reator", "piscina", "bacia", "bacia_n", "bacia_o" };

        const float chamberReach = 58f;
        const float chamberPeek = 24f;
        const float chamberOpen = 120f;
        const float storeyWeight = 3.2f;
        const float furnitureReach = 26f;
        const float furniturePeek = 24f;
        const float yardFar = 380f;
        const float yardNear = 170f;
        const float yardSmall = 130f;
        const float yardIndoors = 90f;
        const int lampLimit = 16;
        const float lampFade = 3f;

        const float watchStep = 0.5f;
        const float watchSeconds = 0.5f;
        const float watchMargin = 0.75f;

        readonly float[] nearLamps = new float[lampLimit];
        readonly List<int> closeLamps = new List<int>();
        Vector3[] lampSpots = new Vector3[0];
        float[] lampGaps = new float[0];
        bool[] lampLit = new bool[0];
        Vector3 watchedFrom;
        float watchTimer;
        bool gathered;
        const float beamStep = 0.003f;
        const float pulseSeconds = 0.05f;
        float beamPower = -1f;
        int pulseCursor;

        readonly List<Chamber> chambers = new List<Chamber>();
        int[] lampRooms = new int[0];
        static readonly List<DeadzoneSet> joined = new List<DeadzoneSet>();
        readonly List<Cluster> clusters = new List<Cluster>();
        int clusterStep;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            joined.Clear();
            veil = 0f;
            enclosed = false;
        }

        public static void Join(DeadzoneSet set) => joined.Add(set);

        void Absorb()
        {
            var moreLamps = new List<Lamp>(lamps);
            var morePulses = new List<Renderer>(pulses);
            for (int i = 0; i < joined.Count; i++)
            {
                DeadzoneSet place = joined[i];
                if (place == null) continue;
                for (int h = 0; h < place.hums.Length; h++)
                {
                    DeadzoneSet.Spot spot = place.hums[h];
                    if (System.Enum.TryParse(spot.kind, out SfxId sound)) hums.Add(new Hum { sound = sound, point = place.transform.TransformPoint(spot.position), place = place.transform, reach = spot.size.x, volume = spot.size.y });
                }
                for (int r = 0; r < place.areas.Length; r++) chambers.Add(new Chamber { area = place.areas[r], place = place.transform });
                if (place.gameObject == gameObject) continue;
                moreLamps.AddRange(place.lamps);
                morePulses.AddRange(place.pulses);
                if (place.details.Length > 0) clusters.Add(new Cluster { center = place.transform.position, reach = place.flat, yard = place.title.Length == 0, small = place.title.Length == 0 && place.weight > 0f, skins = place.details });
            }
            joined.Clear();
            lamps = moreLamps.ToArray();
            pulses = morePulses.ToArray();
            lampRooms = new int[lamps.Length];
            for (int i = 0; i < hums.Count; i++) hums[i].room = RoomAt(hums[i].point);
            lampSpots = new Vector3[lamps.Length];
            lampGaps = new float[lamps.Length];
            lampLit = new bool[lamps.Length];
            for (int i = 0; i < lamps.Length; i++)
            {
                lampRooms[i] = -1;
                if (lamps[i].light == null) continue;
                lampSpots[i] = lamps[i].light.transform.position;
                lampRooms[i] = RoomAt(lampSpots[i]);
                lampLit[i] = true;
                Kindle(i, false);
            }
        }

        void Murmur(Vector3 ear, bool ready, float dt)
        {
            if (hums.Count == 0) return;
            voiceTimer -= dt;
            if (voiceTimer > 0f) return;
            voiceTimer = voiceSeconds;
            bool inside = ready && RoomAt(ear) >= 0;
            for (int i = 0; i < hums.Count; i++)
            {
                Hum hum = hums[i];
                Vector3 offset = hum.point - ear;
                offset.y *= voiceStorey;
                hum.gap = offset.magnitude;
                bool heard = ready && hum.gap < hum.reach && (hum.room < 0 || inside && chambers[hum.room].shown);
                if (!heard) hum.gap = float.MaxValue;
                else if (hum.picked) hum.gap -= voiceHold;
            }
            voiceCount = 0;
            for (int i = 0; i < hums.Count; i++)
            {
                Hum hum = hums[i];
                int closer = 0;
                for (int k = 0; k < hums.Count; k++) if (hums[k].gap < hum.gap || k < i && hums[k].gap == hum.gap) closer++;
                hum.picked = hum.gap < float.MaxValue && closer < voiceLimit;
                if (hum.picked) voiceCount++;
                if (hum.loop == null)
                {
                    if (!hum.picked) continue;
                    hum.loop = SoundLoop.Attach(hum.place, hum.sound, hum.reach, hum.volume);
                    hum.loop.transform.position = hum.point;
                    hum.loop.fadeIn = 0.8f;
                    hum.loop.fadeOut = 0.8f;
                }
                hum.loop.Set(hum.picked, hum.volume * SoundSpace.lull, 1f);
            }
        }

        int RoomAt(Vector3 point)
        {
            int pick = -1;
            float best = 0.35f;
            for (int i = 0; i < chambers.Count; i++)
            {
                float outside = chambers[i].area.Outside(chambers[i].place.InverseTransformPoint(point), 1f);
                if (outside >= best) continue;
                best = outside;
                pick = i;
            }
            return pick;
        }

        void Reveal(Vector3 eye)
        {
            if (chambers.Count == 0) return;
            int inside = RoomAt(eye);
            indoors = inside >= 0;
            enclosed = indoors && biome == Biome.Tundra && System.Array.IndexOf(blindHalls, chambers[inside].area.name) >= 0;
            for (int i = 0; i < chambers.Count; i++)
            {
                Chamber chamber = chambers[i];
                float range = inside >= 0 ? chamberReach : chamber.area.open ? chamberOpen : chamberPeek;
                float gap = chamber.area.Outside(chamber.place.InverseTransformPoint(eye), chamber.area.open ? 1f : storeyWeight);
                bool wanted = gap < range + (chamber.shown ? 3f : 0f);
                if (wanted != chamber.shown)
                {
                    chamber.shown = wanted;
                    Toggle(chamber.area.skins, wanted);
                }
                if (chamber.area.furniture.Length == 0) continue;
                if (chamber.area.open) gap = chamber.area.Outside(chamber.place.InverseTransformPoint(eye), storeyWeight);
                wanted = gap < (inside >= 0 ? furnitureReach : furniturePeek) + (chamber.furnished ? 2f : 0f);
                if (wanted == chamber.furnished) continue;
                chamber.furnished = wanted;
                Toggle(chamber.area.furniture, wanted);
            }
        }

        static void Toggle(Renderer[] skins, bool shown)
        {
            for (int i = 0; i < skins.Length; i++) if (skins[i] != null) skins[i].enabled = shown;
        }

        bool Wanted(int lamp) => lamp >= lampRooms.Length || lampRooms[lamp] < 0 || chambers[lampRooms[lamp]].shown;

        void Kindle(int lamp, bool on)
        {
            if (lampLit[lamp] == on || lamps[lamp].light == null) return;
            lampLit[lamp] = on;
            lamps[lamp].light.enabled = on;
            if (lamps[lamp].shade != null) lamps[lamp].shade.enabled = on;
        }

        bool Watch(Vector3 eye, float dt)
        {
            watchTimer -= dt;
            if (watchTimer > 0f && (eye - watchedFrom).sqrMagnitude < watchStep * watchStep) return false;
            watchTimer = watchSeconds;
            watchedFrom = eye;
            return true;
        }

        void Gather(Vector3 eye)
        {
            closeLamps.Clear();
            float limit = lampRange + watchMargin;
            for (int i = 0; i < lamps.Length; i++)
            {
                if ((lampSpots[i] - eye).sqrMagnitude < limit * limit && Wanted(i) && lamps[i].light != null) closeLamps.Add(i);
                else Kindle(i, false);
            }
        }

        void Douse()
        {
            for (int i = 0; i < closeLamps.Count; i++) Kindle(closeLamps[i], false);
            closeLamps.Clear();
        }

        float LampReach(Vector3 eye)
        {
            int count = 0;
            for (int i = 0; i < closeLamps.Count; i++)
            {
                int lamp = closeLamps[i];
                float distance = Vector3.Distance(lampSpots[lamp], eye);
                lampGaps[lamp] = distance;
                if (distance >= lampRange || count == lampLimit && distance >= nearLamps[count - 1]) continue;
                int at = count < lampLimit ? count++ : count - 1;
                while (at > 0 && nearLamps[at - 1] > distance)
                {
                    nearLamps[at] = nearLamps[at - 1];
                    at--;
                }
                nearLamps[at] = distance;
            }
            return count < lampLimit ? lampRange : nearLamps[count - 1];
        }

        bool indoors;

        void Cull(Vector3 eye)
        {
            if (clusters.Count == 0) return;
            float reachable = Mathf.Lerp(clearRange, clusterRange, presence);
            float yard = indoors ? yardIndoors : Mathf.Lerp(yardFar, yardNear, presence);
            int count = Mathf.Min(clusters.Count, 12);
            for (int n = 0; n < count; n++)
            {
                clusterStep = (clusterStep + 1) % clusters.Count;
                Cluster cluster = clusters[clusterStep];
                float x = cluster.center.x - eye.x;
                float z = cluster.center.z - eye.z;
                float range = (cluster.small ? Mathf.Min(yard, yardSmall) : cluster.yard ? yard : Mathf.Max(clusterRange, reachable)) + cluster.reach + (cluster.shown ? 10f : 0f);
                bool wanted = x * x + z * z < range * range;
                if (wanted == cluster.shown) continue;
                cluster.shown = wanted;
                for (int i = 0; i < cluster.skins.Length; i++) if (cluster.skins[i] != null) cluster.skins[i].enabled = wanted;
            }
        }

        public float presence01 => presence;
        public static float veil { get; private set; }
        public static bool enclosed { get; private set; }

        void Start()
        {
            var set = GetComponent<DeadzoneSet>();
            main = set;
            foreach (Renderer skin in GetComponentsInChildren<Renderer>(true)) if (skin.sharedMaterial != null && skin.sharedMaterial.shader.name.StartsWith("Ilhado/Well") && Skylit(skin.bounds.center)) wells.Add(skin);
            Absorb();
            shelter = new float[lamps.Length];
            for (int i = 0; i < lamps.Length; i++) shelter[i] = lamps[i].light != null ? Deadzone.DarknessAt(lamps[i].light.transform.position) : 0f;
            if (fog != null)
            {
                ParticleSystem.MainModule haze = fog.main;
                haze.simulationSpace = ParticleSystemSimulationSpace.World;
            }
            drone = SoundLoop.Attach(transform, SfxId.DeadzoneDrone);
            if (Deadzone.biome == Biome.Cavern) drone.clip = Resources.Load<AudioClip>("Ambience/Loops/ZumbidoNadir");
            drone.transform.localPosition = set != null ? set.core + Vector3.up * 2f : Vector3.up * 2f;
            drone.fadeIn = 1.5f;
            drone.fadeOut = 2f;
            breath = Breathing(SfxId.MaskBreath);
            gasp = Breathing(SfxId.MaskBreathHard);
        }

        void OnDisable()
        {
            presence = 0f;
            veil = 0f;
            enclosed = false;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            Vector3 eye = Eye(out bool ready);
            float distance = Deadzone.Distance(eye);
            float outside = Deadzone.exists ? -Deadzone.Depth(eye) : float.MaxValue;
            float target = ready && Deadzone.exists ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(16f, -14f, outside)) * Deadzone.Height01(eye) : 0f;
            presence = Mathf.MoveTowards(presence, target, dt * 0.9f);
            veil = presence;
            serene = Mathf.MoveTowards(serene, ready && Skylit(eye) ? 1f : 0f, dt * 0.7f);
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            Detail(ready ? distance : 0f);
            Tint(eye);
            Drift(motes, eye, presence > 0.25f);
            if (ready) Cull(eye);
            bool look = Watch(eye, dt);
            if (ready && look) Reveal(eye);
            if (ready && look) Well(eye);
            Glow(eye, outside, look);
            PlayerAgent local = Game.localPlayer;
            float dose = local != null && local.vitals != null && local.isAlive ? local.vitals.dose01 : 0f;
            if (volume != null) volume.weight = presence * (1f - serene * 0.85f);
            if (sickness != null) sickness.weight = dose * dose;
            Listen(local, distance, outside, dt);
            Murmur(eye, ready, dt);
        }

        static Vector3 Eye(out bool ready)
        {
            PlayerAgent player = Game.localPlayer;
            PlayerCameraRig rig = player != null ? player.cameraRig : null;
            ready = rig != null && rig.worldCamera != null && Game.worldReady;
            return ready ? rig.worldCamera.transform.position : Vector3.zero;
        }

        public static float GloomAt(Vector3 point) => Mathf.Max(Dark(Game.dayNight), Deadzone.DarknessAt(point));

        static float Dark(DayNightCycle cycle) => cycle != null ? 1f - Mathf.Pow(1f - cycle.nightBlend, 1.8f) : 0f;

        float AmbientLift() => biome == Biome.Cavern ? 2.25f : 1f;

        Color AmbientCast() => biome == Biome.Cavern ? new Color(0.92f, 0.86f, 0.74f) : lightTint;

        Color DeepSheen(Color sheen) => biome == Biome.Cavern ? new Color(0.5f, 0.4f, 0.42f) : sheen;

        float LampFloor() => biome == Biome.Cavern ? 0.8f : 0f;

        float GlowLift() => biome == Biome.Cavern ? 2.6f : 1f;

        Color Sheen() => biome == Biome.Tundra ? new Color(0.3f, 0.76f, 0.95f) : biome == Biome.Desert ? new Color(0.92f, 0.8f, 0.34f) : biome == Biome.Cavern ? new Color(0.95f, 0.24f, 0.3f) : new Color(0.46f, 0.95f, 0.3f);

        void Tint(Vector3 eye)
        {
            if (presence <= 0.001f) return;
            DayNightCycle cycle = Game.dayNight;
            float dark = Dark(cycle);
            float cave = Deadzone.DarknessAt(eye);
            Color sheen = Sheen();
            Color haze = fogColor * (Mathf.Lerp(1f, 0.05f, dark) * Mathf.Lerp(1f, 0.22f, cave)) + sheen * (nightHaze * dark * Mathf.Lerp(1f, 0.45f, cave));
            haze.a = 1f;
            float amount = presence * 0.88f;
            RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, haze, amount);
            RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, Mathf.Lerp(fogDensity, caveDensity, cave), amount);
            Color filter = Color.Lerp(Color.white, AmbientCast(), presence * (1f - cave * 0.75f)) * Mathf.Lerp(1f, 1.3f * AmbientLift(), presence);
            float dim = Mathf.Lerp(1f, 0.34f, cave * presence);
            Color lift = Color.Lerp(sheen, DeepSheen(sheen), cave) * (nightAmbient * presence * Mathf.Max(dark, cave)) + closedLight * (presence * dark * cave);
            RenderSettings.ambientSkyColor = RenderSettings.ambientSkyColor * filter * dim + lift;
            RenderSettings.ambientEquatorColor = RenderSettings.ambientEquatorColor * filter * dim + lift;
            RenderSettings.ambientGroundColor = RenderSettings.ambientGroundColor * filter * dim + lift * 0.7f;
            if (serene > 0f)
            {
                float open = Mathf.SmoothStep(0f, 1f, serene);
                RenderSettings.ambientSkyColor = Color.Lerp(RenderSettings.ambientSkyColor, skyAbove, open);
                RenderSettings.ambientEquatorColor = Color.Lerp(RenderSettings.ambientEquatorColor, skyAround, open);
                RenderSettings.ambientGroundColor = Color.Lerp(RenderSettings.ambientGroundColor, skyBelow, open);
                RenderSettings.fogDensity *= 1f - 0.85f * open;
            }
            if (cycle != null && cycle.sun != null)
            {
                cycle.sun.intensity *= Mathf.Lerp(1f, 0.74f, presence);
                cycle.sun.color = Color.Lerp(cycle.sun.color, cycle.sun.color * lightTint, presence);
            }
            Material sky = RenderSettings.skybox;
            if (sky == null) return;
            sky.SetColor(skyTintId, Color.Lerp(sky.GetColor(skyTintId), fogColor * 0.9f, amount * 0.9f));
            sky.SetFloat(skyExposureId, sky.GetFloat(skyExposureId) * Mathf.Lerp(1f, 0.62f, presence));
            sky.SetColor(skyGroundId, Color.Lerp(sky.GetColor(skyGroundId), haze, amount));
        }

        void Well(Vector3 eye)
        {
            if (wells.Count == 0) return;
            bool seen = false;
            for (int i = 0; i < main.secrets.Length && !seen; i++)
            {
                DeadzoneSet.Spot room = main.secrets[i];
                if (room.kind != "vermelho") continue;
                Vector3 local = main.transform.InverseTransformPoint(eye) - room.position;
                seen = Mathf.Abs(local.x) < room.size.x * 0.5f + wellReach && Mathf.Abs(local.z) < room.size.z * 0.5f + wellReach && local.y > -1f && local.y < room.size.y;
            }
            if (seen == wellSeen) return;
            wellSeen = seen;
            for (int i = 0; i < wells.Count; i++) if (wells[i] != null) wells[i].forceRenderingOff = !seen;
        }

        bool Skylit(Vector3 eye)
        {
            if (biome != Biome.Island || main == null) return false;
            Vector3 local = main.transform.InverseTransformPoint(eye);
            for (int i = 0; i < main.secrets.Length; i++) if (main.secrets[i].kind == "vermelho" && DeadzoneSet.Holds(main.secrets[i], local, 0f)) return true;
            return false;
        }

        void Detail(float distance)
        {
            bool wanted = distance < detailRange + (detailed ? 12f : 0f);
            if (wanted == detailed) return;
            detailed = wanted;
            for (int i = 0; i < details.Length; i++) if (details[i] != null) details[i].enabled = wanted;
        }

        static void Drift(ParticleSystem system, Vector3 eye, bool wanted)
        {
            if (system == null) return;
            if (wanted) system.transform.position = eye;
            if (wanted && !system.isEmitting) system.Play(true);
            else if (!wanted && system.isEmitting) system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        void Glow(Vector3 eye, float outside, bool look)
        {
            bool near = outside < lampRange;
            if (fog != null)
            {
                if (near) fog.transform.position = new Vector3(eye.x, Game.terrain != null ? Game.terrain.GetHeight(eye.x, eye.z) + 0.7f : eye.y - 1f, eye.z);
                if (near && !fog.isEmitting) fog.Play(true);
                else if (!near && fog.isEmitting) fog.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            float time = Time.time;
            float dark = Dark(Game.dayNight);
            float dim = Mathf.Max(dark, LampFloor());
            bool arriving = near && !gathered;
            if (near && (look || !gathered)) Gather(eye);
            else if (!near && gathered) Douse();
            gathered = near;
            float lampReach = near ? LampReach(eye) : 0f;
            for (int k = 0; k < closeLamps.Count; k++)
            {
                int i = closeLamps[k];
                Lamp lamp = lamps[i];
                if (lamp.light == null) continue;
                float away = lampGaps[i];
                bool lit = away < lampReach;
                Kindle(i, lit);
                if (!lit) continue;
                float wave = Mathf.PerlinNoise(time * lamp.speed + i * 7.3f, i * 3.1f);
                float broken = lamp.flicker > 0.6f && Mathf.PerlinNoise(time * 7f + i, 9.7f) < 0.34f ? 0.08f : 1f;
                float force = Mathf.Lerp(1f, nightLamps, Mathf.Max(dim, i < shelter.Length ? shelter[i] : 0f));
                lamp.light.intensity = lamp.intensity * force * Mathf.Clamp01((lampReach - away) / lampFade) * (1f - lamp.flicker * wave * 0.8f) * broken * (lamp.shade != null ? lamp.shade.gain : 1f);
            }
            if (block == null) block = new MaterialPropertyBlock();
            float night = Game.dayNight != null ? Game.dayNight.nightBlend : 0f;
            float power = Mathf.Lerp(0.4f, 1f, night) * (0.9f + 0.1f * Mathf.Sin(time * 1.3f));
            if (beams.Length > 0 && Mathf.Abs(power - beamPower) > beamStep)
            {
                beamPower = power;
                block.Clear();
                block.SetFloat(powerId, power);
                for (int i = 0; i < beams.Length; i++) if (beams[i] != null) beams[i].SetPropertyBlock(block);
            }
            if (pulses.Length == 0 || !near) return;
            int turn = arriving ? pulses.Length : Mathf.Min(pulses.Length, Mathf.CeilToInt(pulses.Length * Time.deltaTime / pulseSeconds));
            block.Clear();
            block.SetColor(emissionId, Color.white * ((Mathf.Lerp(0.62f, 0.5f, night) + 0.13f * Mathf.Sin(time * 1.7f)) * GlowLift()));
            for (int i = 0; i < turn; i++)
            {
                pulseCursor = (pulseCursor + 1) % pulses.Length;
                if (pulses[pulseCursor] != null) pulses[pulseCursor].SetPropertyBlock(block);
            }
        }

        SoundLoop Breathing(SfxId sound)
        {
            SoundLoop loop = SoundLoop.Attach(transform, sound);
            loop.flat = true;
            loop.fadeIn = 0.4f;
            loop.fadeOut = 0.3f;
            return loop;
        }

        static bool Hushed(PlayerAgent local)
        {
            if (local == null) return false;
            Vector3 point = local.transform.position + Vector3.up;
            IReadOnlyList<Deadzone.Shelter> places = Deadzone.shelters;
            for (int i = 0; i < places.Count; i++)
            {
                Deadzone.Shelter place = places[i];
                if (place.set != null && place.set.SecretAt(place.Local(point))) return true;
            }
            return false;
        }

        void Listen(PlayerAgent local, float distance, float outside, float dt)
        {
            bool alive = local != null && local.isAlive;
            bool near = outside < 60f;
            hushTimer -= dt;
            if (hushTimer <= 0f)
            {
                hushTimer = hushSeconds;
                hushed = near && Hushed(local);
            }
            droneLevel = Mathf.MoveTowards(droneLevel, near && hushed ? 0.12f : 1f, dt * 0.16f);
            if (drone != null) drone.Set(near, droneLevel, 1f);
            bool wearing = alive && Deadzone.Wearing(local);
            if (wearing != masked)
            {
                masked = wearing;
                bool broke = !wearing && Game.ui != null && Game.ui.hud != null && Game.ui.hud.hazard != null && Game.ui.hud.hazard.isBreaking;
                if (alive && near && !broke) Sfx.Play(wearing ? SfxId.MaskOn : SfxId.MaskOff);
            }
            float effort = alive && local.vitals != null ? 1f - local.vitals.stamina01 : 0f;
            if (wearing && GasMask.TryWorn(local, out ItemStack mask) && GasMask.Left(mask) < GasMask.warning) effort = Mathf.Lerp(0.8f, 1f, 1f - GasMask.Left(mask) / GasMask.warning);
            strain = Mathf.MoveTowards(strain, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 0.8f, effort)), dt * 0.6f);
            bool breathing = wearing && presence > 0.2f;
            if (breath != null) breath.Set(breathing && strain < 0.99f, Mathf.Lerp(0.6f, 0.85f, effort) * Mathf.Sqrt(1f - strain) * presence, Mathf.Lerp(0.98f, 1.06f, effort));
            if (gasp != null) gasp.Set(breathing && strain > 0.01f, Mathf.Lerp(0.8f, 1f, effort) * Mathf.Sqrt(strain) * presence, Mathf.Lerp(0.98f, 1.08f, effort));
            sirenTimer -= dt;
            if (sirenTimer <= 0f)
            {
                sirenTimer = Random.Range(75f, 150f);
                if (distance < 420f) Sfx.PlayAt(SfxId.Siren, transform.position + Vector3.up * 12f, 0.55f, Random.Range(0.86f, 0.94f));
            }
            if (!alive || presence <= 0f) return;
            clickTimer -= dt;
            if (clickTimer > 0f) return;
            float exposure = Deadzone.Exposure01(local.transform.position);
            float rate = Mathf.Lerp(0.8f, 15f, exposure * exposure) * presence;
            clickTimer = -Mathf.Log(Mathf.Max(0.0001f, Random.value)) / Mathf.Max(0.2f, rate);
            Sfx.Play(SfxId.GeigerTick, (0.6f + 0.4f * exposure) * SoundSpace.lull, Random.Range(0.94f, 1.07f));
        }
    }
}
