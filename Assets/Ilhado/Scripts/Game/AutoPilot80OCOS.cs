using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot80OCOS
    {
        static readonly string[] everyone = { "armadura_oca", "lanceiro_oco", "arqueiro_oco", "capitao_oco" };

        static AutoPilot pilot;
        static PlayerAgent player;
        static bool running;
        static int good;
        static int bad;

        public static void Register()
        {
            pilot = null;
            player = null;
            running = false;
            good = 0;
            bad = 0;
            Mode("ocosFotos", Photos);
            Mode("ocosGolpes", Strips);
            Mode("ocosLuta", () => Fights(Flag("-corpo")));
            Mode("ocosMuro", Wall);
            Mode("ocosPosto", Posts);
            Mode("ocosTorre", Tower);
            Mode("ocosTudo", Several);
            Mode("ocosRede", Pair);
            AutoPilot.ShareMode("ocosRede");
        }

        static void Mode(string flag, System.Func<IEnumerator> script) => AutoPilot.RegisterMode(flag, (current, agent, t) => Drive(current, agent, t, script));

        static void Drive(AutoPilot current, PlayerAgent agent, float t, System.Func<IEnumerator> script)
        {
            if (t < 2f || running) return;
            running = true;
            pilot = current;
            player = agent;
            pilot.Once("timeout");
            current.StartCoroutine(Whole(script()));
        }

        static IEnumerator Several()
        {
            foreach (string part in Option("-ocosTudo", "torre,muro,posto").Split(','))
            {
                pilot.Note("== " + part);
                switch (part)
                {
                    case "fotos": yield return Photos(); break;
                    case "fila": yield return Stage(9f); yield return Parade(); break;
                    case "golpes": yield return Strips(); break;
                    case "muro": yield return Wall(); break;
                    case "luta": yield return Fights(Flag("-corpo")); break;
                    case "duelo": yield return Fights(true); break;
                    case "posto": yield return Posts(); break;
                    case "torre": yield return Tower(); break;
                }
                Clear();
                Demolish();
                Time.captureDeltaTime = 0f;
                yield return new WaitForSeconds(0.5f);
            }
        }

        static IEnumerator Whole(IEnumerator script)
        {
            yield return script;
            if (!Game.isHost) yield break;
            pilot.Note($"OCOS total: {good} OK, {bad} FALHA");
            yield return new WaitForSeconds(0.6f);
            pilot.Leave();
        }

        static void Check(bool condition, string text)
        {
            if (condition) good++;
            else bad++;
            pilot.Note((condition ? "OK " : "FALHA ") + text);
        }

        static bool Flag(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length && !args[at + 1].StartsWith("-") ? args[at + 1] : fallback;
        }

        static IEnumerator Until(System.Func<bool> ready, float limit)
        {
            float end = Time.time + limit;
            while (!ready() && Time.time < end) yield return null;
        }

        static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);

        static Vector3 Ground(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static void Clock(bool night, float phase)
        {
            WorldState world = Game.world;
            world.day.Value = 1;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static void Quiet()
        {
            foreach (EnemyCamp camp in Object.FindObjectsByType<EnemyCamp>()) camp.enabled = false;
            Game.enemies.roamerInterval = 100000f;
            Game.enemies.roamerFirstDelay = 100000f;
            Clear();
            Clock(Flag("-ocosNoite"), 0.42f);
        }

        static void Clear()
        {
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = all.Count - 1; i >= 0; i--) if (i < all.Count && all[i] != null && all[i].IsSpawned) all[i].NetworkObject.Despawn(true);
        }

        static Vector3 FlatSpot(float clear)
        {
            Vector3 best = Game.localPlayer.transform.position;
            float bestScore = float.MaxValue;
            var random = new System.Random(77);
            for (int i = 0; i < 9000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float reach = Mathf.Sqrt((float)random.NextDouble()) * Game.terrain.islandRadius * 0.8f;
                Vector3 spot = Ground(new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach));
                if (spot.y < Game.terrain.WaterLevelAt(spot.x, spot.z) + 1.2f || Game.terrain.IsCaveFootprint(spot.x, spot.z)) continue;
                if (Game.pois != null && Game.pois.IsInsidePoi(spot, 20f)) continue;
                float score = Game.terrain.ForestAt(spot.x, spot.z) * 8f;
                for (int k = 0; k < 16 && score < bestScore; k++)
                {
                    Vector3 around = Ground(spot + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * (k < 8 ? clear * 0.5f : clear));
                    score += Mathf.Abs(around.y - spot.y);
                }
                if (score >= bestScore) continue;
                if (Physics.CheckSphere(spot + Vector3.up * (clear * 0.6f + 0.8f), clear * 0.6f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                bestScore = score;
                best = spot;
            }
            return best;
        }

        static IEnumerator Stage(float clear)
        {
            player.vitals.godMode = true;
            Vector3 flat = FlatSpot(clear);
            stage = flat;
            player.ServerTeleport(flat + new Vector3(0f, 0.1f, -14f), 0f);
            yield return new WaitForSeconds(3.5f);
            Quiet();
            yield return new WaitForSeconds(0.5f);
        }

        static Vector3 stage;

        static Enemy Statue(string id, Vector3 spot, float yaw, int look)
        {
            Enemy enemy = Game.enemies.ServerSpawn(id, spot, 1f, true);
            if (enemy == null) return null;
            enemy.enabled = false;
            enemy.ServerFace(Quaternion.Euler(0f, yaw, 0f) * Vector3.forward);
            if (enemy.special is EnemyBehaviourHollow hollow && look >= 0) hollow.Wear(look);
            return enemy;
        }

        static int Looks(string id)
        {
            GameObject prefab = Game.enemies.PrefabFor(id);
            return prefab != null && prefab.TryGetComponent(out HollowGear gear) ? gear.suits.Length : 0;
        }

        static int Bare(string id)
        {
            GameObject prefab = Game.enemies.PrefabFor(id);
            if (prefab == null) return -1;
            int count = 0;
            foreach (SkinnedMeshRenderer skin in prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true)) if (skin.sharedMesh == null) count++;
            return count;
        }

        static string[] Chosen() => Option("-ocos", string.Join(",", everyone)).Split(',');

        static void Snap(string name, Vector3 middle, float yaw, float up, float back, float view)
        {
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.back;
            pilot.DroneShot(name, middle + way * back + Vector3.up * up, middle, view, 700f);
        }

        static IEnumerator Parade()
        {
            var row = new List<Enemy>();
            int total = 0;
            foreach (string id in everyone) total += Looks(id);
            int at = 0;
            foreach (string id in everyone)
            {
                for (int i = 0; i < Looks(id); i++)
                {
                    Enemy enemy = Statue(id, Ground(stage + Vector3.right * ((at - (total - 1) * 0.5f) * -1.35f)), 180f, i);
                    if (enemy != null) row.Add(enemy);
                    at++;
                }
            }
            yield return new WaitForSeconds(1.2f);
            pilot.DroneShot("fila_paz", stage + new Vector3(0f, 2.3f, -12.5f), stage + Vector3.up * 1.4f, 46f, 700f);
            foreach (Enemy enemy in row) enemy.special.ServerStage(EnemyBehaviourHollow.ready);
            yield return new WaitForSeconds(1f);
            pilot.DroneShot("fila_guarda", stage + new Vector3(0f, 2.3f, -12.5f), stage + Vector3.up * 1.4f, 46f, 700f);
            pilot.DroneShot("fila_lado", stage + new Vector3(10.5f, 2.4f, -5.5f), stage + new Vector3(1f, 1.2f, 0f), 44f, 700f);
            pilot.DroneShot("fila_tras", stage + new Vector3(0f, 2.6f, 10.5f), stage + Vector3.up * 1.3f, 44f, 700f);
            foreach (Enemy enemy in row) if (enemy != null && enemy.IsSpawned) enemy.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator Photos()
        {
            yield return Stage(9f);
            yield return Parade();
            if (Flag("-soFila")) yield break;
            foreach (string id in Chosen())
            {
                int looks = Looks(id);
                Check(looks > 0 && Bare(id) == 0, $"{id}: {looks} aparências, {Bare(id)} peças sem malha");
                for (int i = 0; i < looks; i++)
                {
                    Enemy enemy = Statue(id, stage, 180f, i);
                    if (enemy == null) continue;
                    var hollow = (EnemyBehaviourHollow)enemy.special;
                    yield return new WaitForSeconds(0.9f);
                    Vector3 middle = stage + Vector3.up * enemy.height * 0.52f;
                    Snap($"{id}_{i}_a", middle, 0f + 20f, 0.5f, 3.6f, 42f);
                    Snap($"{id}_{i}_b", middle, 200f, 0.7f, 3.8f, 42f);
                    hollow.ServerStage(EnemyBehaviourHollow.ready);
                    yield return new WaitForSeconds(0.8f);
                    Snap($"{id}_{i}_c", middle, 38f, 0.4f, 3.9f, 42f);
                    Snap($"{id}_{i}_d", stage + Vector3.up * enemy.height * 0.86f, 12f, 0.12f, 1.5f, 42f);
                    enemy.NetworkObject.Despawn(true);
                    yield return new WaitForSeconds(0.2f);
                }
            }
        }

        static IEnumerator Strips()
        {
            yield return Stage(9f);
            Time.captureDeltaTime = 1f / 60f;
            string only = Option("-golpe", null);
            foreach (string id in Chosen())
            {
                int look = int.Parse(Option("-aparencia", "0"));
                GameObject prefab = Game.enemies.PrefabFor(id);
                if (prefab == null) continue;
                var plan = prefab.GetComponent<EnemyBehaviourHollow>();
                for (int k = 0; k < plan.blows.Length; k++)
                {
                    HollowBlow blow = plan.blows[k];
                    if (only != null && only != blow.clip) continue;
                    Enemy enemy = Statue(id, stage, 90f, look);
                    var hollow = (EnemyBehaviourHollow)enemy.special;
                    if (blow.bare) hollow.marks.Value = (byte)(hollow.rank == HollowRank.Captain ? 8 : 2);
                    hollow.ServerStage(EnemyBehaviourHollow.ready);
                    yield return new WaitForSeconds(0.7f);
                    hollow.ServerStage((byte)(EnemyBehaviourHollow.firstBlow + k));
                    float[] marks = { 0.12f, blow.hit.x * 0.75f, blow.hit.x - 0.03f, blow.hit.x + 0.02f, blow.hit.y, blow.hit.y + 0.12f, 0.85f };
                    float clock = 0f;
                    for (int m = 0; m < marks.Length;)
                    {
                        yield return null;
                        clock += Time.deltaTime;
                        if (clock < marks[m] * blow.seconds) continue;
                        Snap($"{id}_{blow.clip}_{m}", stage + Vector3.up * 1.05f + Vector3.right * 0.5f, 24f, 0.5f, 4.6f, 46f);
                        m++;
                    }
                    enemy.NetworkObject.Despawn(true);
                    yield return new WaitForSeconds(0.2f);
                }
                if (only != null && only != "morte") continue;
                Enemy victim = Statue(id, stage, 180f, look);
                ((EnemyBehaviourHollow)victim.special).ServerStage(EnemyBehaviourHollow.ready);
                yield return new WaitForSeconds(0.7f);
                victim.enabled = true;
                victim.ApplyDamage(new DamageInfo(9999f, victim.center, Vector3.back + Vector3.right * 0.4f, DamageSource.Bullet));
                float[] ends = { 0.1f, 0.3f, 0.5f, 0.75f, 1f, 1.5f, 2.6f, 4.2f, 5f };
                float age = 0f;
                for (int m = 0; m < ends.Length;)
                {
                    yield return null;
                    age += Time.deltaTime;
                    if (age < ends[m] + (id == "capitao_oco" ? 1.4f : 0f)) continue;
                    Snap($"{id}_morte_{m}", stage + Vector3.up * 0.75f, 24f, 0.7f, 4.4f, 46f);
                    m++;
                }
                yield return new WaitForSeconds(2.5f);
            }
            Time.captureDeltaTime = 0f;
        }
    }
}
