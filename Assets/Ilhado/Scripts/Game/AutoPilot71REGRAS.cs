using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot71REGRAS
    {
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
        const string packId = "mochila_paraquedas";

        static AutoPilot pilot;
        static PlayerAgent player;
        static bool running;
        static bool jumping;
        static float glided;
        static int good;
        static int bad;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Register()
        {
            pilot = null;
            player = null;
            running = false;
            jumping = false;
            good = 0;
            bad = 0;
            Mode("rgAranha", Spider);
            Mode("rgLaser", Shooter);
            Mode("rgLaserAlvo", Duel);
            Mode("rgIma", Magnet);
            Mode("rgNome", Named);
            Mode("rgRevisao", Review);
            AutoPilot.ShareMode("rgAranha");
            AutoPilot.ShareMode("rgLaserAlvo");
            AutoPilot.ShareMode("rgRevisao");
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
            current.StartCoroutine(Hop());
        }

        static IEnumerator Whole(IEnumerator script)
        {
            yield return script;
            if (!Game.isHost) yield break;
            pilot.Note($"REGRAS total: {good} OK, {bad} FALHA");
            yield return new WaitForSeconds(1f);
            pilot.Leave();
        }

        static void Check(bool condition, string text)
        {
            if (condition) good++;
            else bad++;
            pilot.Note((condition ? "OK " : "FALHA ") + text);
        }

        static IEnumerator Hop()
        {
            while (true)
            {
                if (jumping && player.motor.isGrounded) GameInput.SimulatePress(GameButton.Jump);
                yield return null;
            }
        }

        static IEnumerator Until(System.Func<bool> ready, float limit)
        {
            float end = Time.time + limit;
            while (!ready() && Time.time < end) yield return null;
        }

        static Vector3 Ground(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);

        static Vector3 Find(float least, float most)
        {
            TerrainGenerator terrain = Game.terrain;
            var random = new System.Random(71);
            for (int i = 0; i < 40000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float reach = Mathf.Sqrt((float)random.NextDouble()) * terrain.islandRadius * 0.75f;
                Vector3 spot = Ground(new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach));
                if (spot.y < terrain.seaLevel + 3f || terrain.IsCaveFootprint(spot.x, spot.z) || Game.pois.IsSafeZone(spot)) continue;
                float dx = terrain.GetHeight(spot.x + 6f, spot.z) - terrain.GetHeight(spot.x - 6f, spot.z);
                float dz = terrain.GetHeight(spot.x, spot.z + 6f) - terrain.GetHeight(spot.x, spot.z - 6f);
                float slope = Mathf.Atan(new Vector2(dx, dz).magnitude / 12f) * Mathf.Rad2Deg;
                if (slope < least || slope > most) continue;
                if (Physics.CheckSphere(spot + Vector3.up * 14f, 11f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                return spot;
            }
            return Ground(player.transform.position);
        }

        static float Downhill(Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            var fall = new Vector3(terrain.GetHeight(spot.x - 3f, spot.z) - terrain.GetHeight(spot.x + 3f, spot.z), 0f, terrain.GetHeight(spot.x, spot.z - 3f) - terrain.GetHeight(spot.x, spot.z + 3f));
            return Quaternion.LookRotation(fall).eulerAngles.y;
        }

        static PlayerAgent Guest()
        {
            foreach (PlayerAgent other in Game.players) if (other != null && !other.isLocal) return other;
            return null;
        }

        static void Quiet()
        {
            foreach (EnemyCamp camp in Object.FindObjectsByType<EnemyCamp>()) camp.count = 0;
            Game.enemies.roamerInterval = 100000f;
            Game.enemies.roamerFirstDelay = 100000f;
            Clear();
        }

        static void Clear()
        {
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = all.Count - 1; i >= 0; i--) if (i < all.Count && all[i] != null && all[i].IsSpawned) all[i].NetworkObject.Despawn(true);
        }

        static IEnumerator Spider()
        {
            if (!Game.isHost)
            {
                yield return Follow();
                yield break;
            }
            bool wantsGuest = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-rgDupla") >= 0;
            if (wantsGuest) yield return Until(() => Guest() != null && Guest().motor.isPlaced | Guest().isAlive, 60f);
            yield return new WaitForSeconds(wantsGuest ? 6f : 1f);
            Quiet();
            PlayerAgent prey = wantsGuest ? Guest() : player;
            string who = wantsGuest ? "visitante" : "dono";
            Vector3 flat = Find(0f, 4f);
            Vector3 steep = Find(38f, 60f);
            pilot.Note($"plano em {flat}, encosta em {steep}");
            yield return Cling(prey, who + " parado no plano", flat, 0f, 0f);
            yield return Cling(prey, who + " caindo", flat, 55f, 0f);
            yield return Cling(prey, who + " na encosta", steep, 0f, Downhill(steep) + 180f);
            yield return Cling(prey, who + " no ar sobre a encosta", steep, 40f, Downhill(steep) + 180f);
            DebugCheats.Give(prey, packId, 1);
            yield return new WaitForSeconds(0.5f);
            yield return Cling(prey, who + " planando sem aranha", flat, 90f, 0f, true);
            yield return Cling(prey, who + " planando", flat, 90f, 0f);
            prey.inventory.ServerClear();
            yield return new WaitForSeconds(0.5f);
            yield return Shoved(prey, who + " no plano", flat, 0f, 0f);
            yield return Shoved(prey, who + " caindo", flat, 60f, 0f);
            yield return Shoved(prey, who + " na encosta", steep, 0f, Downhill(steep) + 180f);
            foreach (string id in new[] { "aranha_gelo", "zumbi_corredor", "mutante_brutal", "morcegao" }) yield return Hunted(prey, who + " pulando", id, flat);
        }

        static IEnumerator Ready(PlayerAgent prey, Vector3 spot, float height, float yaw)
        {
            if (!prey.isAlive)
            {
                Game.session.RespawnPlayer(prey, false);
                yield return Until(() => prey.isAlive, 5f);
                yield return new WaitForSeconds(1f);
            }
            prey.vitals.godMode = false;
            prey.vitals.health.Value = prey.vitals.maxHealth;
            prey.ServerTeleport(spot + Vector3.up * (height + 0.2f), yaw);
            yield return Until(() => (prey.transform.position - spot - Vector3.up * height).magnitude < 12f, 15f);
            prey.motor.ServerSoftenLanding();
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator Shoved(PlayerAgent prey, string label, Vector3 spot, float height, float yaw)
        {
            yield return Ready(prey, spot, height, yaw);
            Vector3 way = Quaternion.Euler(0f, yaw + 180f, 0f) * Vector3.forward;
            Vector3 start = prey.transform.position;
            float farthest = 0f;
            for (int hit = 0; hit < 4; hit++)
            {
                prey.motor.ServerKnock(way * 12f + Vector3.up * 5f);
                float until = Time.time + (hit < 3 ? 0.35f : 2f);
                while (Time.time < until)
                {
                    yield return null;
                    farthest = Mathf.Max(farthest, Flat(prey.transform.position - start).magnitude);
                }
            }
            Check(farthest > 1.5f && farthest < 9f, $"{label}: 4 pancadas fortes seguidas levam {farthest:0.0} m");
        }

        static IEnumerator Hunted(PlayerAgent prey, string label, string id, Vector3 spot)
        {
            yield return Ready(prey, spot, 0f, 0f);
            Enemy enemy = Game.enemies.ServerSpawn(id, Ground(spot + Vector3.forward * 7f), 1f);
            if (enemy == null)
            {
                Check(false, label + ": sem " + id);
                yield break;
            }
            enemy.ServerHunt(prey);
            jumping = true;
            float busy = 0f;
            float farthest = 0f;
            Vector3 mark = prey.transform.position;
            float window = 0f;
            float end = Time.time + 12f;
            float health = prey.vitals.health.Value;
            while (Time.time < end && prey.isAlive)
            {
                yield return null;
                if (enemy != null && enemy.passesPlayers) busy += Time.deltaTime;
                window += Time.deltaTime;
                if (window < 1f) continue;
                farthest = Mathf.Max(farthest, Flat(prey.transform.position - mark).magnitude);
                mark = prey.transform.position;
                window = 0f;
            }
            jumping = false;
            Check(farthest < 6f, $"{label} contra {id}: no máximo {farthest:0.0} m por segundo, {busy:0.0} s de ataque atravessando, perdeu {health - prey.vitals.health.Value:0} de vida");
            Clear();
            yield return new WaitForSeconds(0.5f);
        }

        static bool Pursued()
        {
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++) if (all[i] != null && all[i].isAlive && Flat(all[i].transform.position - player.transform.position).magnitude < 14f) return true;
            return false;
        }

        static IEnumerator Follow()
        {
            while (true)
            {
                if (player.motor.canOpenCanopy) GameInput.SimulatePress(GameButton.Jump);
                if (Pursued() && player.motor.isGrounded) GameInput.SimulatePress(GameButton.Jump);
                yield return null;
            }
        }

        static IEnumerator Cling(PlayerAgent prey, string label, Vector3 spot, float height, float yaw, bool alone = false)
        {
            if (!prey.isAlive)
            {
                Game.session.RespawnPlayer(prey, false);
                yield return Until(() => prey.isAlive, 5f);
                yield return new WaitForSeconds(1f);
            }
            prey.vitals.godMode = false;
            prey.vitals.health.Value = prey.vitals.maxHealth;
            bool glides = height > 60f;
            prey.ServerTeleport(spot + Vector3.up * (height + 0.2f), yaw);
            yield return Until(() => (prey.transform.position - spot - Vector3.up * height).magnitude < 12f, 15f);
            prey.motor.ServerSoftenLanding();
            yield return new WaitForSeconds(height > 0f ? 0.3f : 1f);
            if (glides && prey.isLocal)
            {
                yield return Until(() => prey.motor.canOpenCanopy, 4f);
                GameInput.SimulatePress(GameButton.Jump);
            }
            if (glides)
            {
                yield return Until(() => prey.motor.isGliding, 5f);
                yield return new WaitForSeconds(1.5f);
            }
            Vector3 at = prey.transform.position;
            Vector3 ahead = Quaternion.Euler(0f, prey.motor.yaw, 0f) * Vector3.forward;
            Enemy enemy = Game.enemies.ServerSpawn("aranha_gelo", at + ahead * 1.2f, 1f);
            yield return null;
            var leaper = enemy != null ? enemy.special as EnemyBehaviourLeaper : null;
            if (leaper == null)
            {
                Check(false, label + ": sem aranha");
                yield break;
            }
            ((Dictionary<ulong, float>)typeof(EnemyBehaviourLeaper).GetField("clingFree", hidden).GetValue(null)).Clear();
            if (alone) Clear();
            else typeof(EnemyBehaviourLeaper).GetMethod("Grab", hidden).Invoke(leaper, new object[] { prey });
            Vector3 start = prey.transform.position;
            Vector3 last = start;
            float clock = 0f;
            float fastest = 0f;
            float farthest = 0f;
            float window = 0f;
            Vector3 mark = start;
            while (clock < 3.6f)
            {
                yield return null;
                clock += Time.deltaTime;
                window += Time.deltaTime;
                Vector3 now = prey.transform.position;
                farthest = Mathf.Max(farthest, Flat(now - start).magnitude);
                if (window >= 0.25f)
                {
                    fastest = Mathf.Max(fastest, Flat(now - mark).magnitude / window);
                    mark = now;
                    window = 0f;
                }
                last = now;
            }
            if (alone) glided = farthest;
            float limit = glides ? glided + 6f : 5f;
            Check(farthest < limit && prey.isAlive, $"{label}: vivo {prey.isAlive}, planando {prey.motor.isGliding}, levado {farthest:0.0} m, mais rápido {fastest:0.0} m/s, altura {last.y - start.y:0.0} m");
            Clear();
            yield return new WaitForSeconds(0.4f);
        }
    }
}
