using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot5F
    {
        const int frameWidth = 800;
        const int frameHeight = 450;

        static bool running;
        static AutoPilot pilot;
        static PlayerAgent player;
        static Camera eye;
        static RenderTexture frame;
        static Texture2D image;
        static int good;
        static int bad;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            running = false;
            pilot = null;
            player = null;
            eye = null;
            frame = null;
            image = null;
            good = 0;
            bad = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            Mode("f5Look", Look);
            Mode("f5Chain", Chain);
            Mode("f5Blast", Blasts);
        }

        static readonly Dictionary<string, System.Func<IEnumerator>> scripts = new Dictionary<string, System.Func<IEnumerator>>();

        static void Mode(string flag, System.Func<IEnumerator> script)
        {
            scripts[flag] = script;
            AutoPilot.RegisterMode(flag, (current, agent, t) => Drive(current, agent, t, script));
        }

        static IEnumerator Chain()
        {
            foreach (string name in Option("-f5Chain", string.Empty).Split(','))
            {
                if (!scripts.TryGetValue("f5" + name, out System.Func<IEnumerator> script)) continue;
                pilot.Note("--- " + name);
                yield return script();
                if (fires != null) fires.ServerExtinguishAll();
                yield return new WaitForSeconds(1f);
            }
        }

        static void Drive(AutoPilot current, PlayerAgent agent, float t, System.Func<IEnumerator> script)
        {
            if (t < 1f || running) return;
            running = true;
            pilot = current;
            player = agent;
            agent.vitals.godMode = true;
            current.StartCoroutine(Guard(script()));
        }

        static IEnumerator Guard(IEnumerator script)
        {
            yield return script;
            Develop();
            if (good + bad > 0) pilot.Note($"F5 total: {good} OK, {bad} FALHA");
            pilot.Note("F5 concluido");
            pilot.Leave();
        }

        static void Check(bool condition, string text)
        {
            if (condition) good++;
            else bad++;
            pilot.Note((condition ? "OK " : "FALHA ") + text);
        }

        static bool HasFlag(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static void SetClock(bool night, float phase)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static void PrepareEye()
        {
            if (eye != null) return;
            var holder = new GameObject("CameraDeFoto");
            eye = holder.AddComponent<Camera>();
            eye.CopyFrom(player.cameraRig.worldCamera);
            eye.cullingMask = ~Layers.viewModelMask;
            eye.enabled = false;
            eye.nearClipPlane = 0.1f;
            eye.farClipPlane = 1600f;
            var data = holder.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            data.renderShadows = true;
            frame = new RenderTexture(frameWidth, frameHeight, 24, RenderTextureFormat.ARGB32) { filterMode = FilterMode.Point };
            frame.Create();
            image = new Texture2D(frameWidth, frameHeight, TextureFormat.RGB24, false);
            eye.targetTexture = frame;
        }

        static void Snap(string name, Vector3 position, Vector3 target, float fieldOfView)
        {
            if (!CombatLibrary.canRender) return;
            PrepareEye();
            eye.transform.SetPositionAndRotation(position, Quaternion.LookRotation(target - position));
            eye.fieldOfView = fieldOfView;
            eye.Render();
            RenderTexture active = RenderTexture.active;
            RenderTexture.active = frame;
            image.ReadPixels(new Rect(0f, 0f, frameWidth, frameHeight), 0, 0);
            RenderTexture.active = active;
            shelf.Add((name, image.GetRawTextureData()));
            if (shelf.Count >= 48) Develop();
        }

        static readonly List<(string name, byte[] pixels)> shelf = new List<(string name, byte[] pixels)>();

        static void Develop()
        {
            if (image == null) return;
            for (int i = 0; i < shelf.Count; i++)
            {
                image.LoadRawTextureData(shelf[i].pixels);
                File.WriteAllBytes(Path.Combine(pilot.shotFolder, shelf[i].name + ".png"), image.EncodeToPNG());
            }
            shelf.Clear();
        }

        static IEnumerator Film(string name, Vector3 position, Vector3 target, float fieldOfView, float[] times, System.Action start)
        {
            start?.Invoke();
            float begin = Time.time;
            for (int i = 0; i < times.Length; i++)
            {
                while (Time.time - begin < times[i]) yield return null;
                yield return new WaitForEndOfFrame();
                Snap($"{name}_{i:00}_{Mathf.RoundToInt(times[i] * 1000f):00000}", position, target, fieldOfView);
            }
            if (Time.captureDeltaTime <= 0f) Develop();
        }

        static IEnumerator Exact(string name, Vector3 position, Vector3 target, float fieldOfView, float[] times, System.Action start)
        {
            Time.captureDeltaTime = 1f / 60f;
            yield return null;
            float game = Time.time;
            float server = air != null ? air.clock : 0f;
            yield return Film(name, position, target, fieldOfView, times, start);
            if (air != null && pilot.Once("relogio")) pilot.Note($"passo fixo: {Time.time - game:0.00} s de jogo e {air.clock - server:0.00} s de servidor");
            Time.captureDeltaTime = 0f;
            Develop();
        }

        static void Boom(Vector3 point, float radius, float structureDamage)
        {
            var template = new DamageInfo(0f, point, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.World, DamageInfo.noClient, 0);
            DamageSystem.Explode(point, radius, 1f, structureDamage, template);
        }

        static Vector3 Water(float depth)
        {
            TerrainGenerator terrain = Game.terrain;
            for (int turn = 0; turn < 36; turn++)
            {
                Vector3 way = Quaternion.Euler(0f, turn * 10f, 0f) * Vector3.forward;
                for (float r = 300f; r < 700f; r += 4f)
                {
                    float height = terrain.GetHeight(way.x * r, way.z * r);
                    if (height < terrain.seaLevel - depth && height > terrain.seaLevel - depth - 3f) return new Vector3(way.x * r, terrain.seaLevel, way.z * r);
                }
            }
            return new Vector3(650f, terrain.seaLevel, 0f);
        }

        static readonly float[] exactTimes = { 0.02f, 0.05f, 0.1f, 0.18f, 0.3f, 0.5f, 0.8f, 1.2f, 1.8f, 2.8f, 4.5f, 7f };

        static IEnumerator Blasts()
        {
            player.model.gameObject.SetActive(false);
            Vector3 site = Clearing(int.Parse(Option("-f5Site", "0")));
            yield return MovePlayer(site + new Vector3(0f, 0f, -30f));
            foreach (string period in Option("-f5Periods", "dia,noite").Split(','))
            {
                bool night = period == "noite";
                SetClock(night, night ? 0.4f : period == "tarde" ? 0.93f : 0.4f);
                yield return new WaitForSeconds(night ? 5f : 2f);
                foreach (string kind in Option("-f5Kinds", "pequena,granada,pesada,molotov").Split(','))
                {
                    string name = period + "_" + kind;
                    if (kind == "pequena") yield return Exact(name, site + new Vector3(0f, 1.6f, -8f), site + Vector3.up, 60f, new[] { 0.02f, 0.05f, 0.1f, 0.18f, 0.3f, 0.5f, 0.8f, 1.2f, 1.8f }, () => Game.projectiles.PlayExplosion(site + Vector3.up, 2f, false));
                    if (kind == "granada") yield return Exact(name, site + new Vector3(0f, 1.9f, -15f), site + Vector3.up * 2.8f, 60f, exactTimes, () => Boom(site + Vector3.up * 0.2f, 5f, 120f));
                    if (kind == "pesada") yield return Exact(name, OpenSide(site, 28f, 2.4f), site + Vector3.up * 7f, 62f, exactTimes, () => Boom(site + Vector3.up * 0.2f, 5f, 650f));
                    if (kind == "bomba") yield return Exact(name, OpenSide(site, 24f, 2.4f), site + Vector3.up * 5f, 60f, exactTimes, () => Boom(site + Vector3.up * 0.2f, 6.2f, 190f));
                    if (kind == "agua")
                    {
                        Vector3 sea = Water(2f);
                        Vector3 back = -sea.normalized;
                        yield return MovePlayer(sea + back * 40f);
                        yield return Exact(name, sea + back * 15f + Vector3.up * 2.4f, sea + Vector3.up * 3f, 60f, exactTimes, () => Boom(sea + Vector3.up * 0.2f, 5f, 120f));
                        yield return MovePlayer(site + new Vector3(0f, 0f, -30f));
                    }
                    if (kind == "molotov") yield return Film(name, site + new Vector3(0f, 2f, -10f), site + Vector3.up * 1f, 60f, new[] { 0.1f, 0.5f, 1f, 2f, 3.5f, 5f, 7f, 10f, 14f, 20f }, () => ThrowAt("molotov", site + Vector3.up * 0.4f, Vector3.down));
                    fires.ServerExtinguishAll();
                    yield return new WaitForSeconds(1f);
                }
            }
        }

        static Vector3 Grounded(Vector3 point)
        {
            point.y = Game.terrain.SurfaceHeight(point.x, point.z);
            return point;
        }

        static IEnumerator MovePlayer(Vector3 point)
        {
            player.motor.Teleport(Grounded(point) + Vector3.up * 0.3f, 0f);
            yield return new WaitForSeconds(0.6f);
        }

        static Vector3 Clearing(int index)
        {
            IReadOnlyList<Vector2> sites = Game.terrain.buildingSites;
            if (sites.Count == 0) return Grounded(Vector3.zero);
            Vector2 site = sites[index % sites.Count];
            return Grounded(new Vector3(site.x, 0f, site.y));
        }

        static Explosive ThrowAt(string itemId, Vector3 position, Vector3 velocity)
        {
            ItemDefinition item = Game.items.Find(itemId);
            GameObject instance = Object.Instantiate(item.spawnPrefab, position, Quaternion.identity);
            var explosive = instance.GetComponent<Explosive>();
            explosive.Arm(item.weapon, Game.items.IndexOf(itemId), player.OwnerClientId, velocity);
            instance.GetComponent<NetworkObject>().Spawn(true);
            return explosive;
        }

        static readonly float[] blastTimes = { 0.02f, 0.06f, 0.12f, 0.2f, 0.32f, 0.5f, 0.75f, 1.1f, 1.6f, 2.4f, 3.5f, 5f };

        static IEnumerator Look()
        {
            Vector3 site = Clearing(0);
            yield return MovePlayer(site + new Vector3(0f, 0f, -26f));
            player.model.gameObject.SetActive(false);
            foreach (string period in Option("-f5Periods", "dia,noite").Split(','))
            {
                bool night = period == "noite";
                SetClock(night, night ? 0.4f : period == "tarde" ? 0.93f : 0.4f);
                yield return new WaitForSeconds(night ? 5f : 2f);
                Vector3 view = site + new Vector3(0f, 2.2f, -17f);
                yield return Film(period + "_granada", view, site + Vector3.up * 2.6f, 60f, blastTimes, () => Game.projectiles.PlayExplosion(site + Vector3.up * 0.3f, 5f, true));
                yield return Film(period + "_pequena", site + new Vector3(0f, 1.6f, -8f), site + Vector3.up * 1f, 60f, new[] { 0.02f, 0.06f, 0.12f, 0.2f, 0.35f, 0.6f }, () => Game.projectiles.PlayExplosion(site + Vector3.up * 1f, 2f, false));
                yield return Film(period + "_molotov", site + new Vector3(0f, 2f, -9f), site + Vector3.up * 0.8f, 60f, new[] { 0.3f, 1f, 2f, 4f, 6f }, () => ThrowAt("molotov", site + Vector3.up * 0.4f, Vector3.down));
                yield return new WaitForSeconds(1f);
            }
            foreach (PoiLamp lamp in Object.FindObjectsByType<PoiLamp>(FindObjectsInactive.Exclude))
            {
                if (lamp.flame == null || !pilot.Once("lamp" + lamp.name)) continue;
                Vector3 at = lamp.transform.position;
                yield return MovePlayer(at + new Vector3(3f, 0f, -3f));
                yield return new WaitForSeconds(1.5f);
                for (int i = 0; i < 3; i++)
                {
                    Snap($"lampada_{lamp.name}_{i}", at + new Vector3(1.6f, 0.8f, -2.2f), at + Vector3.up * 0.3f, 55f);
                    yield return new WaitForSeconds(0.17f);
                }
            }
        }
    }
}
