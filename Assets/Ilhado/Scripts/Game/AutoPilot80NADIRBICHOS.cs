using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot80NADIRBICHOS
    {
        const float hallSide = 27f;
        const float hallTall = 6.4f;

        static readonly string[] beasts = { "mineiro_cristal", "eco_nadir", "verme_lume", "capataz" };

        static AutoPilot pilot;
        static PlayerAgent player;
        static bool running;
        static bool nursing;
        static bool feeling;
        static int good;
        static int bad;
        static float taken;
        static int blows;
        static GameObject hall;
        static Vector3 stage;

        public static void Register()
        {
            pilot = null;
            player = null;
            running = false;
            nursing = false;
            feeling = false;
            good = 0;
            bad = 0;
            hall = null;
            Mode("nbFotos", Photos);
            Mode("nbFilme", Film);
            Mode("nbProva", Proof);
            Mode("nbLuta", Fights);
            Mode("nbZona", ZonePhotos);
            AutoPilot.ShareMode("nbProva");
        }

        static void Mode(string flag, System.Func<IEnumerator> script) => AutoPilot.RegisterMode(flag, (current, agent, t) => Drive(current, agent, t, script));

        static void Drive(AutoPilot current, PlayerAgent agent, float t, System.Func<IEnumerator> script)
        {
            if (t < 2f || running) return;
            running = true;
            pilot = current;
            player = agent;
            pilot.Once("timeout");
            if (!feeling)
            {
                feeling = true;
                GameEvents.localDamaged += Feel;
            }
            if (Game.isHost) current.StartCoroutine(Nurse());
            current.StartCoroutine(Whole(script()));
        }

        static IEnumerator Whole(IEnumerator script)
        {
            yield return script;
            if (!Game.isHost) yield break;
            pilot.Note($"NADIRBICHOS total: {good} OK, {bad} FALHA");
            yield return new WaitForSeconds(1f);
            pilot.Leave();
        }

        static IEnumerator Nurse()
        {
            while (Game.isHost && player != null && player.vitals != null)
            {
                if (nursing && player.isAlive) player.vitals.health.Value = player.vitals.maxHealth;
                yield return null;
            }
        }

        static void Feel(DamageInfo info)
        {
            if (info.attackerKind != AttackerKind.Enemy) return;
            taken += info.amount;
            blows++;
        }

        static void Check(bool condition, string text)
        {
            if (condition) good++;
            else bad++;
            pilot.Note((condition ? "OK " : "FALHA ") + text);
        }

        static string Option(string flag)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
        }

        static bool Has(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static bool Wants(string id)
        {
            string only = Option("-nbSo");
            return only == null || System.Array.IndexOf(only.Split(','), id) >= 0;
        }

        static IEnumerator Until(System.Func<bool> ready, float limit)
        {
            float end = Time.time + limit;
            while (!ready() && Time.time < end) yield return null;
        }

        static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);

        static PlayerAgent Guest()
        {
            foreach (PlayerAgent other in Game.players) if (other != null && !other.isLocal) return other;
            return null;
        }

        static void SetClock(bool night, float phase)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static void Quiet()
        {
            foreach (EnemyCamp camp in Object.FindObjectsByType<EnemyCamp>()) camp.enabled = false;
            foreach (DeadzoneHorde horde in Object.FindObjectsByType<DeadzoneHorde>()) horde.enabled = false;
            Game.enemies.roamerInterval = 100000f;
            Game.enemies.roamerFirstDelay = 100000f;
            Clear();
        }

        static void Clear()
        {
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = all.Count - 1; i >= 0; i--) if (i < all.Count && all[i] != null && all[i].IsSpawned) all[i].NetworkObject.Despawn(true);
        }

        static Vector3 HallSpot()
        {
            Vector3 best = Vector3.zero;
            float worth = float.MaxValue;
            for (int i = 0; i < 400; i++)
            {
                float turn = i * 2.39996f;
                float reach = 60f + i * 0.9f;
                var spot = new Vector3(Mathf.Cos(turn) * reach, 0f, Mathf.Sin(turn) * reach);
                float low = float.MaxValue;
                float high = float.MinValue;
                for (int k = 0; k < 9; k++)
                {
                    float height = Game.terrain.GetHeight(spot.x + (k % 3 - 1) * hallSide * 0.5f, spot.z + (k / 3 - 1) * hallSide * 0.5f);
                    low = Mathf.Min(low, height);
                    high = Mathf.Max(high, height);
                }
                if (low < Game.terrain.WaterLevelAt(spot.x, spot.z) + 1f || Deadzone.Contains(spot, 40f) || Game.pois != null && Game.pois.IsSafeZone(spot)) continue;
                float cost = high - low + reach * 0.004f;
                if (cost >= worth) continue;
                worth = cost;
                best = new Vector3(spot.x, high + 32f, spot.z);
            }
            return best;
        }

        static void Solid(MeshKit kit, Vector3 center, Vector3 size, Swatch swatch)
        {
            kit.Box(center, size, swatch);
            var box = hall.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }

        static void BuildHall(bool pillars)
        {
            stage = HallSpot();
            hall = new GameObject("SalaDeProva") { layer = Layers.world };
            hall.transform.position = stage;
            var kit = new MeshKit();
            float half = hallSide * 0.5f;
            const int tiles = 9;
            float tile = hallSide / tiles;
            for (int x = 0; x < tiles; x++)
                for (int z = 0; z < tiles; z++)
                    kit.Box(new Vector3((x + 0.5f) * tile - half, -0.26f, (z + 0.5f) * tile - half), new Vector3(tile - 0.03f, 0.5f, tile - 0.03f), (x + z) % 2 == 0 ? Swatch.ConcreteDark : Swatch.StoneBlockDark);
            var floor = hall.AddComponent<BoxCollider>();
            floor.center = Vector3.down * 0.51f;
            floor.size = new Vector3(hallSide, 1f, hallSide);
            Solid(kit, new Vector3(0f, hallTall + 0.4f, 0f), new Vector3(hallSide, 0.8f, hallSide), Swatch.BasaltDark);
            for (int i = 0; i < 4; i++)
            {
                bool along = i % 2 == 0;
                float side = i < 2 ? 1f : -1f;
                Solid(kit, along ? new Vector3(0f, hallTall * 0.5f, side * (half + 0.4f)) : new Vector3(side * (half + 0.4f), hallTall * 0.5f, 0f), along ? new Vector3(hallSide, hallTall, 0.8f) : new Vector3(0.8f, hallTall, hallSide), i % 2 == 0 ? Swatch.StoneBlock : Swatch.Concrete);
                for (int k = -2; k <= 2; k++) kit.Box(along ? new Vector3(k * 5.2f, hallTall * 0.5f, side * (half - 0.06f)) : new Vector3(side * (half - 0.06f), hallTall * 0.5f, k * 5.2f), along ? new Vector3(0.5f, hallTall, 0.3f) : new Vector3(0.3f, hallTall, 0.5f), Swatch.BasaltDark);
            }
            if (pillars) for (int i = 0; i < 4; i++) Solid(kit, new Vector3(i % 2 == 0 ? 6.4f : -6.4f, hallTall * 0.5f, i < 2 ? 6.4f : -6.4f), new Vector3(1.3f, hallTall, 1.3f), Swatch.StoneBlock);
            hall.AddComponent<MeshFilter>().sharedMesh = kit.ToMesh("SalaDeProva");
            Material skin = null;
            foreach (string id in new[] { "zumbi", "gosma", "lobo" })
            {
                GameObject prefab = Game.enemies.PrefabFor(id);
                Renderer sample = prefab != null ? prefab.GetComponentInChildren<Renderer>(true) : null;
                if (sample == null) continue;
                skin = sample.sharedMaterial;
                break;
            }
            hall.AddComponent<MeshRenderer>().sharedMaterial = skin;
            for (int i = 0; i < 3; i++)
            {
                var lamp = new GameObject("Lampada").AddComponent<Light>();
                lamp.transform.SetParent(hall.transform, false);
                lamp.transform.localPosition = new Vector3((i - 1) * 8f, hallTall - 1.2f, i == 1 ? -6f : 5f);
                lamp.type = LightType.Point;
                lamp.range = 24f;
                lamp.intensity = i == 1 ? 62f : 40f;
                lamp.color = i == 1 ? new Color(1f, 0.88f, 0.72f) : new Color(0.72f, 0.82f, 1f);
                lamp.shadows = LightShadows.None;
            }
        }

        static Vector3 Inside(float x, float z) => stage + new Vector3(x, 0.02f, z);

        static IEnumerator Stand(PlayerAgent who, Vector3 feet, Vector3 toward)
        {
            Vector3 way = Flat(toward - feet);
            who.ServerTeleport(feet + Vector3.up * 0.1f, way.sqrMagnitude > 0.01f ? Quaternion.LookRotation(way).eulerAngles.y : 0f);
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Open(bool pillars, Vector3 feet, Vector3 toward)
        {
            BuildHall(pillars);
            Quiet();
            nursing = true;
            player.vitals.godMode = false;
            for (float end = Time.time + 25f; Time.time < end;)
            {
                yield return Stand(player, stage + feet, stage + toward);
                if (Flat(player.transform.position - stage - feet).magnitude < 2.5f && Mathf.Abs(player.transform.position.y - stage.y) < 3f) break;
            }
            float ready = Time.time + 25f;
            while (Time.time < ready && !(Game.enemies.nav.Ready(stage, 0) && Game.enemies.nav.Ready(stage, 2))) yield return null;
            yield return Until(() => !player.vitals.isProtected, 40f);
            pilot.Note($"sala de prova em {stage}, navegação {Game.enemies.nav.Ready(stage, 0)} {Game.enemies.nav.Ready(stage, 2)}");
        }

        static Enemy Place(string id, Vector3 feet, Vector3 toward, PlayerAgent prey = null)
        {
            Enemy enemy = Game.enemies.ServerSpawn(id, feet, 1f, true);
            if (enemy == null)
            {
                Check(false, "sem prefab: " + id);
                return null;
            }
            enemy.ServerFace(toward - feet);
            if (enemy.special is EnemyBehaviourCrystalMiner) enemy.special.ServerStage(0);
            if (prey == null) return enemy;
            enemy.ServerHunt(prey);
            enemy.Pursue(prey);
            return enemy;
        }
    }
}
