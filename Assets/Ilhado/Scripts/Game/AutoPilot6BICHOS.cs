using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot6BICHOS
    {
        static readonly string[][] byMap =
        {
            new[] { "gosma", "pulga", "brutamonte", "pirata", "principe_gosma", "muda_ancia" },
            new[] { "gosma_gelo", "lobo", "yeti_jovem", "cacador" },
            new[] { "escorpiao", "lagarto", "mumia", "bandido", "torreta_mecha" }
        };
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("bichosFotos", (pilot, player, t) => Begin(pilot, t, () => Gallery(pilot, player)));
            AutoPilot.RegisterMode("bichosCaca", (pilot, player, t) => Begin(pilot, t, () => Hunt(pilot, player)));
            AutoPilot.RegisterMode("bichosEfeitos", (pilot, player, t) => Begin(pilot, t, () => Effects(pilot, player)));
        }

        static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (t > 1f && pilot.Once("bichosStart")) pilot.StartCoroutine(routine());
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static string[] Chosen()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, "-bichos");
            if (at >= 0 && at + 1 < args.Length) return args[at + 1].Split(',');
            return byMap[Mathf.Clamp(Game.world.mapIndex.Value, 0, 2)];
        }

        public static Vector3 Ground(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        public static Vector3 FlatSpot(float clear)
        {
            Vector3 best = Game.localPlayer.transform.position;
            float bestScore = float.MaxValue;
            var random = new System.Random(77);
            for (int i = 0; i < 9000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float reach = Mathf.Sqrt((float)random.NextDouble()) * Game.terrain.islandRadius * 0.8f;
                Vector3 spot = Ground(new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach));
                if (spot.y < Game.terrain.seaLevel + 1.5f || Game.terrain.IsCaveFootprint(spot.x, spot.z)) continue;
                if (Game.pois != null && Game.pois.IsInsidePoi(spot, 20f)) continue;
                float score = Game.terrain.ForestAt(spot.x, spot.z) * 8f;
                for (int k = 0; k < 16 && score < bestScore; k++)
                {
                    Vector3 around = Ground(spot + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * (k < 8 ? clear * 0.5f : clear));
                    score += Mathf.Abs(around.y - spot.y) + (around.y < Game.terrain.seaLevel + 0.4f ? 20f : 0f);
                }
                if (score >= bestScore) continue;
                if (Physics.CheckSphere(spot + Vector3.up * (clear * 0.6f + 0.8f), clear * 0.6f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                bestScore = score;
                best = spot;
            }
            return best;
        }

        public static void SetClock(bool night, float phase)
        {
            WorldState world = Game.world;
            world.day.Value = 1;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        public static float FlatGap(Vector3 a, Vector3 b) => Vector3.ProjectOnPlane(a - b, Vector3.up).magnitude;

        public static void Quiet()
        {
            foreach (EnemyCamp camp in Object.FindObjectsByType<EnemyCamp>()) camp.count = 0;
            Game.enemies.roamerInterval = 100000f;
            Game.enemies.roamerFirstDelay = 100000f;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                if (i < all.Count && all[i] != null && all[i].IsSpawned) all[i].NetworkObject.Despawn(true);
            }
        }

        public static Enemy Spawn(string id, Vector3 spot, float yaw)
        {
            Enemy enemy = null;
            foreach (NetworkPrefab entry in NetworkManager.Singleton.NetworkConfig.Prefabs.Prefabs)
            {
                if (entry.Prefab == null || !entry.Prefab.TryGetComponent(out Enemy candidate) || candidate.enemyId != id) continue;
                enemy = Object.Instantiate(entry.Prefab, Ground(spot), Quaternion.Euler(0f, yaw, 0f)).GetComponent<Enemy>();
                enemy.ServerPrepare(1f, Ground(spot));
                enemy.NetworkObject.Spawn(true);
                break;
            }
            return enemy;
        }

        public static Enemy Statue(string id, Vector3 spot, float yaw)
        {
            Enemy enemy = Spawn(id, spot, yaw);
            if (enemy == null) return null;
            enemy.transform.SetPositionAndRotation(Ground(spot), Quaternion.Euler(0f, yaw, 0f));
            enemy.enabled = false;
            return enemy;
        }

        static EnemyAnimator PrefabLook(string id)
        {
            foreach (NetworkPrefab entry in NetworkManager.Singleton.NetworkConfig.Prefabs.Prefabs)
            {
                if (entry.Prefab != null && entry.Prefab.TryGetComponent(out Enemy candidate) && candidate.enemyId == id) return entry.Prefab.GetComponent<EnemyAnimator>();
            }
            return null;
        }

        static int Costumes(string id)
        {
            EnemyAnimator look = PrefabLook(id);
            return look != null ? look.costumes.Length : 0;
        }

        static bool Wears(Enemy enemy, int costume)
        {
            EnemyAnimator look = enemy.GetComponent<EnemyAnimator>();
            return look.model != null && look.model.gear.Length > 0 && look.model.gear[0] == look.costumes[costume].gear[0];
        }

        public static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++) yield return null;
        }

        static Vector3 Turn(float yaw) => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

        static void Snap(
            AutoPilot pilot,
            string name,
            Enemy enemy,
            float size,
            float yaw,
            float height,
            float distance)
        {
            Vector3 middle = enemy.transform.position + Vector3.up * (size * 0.46f);
            Vector3 from = middle + Turn(enemy.transform.eulerAngles.y + yaw) * (size * distance) + Vector3.up * (size * height);
            from.y = Mathf.Max(from.y, Ground(from).y + 0.25f);
            pilot.DroneShot(name, from, middle, 40f, 900f);
        }

        static float SizeOf(Enemy enemy)
        {
            Bounds bounds = default;
            bool any = false;
            foreach (Renderer part in enemy.GetComponentsInChildren<Renderer>())
            {
                if (!part.enabled || part is ParticleSystemRenderer) continue;
                Bounds box = part is SkinnedMeshRenderer skin && skin.sharedMesh != null ? new Bounds(enemy.transform.position + skin.sharedMesh.bounds.center, skin.sharedMesh.bounds.size) : part.bounds;
                if (any) bounds.Encapsulate(box);
                else bounds = box;
                any = true;
            }
            return Mathf.Clamp(Mathf.Max(bounds.size.y, Mathf.Max(bounds.size.x, bounds.size.z) * 0.72f), 0.8f, 6f);
        }

        static IEnumerator Gallery(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Quiet();
            SetClock(false, 0.36f);
            Vector3 flat = FlatSpot(11f);
            player.ServerTeleport(flat + new Vector3(0f, 0.1f, -22f), 0f);
            yield return new WaitForSeconds(3f);
            Quiet();
            string[] chosen = Chosen();
            Time.captureDeltaTime = 1f / 30f;
            var queue = new List<(string id, int costume)>();
            foreach (string id in chosen)
            {
                int count = Costumes(id);
                for (int i = 0; i < Mathf.Max(1, count); i++) queue.Add((id, count > 1 ? i : -1));
            }
            foreach ((string kind, int costume) in queue)
            {
                Enemy enemy = Statue(kind, flat, 180f);
                for (int attempt = 0; attempt < 40 && enemy != null && costume >= 0 && !Wears(enemy, costume); attempt++)
                {
                    enemy.NetworkObject.Despawn(true);
                    enemy = Statue(kind, flat, 180f);
                }
                if (enemy == null)
                {
                    Check(pilot, false, kind + " não foi criado");
                    continue;
                }
                string id = costume >= 0 ? kind + costume : kind;
                yield return Frames(enemy.GetComponent<EnemyAnimator>().model != null ? 45 : 20);
                float size = SizeOf(enemy);
                Report(pilot, enemy);
                Snap(pilot, id + "_1frente", enemy, size, 32f, 0.28f, 2.1f);
                Snap(pilot, id + "_2lado", enemy, size, 90f, 0.12f, 2.1f);
                Snap(pilot, id + "_3tras", enemy, size, 212f, 0.5f, 2.1f);
                Snap(pilot, id + "_4rosto", enemy, size, 6f, 0.1f, 1.25f);
                yield return Walk(pilot, enemy, id, size, flat);
                enemy.transform.SetPositionAndRotation(flat, Quaternion.Euler(0f, 180f, 0f));
                yield return Frames(14);
                enemy.animState.Value = (byte)EnemyAnim.Windup;
                yield return Frames(Mathf.Max(3, Mathf.RoundToInt(enemy.attackWindup * 28f)));
                Snap(pilot, id + "_6arma", enemy, size, 50f, 0.2f, 2.1f);
                enemy.animState.Value = (byte)EnemyAnim.Attack;
                yield return Frames(3);
                Snap(pilot, id + "_7golpe", enemy, size, 50f, 0.2f, 2.1f);
                enemy.animState.Value = (byte)EnemyAnim.Idle;
                yield return Frames(12);
                enemy.animState.Value = (byte)EnemyAnim.Dead;
                yield return Frames(17);
                Snap(pilot, id + "_8morto", enemy, size, 50f, 0.45f, 2.1f);
                enemy.NetworkObject.Despawn(true);
                yield return null;
            }
            yield return Group(pilot, chosen, flat);
            Time.captureDeltaTime = 0f;
            pilot.Note($"resultado bichosFotos: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static void Report(AutoPilot pilot, Enemy enemy)
        {
            int triangles = 0;
            int parts = 0;
            foreach (Renderer part in enemy.GetComponentsInChildren<Renderer>(true))
            {
                Mesh mesh = part is SkinnedMeshRenderer skin ? skin.sharedMesh : part.TryGetComponent(out MeshFilter filter) ? filter.sharedMesh : null;
                if (mesh == null) continue;
                triangles += (int)mesh.GetIndexCount(0) / 3;
                parts++;
            }
            Check(pilot, parts > 0 && parts <= 10, $"{enemy.enemyId}: {triangles} triângulos em {parts} peças, vida {enemy.maxHealth:0}, dano {enemy.damage:0}, velocidade {enemy.moveSpeed}");
        }

        static IEnumerator Walk(AutoPilot pilot, Enemy enemy, string id, float size, Vector3 flat)
        {
            if (enemy.moveSpeed <= 0f) yield break;
            Vector3 heading = Vector3.right;
            Vector3 spot = flat - heading * Mathf.Min(5f, enemy.moveSpeed * 0.8f);
            enemy.transform.SetPositionAndRotation(Ground(spot), Quaternion.LookRotation(heading));
            yield return Frames(4);
            EnemyRig rig = enemy.GetComponent<EnemyRig>();
            int legs = rig != null ? rig.legs.Length : 0;
            var last = new Vector3[legs];
            float slid = 0f;
            float walked = 0f;
            for (int frame = 0; frame < 34; frame++)
            {
                spot += heading * (enemy.moveSpeed / 30f);
                enemy.transform.position = Ground(spot);
                yield return null;
                for (int i = 0; i < legs; i++)
                {
                    Vector3 sole = Sole(rig.legs[i]);
                    bool planted = frame > 12 && sole.y - Ground(sole).y < 0.03f && last[i].y - Ground(last[i]).y < 0.03f;
                    if (planted)
                    {
                        slid += Vector3.ProjectOnPlane(sole - last[i], Vector3.up).magnitude;
                        walked += enemy.moveSpeed / 30f;
                    }
                    last[i] = sole;
                }
                if (frame >= 22 && (frame - 22) % 3 == 0) Snap(pilot, id + "_5anda" + (frame - 22) / 3, enemy, size, 78f, 0.12f, 2.1f);
            }
            if (legs > 0) Check(pilot, walked > 0f && slid / walked < 0.25f, $"{id}: pata no chão escorrega {(walked > 0f ? slid / walked * 100f : 0f):0}% do que o corpo anda");
        }

        static Vector3 Sole(EnemyRig.Leg leg) => leg.foot != null ? leg.foot.TransformPoint(leg.sole - leg.footRest) : leg.knee.TransformPoint(leg.footRest - leg.kneeRest);

        static IEnumerator Group(AutoPilot pilot, string[] chosen, Vector3 flat)
        {
            var line = new List<Enemy>();
            float x = -(chosen.Length - 1) * 1.3f;
            for (int i = 0; i < chosen.Length; i++) line.Add(Statue(chosen[i], flat + new Vector3(x + i * 2.6f, 0f, i % 2 * 1.4f), 180f + (x + i * 2.6f) * 3f));
            yield return Frames(45);
            Vector3 eye = flat + new Vector3(0f, 1.8f, -9.5f);
            eye.y = Ground(eye).y + 1.8f;
            pilot.DroneShot("z_grupo_dia", eye, flat + Vector3.up * 0.9f, 60f, 900f);
            Time.captureDeltaTime = 0f;
            SetClock(true, 0.4f);
            yield return new WaitForSeconds(2.5f);
            pilot.DroneShot("z_grupo_noite", eye, flat + Vector3.up * 0.9f, 60f, 900f);
            foreach (Enemy enemy in line) if (enemy != null) enemy.NetworkObject.Despawn(true);
        }

        static void Puff(GameObject prefab, Enemy enemy, Vector3 local, float scale)
        {
            if (prefab != null) Vfx.Spawn(prefab, enemy.transform.TransformPoint(local), enemy.transform.rotation, scale);
        }

        static IEnumerator Effects(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Quiet();
            SetClock(false, 0.36f);
            Vector3 flat = FlatSpot(11f);
            player.ServerTeleport(flat + new Vector3(0f, 0.1f, -22f), 0f);
            yield return new WaitForSeconds(3f);
            Quiet();
            Time.captureDeltaTime = 1f / 30f;
            foreach (string id in Chosen())
            {
                Enemy enemy = Statue(id, flat, 180f);
                if (enemy == null)
                {
                    Check(pilot, false, id + " não foi criado");
                    continue;
                }
                EnemyAnimator look = enemy.GetComponent<EnemyAnimator>();
                yield return Frames(look.model != null ? 40 : 12);
                float size = SizeOf(enemy);
                Puff(look.stepVfxPrefab, enemy, Vector3.zero, look.vfxScale);
                Puff(look.poisonVfxPrefab, enemy, new Vector3(0.3f, enemy.height * 0.6f, 0.4f), 1f);
                yield return Frames(6);
                Snap(pilot, id + "_a_passo", enemy, size, 40f, 0.2f, 2.2f);
                yield return Frames(20);
                if (enemy.isRanged && look.aimVfxPrefab != null)
                {
                    Vfx.Spawn(look.aimVfxPrefab, enemy.transform.TransformPoint(enemy.muzzleOffset), enemy.transform.rotation, 1f, enemy.transform);
                    yield return Frames(4);
                    Snap(pilot, id + "_b_mira", enemy, size, 12f, 0.1f, 2.2f);
                    yield return Frames(14);
                }
                enemy.enabled = true;
                enemy.ServerKill();
                yield return Frames(3);
                Snap(pilot, id + "_c_morte0", enemy, size, 40f, 0.25f, 2.4f);
                yield return Frames(7);
                Snap(pilot, id + "_c_morte1", enemy, size, 40f, 0.25f, 2.4f);
                yield return Frames(30);
                if (enemy != null && enemy.IsSpawned) enemy.NetworkObject.Despawn(true);
                yield return Frames(2);
            }
            Enemy giant = Game.enemies.ServerSpawnChampion(Chosen()[0], flat, player);
            if (giant != null)
            {
                giant.enabled = false;
                yield return Frames(50);
                Snap(pilot, "z_gigante", giant, SizeOf(giant), 35f, 0.2f, 2f);
                giant.enabled = true;
                giant.ServerKill();
                yield return Frames(5);
                Snap(pilot, "z_gigante_morte", giant, 4f, 35f, 0.2f, 2.2f);
                yield return Frames(20);
            }
            Time.captureDeltaTime = 0f;
            SetClock(true, 0.4f);
            for (int i = 0; i < 3; i++)
            {
                yield return new WaitForSeconds(3f);
                Vector3 eye = player.transform.position + Vector3.up * 1.7f;
                pilot.DroneShot("z_noite" + i, eye, eye + Turn(i * 110f) * 10f + Vector3.down * 0.6f, 70f, 900f);
            }
            pilot.Note($"resultado bichosEfeitos: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static bool HeadShot(Enemy enemy, float yaw)
        {
            Vector3 head = enemy.headRadius > 0f ? enemy.transform.TransformPoint(enemy.headCenter) : enemy.transform.position + Vector3.up * enemy.height * Mathf.Lerp(enemy.headFraction, 1f, 0.3f);
            Vector3 from = Quaternion.Euler(0f, yaw, 0f) * enemy.transform.forward;
            return Physics.Raycast(head + from * 5f, -from, out RaycastHit found, 8f, Layers.enemyMask, QueryTriggerInteraction.Collide) && found.collider.GetComponentInParent<Enemy>() == enemy && enemy.IsHeadshot(found.point);
        }

        static IEnumerator Hunt(AutoPilot pilot, PlayerAgent player)
        {
            GameSettings.thirdPerson = false;
            Quiet();
            SetClock(false, 0.36f);
            Vector3 flat = FlatSpot(14f);
            player.motor.Teleport(flat + Vector3.up * 0.06f, 0f);
            yield return new WaitForSeconds(6.5f);
            Quiet();
            foreach (string id in Chosen())
            {
                player.vitals.ServerHeal(1000f);
                player.vitals.ApplyPoison(0.0001f, 0.01f);
                player.motor.Teleport(flat + Vector3.up * 0.06f, 0f);
                yield return new WaitForSeconds(0.3f);
                Enemy enemy = Spawn(id, flat + Vector3.forward * 9f, 180f);
                if (enemy == null) continue;
                enemy.ServerAlert(player);
                float before = player.vitals.health.Value;
                float start = Time.time;
                float nearest = 100f;
                bool struck = false;
                bool pictured = false;
                while (Time.time < start + 9f && enemy != null && enemy.isAlive && !struck)
                {
                    float gap = Vector3.Distance(enemy.transform.position, player.transform.position);
                    nearest = Mathf.Min(nearest, gap);
                    if (!pictured && gap < 4.5f && enemy.animState.Value != (byte)EnemyAnim.Windup)
                    {
                        pictured = true;
                        Snap(pilot, id + "_9caca", enemy, SizeOf(enemy), 40f, 0.25f, 2.2f);
                    }
                    if (player.vitals.health.Value < before - 0.5f)
                    {
                        struck = true;
                        Snap(pilot, id + "_9acerto", enemy, SizeOf(enemy), 60f, 0.25f, 2.4f);
                    }
                    yield return null;
                }
                Check(pilot, struck, $"{id}: chegou a {nearest:0.0} m e acertou em {Time.time - start:0.0} s, dano {before - player.vitals.health.Value:0}");
                if (enemy != null && enemy.isAlive)
                {
                    float full = enemy.health.Value;
                    var body = new DamageInfo(1f, enemy.center, Vector3.forward, DamageSource.Bullet, false).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0);
                    DamageSystem.Apply(enemy, body);
                    Check(pilot, enemy.health.Value < full, id + ": sente o tiro");
                    Physics.SyncTransforms();
                    int struckHeads = 0;
                    for (int side = 0; side < 4; side++) if (HeadShot(enemy, side * 90f)) struckHeads++;
                    int sides = id == "torreta_mecha" || id == "muda_ancia" ? 1 : 3;
                    Check(pilot, HeadShot(enemy, 0f) && struckHeads >= sides, $"{id}: tiro na cabeça vale de frente e em {struckHeads} de 4 lados");
                }
                if (enemy != null && enemy.IsSpawned) enemy.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(id == "escorpiao" ? 5f : 0.4f);
            }
            pilot.Note($"resultado bichosCaca: {passed} OK, {failed} falhas");
            pilot.Leave();
        }
    }
}
