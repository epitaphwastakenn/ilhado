using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot71BDESERTO
    {
        struct Take
        {
            public string clip;
            public float[] at;
            public float speed;
        }

        static AutoPilot pilot;
        static PlayerAgent player;
        static bool running;
        static int good;
        static int bad;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Register()
        {
            pilot = null;
            player = null;
            running = false;
            good = 0;
            bad = 0;
            Mode("bdFotos", Photos);
            Mode("bdProva", Proof);
            AutoPilot.ShareMode("bdProva");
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
            pilot.Note($"BDESERTO total: {good} OK, {bad} FALHA");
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
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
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

        static bool Stage(string kind, out Vector3 spot, out Vector3 ahead)
        {
            spot = Vector3.zero;
            ahead = Vector3.forward;
            float best = 0f;
            foreach (Deadzone.Shelter shelter in Deadzone.shelters)
            {
                if (shelter.set == null) continue;
                foreach (DeadzoneSet.Spot den in shelter.set.dens)
                {
                    if (kind != null && den.kind != kind) continue;
                    Vector3 feet = shelter.World(den.position);
                    float room = 20f;
                    float longest = 0f;
                    Vector3 way = Vector3.forward;
                    for (int i = 0; i < 24; i++)
                    {
                        Vector3 direction = Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward;
                        float reach = Physics.Raycast(feet + Vector3.up * 1.2f, direction, out RaycastHit hit, 20f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.distance : 20f;
                        room = Mathf.Min(room, reach);
                        if (reach <= longest) continue;
                        longest = reach;
                        way = direction;
                    }
                    float worth = Mathf.Min(room, 4f) * 3f + longest;
                    if (worth <= best) continue;
                    best = worth;
                    spot = feet;
                    ahead = way;
                }
            }
            return best > 0f;
        }

        static IEnumerator Stand(PlayerAgent who, Vector3 feet, Vector3 toward)
        {
            float yaw = Quaternion.LookRotation(Flat(toward - feet).sqrMagnitude > 0.01f ? Flat(toward - feet) : Vector3.forward).eulerAngles.y;
            who.ServerTeleport(feet + Vector3.up * 0.1f, yaw);
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator Photos()
        {
            string only = Option("-bdSo");
            player.vitals.godMode = true;
            Quiet();
            if (!Stage(Option("-bdSala"), out Vector3 spot, out Vector3 ahead))
            {
                Check(false, "sem sala para fotografar");
                yield break;
            }
            pilot.Note($"sala em {Deadzone.Local(spot)}");
            Vector3 corner = -ahead - Vector3.Cross(Vector3.up, ahead);
            float room = Physics.Raycast(spot + Vector3.up * 1.2f, corner.normalized, out RaycastHit wall, 9f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? wall.distance - 0.8f : 8f;
            yield return Stand(player, spot + corner.normalized * Mathf.Max(1.5f, room), spot);
            yield return new WaitForSeconds(4f);
            foreach (string id in new[] { "parasita", "cientista", "vidente", "couracado" })
            {
                if (only != null && only != id || Game.enemies.PrefabFor(id) == null) continue;
                yield return Portrait(id, spot, ahead);
            }
            player.vitals.godMode = false;
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-bdProva") >= 0) yield return Proof();
        }

        static Take[] TakesOf(string id)
        {
            switch (id)
            {
                case "parasita":
                    return new[]
                    {
                        new Take { clip = "andar", speed = 1.4f, at = new[] { 0.2f, 0.37f, 0.54f } },
                        new Take { clip = "correr", speed = 5.8f, at = new[] { 0.3f, 0.36f, 0.42f, 0.48f } },
                        new Take { clip = "bicada", at = new[] { 0.3f, 0.42f } },
                        new Take { clip = "bote", at = new[] { 0.42f } },
                        new Take { clip = "voo", at = new[] { 0.3f } },
                        new Take { clip = "tonto", at = new[] { 0.3f, 1.1f } },
                        new Take { clip = "morte", at = new[] { 0.25f, 0.6f, 1.6f } }
                    };
                case "cientista":
                    return new[]
                    {
                        new Take { clip = "andar", speed = 1.3f, at = new[] { 0.3f, 0.6f, 0.9f } },
                        new Take { clip = "correr", speed = 3.3f, at = new[] { 0.3f, 0.5f } },
                        new Take { clip = "garra", at = new[] { 0.44f, 0.6f } },
                        new Take { clip = "chicote", at = new[] { 0.6f, 0.86f, 1.15f } },
                        new Take { clip = "morte", at = new[] { 0.3f, 0.65f, 2.3f } },
                        new Take { clip = "parto", at = new[] { 0.55f, 1.1f, 2.3f } }
                    };
                case "vidente":
                    return new[]
                    {
                        new Take { clip = "andar", speed = 1.7f, at = new[] { 0.3f, 0.6f, 0.9f } },
                        new Take { clip = "carga", at = new[] { 0.5f, 1.15f } },
                        new Take { clip = "disparo", at = new[] { 0.2f } },
                        new Take { clip = "pulso", at = new[] { 0.45f, 0.68f } },
                        new Take { clip = "tonto", at = new[] { 0.25f, 0.9f } },
                        new Take { clip = "morte", at = new[] { 0.6f, 1.4f, 2.5f } }
                    };
                case "couracado":
                    return new[]
                    {
                        new Take { clip = "andar", speed = 1.7f, at = new[] { 0.3f, 0.7f } },
                        new Take { clip = "preparo", at = new[] { 0.45f, 1.05f } },
                        new Take { clip = "investida", at = new[] { 0.3f } },
                        new Take { clip = "pancada", at = new[] { 0.8f, 1.12f, 1.4f } },
                        new Take { clip = "giro", at = new[] { 0.6f, 1.05f } },
                        new Take { clip = "tonto", at = new[] { 1.2f } },
                        new Take { clip = "morte", at = new[] { 0.5f, 1.4f, 2.9f } }
                    };
                default: return new Take[0];
            }
        }

        static IEnumerator Portrait(string id, Vector3 spot, Vector3 ahead)
        {
            Vector3 right = Vector3.Cross(Vector3.up, ahead);
            Enemy enemy = Game.enemies.ServerSpawn(id, spot, 1f, true);
            Check(enemy != null, "prefab " + id);
            if (enemy == null) yield break;
            enemy.enabled = false;
            enemy.ServerFace(ahead);
            yield return new WaitForSeconds(1f);
            AlienBody body = enemy.GetComponent<AlienBody>();
            float tall = enemy.height;
            Vector3 middle = spot + Vector3.up * tall * 0.55f;
            float back = 1.1f + tall * 1.25f;
            pilot.DroneShot(id + "_a1_frente", middle + (ahead + right * 0.35f).normalized * back + Vector3.up * tall * 0.2f, middle, 50f, 300f);
            pilot.DroneShot(id + "_a2_lado", middle + right * back, middle, 50f, 300f);
            pilot.DroneShot(id + "_a3_costas", middle - (ahead * 0.9f - right * 0.5f).normalized * back + Vector3.up * tall * 0.25f, middle, 50f, 300f);
            pilot.DroneShot(id + "_a4_longe", middle + ahead * 9f + Vector3.up * 0.7f, middle, 45f, 300f);
            foreach (Take take in TakesOf(id))
            {
                bool walks = take.speed > 0f;
                if (!walks) body.Play(take.clip, 0.05f);
                body.slack = take.clip == "chicote" ? 0.12f : 1f;
                float clock = 0f;
                int shot = 0;
                Vector3 start = spot - ahead * (walks ? take.speed * 0.35f : 0f);
                while (shot < take.at.Length)
                {
                    if (walks) enemy.transform.position = start + ahead * (take.speed * clock);
                    yield return null;
                    clock += Time.deltaTime;
                    if (clock < take.at[shot]) continue;
                    Vector3 at = enemy.transform.position + Vector3.up * tall * 0.5f;
                    pilot.DroneShot($"{id}_b_{take.clip}_{shot}", at + (right + ahead * 0.55f).normalized * back * 1.1f + Vector3.up * tall * 0.15f, at, 50f, 300f);
                    shot++;
                }
                enemy.transform.position = spot;
                body.Stop(0.1f);
                yield return new WaitForSeconds(0.3f);
            }
            enemy.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.3f);
        }

        static Vector3 Open()
        {
            Vector3 gate = Deadzone.World(new Vector3(0f, 0f, Deadzone.radius + 55f));
            gate.y = Game.terrain.GetHeight(gate.x, gate.z);
            return gate;
        }

        static IEnumerator Proof()
        {
            if (!Game.isHost)
            {
                yield return Follow();
                yield break;
            }
            string only = Option("-bdSo");
            bool pair = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-bdDupla") >= 0;
            if (pair)
            {
                yield return Until(() => Guest() != null && Guest().isAlive && Guest().isIdentified, 90f);
                yield return new WaitForSeconds(5f);
            }
            Quiet();
            PlayerAgent prey = pair ? Guest() : player;
            string who = pair ? "visitante" : "dono";
            if (only == null || only == "parasita") yield return Parasite(prey, who);
            if (only == null || only == "cientista") yield return Host(prey, who);
            if (only == null || only == "vidente") yield return Seer(prey, who);
            if (only == null || only == "couracado") yield return Bulwark(prey, who);
            if (!pair && (only == null || only == "sumico")) yield return Blinks(prey);
        }

        static IEnumerator Follow()
        {
            float next = 0f;
            while (true)
            {
                if (EnemyBehaviourParasite.Prompt(player) != null && Time.time >= next)
                {
                    next = Time.time + 0.2f;
                    GameInput.SimulatePress(GameButton.Interact);
                }
                yield return null;
            }
        }

        static IEnumerator Fresh(PlayerAgent prey, Vector3 spot)
        {
            if (!prey.isAlive)
            {
                Game.session.RespawnPlayer(prey, false);
                yield return Until(() => prey.isAlive, 5f);
            }
            prey.vitals.godMode = false;
            for (float end = Time.time + 25f; Time.time < end;)
            {
                yield return Stand(prey, spot, spot + Vector3.forward);
                if (Flat(prey.transform.position - spot).magnitude < 2.5f) break;
            }
            float gap = Flat(prey.transform.position - spot).magnitude;
            if (gap >= 2.5f) Check(false, $"jogador não chegou ao lugar da prova, ficou a {gap:0.0} m");
            yield return Until(() => !prey.vitals.isProtected, 40f);
            prey.vitals.health.Value = prey.vitals.maxHealth;
        }
    }
}
