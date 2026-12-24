using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot71BTUNDRA
    {
        static readonly string[] ids = { "lobo_mutante", "alce_mutante", "corvos_mutantes", "liquidador", "urso_mutante" };

        static AutoPilot pilot;
        static PlayerAgent player;
        static bool running;
        static int good;
        static int bad;
        static Vector3 center;
        static Vector3 ahead;
        static Vector3 right;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Register()
        {
            pilot = null;
            player = null;
            running = false;
            good = bad = 0;
            Mode("btDesfile", Parade);
            Mode("btGolpes", Blows);
            Mode("btProva", Proof);
            Mode("btToca", Dens);
            Mode("btFinal", Final);
            AutoPilot.ShareMode("btProva");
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

        static IEnumerator Whole(IEnumerator script)
        {
            yield return script;
            if (!Game.isHost) yield break;
            pilot.Note($"BTUNDRA total: {good} OK, {bad} FALHA");
            yield return new WaitForSeconds(1f);
            pilot.Leave();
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
            int index = System.Array.IndexOf(args, flag);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
        }

        static bool Wanted(string id)
        {
            string only = Option("-btSo");
            return only == null || only.Contains(id);
        }

        static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);

        static IEnumerator Wait(float seconds)
        {
            yield return new WaitForSeconds(seconds);
        }

        static IEnumerator Until(System.Func<bool> ready, float limit)
        {
            float end = Time.time + limit;
            while (!ready() && Time.time < end) yield return null;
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
            Game.enemies.roamerInterval = 100000f;
            Game.enemies.roamerFirstDelay = 100000f;
            Clear();
        }

        static void Clear()
        {
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = all.Count - 1; i >= 0; i--) if (i < all.Count && all[i] != null && all[i].IsSpawned) all[i].NetworkObject.Despawn(true);
        }

        static void Settle()
        {
            float best = -1f;
            for (int i = 0; i < 72; i++)
            {
                float angle = i * 5f * Mathf.Deg2Rad;
                float away = i % 2 == 0 ? 66f : 82f;
                Vector3 spot = EnemyManager.GroundAt(Deadzone.World(new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * away));
                float free = 0f;
                for (float reach = 2f; reach <= 11f; reach += 1.5f)
                {
                    if (Physics.CheckSphere(spot + Vector3.up * (reach + 0.6f), reach, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) break;
                    free = reach;
                }
                if (free <= best) continue;
                best = free;
                center = spot;
                float turn = angle + Deadzone.yaw * Mathf.Deg2Rad;
                ahead = -new Vector3(Mathf.Sin(turn), 0f, Mathf.Cos(turn));
            }
            right = Vector3.Cross(Vector3.up, ahead);
        }

        static IEnumerator Stand(Vector3 spot, Vector3 target)
        {
            Vector3 flat = target - spot;
            player.motor.Teleport(spot + Vector3.up * 0.1f, Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg);
            yield return Wait(0.5f);
        }

        static IEnumerator Prepare()
        {
            player.vitals.godMode = true;
            SetClock(false, 0.35f);
            Quiet();
            Settle();
            yield return Stand(EnemyManager.GroundAt(center + ahead * 15f), center);
            yield return Wait(2f);
            Clear();
        }

        static Enemy Place(string id, Vector3 spot, Vector3 facing)
        {
            Enemy enemy = Game.enemies.ServerSpawn(id, EnemyManager.GroundAt(spot), 1f);
            if (enemy == null)
            {
                Check(false, "sem prefab: " + id);
                return null;
            }
            enemy.ServerFace(facing);
            return enemy;
        }

        static float Reach(Enemy enemy) => enemy.enemyId == "urso_mutante" ? 4.8f : enemy.enemyId == "alce_mutante" ? 4.4f : enemy.enemyId == "liquidador" ? 2.9f : 2.7f;

        static IEnumerator Parade()
        {
            yield return Prepare();
            foreach (string id in ids)
            {
                if (!Wanted(id)) continue;
                Enemy enemy = Place(id, center, ahead);
                if (enemy == null) continue;
                enemy.aggroRange = 0f;
                yield return Wait(0.9f);
                enemy.enabled = false;
                Views(enemy, id);
                enemy.enabled = true;
                enemy.NetworkObject.Despawn(true);
                yield return Wait(0.3f);
            }
            var line = new List<Enemy>();
            float[] places = { -4.6f, 3.1f, 0.2f, -1.7f, 5.8f };
            for (int i = 0; i < ids.Length; i++)
            {
                Enemy enemy = Place(ids[i], center + right * places[i] - ahead * (i == 1 || i == 4 ? 1f : 0f), ahead);
                if (enemy == null) continue;
                enemy.aggroRange = 0f;
                line.Add(enemy);
            }
            yield return Wait(1f);
            foreach (Enemy enemy in line) enemy.enabled = false;
            Vector3 middle = center + Vector3.up * 1.2f + right * 0.6f;
            pilot.DroneShot("familia_dia", middle + ahead * 8.5f + Vector3.up * 0.6f, middle, 60f, 400f);
            SetClock(true, 0.45f);
            yield return Wait(3f);
            pilot.DroneShot("familia_noite", middle + ahead * 8.5f + Vector3.up * 0.6f, middle, 60f, 400f);
        }

        static void Views(Enemy enemy, string name)
        {
            float back = Reach(enemy);
            Vector3 at = enemy.transform.position + Vector3.up * enemy.height * 0.5f;
            Vector3 front = enemy.transform.forward;
            Vector3 side = enemy.transform.right;
            pilot.DroneShot(name + "_a_frente", at + (front * 0.86f + side * 0.5f) * back + Vector3.up * 0.4f, at, 50f, 300f);
            pilot.DroneShot(name + "_b_lado", at + side * back + Vector3.up * 0.2f, at, 50f, 300f);
            pilot.DroneShot(name + "_c_costas", at - (front * 0.86f - side * 0.5f) * back + Vector3.up * 0.6f, at, 50f, 300f);
            Vector3 face = enemy.headRadius > 0f ? enemy.transform.TransformPoint(enemy.headCenter) : at;
            pilot.DroneShot(name + "_d_rosto", face + (front * 0.9f - side * 0.44f) * (0.7f + back * 0.3f) + Vector3.up * 0.1f, face, 45f, 300f);
        }

        static IEnumerator Blows()
        {
            yield return Prepare();
            yield return Film("lobo_mutante", "ronda", 0, 6.5f, 8, 0.3f, null);
            yield return Film("lobo_mutante", "bote", 2, 5.5f, 11, 0.12f, null);
            yield return Film("lobo_mutante", "morde", 5, 1.9f, 9, 0.13f, null);
            yield return Film("lobo_mutante", "cabeca", 32, 7f, 4, 0.4f, null);
            yield return Film("lobo_mutante", "uiva", 6, 7f, 4, 0.4f, null);
            yield return Film("lobo_mutante", "morre", 0, 7f, 7, 0.2f, enemy => enemy.ServerKill());
            yield return Film("alce_mutante", "anda", 0, 16f, 6, 0.25f, enemy => enemy.special.ServerStage(0));
            yield return Film("alce_mutante", "investe", 1, 13f, 14, 0.16f, null);
            yield return Film("alce_mutante", "chifra", 4, 2.6f, 8, 0.15f, null);
            yield return Film("alce_mutante", "coice", 5, 8f, 7, 0.14f, null);
            yield return Film("alce_mutante", "tonto", 3, 8f, 4, 0.4f, null);
            yield return Film("alce_mutante", "morre", 0, 9f, 8, 0.24f, enemy => enemy.ServerKill());
            yield return Film("corvos_mutantes", "pousados", 0, 14f, 3, 0.5f, enemy => enemy.special.ServerStage(0));
            yield return Film("corvos_mutantes", "voam", 1, 6f, 14, 0.3f, null);
            yield return Film("corvos_mutantes", "caem", 2, 6f, 7, 0.16f, enemy => enemy.ServerKill());
            yield return Film("liquidador", "anda", 0, 12f, 6, 0.25f, enemy => enemy.special.ServerStage(0));
            yield return Film("liquidador", "jato", 1, 4.6f, 13, 0.2f, null);
            yield return Film("liquidador", "golpe", 3, 1.8f, 7, 0.16f, null);
            yield return Film("liquidador", "estoura", 4, 7f, 20, 0.22f, null);
            yield return Film("liquidador", "morre", 0, 8f, 12, 0.24f, enemy => enemy.ServerKill());
            yield return Film("urso_mutante", "ruge", 1, 10f, 5, 0.35f, null);
            yield return Film("urso_mutante", "patada", 2, 3f, 9, 0.16f, null);
            yield return Film("urso_mutante", "esmaga", 3, 4f, 13, 0.2f, null);
            yield return Film("urso_mutante", "investe", 4, 15f, 12, 0.2f, null);
            yield return Film("urso_mutante", "sopra", 6, 9f, 5, 0.4f, null);
            yield return Film("urso_mutante", "morre", 0, 10f, 9, 0.3f, enemy => enemy.ServerKill());
        }

        static IEnumerator Final()
        {
            yield return Prepare();
            yield return Film("lobo_mutante", "bote", 2, 5.5f, 9, 0.14f, null);
            yield return Film("lobo_mutante", "morde", 5, 1.9f, 6, 0.17f, null);
            yield return Film("alce_mutante", "investe", 1, 13f, 6, 0.32f, null);
            yield return Film("liquidador", "jato", 1, 4.6f, 7, 0.36f, null);
            yield return Film("liquidador", "estoura", 4, 7f, 12, 0.36f, null);
            yield return Film("urso_mutante", "esmaga", 3, 4f, 7, 0.36f, null);
            yield return Film("urso_mutante", "sopra", 6, 9f, 3, 0.5f, null);
            Enemy giant = Game.enemies.ServerSpawnChampion("lobo_mutante", center, player);
            Check(giant != null, "lobo gigante nasce");
            for (int i = 0; giant != null && i < 5; i++)
            {
                yield return Wait(0.7f);
                Vector3 at = giant.transform.position + Vector3.up * giant.height * 0.5f;
                pilot.DroneShot("gigante_" + i, at + right * 6f + ahead * 2.5f + Vector3.up * 0.6f, at, 55f, 300f);
            }
            if (giant != null) giant.NetworkObject.Despawn(true);
            SetClock(true, 0.45f);
            yield return Wait(2.5f);
            foreach (string id in ids)
            {
                if (!Wanted(id)) continue;
                Enemy enemy = Place(id, center, ahead);
                if (enemy == null) continue;
                enemy.aggroRange = 0f;
                yield return Wait(0.9f);
                enemy.enabled = false;
                Views(enemy, "noite_" + id);
                enemy.NetworkObject.Despawn(true);
                yield return Wait(0.2f);
            }
            if (Object.FindAnyObjectByType<DeadzoneHorde>(FindObjectsInactive.Include) != null) yield return Dens();
        }

        static float Farthest(EnemyBehaviourCrowFlock flock)
        {
            float far = 0f;
            for (int i = 0; i < flock.crows.Length; i++) far = Mathf.Max(far, Vector3.Distance(flock.crows[i].body.position, flock.transform.position));
            return far;
        }

        static IEnumerator Film(string id, string scene, int stage, float distance, int frames, float step, System.Action<Enemy> act)
        {
            if (!Wanted(id)) yield break;
            Vector3 spot = EnemyManager.GroundAt(center - ahead * 4f);
            yield return Stand(EnemyManager.GroundAt(spot + ahead * distance), spot + Vector3.up);
            Enemy enemy = Place(id, spot, scene == "coice" ? -ahead : ahead);
            if (enemy == null) yield break;
            yield return Wait(0.4f);
            enemy.ServerHunt(player);
            yield return Wait(0.35f);
            if (act != null) act(enemy);
            else if (stage != 0) enemy.special.ServerStage((byte)stage);
            for (int i = 0; i < frames && enemy != null; i++)
            {
                float back = Reach(enemy) * (id == "corvos_mutantes" ? 1.5f : 1.05f);
                Vector3 at = enemy.transform.position + Vector3.up * enemy.height * 0.55f;
                pilot.DroneShot($"g_{id}_{scene}_{i:00}", at + right * back + ahead * back * 0.45f + Vector3.up * 0.3f, at + ahead * 0.35f, 52f, 300f);
                yield return Wait(step);
            }
            if (enemy != null && enemy.IsSpawned) enemy.NetworkObject.Despawn(true);
            yield return Wait(0.3f);
        }

        static IEnumerator Dens()
        {
            player.vitals.godMode = true;
            SetClock(false, 0.35f);
            DeadzoneHorde horde = Object.FindAnyObjectByType<DeadzoneHorde>();
            if (horde == null)
            {
                Check(false, "sem criaturas na zona");
                yield break;
            }
            var count = new Dictionary<string, int>();
            for (int i = 0; i < horde.places.Count; i++) count[horde.places[i].enemyId] = count.TryGetValue(horde.places[i].enemyId, out int have) ? have + 1 : 1;
            foreach (KeyValuePair<string, int> pair in count) pilot.Note($"{pair.Key}: {pair.Value}");
            horde.enabled = false;
            foreach (string id in ids)
            {
                if (!Wanted(id)) continue;
                Check(count.ContainsKey(id), id + " tem lugar na zona");
                int shown = 0;
                for (int i = 0; i < horde.places.Count && shown < 2; i++)
                {
                    DeadzoneHorde.Seat seat = horde.places[i];
                    if (seat.enemyId != id) continue;
                    shown++;
                    Clear();
                    player.motor.Teleport(seat.den + Vector3.up * 0.2f, 0f);
                    yield return Wait(2.5f);
                    Enemy enemy = Game.enemies.ServerSpawn(id, seat.den, 1f, true);
                    if (enemy == null) continue;
                    enemy.aggroRange = 0f;
                    Vector3 view = Open(seat.den, Reach(enemy) * 1.35f);
                    player.motor.Teleport(seat.den + view * Mathf.Min(6f, view.magnitude * 1.2f), 0f);
                    enemy.ServerFace(Quaternion.Euler(0f, 24f, 0f) * view);
                    yield return Wait(0.8f);
                    Vector3 at = seat.den + Vector3.up * enemy.height * 0.55f;
                    pilot.DroneShot($"toca_{id}_{shown}", seat.den + view + Vector3.up * 1.5f, at, 62f, 300f);
                }
            }
        }

        static Vector3 Open(Vector3 den, float wanted)
        {
            Vector3 best = Vector3.forward;
            float longest = 0f;
            for (int i = 0; i < 24; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward;
                float reach = Physics.SphereCast(den + Vector3.up * 1.4f, 0.25f, way, out RaycastHit hit, wanted, Layers.worldMask, QueryTriggerInteraction.Ignore) ? hit.distance : wanted;
                if (reach <= longest) continue;
                longest = reach;
                best = way * Mathf.Max(0.6f, reach - 0.3f);
            }
            return best;
        }
    }
}
