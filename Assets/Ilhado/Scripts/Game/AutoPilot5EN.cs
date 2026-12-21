using System.Collections;
using System.Collections.Generic;
using System.Text;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot5EN
    {
        static readonly string[] creatures = { "coco_bomba", "morcegao", "caranguejo_escudeiro", "sapo_cuspidor", "aranha_gelo", "boneco_neve", "assombracao", "duende_corneteiro", "formiga_leao", "feneco_ladrao", "escaravelho", "jarro_maldito" };
        static int passed;
        static int failed;
        static string lastOmen;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            passed = 0;
            failed = 0;
            lastOmen = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("enGallery", (pilot, player, t) => Begin(pilot, t, () => Gallery(pilot, player)));
            AutoPilot.RegisterMode("enAct", (pilot, player, t) => Begin(pilot, t, () => Act(pilot, player)));
            AutoPilot.RegisterMode("enProveA", (pilot, player, t) => Begin(pilot, t, () => Prove(pilot, player, 0)));
            AutoPilot.RegisterMode("enProveB", (pilot, player, t) => Begin(pilot, t, () => Prove(pilot, player, 1)));
            AutoPilot.RegisterMode("enRoam", (pilot, player, t) => Begin(pilot, t, () => Roam(pilot, player)));
            AutoPilot.RegisterMode("enNight", (pilot, player, t) => Begin(pilot, t, () => Night(pilot, player)));
            AutoPilot.RegisterMode("enBoss", (pilot, player, t) => Begin(pilot, t, () => Boss(pilot, player)));
            AutoPilot.RegisterMode("enNet", (pilot, player, t) => Begin(pilot, t, () => Host(pilot, player)));
            AutoPilot.RegisterMode("enPerf", (pilot, player, t) => Begin(pilot, t, () => Perf(pilot, player)));
            GameEvents.nightOmen += OnOmen;
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-enNet") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var watcher = new GameObject("[Cliente EN]");
            Object.DontDestroyOnLoad(watcher);
            watcher.AddComponent<ClientWatch>();
        }

        static void OnOmen(string line) => lastOmen = line;

        class ClientWatch : MonoBehaviour
        {
            bool started;

            void Update()
            {
                if (started || Game.localPlayer == null || !Game.worldReady || Game.isServer) return;
                started = true;
                StartCoroutine(Client(Object.FindAnyObjectByType<AutoPilot>(), Game.localPlayer));
            }
        }

        static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (t > 1f && pilot.Once("enStart")) pilot.StartCoroutine(routine());
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void Summary(AutoPilot pilot, string label) => pilot.Note($"resultado {label}: {passed} OK, {failed} falhas");

        static Vector3 Ground(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static Vector3 FlatSpot(float clear, int skip)
        {
            Vector3 best = Game.localPlayer.transform.position;
            float bestScore = float.MaxValue;
            var random = new System.Random(77 + skip);
            for (int i = 0; i < 6000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float reach = Mathf.Sqrt((float)random.NextDouble()) * Game.terrain.islandRadius * 0.8f;
                Vector3 spot = Ground(new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach));
                if (spot.y < Game.terrain.seaLevel + 1f || Game.terrain.IsCaveFootprint(spot.x, spot.z)) continue;
                if (Game.pois != null && Game.pois.IsSafeZone(spot)) continue;
                float score = Game.terrain.ForestAt(spot.x, spot.z) * 6f;
                for (int k = 0; k < 16 && score < bestScore; k++)
                {
                    Vector3 around = Ground(spot + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * (k < 8 ? clear * 0.5f : clear));
                    score += Mathf.Abs(around.y - spot.y) + (around.y < Game.terrain.seaLevel + 0.4f ? 20f : 0f);
                }
                if (score >= bestScore) continue;
                if (Physics.CheckSphere(spot + Vector3.up * (clear * 0.6f + 0.8f), clear * 0.6f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                if (Hidden(spot, 0.5f) || Hidden(spot, 1.3f)) continue;
                bestScore = score;
                best = spot;
            }
            return best;
        }

        static bool Hidden(Vector3 spot, float height) => Physics.Linecast(spot + Vector3.up * height, Ground(spot + Vector3.forward * 17f) + Vector3.up * height, Layers.worldMask | Layers.structureMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);

        static void SetClock(bool night, float phase, int day)
        {
            WorldState world = Game.world;
            world.day.Value = day;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static void ClearEnemies()
        {
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                if (i < all.Count && all[i] != null && all[i].IsSpawned) all[i].NetworkObject.Despawn(true);
            }
        }

        static void StopCamps()
        {
            foreach (EnemyCamp camp in Object.FindObjectsByType<EnemyCamp>()) camp.count = 0;
            Game.enemies.roamerInterval = 100000f;
            Game.enemies.roamerFirstDelay = 100000f;
            Game.enemies.enabled = true;
        }

        static Enemy Spawn(string id, Vector3 spot)
        {
            Enemy enemy = Game.enemies.ServerSpawn(id, Ground(spot), 1f);
            PlayerAgent closest = null;
            foreach (PlayerAgent player in Game.players) if (closest == null || Planar(player.transform.position, spot) < Planar(closest.transform.position, spot)) closest = player;
            if (enemy != null && closest != null) enemy.ServerFace(closest.transform.position - spot);
            return enemy;
        }

        static Enemy Statue(string id, Vector3 spot, float yaw)
        {
            Enemy enemy = Spawn(id, spot);
            if (enemy == null) return null;
            enemy.transform.position = Ground(spot) + Vector3.up * (id == "morcegao" ? 1.6f : 0.02f);
            enemy.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            enemy.enabled = false;
            return enemy;
        }

        static string[] Roster()
        {
            int start = Mathf.Clamp(Game.world.mapIndex.Value, 0, 2) * 4;
            return new[] { creatures[start], creatures[start + 1], creatures[start + 2], creatures[start + 3] };
        }

        static IEnumerator Gallery(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            StopCamps();
            ClearEnemies();
            SetClock(false, 0.4f, 1);
            Vector3 flat = FlatSpot(10f, 0);
            player.ServerTeleport(flat + new Vector3(0f, 0.1f, -14f), 0f);
            yield return new WaitForSeconds(2.5f);
            string[] roster = Roster();
            foreach (string id in roster)
            {
                Enemy enemy = Statue(id, flat, 0f);
                yield return new WaitForSeconds(1.1f);
                if (enemy == null)
                {
                    Check(pilot, false, id + " não foi criado");
                    continue;
                }
                WakeUp(enemy);
                yield return new WaitForSeconds(0.9f);
                float size = Mathf.Max(enemy.height, enemy.radius * 2.4f);
                if (id == "morcegao") size = 2f;
                Vector3 middle = enemy.transform.position + Vector3.up * (enemy.height * 0.5f);
                Vector3 front = Quaternion.Euler(0f, 32f, 0f) * Vector3.forward;
                pilot.DroneShot("a_" + id + "_frente", middle + front * size * 2.1f + Vector3.up * size * 0.45f, middle, 42f, 900f);
                pilot.DroneShot("a_" + id + "_lado", middle + Vector3.right * size * 2.2f + Vector3.up * size * 0.25f, middle, 42f, 900f);
                pilot.DroneShot("a_" + id + "_tras", middle - front * size * 2.1f + Vector3.up * size * 0.9f, middle, 42f, 900f);
                int triangles = 0;
                foreach (MeshFilter filter in enemy.GetComponentsInChildren<MeshFilter>(true)) if (filter.sharedMesh != null) triangles += (int)filter.sharedMesh.GetIndexCount(0) / 3;
                pilot.Note($"{id}: {triangles} triângulos, vida {enemy.maxHealth}, dano {enemy.damage}, velocidade {enemy.moveSpeed}");
                enemy.NetworkObject.Despawn(true);
                yield return null;
            }
            var line = new List<Enemy>();
            for (int i = 0; i < roster.Length; i++) line.Add(Statue(roster[i], flat + new Vector3(-3.6f + i * 2.4f, 0f, 0f), 0f));
            for (int i = 0; i < 3; i++) line.Add(Statue(Game.world.map.campEnemies[i], flat + new Vector3(-3f + i * 3f, 0f, -3.4f), 0f));
            yield return new WaitForSeconds(1.2f);
            foreach (Enemy enemy in line) WakeUp(enemy);
            yield return new WaitForSeconds(0.4f);
            pilot.DroneShot("b_todos_dia", flat + new Vector3(0f, 2.6f, 9f), flat + new Vector3(0f, 0.8f, -1f), 55f, 900f);
            SetClock(true, 0.4f, 1);
            yield return new WaitForSeconds(2f);
            pilot.DroneShot("b_todos_noite", flat + new Vector3(0f, 2.6f, 9f), flat + new Vector3(0f, 0.8f, -1f), 55f, 900f);
            pilot.Leave();
        }

        static void WakeUp(Enemy enemy)
        {
            if (enemy == null) return;
            if (enemy.special is EnemyBehaviourMimic mimic) mimic.phase.Value = 2;
            if (enemy.special is EnemyBehaviourSpectre spectre) spectre.fadeRange = 2f * (spectre.solidRange = 200f);
        }

        static IEnumerator Until(System.Func<bool> done, float limit)
        {
            float end = Time.time + limit;
            while (Time.time < end && !done()) yield return null;
        }

        static byte Phase(Enemy enemy) => enemy != null && enemy.special != null && enemy.IsSpawned ? enemy.special.phase.Value : (byte)255;

        static void Heal(PlayerAgent player)
        {
            player.vitals.ServerHeal(1000f);
            player.vitals.ApplyPoison(0.0001f, 0.01f);
        }

        static void Stand(PlayerAgent player, Vector3 spot, Vector3 look)
        {
            Vector3 direction = look - spot;
            player.motor.Teleport(Ground(spot) + Vector3.up * 0.06f, Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg);
            Physics.SyncTransforms();
        }

        static float Hit(Enemy enemy, PlayerAgent player, float amount, Vector3 direction, bool critical = false)
        {
            float before = enemy.health.Value;
            var info = new DamageInfo(amount, enemy.center - direction * enemy.radius, direction, DamageSource.Bullet, critical).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0);
            DamageSystem.Apply(enemy, info);
            return before - enemy.health.Value;
        }

        static void Kill(Enemy enemy, PlayerAgent player)
        {
            if (enemy != null && enemy.isAlive) Hit(enemy, player, 100000f, Vector3.forward);
        }

        static int Living(string id)
        {
            int count = 0;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++) if (all[i] != null && all[i].isAlive && all[i].enemyId == id) count++;
            return count;
        }

        static float Planar(Vector3 a, Vector3 b)
        {
            a.y = b.y;
            return Vector3.Distance(a, b);
        }

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player, int half)
        {
            GameSettings.thirdPerson = false;
            StopCamps();
            ClearEnemies();
            SetClock(false, 0.3f, 1);
            Vector3 flat = FlatSpot(16f, 3);
            Stand(player, flat, flat + Vector3.forward);
            yield return new WaitForSeconds(6.5f);
            IEnumerator[] tests = half == 0
                ? new[] { Bomb(pilot, player, flat), Diver(pilot, player, flat), Shield(pilot, player, flat), Spitter(pilot, player, flat), Caller(pilot, player, flat), Spectre(pilot, player, flat) }
                : new[] { Mimic(pilot, player, flat), Leaper(pilot, player, flat), Burrower(pilot, player, flat), Thief(pilot, player, flat), Splitter(pilot, player, flat), Swarm(pilot, player, flat) };
            foreach (IEnumerator test in tests)
            {
                ClearEnemies();
                if (!player.vitals.isAlive)
                {
                    player.RequestRespawnRpc(false);
                    yield return new WaitForSeconds(7f);
                }
                Stand(player, flat, flat + Vector3.forward);
                Heal(player);
                yield return new WaitForSeconds(0.4f);
                yield return test;
            }
            Summary(pilot, half == 0 ? "enProveA" : "enProveB");
            pilot.Leave();
        }

        static IEnumerator Bomb(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Enemy bomb = Spawn("coco_bomba", flat + Vector3.forward * 9f);
            yield return Until(() => Phase(bomb) == 1, 8f);
            float lit = Time.time;
            bool swelled = Phase(bomb) == 1;
            float before = player.vitals.health.Value;
            yield return Until(() => bomb == null || Phase(bomb) != 1, 3f);
            yield return null;
            float lost = before - player.vitals.health.Value;
            Check(pilot, swelled && lost > 8f && lost < 60f, $"coco-bomba: pavio de {Time.time - lit:0.00}s e {lost:0.0} de dano em quem ficou parado");
            yield return new WaitForSeconds(1.6f);
            Heal(player);
            Enemy second = Spawn("coco_bomba", flat + Vector3.forward * 8f);
            yield return Until(() => Phase(second) == 1, 8f);
            before = player.vitals.health.Value;
            Stand(player, flat - Vector3.forward * 9f, flat);
            yield return new WaitForSeconds(0.5f);
            Check(pilot, Phase(second) == 0 && second.isAlive && player.vitals.health.Value >= before - 0.01f, $"coco-bomba desincha quando o alvo corre (fase {Phase(second)})");
            Stand(player, flat - Vector3.forward * 14f, flat);
            if (second != null && second.IsSpawned) second.NetworkObject.Despawn(true);
            Enemy third = Spawn("coco_bomba", flat);
            Enemy near = Spawn("escorpiao", flat + Vector3.right * 1.6f);
            yield return null;
            near.enabled = false;
            third.enabled = true;
            float nearHealth = near.health.Value;
            Vector3 burstAt = third.transform.position;
            near.transform.position = burstAt + Vector3.right * 1.4f;
            Physics.SyncTransforms();
            Kill(third, player);
            yield return new WaitForSeconds(0.9f);
            Check(pilot, near.health.Value < nearHealth, $"coco-bomba abatido estoura e fere inimigos perto ({nearHealth:0} para {near.health.Value:0})");
        }

        static IEnumerator Diver(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Enemy bat = Spawn("morcegao", flat + Vector3.forward * 10f);
            float highest = 0f;
            float lowest = 100f;
            float before = player.vitals.health.Value;
            int dives = 0;
            byte last = 0;
            float end = Time.time + 17f;
            while (Time.time < end && player.vitals.health.Value >= before - 0.5f)
            {
                float height = bat.transform.position.y - Game.terrain.GetHeight(bat.transform.position.x, bat.transform.position.z);
                highest = Mathf.Max(highest, height);
                lowest = Mathf.Min(lowest, height);
                byte phase = Phase(bat);
                if (phase == 2 && last != 2) dives++;
                last = phase;
                yield return null;
            }
            Check(pilot, dives > 0 && player.vitals.health.Value < before, $"morcegão: {dives} mergulho(s) até acertar, altura {lowest:0.0} a {highest:0.0} m, dano {before - player.vitals.health.Value:0.0}");
            yield return Until(() => Phase(bat) == 1, 12f);
            Hit(bat, player, 8f, Vector3.forward);
            yield return null;
            Check(pilot, Phase(bat) == 4, "morcegão atingido no grito fica tonto");
        }

        static IEnumerator Shield(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Enemy crab = Spawn("caranguejo_escudeiro", flat + Vector3.forward * 7f);
            crab.FaceNow(-Vector3.forward);
            yield return new WaitForSeconds(0.3f);
            crab.FaceNow(-Vector3.forward);
            float front = Hit(crab, player, 40f, Vector3.forward);
            float eyes = Hit(crab, player, 20f, Vector3.forward, true);
            float back = Hit(crab, player, 40f, -Vector3.forward);
            Check(pilot, front < 6f && back > 35f && eyes > 18f, $"caranguejo: frente {front:0.0}/40, costas {back:0.0}/40, olhos {eyes:0.0}/20");
            crab.NetworkObject.Despawn(true);
            Heal(player);
            crab = Spawn("caranguejo_escudeiro", flat + Vector3.forward * 5f);
            yield return Until(() => Phase(crab) == 1, 10f);
            bool raised = Phase(crab) == 1;
            float open = Hit(crab, player, 20f, (crab.transform.position - player.transform.position).normalized);
            float before = player.vitals.health.Value;
            yield return Until(() => Phase(crab) == 2, 2f);
            yield return null;
            float lost = before - player.vitals.health.Value;
            Check(pilot, raised && lost > 5f, $"caranguejo: pancada com aviso tirou {lost:0.0}");
            Check(pilot, open > 18f, $"caranguejo com a garra erguida leva dano cheio pela frente ({open:0.0}/20)");
            Heal(player);
            yield return Until(() => Phase(crab) == 1, 8f);
            before = player.vitals.health.Value;
            Stand(player, crab.transform.position - crab.transform.forward * 2.6f, crab.transform.position);
            yield return Until(() => Phase(crab) == 2, 2f);
            yield return null;
            Check(pilot, player.vitals.health.Value >= before - 0.01f, "caranguejo: dar a volta durante o aviso evita a pancada");
        }

        static IEnumerator Spitter(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Enemy frog = Spawn("sapo_cuspidor", flat + Vector3.forward * 11f);
            float before = player.vitals.health.Value;
            float sum = 0f;
            int samples = 0;
            bool puffed = false;
            float end = Time.time + 9f;
            while (Time.time < end)
            {
                puffed |= Phase(frog) == 1;
                sum += Planar(frog.transform.position, player.transform.position);
                samples++;
                yield return null;
            }
            float lost = before - player.vitals.health.Value;
            Check(pilot, puffed && lost > 6f, $"sapo cuspidor: {lost:0.0} de dano em 9 s parado");
            Check(pilot, sum / samples > 6f, $"sapo mantém distância: média {sum / samples:0.0} m");
            Heal(player);
            Stand(player, frog.transform.position + Vector3.back * 3f, frog.transform.position);
            float start = Planar(frog.transform.position, player.transform.position);
            yield return Until(() => Phase(frog) == 2, 4f);
            yield return new WaitForSeconds(0.8f);
            float after = Planar(frog.transform.position, player.transform.position);
            Check(pilot, after > start + 2f, $"sapo salta para trás quando chegam perto ({start:0.0} para {after:0.0} m)");
        }

        static IEnumerator Caller(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Enemy goblin = Spawn("duende_corneteiro", flat + Vector3.forward * 15f);
            yield return Until(() => Phase(goblin) == 1, 8f);
            bool blew = Phase(goblin) == 1;
            float start = Time.time;
            yield return Until(() => Living("lobo") + Living("gosma_gelo") > 0, 4f);
            int pack = Living("lobo") + Living("gosma_gelo");
            Check(pilot, blew && pack >= 2 && pack <= 3, $"corneteiro: toque de {Time.time - start:0.0}s chamou {pack}");
            ClearEnemies();
            yield return null;
            goblin = Spawn("duende_corneteiro", flat + Vector3.forward * 15f);
            yield return Until(() => Phase(goblin) == 1, 8f);
            yield return new WaitForSeconds(0.5f);
            Hit(goblin, player, 10f, Vector3.forward);
            yield return null;
            bool cut = Phase(goblin) == 2;
            yield return new WaitForSeconds(2.2f);
            pack = Living("lobo") + Living("gosma_gelo");
            Check(pilot, cut && pack == 0, $"corneteiro interrompido com um tiro não chama ninguém ({pack})");
        }

        static IEnumerator Spectre(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            SetClock(true, 0.3f, 1);
            player.vitals.godMode = true;
            player.flashlight.Value = false;
            var spots = new[] { 15f, 4f };
            var seen = new float[3];
            for (int i = 0; i < 3; i++)
            {
                float distance = i < 2 ? spots[i] : 15f;
                Enemy ghost = Spawn("assombracao", flat + Vector3.forward * distance);
                ghost.moveSpeed = 0f;
                Stand(player, flat, flat + Vector3.forward);
                player.motor.AddRecoil(player.motor.pitch, 0f);
                player.flashlight.Value = i == 2;
                yield return new WaitForSeconds(1.6f);
                var spectre = (EnemyBehaviourSpectre)ghost.special;
                seen[i] = spectre.veilVisible;
                if (i == 2) Check(pilot, spectre.isLit && ghost.isFrozen, $"assombração: a lanterna revela e deixa lenta (iluminada={spectre.isLit} lenta={ghost.isFrozen})");
                ghost.NetworkObject.Despawn(true);
                yield return null;
            }
            player.flashlight.Value = false;
            player.vitals.godMode = false;
            Check(pilot, seen[0] < 0.05f && seen[1] > 0.6f && seen[2] > 0.6f, $"assombração visível: a 15 m {seen[0]:0.00}, a 4 m {seen[1]:0.00}, a 15 m na lanterna {seen[2]:0.00}");
            SetClock(false, 0.3f, 1);
        }

        static IEnumerator Mimic(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Enemy snowman = Spawn("boneco_neve", flat + Vector3.forward * 14f);
            Stand(player, flat, flat + Vector3.forward);
            snowman.ServerMakeRoamer(player);
            yield return new WaitForSeconds(0.3f);
            Vector3 start = snowman.transform.position;
            yield return new WaitForSeconds(3f);
            float watched = Planar(start, snowman.transform.position);
            Stand(player, flat, flat - Vector3.forward);
            yield return new WaitForSeconds(2f);
            float unseen = Planar(start, snowman.transform.position);
            Check(pilot, watched < 0.15f && unseen > 3f, $"boneco de neve: {watched:0.00} m sendo olhado, {unseen:0.0} m sem ninguém olhando");
            float before = player.vitals.health.Value;
            yield return Until(() => Phase(snowman) == 2, 7f);
            Check(pilot, Phase(snowman) == 2, $"boneco acorda a {Planar(player.transform.position, snowman.transform.position):0.0} m");
            yield return Until(() => player.vitals.health.Value < before - 1f, 6f);
            Check(pilot, player.vitals.health.Value < before - 1f, $"boneco acordado ataca ({before - player.vitals.health.Value:0.0} de dano)");
            Heal(player);
            Stand(player, snowman.transform.position + Vector3.back * 12f, snowman.transform.position);
            before = player.vitals.health.Value;
            yield return Until(() => Phase(snowman) == 3, 5f);
            bool threw = Phase(snowman) == 3;
            yield return Until(() => player.vitals.health.Value < before - 1f, 3f);
            Check(pilot, threw && player.vitals.health.Value < before - 1f, $"bola de neve acerta de longe ({before - player.vitals.health.Value:0.0})");
        }

        static IEnumerator Leaper(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Enemy spider = Spawn("aranha_gelo", flat + Vector3.forward * 11f);
            float before = player.vitals.health.Value;
            yield return Until(() => Phase(spider) == 3, 14f);
            bool clung = Phase(spider) == 3;
            float start = Time.time;
            yield return null;
            float gap = Vector3.Distance(spider.center, player.eyePosition);
            yield return Until(() => Phase(spider) != 3, 5f);
            Check(pilot, clung && gap < 1.2f, $"aranha gruda no rosto (a {gap:0.00} m do olho) por {Time.time - start:0.0}s e tira {before - player.vitals.health.Value:0.0}");
            ClearEnemies();
            Heal(player);
            yield return new WaitForSeconds(7f);
            spider = Spawn("aranha_gelo", flat + Vector3.forward * 8f);
            yield return Until(() => Phase(spider) == 3, 14f);
            clung = Phase(spider) == 3;
            yield return new WaitForSeconds(0.2f);
            Hit(spider, player, 16f, player.transform.forward);
            yield return null;
            Check(pilot, clung && Phase(spider) == 4, "aranha solta ao levar 16 de dano");
        }

        static IEnumerator Burrower(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Enemy ant = Spawn("formiga_leao", flat + Vector3.forward * 13f);
            float before = player.vitals.health.Value;
            yield return Until(() => Phase(ant) == 2, 8f);
            bool buried = Phase(ant) == 2;
            float blocked = Hit(ant, player, 50f, Vector3.forward);
            yield return Until(() => Phase(ant) == 3, 9f);
            float gap = Planar(ant.transform.position, player.transform.position);
            yield return Until(() => Phase(ant) == 0, 3f);
            float lost = before - player.vitals.health.Value;
            Check(pilot, buried && blocked <= 0f && lost > 8f, $"formiga-leão: enterrada leva {blocked:0}, sobe a {gap:0.0} m e tira {lost:0.0}");
            float open = Hit(ant, player, 20f, Vector3.forward);
            Check(pilot, open > 18f, "formiga-leão na superfície leva dano normal");
            Heal(player);
            ant.NetworkObject.Despawn(true);
            ant = Spawn("formiga_leao", flat + Vector3.forward * 10f);
            yield return Until(() => Phase(ant) == 3, 14f);
            before = player.vitals.health.Value;
            Stand(player, flat + Vector3.right * 6f, flat);
            yield return Until(() => Phase(ant) == 0, 3f);
            Check(pilot, player.vitals.health.Value >= before - 0.01f, "formiga-leão: sair do círculo evita a mordida");
        }

        static IEnumerator Thief(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            ushort coin = Game.items.IndexOf("coin");
            player.inventory.ServerClear();
            DebugCheats.Give(player, "coin", 100);
            yield return null;
            int before = player.inventory.ServerCount(coin);
            Enemy fox = Spawn("feneco_ladrao", flat + Vector3.forward * 9f);
            yield return Until(() => Phase(fox) == 1, 9f);
            int left = player.inventory.ServerCount(coin);
            Check(pilot, Phase(fox) == 1 && left == before - 30, $"feneco rouba: {before} para {left} moedas");
            yield return new WaitForSeconds(1.2f);
            float away = Planar(fox.transform.position, player.transform.position);
            Check(pilot, away > 6f, $"feneco foge: {away:0.0} m em 1,2 s");
            Kill(fox, player);
            yield return new WaitForSeconds(0.4f);
            int dropped = 0;
            foreach (WorldItem item in Object.FindObjectsByType<WorldItem>()) if (item.stack.Value.item == coin) dropped += item.stack.Value.amount;
            Check(pilot, dropped >= 30, $"feneco abatido devolve as moedas ({dropped} no chão)");
            Enemy second = Spawn("feneco_ladrao", flat + Vector3.forward * 7f);
            yield return Until(() => Phase(second) == 1, 9f);
            yield return Until(() => second == null || !second.isAlive, 18f);
            Check(pilot, second == null || !second.isAlive, "feneco some com o roubo se ninguém o derruba");
        }

        static IEnumerator Splitter(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Enemy jar = Spawn("jarro_maldito", flat + Vector3.forward * 7f);
            float before = player.vitals.health.Value;
            yield return Until(() => Phase(jar) == 3, 9f);
            yield return null;
            float lost = before - player.vitals.health.Value;
            Check(pilot, Phase(jar) == 3 && lost > 8f, $"jarro: salto com aviso tirou {lost:0.0}");
            player.vitals.godMode = true;
            Kill(jar, player);
            yield return new WaitForSeconds(0.3f);
            int bugs = Living("escaravelho");
            Check(pilot, bugs >= 3 && bugs <= 4, $"jarro quebrado solta {bugs} escaravelhos");
            player.vitals.godMode = false;
        }

        static IEnumerator Swarm(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            for (int i = 0; i < 6; i++) Spawn("escaravelho", flat + new Vector3(i - 2.5f, 0f, 12f));
            float before = player.vitals.health.Value;
            int lunges = 0;
            var last = new Dictionary<Enemy, byte>();
            float end = Time.time + 7f;
            while (Time.time < end)
            {
                IReadOnlyList<Enemy> all = Game.enemies.active;
                for (int i = 0; i < all.Count; i++)
                {
                    byte phase = Phase(all[i]);
                    last.TryGetValue(all[i], out byte previous);
                    if (phase == 1 && previous != 1) lunges++;
                    last[all[i]] = phase;
                }
                yield return null;
            }
            float lost = before - player.vitals.health.Value;
            Check(pilot, lunges >= 6 && lost > 8f && lost < 90f, $"escaravelhos: {lunges} botes de 6 bichos em 7 s, {lost:0.0} de dano parado");
        }

        static IEnumerator Act(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            StopCamps();
            ClearEnemies();
            bool night = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-enNoite") >= 0;
            SetClock(night, 0.35f, 1);
            Vector3 flat = FlatSpot(14f, 1);
            Stand(player, flat, flat + Vector3.forward);
            GameSettings.thirdPerson = false;
            DebugCheats.Give(player, "coin", 200);
            yield return new WaitForSeconds(2.5f);
            foreach (string id in Roster())
            {
                Stand(player, flat, flat + Vector3.forward);
                Enemy enemy = Spawn(id, flat + new Vector3(1f, 0f, 9f));
                if (id == "assombracao") player.flashlight.Value = true;
                byte last = 255;
                int count = 0;
                float end = Time.time + (id == "escaravelho" ? 5f : 11f);
                if (id == "escaravelho") for (int i = 0; i < 5; i++) Spawn(id, flat + new Vector3(i - 2f, 0f, 10f));
                float next = 0f;
                while (Time.time < end && enemy != null && enemy.IsSpawned && count < 14)
                {
                    byte phase = Phase(enemy);
                    if (phase != last || Time.time > next)
                    {
                        if (phase != last) yield return new WaitForSeconds(0.16f);
                        last = phase;
                        next = Time.time + 0.55f;
                        if (enemy == null || !enemy.IsSpawned) break;
                        Vector3 middle = (enemy.center + player.eyePosition) * 0.5f;
                        float reach = Mathf.Clamp(Planar(enemy.transform.position, player.transform.position), 3.2f, 11f);
                        if (count % 3 == 1) pilot.Shot($"{id}_{count:00}_fase{phase}_olho");
                        else pilot.DroneShot($"{id}_{count:00}_fase{phase}", middle + new Vector3(reach * 0.85f, 1.1f, 0.6f), enemy.center, 52f, 900f);
                        count++;
                    }
                    yield return null;
                }
                if (enemy != null && enemy.isAlive)
                {
                    Vector3 at = enemy.center;
                    Kill(enemy, player);
                    yield return new WaitForSeconds(0.25f);
                    pilot.DroneShot(id + "_morte", at + new Vector3(3.4f, 1.2f, 1f), at, 52f, 900f);
                    yield return new WaitForSeconds(0.5f);
                    pilot.DroneShot(id + "_morte2", at + new Vector3(3.4f, 1.2f, 1f), at, 52f, 900f);
                }
                player.flashlight.Value = false;
                yield return new WaitForSeconds(0.4f);
                ClearEnemies();
            }
            pilot.Leave();
        }

        static IEnumerator Roam(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            StopCamps();
            ClearEnemies();
            SetClock(true, 0.1f, 3);
            Vector3 flat = FlatSpot(16f, 3);
            Stand(player, flat, flat + Vector3.forward);
            yield return new WaitForSeconds(6.5f);
            foreach (string id in Roster())
            {
                ClearEnemies();
                player.flashlight.Value = true;
                yield return new WaitForSeconds(0.4f);
                var group = new List<Enemy>();
                for (int i = 0; i < 4; i++)
                {
                    Vector3 spot = flat + Quaternion.Euler(0f, 45f + i * 90f, 0f) * Vector3.forward * 45f;
                    if (!Game.terrain.IsLand(spot.x, spot.z) || Game.pois.IsSafeZone(spot)) continue;
                    Enemy enemy = Game.enemies.ServerSpawn(id, Ground(spot), 20f);
                    enemy.ServerMakeRoamer(player);
                    group.Add(enemy);
                }
                var hunting = new HashSet<Enemy>();
                float nearest = float.MaxValue;
                float first = -1f;
                float started = Time.time;
                while (Time.time - started < 50f && (hunting.Count < group.Count || nearest > 9f))
                {
                    if (Time.time - started > 20f) Stand(player, flat, flat + Quaternion.Euler(0f, (Time.time - started) * 40f, 0f) * Vector3.forward);
                    foreach (Enemy enemy in group)
                    {
                        if (enemy == null || !enemy.isAlive) continue;
                        nearest = Mathf.Min(nearest, Planar(enemy.transform.position, player.transform.position));
                        if (enemy.target == null || !hunting.Add(enemy)) continue;
                        if (first < 0f) first = Time.time - started;
                    }
                    yield return new WaitForSeconds(0.1f);
                }
                Check(pilot, nearest < 9f && hunting.Count * 2 >= group.Count, $"ronda de {id}: {hunting.Count} de {group.Count} acharam o jogador saindo de 45 m, primeira em {first:0} s, mais perto {nearest:0.0} m");
            }
            Game.enemies.ServerKillAll(flat, 300f);
            ClearEnemies();
            player.flashlight.Value = false;
            yield return new WaitForSeconds(0.5f);
            int sent = Game.enemies.ServerSpawnPack(Game.world.map.roamerEnemies[0], player, flat + Vector3.forward * 12f, 20f, 3);
            float limit = Time.time + 25f;
            int found = 0;
            while (Time.time < limit && found < sent)
            {
                found = 0;
                IReadOnlyList<Enemy> all = Game.enemies.active;
                for (int i = 0; i < all.Count; i++) if (all[i] != null && all[i].isAlive && all[i].target == player) found++;
                yield return new WaitForSeconds(0.1f);
            }
            Check(pilot, sent > 0 && found == sent, $"bando chamado: {found} de {sent} acham quem a corneta apontou, em {25f - (limit - Time.time):0} s");
            Summary(pilot, "enRoam");
            pilot.Leave();
        }

        static IEnumerator Night(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            MapDefinition map = Game.world.map;
            for (int day = 1; day <= 8; day++)
            {
                var tally = new SortedDictionary<string, int>();
                string last = null;
                for (int i = 0; i < 600; i++)
                {
                    NightSpawn pick = NightRoster.Pick(map, day, last, null);
                    last = pick.enemyId;
                    tally.TryGetValue(last, out int count);
                    tally[last] = count + 1;
                }
                var text = new StringBuilder($"noite {day}: {tally.Count} tipos");
                foreach (KeyValuePair<string, int> pair in tally) text.Append($" {pair.Key}={pair.Value / 6}%");
                pilot.Note(text.ToString());
                if (day == 1) Check(pilot, tally.Count == 3, "primeira noite: três tipos leves");
                if (day == 6) Check(pilot, tally.Count >= 6, $"sexta noite: {tally.Count} tipos");
            }
            var camps = new SortedDictionary<string, int>();
            IReadOnlyList<Enemy> placed = Game.enemies.active;
            for (int i = 0; i < placed.Count; i++)
            {
                camps.TryGetValue(placed[i].enemyId, out int count);
                camps[placed[i].enemyId] = count + 1;
            }
            var campText = new StringBuilder("acampamentos:");
            int fresh = 0;
            foreach (KeyValuePair<string, int> pair in camps)
            {
                campText.Append($" {pair.Key}={pair.Value}");
                if (System.Array.IndexOf(creatures, pair.Key) >= 0) fresh++;
            }
            pilot.Note(campText.ToString());
            Check(pilot, fresh >= 2, $"{fresh} criaturas novas nos acampamentos");
            StopCamps();
            ClearEnemies();
            Vector3 flat = FlatSpot(14f, 2);
            Stand(player, flat, flat + Vector3.forward);
            yield return new WaitForSeconds(1f);
            Game.enemies.roamerInterval = 2.5f;
            Game.enemies.roamerFirstDelay = 0.5f;
            var kinds = new HashSet<string>();
            SetClock(true, 0.02f, 7);
            int frames = 0;
            float started = Time.realtimeSinceStartup;
            float worst = 0f;
            float end = Time.time + 32f;
            while (Time.time < end)
            {
                IReadOnlyList<Enemy> all = Game.enemies.active;
                for (int i = 0; i < all.Count; i++) if (all[i] != null) kinds.Add(all[i].enemyId);
                frames++;
                worst = Mathf.Max(worst, Time.unscaledDeltaTime);
                yield return null;
            }
            float average = (Time.realtimeSinceStartup - started) * 1000f / frames;
            var roamed = new StringBuilder($"noite 7 ao vivo: {Game.enemies.roamerCount} rondando, {average:0.0} ms por quadro, pior {worst * 1000f:0} ms:");
            foreach (string kind in kinds) roamed.Append(' ').Append(kind);
            pilot.Note(roamed.ToString());
            Check(pilot, kinds.Count >= 5, $"{kinds.Count} tipos na mesma noite");
            float near = float.MaxValue;
            IReadOnlyList<Enemy> alive = Game.enemies.active;
            for (int i = 0; i < alive.Count; i++) if (alive[i] != null && alive[i].isAlive) near = Mathf.Min(near, Planar(alive[i].transform.position, player.transform.position));
            Check(pilot, near < 12f, $"rondas chegam ao jogador (mais perto a {near:0.0} m)");
            pilot.Shot("noite_ao_vivo");
            SetClock(false, 0.05f, 8);
            yield return new WaitForSeconds(28f);
            Check(pilot, Game.enemies.roamerCount == 0, $"de manhã as rondas somem (sobraram {Game.enemies.roamerCount})");
            Summary(pilot, "enNight");
            pilot.Leave();
        }

        static IEnumerator Perf(AutoPilot pilot, PlayerAgent player)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            player.vitals.godMode = true;
            StopCamps();
            ClearEnemies();
            SetClock(true, 0.2f, 1);
            Vector3 flat = FlatSpot(14f, 2);
            Stand(player, flat, flat + Vector3.forward);
            yield return new WaitForSeconds(3f);
            string[] fresh = Roster();
            string[] old = Game.world.map.campEnemies;
            var sums = new float[3];
            for (int round = 0; round < 9; round++)
            {
                int kind = round % 3;
                ClearEnemies();
                yield return null;
                for (int i = 0; kind > 0 && i < 20; i++)
                {
                    string[] pool = kind == 1 ? old : fresh;
                    Enemy enemy = Spawn(pool[i % pool.Length], flat + new Vector3(i % 5 * 2.5f - 5f, 0f, 8f + i / 5 * 2.5f));
                    if (enemy != null) enemy.ServerMakeRoamer(player);
                }
                yield return new WaitForSeconds(1.2f);
                int frames = Time.frameCount;
                float start = Time.realtimeSinceStartup;
                long memory = System.GC.CollectionCount(0);
                yield return new WaitForSeconds(3f);
                float milliseconds = (Time.realtimeSinceStartup - start) * 1000f / (Time.frameCount - frames);
                sums[kind] += milliseconds;
                pilot.Note($"{(kind == 0 ? "vazio" : kind == 1 ? "20 antigos" : "20 novos")}: {milliseconds:0.00} ms por quadro, coletas {System.GC.CollectionCount(0) - memory}");
            }
            pilot.Note($"média: vazio {sums[0] / 3f:0.00} ms, 20 antigos {sums[1] / 3f:0.00} ms, 20 novos {sums[2] / 3f:0.00} ms");
            pilot.Leave();
        }

        static string Order(int seed, string[] bosses, int rounds)
        {
            var bag = new List<string>();
            string last = null;
            var text = new StringBuilder();
            for (int round = 0; round < rounds; round++)
            {
                BossBag.Fill(bag, bosses, seed, round, last);
                foreach (string id in bag) text.Append(id).Append(' ');
                last = bag[bag.Count - 1];
            }
            return text.ToString();
        }

        static IEnumerator Boss(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            BossDirector director = Game.bosses;
            string[] bosses = Game.world.map.bosses;
            int repeats = 0;
            int incomplete = 0;
            var firsts = new Dictionary<string, int>();
            for (int seed = 0; seed < 3000; seed++)
            {
                string[] order = Order(seed, bosses, 4).Trim().Split(' ');
                for (int i = 1; i < order.Length; i++) if (order[i] == order[i - 1]) repeats++;
                for (int round = 0; round < 4; round++)
                {
                    var set = new HashSet<string>();
                    for (int i = 0; i < bosses.Length; i++) set.Add(order[round * bosses.Length + i]);
                    if (set.Count != bosses.Length) incomplete++;
                }
                firsts.TryGetValue(order[0], out int count);
                firsts[order[0]] = count + 1;
            }
            var spread = new StringBuilder();
            bool even = firsts.Count == bosses.Length;
            foreach (KeyValuePair<string, int> pair in firsts)
            {
                spread.Append($" {pair.Key}={pair.Value / 30f:0.0}%");
                even &= pair.Value > 3000f / bosses.Length * 0.8f;
            }
            Check(pilot, repeats == 0 && incomplete == 0, $"3000 sementes, 4 rodadas: {repeats} repetições seguidas, {incomplete} rodadas incompletas");
            Check(pilot, even, "primeiro chefe por semente:" + spread);
            Check(pilot, Order(42, bosses, 3) == Order(42, bosses, 3) && Order(42, bosses, 3) != Order(43, bosses, 3), "mesma semente, mesma ordem");
            int lines = 0;
            for (int b = 0; b < BossOmens.bossCount; b++)
            {
                for (int l = 0; l < BossOmens.lineCount; l++) if (!string.IsNullOrEmpty(BossOmens.TextOf(BossOmens.Encode(BossOmens.BossAt(b), l)))) lines++;
            }
            Check(pilot, lines == 30, $"{lines} frases de {BossOmens.bossCount} chefes");
            for (int spawned = 0; spawned <= bosses.Length + 1; spawned++)
            {
                var bag = new List<string>();
                BossBag.Resume(bag, bosses, 42, spawned, out int round, out string last);
                bool clean = !bag.Contains(last) || spawned % bosses.Length == 0 && bag[0] != last;
                Check(pilot, clean && bag.Count == bosses.Length - spawned % bosses.Length, $"save antigo com {spawned} chefe(s): último {last ?? "nenhum"}, faltam {string.Join(", ", bag)}");
            }
            Vector3 flat = FlatSpot(12f, 4);
            Stand(player, flat, flat + Vector3.forward);
            int interval = Mathf.Max(1, Game.world.bossIntervalDays.Value);
            var seen = new List<string>();
            for (int turn = 0; turn < 2; turn++)
            {
                lastOmen = null;
                SetClock(false, 10.9f / 12f, interval * (turn + 1));
                yield return new WaitForSeconds(0.7f);
                Check(pilot, lastOmen == null, $"antes das 17h nada aparece ({Game.world.clockText})");
                yield return Until(() => lastOmen != null, 8f);
                string clock = Game.world.clockText;
                string chosen = director.PrepareNext();
                Check(pilot, lastOmen != null && clock.StartsWith("17:0"), $"aviso às {clock}: \"{lastOmen}\" (sorteado: {chosen})");
                Check(pilot, BossOmens.TextOf(director.omen.Value) == lastOmen && director.omen.Value / 8 - 1 >= 0 && BossOmens.BossAt(director.omen.Value / 8 - 1) == chosen, "a frase é do chefe sorteado");
                yield return new WaitForSeconds(3.4f);
                pilot.Shot("aviso_" + chosen);
                string saved = director.CaptureState();
                Check(pilot, saved.Contains("\"nextBossId\":\"" + chosen + "\""), "o chefe anunciado entra no save");
                director.RestoreState(saved);
                Check(pilot, director.PrepareNext() == chosen, "carregar o save mantém o chefe anunciado");
                SetClock(false, 11.97f / 12f, interval * (turn + 1));
                yield return Until(() => director.activeBoss != null, 9f);
                BossBase boss = director.activeBoss;
                Check(pilot, boss != null && boss.bossId == chosen && Game.world.clockText.StartsWith("18:"), $"às {Game.world.clockText} despertou {(boss != null ? boss.bossId : "ninguém")}");
                yield return new WaitForSeconds(1.2f);
                pilot.Shot("despertar_" + chosen);
                seen.Add(chosen);
                if (boss != null) boss.ServerVanish();
                yield return new WaitForSeconds(0.5f);
            }
            Check(pilot, seen[0] != seen[1], $"dois chefes diferentes em sequência: {seen[0]}, {seen[1]}");
            Summary(pilot, "enBoss");
            pilot.Leave();
        }

        static IEnumerator Host(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            StopCamps();
            ClearEnemies();
            Vector3 flat = FlatSpot(14f, 5);
            Stand(player, flat, flat + Vector3.forward);
            int interval = Mathf.Max(1, Game.world.bossIntervalDays.Value);
            SetClock(false, 11.03f / 12f, interval);
            Game.world.dayLength.Value = 2400f;
            SetClock(false, 11.03f / 12f, interval);
            yield return Until(() => Game.bosses.omen.Value != 0, 5f);
            pilot.Note($"presságio no anfitrião: {BossOmens.TextOf(Game.bosses.omen.Value)}");
            yield return Until(() => Game.players.Count > 1, 60f);
            yield return new WaitForSeconds(12f);
            PlayerAgent guest = null;
            foreach (PlayerAgent other in Game.players) if (other != player) guest = other;
            if (guest == null)
            {
                Check(pilot, false, "nenhum visitante entrou");
                pilot.Leave();
                yield break;
            }
            foreach (string id in creatures)
            {
                Vector3 place = Ground(flat + Vector3.left * 8f);
                guest.ServerTeleport(place + Vector3.up * 0.1f, 0f);
                guest.vitals.ServerHeal(1000f);
                Stand(player, flat + Vector3.back * 45f, flat);
                yield return new WaitForSeconds(0.5f);
                Enemy enemy = Spawn(id, place + Vector3.forward * 10f);
                enemy.ServerMakeRoamer(guest);
                guest.vitals.ApplySlow(95f, 10f);
                float before = guest.vitals.health.Value;
                int top = 0;
                float end = Time.time + 8.5f;
                while (Time.time < end && enemy != null && enemy.IsSpawned)
                {
                    if (Phase(enemy) < 8) top |= 1 << Phase(enemy);
                    yield return null;
                }
                pilot.Note($"{id} contra o visitante: fases {System.Convert.ToString(top, 2)}, dano {before - guest.vitals.health.Value:0.0}");
                if (!guest.vitals.isAlive) guest.vitals.ServerReviveFull();
                ClearEnemies();
            }
            pilot.Leave();
        }

        static IEnumerator Client(AutoPilot pilot, PlayerAgent player)
        {
            yield return Until(() => lastOmen != null, 6f);
            Check(pilot, lastOmen != null && Game.bosses != null && BossOmens.TextOf(Game.bosses.omen.Value) == lastOmen, $"quem entra depois das 17h também lê o presságio: \"{lastOmen}\"");
            yield return Until(() => Game.session.state == SessionState.InGame, 10f);
            var phases = new SortedDictionary<string, int>();
            float end = Time.time + 150f;
            while (Time.time < end && Game.session.state == SessionState.InGame)
            {
                IReadOnlyList<Enemy> all = Game.enemies.active;
                for (int i = 0; i < all.Count; i++)
                {
                    if (all[i] == null || all[i].special == null || !all[i].IsSpawned) continue;
                    phases.TryGetValue(all[i].enemyId, out int mask);
                    phases[all[i].enemyId] = mask | 1 << all[i].special.phase.Value;
                }
                yield return null;
            }
            var text = new StringBuilder("cliente viu fases:");
            foreach (KeyValuePair<string, int> pair in phases) text.Append($" {pair.Key}={System.Convert.ToString(pair.Value, 2)}");
            pilot.Note(text.ToString());
            Check(pilot, phases.Count == creatures.Length, $"cliente viu {phases.Count} de {creatures.Length} criaturas");
            Summary(pilot, "enNet cliente");
        }
    }
}
