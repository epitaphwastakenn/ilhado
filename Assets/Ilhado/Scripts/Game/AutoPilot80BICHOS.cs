using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot80BICHOS
    {
        static readonly string[] ids = { "cristalino", "aranha_geodo", "morcego_lume", "cogumelao", "fungo_curandeiro", "escavador" };

        static AutoPilot pilot;
        static PlayerAgent player;
        static bool running;
        static int good;
        static int bad;
        static Vector3 field;
        static Vector3 ahead;
        static Vector3 right;
        static readonly List<GameObject> stage = new List<GameObject>();

        public static void Register()
        {
            pilot = null;
            player = null;
            running = false;
            good = bad = 0;
            stage.Clear();
            Mode("bc80Desfile", Parade);
            Mode("bc80Golpes", Blows);
            Mode("bc80Prova", Proof);
            Mode("bc80Luta", Fights);
            Mode("bc80Mapa", Wild);
            Mode("bc80Ninhos", Nests);
            Mode("bc80Tudo", Everything);
            AutoPilot.ShareMode("bc80Prova");
        }

        static IEnumerator Everything()
        {
            if (pilot.mapNumber == 0) yield return Proof();
            else if (pilot.mapNumber == 1) yield return Fights();
            else
            {
                yield return Wild();
                yield return Blows();
            }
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
            pilot.Note($"BICHOS80 total: {good} OK, {bad} FALHA");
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

        static bool Has(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static bool Wanted(string id)
        {
            string only = Option("-bcSo");
            return only == null || System.Array.IndexOf(only.Split(','), id) >= 0;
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

        static Vector3 FlatGround(float reach = 15f)
        {
            TerrainGenerator terrain = Game.terrain;
            var random = new System.Random(80);
            Vector3 best = EnemyManager.GroundAt(player.transform.position);
            float smoothest = float.MaxValue;
            for (int i = 0; i < 30000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float away = Mathf.Sqrt((float)random.NextDouble()) * terrain.islandRadius * 0.85f;
                Vector3 spot = EnemyManager.GroundAt(new Vector3(Mathf.Cos(angle) * away, 0f, Mathf.Sin(angle) * away));
                if (spot.y < terrain.seaLevel + 2f || terrain.IsCaveFootprint(spot.x, spot.z) || Game.pois.IsSafeZone(spot) || Deadzone.Distance(spot) < Deadzone.radius + 40f) continue;
                if (NearPlace(spot, 24f) || terrain.roadMap != null && terrain.roadMap.Near(spot.x, spot.z, reach + 3f)) continue;
                float rough = 0f;
                for (int k = 0; k < 12; k++)
                {
                    float turn = k * Mathf.PI / 6f;
                    float far = k % 2 == 0 ? reach * 0.55f : reach;
                    rough = Mathf.Max(rough, Mathf.Abs(terrain.GetHeight(spot.x + Mathf.Cos(turn) * far, spot.z + Mathf.Sin(turn) * far) - spot.y));
                }
                if (rough >= smoothest || Physics.CheckSphere(spot + Vector3.up * (reach * 0.86f + 0.7f), reach * 0.84f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                smoothest = rough;
                best = spot;
                if (rough < 0.35f) break;
            }
            best = EnemyManager.GroundAt(best);
            pilot.Note($"campo de prova em {best:0}, desnível {smoothest:0.00} m");
            return best;
        }

        static bool NearPlace(Vector3 spot, float margin)
        {
            IReadOnlyList<PoiInfo> places = Game.pois.pois;
            for (int i = 0; i < places.Count; i++) if (Flat(places[i].position - spot).magnitude < places[i].radius + margin) return true;
            return false;
        }

        static void Block(Vector3 center, Vector3 size)
        {
            var cube = new GameObject("Bloco de prova") { layer = Layers.world };
            cube.transform.position = center;
            var kit = new MeshKit();
            kit.Box(Vector3.zero, size, Swatch.CavernRock);
            cube.AddComponent<MeshFilter>().sharedMesh = kit.ToMesh("Bloco");
            cube.AddComponent<MeshRenderer>().sharedMaterial = Game.enemies.PrefabFor("lobo").GetComponent<EnemyAnimator>().renderers[0].sharedMaterial;
            cube.AddComponent<BoxCollider>().size = size;
            stage.Add(cube);
        }

        static void Hall(float half, float height)
        {
            Strike();
            Vector3 middle = field + Vector3.up * (height * 0.5f - 0.6f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward;
                Block(middle + way * (half + 0.5f), i % 2 == 0 ? new Vector3(half * 2f + 2f, height + 1.2f, 1f) : new Vector3(1f, height + 1.2f, half * 2f + 2f));
            }
            Block(field + Vector3.up * (height + 0.5f), new Vector3(half * 2f + 2f, 1f, half * 2f + 2f));
            Block(field + new Vector3(half * 0.55f, height * 0.5f, half * 0.35f), new Vector3(1.6f, height, 1.6f));
            Physics.SyncTransforms();
        }

        static void Strike()
        {
            foreach (GameObject piece in stage) if (piece != null) Object.Destroy(piece);
            stage.Clear();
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
            SetClock(Has("-bcNoite"), Has("-bcNoite") ? 0.45f : 0.35f);
            Quiet();
            field = FlatGround();
            ahead = Vector3.forward;
            right = Vector3.right;
            yield return Stand(EnemyManager.GroundAt(field + ahead * 15f), field);
            yield return Wait(2.5f);
            Clear();
        }

        static Enemy Place(string id, Vector3 spot, Vector3 facing, bool exact = false)
        {
            Enemy enemy = Game.enemies.ServerSpawn(id, exact ? spot : EnemyManager.GroundAt(spot), 1f, exact);
            if (enemy == null)
            {
                Check(false, "sem prefab: " + id);
                return null;
            }
            enemy.ServerFace(facing);
            return enemy;
        }

        static float Reach(string id) => id == "cogumelao" ? 5.2f : id == "aranha_geodo" ? 3.9f : id == "cristalino" ? 3.5f : id == "morcego_lume" ? 2.7f : id == "fungo_curandeiro" ? 2.5f : 3f;

        static void Calm(Enemy enemy)
        {
            enemy.aggroRange = 0f;
            enemy.patrolRadius = 0f;
        }

        static IEnumerator Parade()
        {
            yield return Prepare();
            foreach (string id in ids)
            {
                if (!Wanted(id)) continue;
                int copies = id == "escavador" ? 6 : 1;
                for (int copy = 0; copy < copies; copy++)
                {
                    Enemy enemy = Place(id, field, ahead);
                    if (enemy == null) break;
                    Calm(enemy);
                    if (id == "cogumelao") enemy.special.ServerStage(0);
                    yield return Wait(1f);
                    enemy.enabled = false;
                    Views(enemy, copies > 1 ? id + copy : id);
                    enemy.enabled = true;
                    enemy.NetworkObject.Despawn(true);
                    yield return Wait(0.25f);
                }
            }
            if (Option("-bcSo") != null) yield break;
            var line = new List<Enemy>();
            float[] places = { -3.4f, 3.6f, 1.2f, -0.6f, -5.4f, 6.4f };
            float[] depths = { 0.4f, 0.6f, 1.6f, -1.4f, 0.7f, 0.2f };
            for (int i = 0; i < ids.Length; i++)
            {
                Enemy enemy = Place(ids[i], field + right * places[i] + ahead * depths[i], ahead);
                if (enemy == null) continue;
                Calm(enemy);
                if (ids[i] == "cogumelao") enemy.special.ServerStage(0);
                line.Add(enemy);
            }
            yield return Wait(1f);
            foreach (Enemy enemy in line) enemy.enabled = false;
            Vector3 middle = field + Vector3.up * 1.3f + right * 0.4f;
            pilot.DroneShot("familia_dia", middle + ahead * 9f + Vector3.up * 0.5f, middle, 62f, 400f);
            SetClock(true, 0.45f);
            yield return Wait(3f);
            pilot.DroneShot("familia_noite", middle + ahead * 9f + Vector3.up * 0.5f, middle, 62f, 400f);
            foreach (Enemy enemy in line) Views(enemy, "noite_" + enemy.enemyId);
        }

        static void Views(Enemy enemy, string name)
        {
            float back = Reach(enemy.enemyId);
            Vector3 at = enemy.transform.position + Vector3.up * enemy.height * 0.5f;
            Vector3 front = enemy.transform.forward;
            Vector3 side = enemy.transform.right;
            pilot.DroneShot(name + "_a_frente", at + (front * 0.86f + side * 0.5f) * back + Vector3.up * 0.5f, at, 50f, 300f);
            pilot.DroneShot(name + "_b_costas", at - (front * 0.86f - side * 0.5f) * back + Vector3.up * 0.8f, at, 50f, 300f);
            Vector3 face = enemy.headRadius > 0f ? enemy.transform.TransformPoint(enemy.headCenter) : at;
            if (enemy.enemyId == "cristalino") face = enemy.transform.TransformPoint(new Vector3(0f, 0.6f, 0.85f));
            pilot.DroneShot(name + "_c_rosto", face + (front * 0.92f - side * 0.4f) * (0.5f + back * 0.24f) + Vector3.up * 0.04f, face, 45f, 300f);
        }

        static IEnumerator Blows()
        {
            yield return Prepare();
            Hall(13f, Option("-bcTeto") != null ? float.Parse(Option("-bcTeto"), System.Globalization.CultureInfo.InvariantCulture) : 7.5f);
            yield return Film("cristalino", "anda", 0, 9f, 6, 0.22f, null);
            yield return Film("cristalino", "descarga", 0, 6f, 13, 0.16f, enemy => Burst(enemy));
            yield return Film("cristalino", "rola", 3, 8f, 16, 0.17f, enemy => Roll(enemy));
            yield return Film("cristalino", "bote", 6, 1.9f, 7, 0.14f, null);
            yield return Film("cristalino", "quebra", 0, 6f, 8, 0.2f, enemy => pilot.StartCoroutine(Chisel(enemy)));
            yield return Film("cristalino", "morre", 0, 6f, 8, 0.24f, enemy => enemy.ServerKill());
            yield return Film("aranha_geodo", "anda", 0, 9f, 5, 0.2f, enemy => enemy.special.ServerStage(0));
            yield return Film("aranha_geodo", "teia", 5, 8f, 14, 0.16f, null);
            yield return Film("aranha_geodo", "sobe", 0, 6f, 26, 0.22f, null);
            yield return Film("aranha_geodo", "morde", 9, 1.8f, 7, 0.14f, null);
            yield return Film("aranha_geodo", "cai", 7, 6f, 8, 0.4f, null);
            yield return Film("aranha_geodo", "morre", 0, 6f, 8, 0.25f, enemy => enemy.ServerKill());
            yield return Film("morcego_lume", "pendurado", 0, 12f, 3, 0.8f, enemy => { });
            yield return Film("morcego_lume", "larga", 2, 2.6f, 18, 0.12f, null);
            yield return Film("morcego_lume", "voa", 0, 5f, 22, 0.2f, enemy => enemy.special.ServerStage(4));
            yield return Film("morcego_lume", "morre", 0, 6f, 9, 0.2f, enemy => enemy.ServerKill());
            yield return Film("cogumelao", "acorda", 1, 5f, 12, 0.3f, null);
            yield return Film("cogumelao", "golpe", 3, 2.4f, 12, 0.15f, null);
            yield return Film("cogumelao", "varre", 4, 2.2f, 9, 0.14f, null);
            yield return Film("cogumelao", "esporos", 5, 5f, 18, 0.24f, null);
            yield return Film("cogumelao", "arremessa", 7, 10f, 16, 0.2f, null);
            yield return Film("cogumelao", "morre", 0, 6f, 12, 0.26f, enemy => enemy.ServerKill());
            yield return Film("fungo_curandeiro", "cura", 0, 10f, 14, 0.3f, enemy => Wound(enemy));
            yield return Film("fungo_curandeiro", "foge", 0, 4f, 12, 0.25f, null);
            yield return Film("fungo_curandeiro", "sopra", 3, 2f, 7, 0.15f, null);
            yield return Film("fungo_curandeiro", "morre", 0, 5f, 8, 0.22f, enemy => enemy.ServerKill());
            yield return Film("escavador", "atira", 0, 9f, 10, 0.4f, null);
            yield return Film("escavador", "dinamite", 1, 10f, 14, 0.2f, null);
            Strike();
        }

        static void Burst(Enemy enemy)
        {
            var crawler = (EnemyBehaviourGeodeCrawler)enemy.special;
            crawler.rollRange = new Vector2(90f, 99f);
            crawler.biteRange = 0f;
            crawler.ServerHurry();
        }

        static void Roll(Enemy enemy)
        {
            var crawler = (EnemyBehaviourGeodeCrawler)enemy.special;
            crawler.burstRange = 0f;
            crawler.rollRange = new Vector2(1f, 30f);
            crawler.ServerHurry();
        }

        static IEnumerator Chisel(Enemy enemy)
        {
            var crawler = (EnemyBehaviourGeodeCrawler)enemy.special;
            for (int i = 0; i < crawler.shards.Length && enemy != null && enemy.isAlive; i++)
            {
                Vector3 at = enemy.transform.TransformPoint(crawler.shardHits[i].center);
                enemy.ApplyDamage(new DamageInfo(30f, at, (enemy.center - at).normalized, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                yield return Wait(0.16f);
            }
        }

        static void Wound(Enemy healer)
        {
            Enemy brute = Place("cogumelao", healer.transform.position + right * 1.5f + ahead * 5.5f, ahead);
            if (brute == null) return;
            brute.special.ServerStage(0);
            brute.ApplyDamage(new DamageInfo(210f, brute.center, Vector3.forward, DamageSource.Fall));
        }

        static IEnumerator Film(string id, string scene, int act, float distance, int frames, float step, System.Action<Enemy> prepare)
        {
            if (!Wanted(id) || Option("-bcCena") != null && Option("-bcCena") != scene) yield break;
            Clear();
            Vector3 spot = field - ahead * 3f;
            yield return Stand(EnemyManager.GroundAt(spot + ahead * distance), spot + Vector3.up);
            Enemy enemy = Place(id, spot, ahead);
            if (enemy == null) yield break;
            yield return Wait(0.5f);
            if (scene != "pendurado" && scene != "acorda") enemy.ServerHunt(player);
            yield return Wait(0.3f);
            if (prepare != null) prepare(enemy);
            else if (act != 0) enemy.special.ServerStage((byte)act);
            float back = Reach(id) * (scene == "sobe" || scene == "voa" || scene == "cura" || scene == "larga" || scene == "pendurado" ? 2.1f : scene == "rola" || scene == "descarga" || scene == "esporos" || scene == "arremessa" || scene == "teia" || scene == "dinamite" ? 1.6f : 1.1f);
            for (int i = 0; i < frames && enemy != null; i++)
            {
                Vector3 at = enemy.transform.position + Vector3.up * enemy.height * 0.55f;
                Vector3 look = scene == "larga" || scene == "sobe" || scene == "voa" || scene == "cura" ? Vector3.Lerp(at, player.transform.position + Vector3.up * 2f, 0.45f) : at + ahead * 0.4f;
                Vector3 eye = look + right * back + ahead * back * 0.35f + Vector3.up * 0.6f;
                if (Physics.Linecast(look, eye, out RaycastHit wall, Layers.worldMask, QueryTriggerInteraction.Ignore)) eye = wall.point + (look - eye).normalized * 0.4f;
                pilot.DroneShot($"g_{id}_{scene}_{i:00}", eye, look, 58f, 300f);
                yield return Wait(step);
            }
            Clear();
            yield return Wait(0.3f);
        }

        static IEnumerator Nests()
        {
            player.vitals.godMode = true;
            SetClock(Has("-bcNoite"), Has("-bcNoite") ? 0.45f : 0.35f);
            Game.enemies.roamerInterval = 100000f;
            Game.enemies.roamerFirstDelay = 100000f;
            yield return Wait(3f);
            foreach (string id in CavernWilds.nests)
            {
                if (!Wanted(id)) continue;
                bool found = AbismoPlaces.TryStand(id, out AbismoStand stand);
                Check(found, "ninho no mapa: " + id);
                if (!found) continue;
                Vector3 heart = stand.position;
                yield return Stand(EnemyManager.GroundAt(stand.World(new Vector3(0f, 0f, 24f))), heart);
                yield return Wait(3.5f);
                Vector3 far = Lifted(stand.World(new Vector3(3.6f, 0f, 14.5f)), 1.7f);
                pilot.DroneShot(id + "_a_chegada", far, heart + Vector3.up * 2.6f, 62f, 900f);
                pilot.DroneShot(id + "_b_dentro", Lifted(stand.World(new Vector3(-3f, 0f, 5.6f)), 1.65f), heart + stand.World(new Vector3(0.6f, 0f, -3f)) - stand.position + Vector3.up * 2.6f, 74f, 900f);
                pilot.DroneShot(id + "_c_alto", heart + stand.World(new Vector3(-17f, 0f, 15f)) - stand.position + Vector3.up * 13f, heart + Vector3.up, 55f, 900f);
                Tally(id, heart);
                yield return Stand(EnemyManager.GroundAt(stand.World(new Vector3(0f, 0f, 3.5f))), heart);
                for (int i = 0; i < 4; i++)
                {
                    yield return Wait(1.6f);
                    pilot.DroneShot(id + "_d_acorda" + i, Lifted(stand.World(new Vector3(6.4f, 0f, 9.5f)), 2.4f), player.transform.position + Vector3.up * 2.2f, 70f, 900f);
                }
            }
        }

        static Vector3 Lifted(Vector3 point, float height) => new Vector3(point.x, Mathf.Max(point.y, Game.terrain.GetHeight(point.x, point.z)) + height, point.z);

        static void Tally(string id, Vector3 heart)
        {
            var text = new System.Text.StringBuilder(id + ":");
            IReadOnlyList<Enemy> all = Game.enemies.active;
            int count = 0;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy enemy = all[i];
                if (enemy == null || !enemy.isAlive || Flat(enemy.transform.position - heart).magnitude > 30f) continue;
                count++;
                text.Append(' ').Append(enemy.enemyId).Append(" fase ").Append(enemy.special != null ? enemy.special.phase.Value : 0).Append(" a ").Append((enemy.transform.position.y - Game.terrain.GetHeight(enemy.transform.position.x, enemy.transform.position.z)).ToString("0.0")).Append(" m;");
            }
            Check(count >= 4, count + " bichos; " + text);
        }

        static IEnumerator Wild()
        {
            player.vitals.godMode = true;
            SetClock(false, 0.35f);
            yield return Wait(4f);
            var count = new Dictionary<string, int>();
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++) if (all[i] != null) count[all[i].enemyId] = count.TryGetValue(all[i].enemyId, out int have) ? have + 1 : 1;
            foreach (KeyValuePair<string, int> pair in count) pilot.Note($"no mapa {pair.Key}: {pair.Value}");
            foreach (CastleGarrison garrison in Object.FindObjectsByType<CastleGarrison>())
            {
                if (garrison.name != "Bichos soltos") continue;
                var plan = new Dictionary<string, int>();
                foreach (CastleGarrison.Post post in garrison.places) plan[post.plan.enemyId] = plan.TryGetValue(post.plan.enemyId, out int have) ? have + 1 : 1;
                foreach (KeyValuePair<string, int> pair in plan) pilot.Note($"solto {pair.Key}: {pair.Value}");
                var seen = new Dictionary<string, int>();
                foreach (CastleGarrison.Post post in garrison.places)
                {
                    int times = seen.TryGetValue(post.plan.enemyId, out int already) ? already : 0;
                    if (times >= 2 || !Wanted(post.plan.enemyId)) continue;
                    seen[post.plan.enemyId] = times + 1;
                    yield return Stand(EnemyManager.GroundAt(post.plan.position + new Vector3(16f, 0f, 9f)), post.plan.position);
                    yield return Wait(2.5f);
                    Vector3 at = post.enemy != null ? post.enemy.center : post.plan.position + Vector3.up;
                    Vector3 eye = at + new Vector3(6.5f, 1.8f, 4.5f);
                    if (Physics.Linecast(at, eye, out RaycastHit wall, Layers.worldMask, QueryTriggerInteraction.Ignore)) eye = wall.point + (at - eye).normalized * 0.4f;
                    pilot.DroneShot($"solto_{post.plan.enemyId}_{times}", eye, at, 64f, 900f);
                    pilot.Note($"solto {post.plan.enemyId} em {post.plan.position:0}, fase {(post.enemy != null && post.enemy.special != null ? post.enemy.special.phase.Value : -1)}");
                }
            }
            if (Has("-bcSoltos")) yield break;
            var shown = new Dictionary<string, int>();
            for (int i = 0; i < all.Count; i++)
            {
                Enemy enemy = all[i];
                if (enemy == null || !enemy.isAlive || System.Array.IndexOf(ids, enemy.enemyId) < 0) continue;
                int times = shown.TryGetValue(enemy.enemyId, out int seen) ? seen : 0;
                if (times >= 3) continue;
                shown[enemy.enemyId] = times + 1;
                Vector3 at = enemy.center;
                yield return Stand(EnemyManager.GroundAt(at + new Vector3(9f, 0f, 6f)), at);
                yield return Wait(1.2f);
                if (enemy == null) continue;
                at = enemy.center;
                Vector3 eye = at + new Vector3(5.5f, 1.6f, 4f);
                if (Physics.Linecast(at, eye, out RaycastHit wall, Layers.worldMask, QueryTriggerInteraction.Ignore)) eye = wall.point + (at - eye).normalized * 0.4f;
                pilot.DroneShot($"mapa_{enemy.enemyId}_{times}", eye, at, 60f, 900f);
            }
        }
    }
}
