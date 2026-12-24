using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot71MORTOS
    {
        static readonly string[] ids = { "zumbi", "zumbi_corredor", "zumbi_inchado", "mutante_brutal" };

        static int passed;
        static int failed;
        static bool quiet;
        static Vector3 center;
        static Vector3 ahead;
        static Vector3 right;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            passed = failed = 0;
            quiet = false;
            AutoPilot.RegisterMode("mortosDesfile", (pilot, player, t) => Begin(pilot, t, () => Parade(pilot, player)));
            AutoPilot.RegisterMode("mortosAviso", (pilot, player, t) => Begin(pilot, t, () => Warnings(pilot, player)));
            AutoPilot.RegisterMode("mortosProva", (pilot, player, t) => Begin(pilot, t, () => Proof(pilot, player)));
            AutoPilot.RegisterMode("mortosGolpes", (pilot, player, t) => Begin(pilot, t, () => Blows(pilot, player)));
        }

        static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (t > 1f && pilot.Once("mortos")) pilot.StartCoroutine(routine());
        }

        static void Check(AutoPilot pilot, bool good, string text)
        {
            if (good) passed++;
            else failed++;
            pilot.Note((good ? "OK    " : "FALHA ") + text);
        }

        static IEnumerator Wait(float seconds)
        {
            yield return new WaitForSeconds(seconds);
        }

        static void SetClock(bool night, float phase)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static IEnumerator Stand(PlayerAgent player, Vector3 spot, Vector3 target)
        {
            Vector3 flat = target - spot;
            player.motor.Teleport(spot + Vector3.up * 0.1f, Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg);
            yield return Wait(0.5f);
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

        static IEnumerator Prepare(PlayerAgent player)
        {
            player.vitals.godMode = true;
            SetClock(false, 0.35f);
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) if (enemy.IsSpawned) enemy.ServerVanish();
            Settle();
            yield return Stand(player, EnemyManager.GroundAt(center + ahead * 14f), center);
            yield return Wait(2f);
        }

        static Enemy Place(AutoPilot pilot, string id, Vector3 spot, int skin, int head)
        {
            Enemy enemy = Game.enemies.ServerSpawn(id, EnemyManager.GroundAt(spot), 1f);
            if (enemy == null)
            {
                Check(pilot, false, "sem prefab: " + id);
                return null;
            }
            enemy.ServerFace(ahead);
            enemy.aggroRange = 0f;
            UndeadBody body = enemy.GetComponent<UndeadBody>();
            if (body == null) return enemy;
            enemy.special.ServerStage(0);
            int looks = Mathf.Max(1, Fitting(body.skins));
            int faces = Mathf.Max(1, Fitting(body.heads));
            for (int number = 0; number < 60000; number++)
            {
                if (number % looks != skin % looks || number / 97 % faces != head % faces) continue;
                body.Wear(number, Deadzone.biome);
                break;
            }
            return enemy;
        }

        static int Fitting(UndeadBody.Skin[] choices)
        {
            int count = 0;
            foreach (UndeadBody.Skin choice in choices) if (choice.Fits(Deadzone.biome)) count++;
            return count;
        }

        static IEnumerator Clear(List<Enemy> line)
        {
            foreach (Enemy enemy in line)
            {
                if (enemy == null || !enemy.IsSpawned) continue;
                enemy.enabled = true;
                enemy.ServerVanish();
            }
            line.Clear();
            yield return Wait(1.2f);
        }

        static IEnumerator Parade(AutoPilot pilot, PlayerAgent player)
        {
            yield return Prepare(player);
            var line = new List<Enemy>();
            for (int round = 0; round < 2; round++)
            {
                for (int i = 0; i < 3; i++) line.Add(Place(pilot, "zumbi", center + right * ((i - 1f) * 1.5f), i + round * 3, i + round * 3));
                yield return Shoot(pilot, line, "zumbi" + round, 5.4f, 1.05f, round == 0);
            }
            for (int i = 0; i < 3; i++) line.Add(Place(pilot, "zumbi_corredor", center + right * ((i - 1f) * 1.7f), i, i));
            yield return Shoot(pilot, line, "corredor", 4.6f, 1.05f, true);
            for (int i = 0; i < 3; i++) line.Add(Place(pilot, "zumbi_inchado", center + right * ((i - 1f) * 2f), i, i));
            yield return Shoot(pilot, line, "inchado", 5.2f, 1.1f, true);
            for (int i = 0; i < 2; i++) line.Add(Place(pilot, "mutante_brutal", center + right * ((i - 0.5f) * 3.6f), 0, i));
            yield return Shoot(pilot, line, "brutal", 6.4f, 1.5f, true);
            for (int i = 0; i < 2; i++)
            {
                line.Add(Place(pilot, "mutante_brutal", center + right * ((i - 0.5f) * 3.6f), 0, i + 1));
                line[i].special.ServerStage(16);
            }
            yield return Wait(1f);
            yield return Shoot(pilot, line, "furia", 6.4f, 1.5f, true);
            string[] peers = { "mumia", "zumbi", "yeti_jovem", "zumbi_inchado", "zumbi_corredor", "brutamonte" };
            for (int i = 0; i < peers.Length; i++) if (Game.enemies.PrefabFor(peers[i]) != null) line.Add(Place(pilot, peers[i], center + right * ((i - 2.5f) * 2f), i, i));
            yield return Shoot(pilot, line, "comparar", 7.4f, 1.1f, false);
            SetClock(true, 0.45f);
            yield return Wait(3f);
            string[] mixed = { "zumbi", "zumbi_corredor", "zumbi", "zumbi_inchado" };
            for (int i = 0; i < 4; i++) line.Add(Place(pilot, mixed[i], center + right * ((i - 1.5f) * 1.8f), i, i));
            yield return Shoot(pilot, line, "noite", 6f, 1.1f, false);
            pilot.Note($"resultado mortosDesfile: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static IEnumerator Shoot(AutoPilot pilot, List<Enemy> line, string name, float back, float height, bool rear)
        {
            yield return Wait(0.5f);
            foreach (Enemy enemy in line) if (enemy != null) enemy.enabled = false;
            yield return Wait(0.7f);
            Vector3 middle = center + Vector3.up * height;
            pilot.DroneShot(name + "_a_frente", middle + ahead * back + Vector3.up * 0.5f, middle, 58f, 300f);
            if (rear) pilot.DroneShot(name + "_b_costas", middle - ahead * back + right * 1.4f + Vector3.up * 0.5f, middle, 58f, 300f);
            for (int i = 0; i < line.Count; i++)
            {
                if (line[i] == null) continue;
                UndeadBody body = line[i].GetComponent<UndeadBody>();
                if (body == null) continue;
                Vector3 face = body.head.position + body.head.up * 0.2f;
                pilot.DroneShot(name + "_c_rosto" + i, face + ahead * (0.95f + line[i].height * 0.12f) + right * 0.35f, face - Vector3.up * 0.14f, 50f, 300f);
            }
            yield return Clear(line);
        }

        static IEnumerator Warnings(AutoPilot pilot, PlayerAgent player)
        {
            yield return Prepare(player);
            quiet = true;
            foreach (string id in ids) yield return Film(pilot, player, id, "bate", 0, id == "zumbi_inchado" ? 9f : 3f, 34, 0.06f, null);
            quiet = false;
            pilot.Note($"resultado mortosAviso: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static IEnumerator Proof(AutoPilot pilot, PlayerAgent player)
        {
            yield return Indoors(pilot, player, 6);
            yield return Prepare(player);
            quiet = true;
            foreach (string id in ids) yield return Film(pilot, player, id, "anda", 0, 8f, 14, 0.12f, null);
            foreach (string id in ids) yield return Film(pilot, player, id, "bate", 0, id == "zumbi_inchado" ? 9f : 3f, 16, 0.1f, null);
            for (int i = 0; i < ids.Length; i++)
            {
                Enemy enemy = Place(pilot, ids[i], center - ahead * 3f + right * ((i - 1.5f) * 2.6f), i, i);
                if (enemy == null) continue;
                enemy.enabled = true;
                enemy.ServerKill();
            }
            yield return Wait(2.6f);
            pilot.DroneShot("m_corpos", center + ahead * 3.4f + Vector3.up * 2.6f, center - ahead * 3f, 58f, 300f);
            quiet = false;
            pilot.Note($"resultado mortosProva: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static IEnumerator Indoors(AutoPilot pilot, PlayerAgent player, int wanted)
        {
            player.vitals.godMode = true;
            SetClock(false, 0.4f);
            var dens = new List<Vector3>();
            foreach (Deadzone.Shelter shelter in Deadzone.shelters)
            {
                if (shelter.set == null) continue;
                foreach (DeadzoneSet.Spot spot in shelter.set.dens) dens.Add(shelter.World(spot.position));
            }
            pilot.Note($"tocas: {dens.Count}");
            foreach (DeadzoneHorde horde in Object.FindObjectsByType<DeadzoneHorde>()) horde.enabled = false;
            int step = Mathf.Max(1, dens.Count / wanted);
            int taken = 0;
            for (int i = 0; i < dens.Count && taken < wanted; i += step)
            {
                Vector3 den = dens[i] + Vector3.up * 0.05f;
                Vector3 eye = den + Vector3.up * 1.6f;
                Vector3 best = Vector3.forward;
                float reach = 0f;
                for (int k = 0; k < 24; k++)
                {
                    Vector3 way = Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward;
                    float clear = Physics.SphereCast(eye, 0.25f, way, out RaycastHit wall, 5.5f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) ? wall.distance : 5.5f;
                    if (clear <= reach) continue;
                    reach = clear;
                    best = way;
                }
                yield return Stand(player, den + best * Mathf.Max(1.2f, reach - 0.4f), den);
                foreach (Enemy other in Object.FindObjectsByType<Enemy>()) if (other.IsSpawned) other.ServerVanish();
                yield return Wait(1.6f);
                Enemy enemy = Game.enemies.ServerSpawn(ids[taken % 3], den, 1f, true);
                if (enemy == null) continue;
                enemy.ServerFace(best);
                enemy.special.ServerStage(0);
                enemy.ServerHunt(player);
                yield return Wait(0.7f);
                Vector3 at = enemy.transform.position + Vector3.up * 1.15f;
                pilot.DroneShot($"d{taken:00}_{enemy.enemyId}", player.transform.position + Vector3.up * 1.6f, at, 68f, 300f);
                taken++;
                enemy.ServerVanish();
            }
            Check(pilot, taken == wanted, $"fotos dentro: {taken} de {wanted}");
        }

        static IEnumerator Blows(AutoPilot pilot, PlayerAgent player)
        {
            yield return Prepare(player);
            foreach (string id in ids)
            {
                yield return Film(pilot, player, id, "anda", 0, 9f, 8, 0.22f, null);
                yield return Film(pilot, player, id, "bate", 0, 2.6f, id == "zumbi" ? 26 : 14, 0.13f, null);
            }
            yield return Film(pilot, player, "zumbi", "levanta", 1, 5f, 9, 0.24f, null);
            yield return Film(pilot, player, "zumbi", "muta", 3, 8f, 9, 0.2f, null);
            yield return Film(pilot, player, "zumbi_corredor", "bote", 0, 7f, 12, 0.12f, null);
            yield return Film(pilot, player, "zumbi_inchado", "cospe", 0, 9f, 10, 0.2f, null);
            yield return Film(pilot, player, "zumbi_inchado", "incha", 2, 9f, 8, 0.22f, null);
            yield return Film(pilot, player, "mutante_brutal", "muda", 22, 9f, 10, 0.24f, null);
            foreach (string id in ids) yield return Film(pilot, player, id, "morre", 0, 5f, 8, 0.17f, enemy => enemy.ServerKill());
            pilot.Note($"resultado mortosGolpes: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static IEnumerator Film(AutoPilot pilot, PlayerAgent player, string id, string scene, int stage, float distance, int frames, float step, System.Action<Enemy> act)
        {
            Vector3 spot = EnemyManager.GroundAt(center - ahead * 3f);
            yield return Stand(player, EnemyManager.GroundAt(spot + ahead * distance), spot + Vector3.up);
            Enemy enemy = Game.enemies.ServerSpawn(id, spot, 1f);
            if (enemy == null)
            {
                Check(pilot, false, "sem prefab: " + id);
                yield break;
            }
            enemy.ServerFace(ahead);
            enemy.special.ServerStage((byte)stage);
            yield return Wait(stage == 1 ? 1.1f : 0.35f);
            enemy.ServerHunt(player);
            if (act != null)
            {
                yield return Wait(0.6f);
                act(enemy);
            }
            UndeadBody body = enemy.GetComponent<UndeadBody>();
            float worst = 0f;
            float sum = 0f;
            float sunk = 0f;
            int count = 0;
            Vector3 heart = Vector3.zero;
            int warned = 0;
            int busy = 0;
            EnemyAnimator look = enemy.GetComponent<EnemyAnimator>();
            Vector3 mean = Vector3.zero;
            for (int i = 0; i < frames && enemy != null; i++)
            {
                Vector3 at = enemy.transform.position + Vector3.up * enemy.height * 0.55f;
                float back = 1.6f + enemy.height * 1.1f;
                if (!quiet) pilot.DroneShot($"g_{id}_{scene}_{i:00}", at + right * back + ahead * back * 0.5f + Vector3.up * 0.35f, at + ahead * 0.4f, 50f, 300f);
                busy = enemy.special.isBusy ? busy + 1 : 0;
                if (warned < (quiet ? 1 : 3) && scene != "anda" && (enemy.state == EnemyAnim.Windup && look.windup01 > 0.4f || id != "zumbi" && scene != "morre" && busy > 2))
                {
                    warned++;
                    pilot.DroneShot($"h_aviso_{id}_{scene}_{warned}", body.head.position + ahead * (1.2f + enemy.height * 0.7f) + right * 0.5f, body.head.position - Vector3.up * enemy.height * 0.12f, 50f, 300f);
                }
                if (enemy.isAlive && enemy.headHit != null)
                {
                    Vector3 real = enemy.transform.InverseTransformPoint(body.head.position + body.head.up * (id == "mutante_brutal" ? 0.14f : 0.25f) + body.head.forward * (id == "mutante_brutal" ? 0.14f : 0.02f));
                    float miss = Vector3.Distance(real, ((SphereCollider)enemy.headHit).center);
                    worst = Mathf.Max(worst, miss);
                    sum += miss;
                    mean += real;
                    count++;
                    float floor = Physics.Raycast(enemy.transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 3f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.point.y : enemy.transform.position.y;
                    float sole = Mathf.Min(body.footL.position.y, body.footR.position.y) - (id == "mutante_brutal" ? 0.17f : id == "zumbi_inchado" ? 0.12f : 0.1f) - floor;
                    if (Mathf.Abs(sole) > Mathf.Abs(sunk)) sunk = sole;
                    if (id == "mutante_brutal") heart += enemy.transform.InverseTransformPoint(body.GetComponent<EnemyBehaviourBrute>().heart.position);
                }
                yield return Wait(step);
            }
            if (count > 0 && scene == "anda") Check(pilot, sum / count < 0.2f, $"{id}: cabeça a {sum / count:0.00} m do alvo (pior {worst:0.00}), média {mean / count:F2}{(id == "mutante_brutal" ? $", coração {heart / count:F2}" : string.Empty)}");
            if (count > 0 && scene == "bate") Check(pilot, Mathf.Abs(sunk) < 0.09f, $"{id}: sola a {sunk:0.00} m do chão no pior quadro");
            if (enemy != null && enemy.IsSpawned && enemy.isAlive) enemy.ServerVanish();
            yield return Wait(0.9f);
        }
    }
}
