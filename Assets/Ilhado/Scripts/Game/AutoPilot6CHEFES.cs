using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot6CHEFES
    {
        static bool running;
        static AutoPilot pilot;
        static PlayerAgent player;
        static int good;
        static int bad;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            running = false;
            pilot = null;
            player = null;
            good = 0;
            bad = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            Mode("chMarch", March);
            Mode("chSiege", Siege);
        }

        static void Mode(string flag, System.Func<IEnumerator> script) => AutoPilot.RegisterMode(flag, (current, agent, t) => Drive(current, agent, t, script));

        static void Drive(AutoPilot current, PlayerAgent agent, float t, System.Func<IEnumerator> script)
        {
            if (t < 1f || running) return;
            running = true;
            pilot = current;
            player = agent;
            agent.vitals.godMode = true;
            pilot.Once("timeout");
            current.StartCoroutine(Whole(script()));
        }

        static IEnumerator Whole(IEnumerator script)
        {
            yield return script;
            pilot.Note($"CHEFES total: {good} OK, {bad} FALHA");
            pilot.Leave();
        }

        static void Check(bool condition, string text)
        {
            if (condition) good++;
            else bad++;
            pilot.Note((condition ? "OK " : "FALHA ") + text);
        }

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static Vector3 Grounded(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static IEnumerator Go(Vector3 point)
        {
            player.ServerTeleport(Grounded(point) + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator March()
        {
            float scale = float.Parse(Option("-chScale", "4"));
            var watch = System.Diagnostics.Stopwatch.StartNew();
            BossRoute.Ensure();
            pilot.Note($"malha de caminhos: {watch.Elapsed.TotalMilliseconds:0.0} ms, {BossRoute.openCells} de {BossRoute.cells} células livres");
            Vector3 arena = Game.pois.bossArena;
            var path = new List<Vector3>();
            string[] ids = Option("-chBoss", string.Join(",", Game.world.map.bosses)).Split(',');
            foreach (string id in ids)
            {
                Vector3 hide = Vector3.zero;
                float far = 0f;
                for (int i = 0; i < 400; i++)
                {
                    Vector2 around = Random.insideUnitCircle * 500f;
                    var spot = new Vector3(around.x, 0f, around.y);
                    float distance = BossBase.PlanarDistance(spot, arena);
                    if (!Game.terrain.IsLand(spot.x, spot.z) || Game.pois.IsInsidePoi(spot, 30f) || distance < 230f || distance > 380f || !BossRoute.IsOpen(spot)) continue;
                    watch.Restart();
                    if (!BossRoute.Find(arena, spot, path)) continue;
                    hide = spot;
                    far = distance;
                    break;
                }
                pilot.Note($"{id}: jogador a {far:0} m, caminho com {path.Count} pontos em {watch.Elapsed.TotalMilliseconds:0.0} ms");
                yield return Go(hide);
                BossBase boss = Game.bosses.ServerSpawnDebug(id, arena);
                if (boss == null) continue;
                yield return new WaitForSeconds(boss.introDuration + 1f);
                boss.ServerSetHealth01(0.7f);
                float before = boss.health.Value;
                boss.ServerMarchNow();
                boss.ApplyDamage(new DamageInfo(1f, boss.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                before = boss.health.Value;
                Time.timeScale = scale;
                float started = Time.time;
                Vector3 last = boss.transform.position;
                float walked = 0f;
                float still = 0f;
                float worst = 0f;
                var seen = new List<string>();
                BossErrand shown = BossErrand.None;
                bool reached = false;
                int crushed = 0;
                while (Time.time - started < 260f && boss != null && boss.IsSpawned)
                {
                    yield return new WaitForSeconds(1f);
                    float step = BossBase.PlanarDistance(boss.transform.position, last);
                    last = boss.transform.position;
                    walked += step;
                    still = step < 0.5f && boss.isMarching && !boss.isRampaging ? still + 1f : 0f;
                    worst = Mathf.Max(worst, still);
                    if (boss.currentErrand != shown)
                    {
                        shown = boss.currentErrand;
                        seen.Add(shown + "@" + (Time.time - started).ToString("0"));
                    }
                    if (BossBase.PlanarDistance(boss.arena, boss.transform.position) > 22f && boss.isMarching) crushed++;
                    if (boss.target == null) continue;
                    reached = true;
                    break;
                }
                Time.timeScale = 1f;
                if (boss == null || !boss.IsSpawned)
                {
                    Check(false, id + " sumiu na marcha");
                    continue;
                }
                pilot.Note($"{id}: andou {walked:0} m em {Time.time - started:0} s, rumos {string.Join(" ", seen)}");
                Check(reached, $"{id} encontrou o jogador (a {BossBase.PlanarDistance(boss.transform.position, player.transform.position):0} m)");
                Check(worst < 14f, $"{id} parado no máximo {worst:0} s seguidos");
                Check(crushed < 4, $"{id} território acompanha a marcha");
                Check(boss.health.Value <= before + 0.01f, $"{id} não recuperou vida ({before:0} para {boss.health.Value:0})");
                if (pilot.shotFolder != null) Picture(id + "_marcha", boss);
                yield return null;
                boss.ServerVanish();
                yield return new WaitForSeconds(0.5f);
            }
        }

        static void Picture(string name, BossBase boss)
        {
            Vector3 body = boss.transform.position;
            body.y = Mathf.Max(body.y, Game.terrain.GetHeight(body.x, body.z));
            Vector3 from = body + Quaternion.Euler(0f, 35f, 0f) * boss.forward * (boss.height * 1.6f + 14f);
            from.y = Mathf.Max(from.y, Game.terrain.GetHeight(from.x, from.z)) + boss.height * 0.55f + 3f;
            pilot.DroneShot(name, from, body + Vector3.up * boss.height * 0.45f, 62f, 900f);
        }

        static StructurePiece Build(string id, Vector3 position, float yaw)
        {
            BuildPiece piece = Game.building.catalog.Find(id);
            return piece != null ? Game.building.ServerSpawnFor(piece, position, Quaternion.Euler(0f, yaw, 0f), player) : null;
        }

        static IEnumerator Siege()
        {
            string[] ids = Option("-chBoss", string.Join(",", Game.world.map.bosses)).Split(',');
            Vector3 arena = Game.pois.bossArena;
            var path = new List<Vector3>();
            foreach (string id in ids)
            {
                Vector3 site = Vector3.zero;
                for (int i = 0; i < 4000; i++)
                {
                    Vector2 around = Random.insideUnitCircle * 260f;
                    Vector3 spot = arena + new Vector3(around.x, 0f, around.y);
                    if (!Game.terrain.IsLand(spot.x, spot.z) || Game.pois.IsInsidePoi(spot, 45f) || around.magnitude < 110f || Game.terrain.GetNormal(spot.x, spot.z).y < 0.985f) continue;
                    if (!BossRoute.IsOpen(spot) || !BossRoute.Find(arena, spot, path)) continue;
                    site = Grounded(spot);
                    break;
                }
                yield return Go(site);
                var built = new List<StructurePiece>();
                for (int x = 0; x < 3; x++)
                {
                    for (int z = 0; z < 3; z++) built.Add(Build("fundacao_madeira", site + new Vector3((x - 1) * 3f, 0.4f, (z - 1) * 3f), 0f));
                }
                for (int i = 0; i < 3; i++)
                {
                    float along = (i - 1) * 3f;
                    built.Add(Build("parede_madeira", site + new Vector3(along, 0.4f, 4.5f), 0f));
                    built.Add(Build("parede_madeira", site + new Vector3(along, 0.4f, -4.5f), 180f));
                    built.Add(Build("parede_madeira", site + new Vector3(4.5f, 0.4f, along), 90f));
                    built.Add(Build("parede_madeira", site + new Vector3(-4.5f, 0.4f, along), 270f));
                }
                StructurePiece bed = Build("cama", site + Vector3.up * 0.4f, 0f);
                built.RemoveAll(item => item == null);
                pilot.Note($"{id}: base com {built.Count} peças a {BossBase.PlanarDistance(site, arena):0} m");
                Game.pois.TryFind(PoiKind.Trader, out PoiInfo trader);
                yield return Go(trader.position + new Vector3(3f, 0f, 8f));
                BossBase boss = Game.bosses.ServerSpawnDebug(id, arena);
                if (boss == null || bed == null) continue;
                yield return new WaitForSeconds(boss.introDuration + 1f);
                boss.ServerMarchNow();
                Check(boss.ServerRaid(bed), id + " escolheu a base");
                Time.timeScale = 3f;
                float started = Time.time;
                bool rampaged = false;
                int shots = 0;
                while (Time.time - started < 220f && boss != null && boss.IsSpawned)
                {
                    yield return new WaitForSeconds(0.5f);
                    if (boss.isRampaging && !rampaged)
                    {
                        rampaged = true;
                        pilot.Note($"{id}: chegou em {Time.time - started:0} s");
                    }
                    if (rampaged && shots < 4 && Random.value < 0.12f)
                    {
                        Time.timeScale = 1f;
                        yield return null;
                        Vector3 from = site + new Vector3(17f, 9f + shots, -21f);
                        from.y = Mathf.Max(from.y, Game.terrain.GetHeight(from.x, from.z) + 3f);
                        pilot.DroneShot($"{id}_cerco_{shots++}", from, site + Vector3.up * 5f, 66f, 900f);
                        Time.timeScale = 3f;
                    }
                    if (rampaged && !boss.isRampaging) break;
                }
                Time.timeScale = 1f;
                int left = 0;
                for (int i = 0; i < built.Count; i++) left += built[i] != null && built[i].isAlive ? 1 : 0;
                Check(rampaged, id + " atacou a base");
                Check(left < built.Count, $"{id} derrubou {built.Count - left} de {built.Count} peças");
                if (boss != null && boss.IsSpawned) boss.ServerVanish();
                for (int i = 0; i < built.Count; i++) if (built[i] != null && built[i].isAlive) built[i].ServerDestroy(false);
                if (bed != null && bed.isAlive) bed.ServerDestroy(false);
                yield return new WaitForSeconds(1f);
            }
        }
    }
}
