using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot71BILHA
    {
        static readonly string[] ids = { "afogado", "lanterna", "caranguejo_broca", "mergulhador" };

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
            good = 0;
            bad = 0;
            Mode("bilhaDesfile", Parade);
            Mode("bilhaGolpes", Blows);
            Mode("bilhaCena", Rooms);
            Mode("bilhaProva", Proof);
            Mode("bilhaFinal", Last);
            AutoPilot.ShareMode("bilhaProva");
            AutoPilot71CRIATURAS.Register();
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
            pilot.Note($"BILHA total: {good} OK, {bad} FALHA");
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
            string[] words = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(words, "-" + flag);
            return index >= 0 && index + 1 < words.Length ? words[index + 1] : null;
        }

        static bool Wanted(string id)
        {
            string only = Option("bilhaSo");
            return Game.enemies.PrefabFor(id) != null && (only == null || System.Array.IndexOf(only.Split(','), id) >= 0);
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
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = all.Count - 1; i >= 0; i--) if (i < all.Count && all[i] != null && all[i].IsSpawned) all[i].NetworkObject.Despawn(true);
        }

        static void Settle()
        {
            float best = -1f;
            for (int i = 0; i < 48; i++)
            {
                float angle = i * 7.5f * Mathf.Deg2Rad;
                Vector3 spot = EnemyManager.GroundAt(Deadzone.World(new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * 66f));
                float free = 0f;
                for (float reach = 2f; reach <= 11f; reach += 1.5f)
                {
                    if (Physics.CheckSphere(spot + Vector3.up * (reach + 0.6f), reach, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) break;
                    free = reach;
                }
                if (free <= best) continue;
                best = free;
                center = spot;
                ahead = -new Vector3(Mathf.Sin(angle + Deadzone.yaw * Mathf.Deg2Rad), 0f, Mathf.Cos(angle + Deadzone.yaw * Mathf.Deg2Rad));
            }
            right = Vector3.Cross(Vector3.up, ahead);
        }

        static IEnumerator Stand(PlayerAgent agent, Vector3 spot, Vector3 target)
        {
            Vector3 flat = target - spot;
            float yaw = Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg;
            if (agent.isLocal) agent.motor.Teleport(spot + Vector3.up * 0.1f, yaw);
            else
            {
                agent.ServerTeleport(spot + Vector3.up * 0.2f, yaw);
                float end = Time.time + 15f;
                while ((agent.transform.position - spot).magnitude > 2.5f && Time.time < end) yield return null;
            }
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Prepare(bool night)
        {
            player.vitals.godMode = true;
            SetClock(night, night ? 0.4f : 0.35f);
            Quiet();
            Settle();
            yield return Stand(player, EnemyManager.GroundAt(center + ahead * 14f), center);
            yield return new WaitForSeconds(2.5f);
        }

        static Enemy Place(string id, Vector3 spot, Vector3 toward, int look = -1)
        {
            Enemy enemy = Game.enemies.ServerSpawn(id, spot, 1f);
            if (enemy == null)
            {
                Check(false, "sem prefab: " + id);
                return null;
            }
            enemy.ServerFace(toward);
            enemy.special.ServerStage(0);
            enemy.aggroRange = 0f;
            UndeadBody body = enemy.GetComponent<UndeadBody>();
            if (look >= 0 && body != null) body.Wear(look % Mathf.Max(1, body.skins.Length) + 97 * (look % Mathf.Max(1, body.heads.Length)) * body.skins.Length, Deadzone.biome);
            return enemy;
        }

        static IEnumerator Clear(List<Enemy> line)
        {
            foreach (Enemy enemy in line) if (enemy != null && enemy.IsSpawned) enemy.NetworkObject.Despawn(true);
            line.Clear();
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Parade()
        {
            yield return Prepare(false);
            var line = new List<Enemy>();
            foreach (string id in ids)
            {
                if (!Wanted(id)) continue;
                Enemy model = Game.enemies.PrefabFor(id).GetComponent<Enemy>();
                UndeadBody body = model.GetComponent<UndeadBody>();
                int looks = body != null ? Mathf.Max(body.skins.Length, 1) : 1;
                float gap = model.height * 0.55f + model.radius * 1.6f;
                for (int i = 0; i < looks; i++) line.Add(Place(id, EnemyManager.GroundAt(center + right * ((i - (looks - 1) * 0.5f) * gap)), ahead, i));
                yield return new WaitForSeconds(0.9f);
                foreach (Enemy enemy in line) if (enemy != null) enemy.enabled = false;
                Vector3 middle = center + Vector3.up * model.height * 0.52f;
                float back = model.height * 1.7f + model.radius * 2f + looks * 0.5f;
                pilot.DroneShot("d_" + id + "_a_frente", middle + ahead * back + right * 0.8f + Vector3.up * 0.4f, middle, 55f, 300f);
                pilot.DroneShot("d_" + id + "_b_costas", middle - ahead * back - right * 1.2f + Vector3.up * 0.7f, middle, 55f, 300f);
                pilot.DroneShot("d_" + id + "_c_lado", middle + right * back + ahead * 0.6f + Vector3.up * 0.3f, middle, 55f, 300f);
                pilot.DroneShot("d_" + id + "_d_rosto", middle + ahead * (model.height * 0.75f + model.radius) + right * 0.5f + Vector3.up * model.height * 0.36f, middle + Vector3.up * model.height * 0.3f, 50f, 300f);
                SetClock(true, 0.4f);
                yield return new WaitForSeconds(1.2f);
                pilot.DroneShot("d_" + id + "_e_noite", middle + ahead * back + right * 0.8f + Vector3.up * 0.4f, middle, 55f, 300f);
                pilot.DroneShot("d_" + id + "_f_40m", middle + ahead * 40f + Vector3.up * 1.2f, middle, 30f, 300f);
                SetClock(false, 0.35f);
                yield return Clear(line);
                yield return new WaitForSeconds(0.8f);
            }
        }

        static IEnumerator Blows()
        {
            yield return Prepare(false);
            foreach (string id in ids)
            {
                if (!Wanted(id)) continue;
                yield return Film(id, "anda", 0, 10f, 6, 0.3f, false);
                yield return Film(id, "bate", 0, 2.4f, 16, 0.14f, false);
                yield return Scenes(id);
                yield return Film(id, "morre", 0, 5f, 8, 0.2f, true);
            }
        }

        static IEnumerator Scenes(string id)
        {
            switch (id)
            {
                case "afogado":
                    yield return Film(id, "espera", 1, 11f, 2, 0.6f, false);
                    yield return Film(id, "levanta", 2, 7f, 10, 0.16f, false);
                    yield return Film(id, "cospe", 3, 7f, 34, 0.14f, false);
                    break;
                case "lanterna":
                    yield return Film(id, "atrai", 1, 13f, 3, 0.6f, false);
                    yield return Film(id, "bote", 2, 6f, 16, 0.13f, false);
                    yield return Film(id, "clarao", 5, 9f, 14, 0.16f, false);
                    yield return Film(id, "tonta", 6, 9f, 6, 0.3f, false);
                    break;
                case "caranguejo_broca":
                    yield return Film(id, "cava", 2, 9f, 24, 0.17f, false);
                    yield return Film(id, "investe", 6, 9f, 16, 0.15f, false);
                    yield return Film(id, "preso", 8, 9f, 6, 0.4f, false);
                    break;
                case "mergulhador":
                    yield return Film(id, "pancada", 1, 3f, 16, 0.16f, false);
                    yield return Film(id, "giro", 3, 3f, 14, 0.11f, false);
                    yield return Film(id, "ancora", 4, 9f, 20, 0.12f, false);
                    yield return Film(id, "vidro", 22, 7f, 9, 0.35f, false);
                    break;
            }
        }

        static IEnumerator Last()
        {
            yield return Prepare(false);
            yield return Film("afogado", "anda", 0, 10f, 3, 0.35f, false);
            yield return Film("afogado", "levanta", 2, 7f, 5, 0.25f, false);
            yield return Film("afogado", "cospe", 3, 7f, 14, 0.24f, false);
            yield return Film("lanterna", "anda", 0, 10f, 3, 0.35f, false);
            yield return Film("lanterna", "bote", 2, 6f, 6, 0.24f, false);
            yield return Film("caranguejo_broca", "cava", 2, 9f, 7, 0.16f, false);
            yield return Film("caranguejo_broca", "morre", 0, 5f, 4, 0.4f, true);
            yield return Film("mergulhador", "giro", 3, 3f, 8, 0.17f, false);
            yield return Film("mergulhador", "vidro", 22, 7f, 5, 0.5f, false);
            yield return Film("mergulhador", "morre", 0, 5f, 4, 0.6f, true);
            SetClock(true, 0.4f);
            yield return Stand(player, EnemyManager.GroundAt(center + ahead * 14f), center);
            var line = new List<Enemy>();
            for (int i = 0; i < ids.Length; i++) line.Add(Place(ids[i], EnemyManager.GroundAt(center + right * ((i - 1.5f) * 2.9f)), ahead, i));
            yield return new WaitForSeconds(0.6f);
            if (line[1] != null) line[1].special.ServerStage(1);
            yield return new WaitForSeconds(2.5f);
            Vector3 middle = center + Vector3.up * 1.1f;
            pilot.DroneShot("noite_perto", middle + ahead * 8f + Vector3.up * 0.6f, middle, 62f, 300f);
            Vector3 far = ahead;
            for (int i = 0; i < 72; i++)
            {
                Vector3 way = Quaternion.Euler(0f, (i % 2 == 0 ? 1 : -1) * i * 2.5f, 0f) * ahead;
                if (Physics.Raycast(middle + Vector3.up * 0.8f, way, 40f, Layers.worldMask | Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                far = way;
                break;
            }
            pilot.DroneShot("noite_40m", middle + far * 40f + Vector3.up * 0.8f, middle, 24f, 300f);
            yield return Clear(line);
            SetClock(false, 0.35f);
            yield return Rooms();
        }

        static IEnumerator Film(string id, string scene, int stage, float distance, int frames, float step, bool kill)
        {
            Vector3 spot = EnemyManager.GroundAt(center - ahead * 3f);
            yield return Stand(player, EnemyManager.GroundAt(spot + ahead * distance), spot + Vector3.up);
            Enemy enemy = Game.enemies.ServerSpawn(id, spot, 1f);
            if (enemy == null)
            {
                Check(false, "sem prefab: " + id);
                yield break;
            }
            enemy.ServerFace(ahead);
            enemy.special.ServerStage(0);
            enemy.ServerHunt(player);
            yield return new WaitForSeconds(0.4f);
            enemy.special.ServerStage((byte)stage);
            if (kill)
            {
                yield return new WaitForSeconds(0.4f);
                enemy.ServerKill();
            }
            Transform head = enemy.headHit != null ? enemy.GetComponent<UndeadBody>()?.head : null;
            Vector3 mean = Vector3.zero;
            int count = 0;
            for (int i = 0; i < frames && enemy != null; i++)
            {
                Vector3 at = enemy.transform.position + Vector3.up * enemy.height * 0.5f;
                float back = 1.4f + enemy.height * 1.15f + enemy.radius;
                pilot.DroneShot($"g_{id}_{scene}_{i:00}", at + right * back + ahead * back * 0.55f + Vector3.up * 0.5f, at + ahead * 0.5f, 52f, 300f);
                if (head != null && enemy.isAlive)
                {
                    mean += enemy.transform.InverseTransformPoint(head.position + head.up * 0.27f + head.forward * 0.03f);
                    count++;
                }
                yield return new WaitForSeconds(step);
            }
            if (count > 0) pilot.Note($"{id} {scene}: cabeça em {mean / count:F2}, alvo {enemy.headCenter:F2}");
            if (enemy != null && enemy.IsSpawned) enemy.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.4f);
        }

        static bool FindDen(string id, out Vector3 den)
        {
            den = Vector3.zero;
            foreach (Deadzone.Shelter shelter in Deadzone.shelters)
            {
                if (shelter.set == null) continue;
                foreach (DeadzoneSet.Spot[] list in new[] { shelter.set.dens, shelter.set.lairs })
                {
                    foreach (DeadzoneSet.Spot spot in list)
                    {
                        if (spot.kind != id) continue;
                        den = shelter.World(spot.position);
                        return true;
                    }
                }
            }
            return false;
        }

        static IEnumerator Rooms()
        {
            player.vitals.godMode = true;
            Quiet();
            foreach (string id in ids)
            {
                if (!Wanted(id)) continue;
                if (!FindDen(id, out Vector3 den))
                {
                    pilot.Note("sem toca no mapa para " + id);
                    continue;
                }
                yield return Stand(player, den, den + Vector3.forward);
                yield return new WaitForSeconds(2.5f);
                Vector3 way = Vector3.forward;
                float longest = 0f;
                for (int i = 0; i < 24; i++)
                {
                    Vector3 direction = Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward;
                    float reach = Physics.SphereCast(den + Vector3.up * 1.3f, 0.35f, direction, out RaycastHit hit, 14f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) ? hit.distance : 14f;
                    if (reach <= longest) continue;
                    longest = reach;
                    way = direction;
                }
                yield return Stand(player, DeadzoneHorde.SpotNear(den + way * Mathf.Max(1f, longest - 1.5f), 1f), den);
                Enemy enemy = Game.enemies.ServerSpawn(id, DeadzoneHorde.SpotNear(den, 1f), 1f, true);
                if (enemy == null) continue;
                enemy.ServerFace(way);
                yield return new WaitForSeconds(0.6f);
                for (int i = 0; i < 7 && enemy != null; i++)
                {
                    if (i == 2) enemy.ServerHunt(player);
                    if (i == 4) enemy.special.ServerStage((byte)2);
                    Vector3 eye = player.eyePosition;
                    pilot.DroneShot($"s_{id}_{i:00}", eye, enemy.transform.position + Vector3.up * enemy.height * 0.5f, 62f, 200f);
                    yield return new WaitForSeconds(i < 2 ? 0.3f : 0.6f);
                }
                if (enemy != null && enemy.IsSpawned) enemy.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
        }
    }
}
