using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot71REVISAO
    {
        const float reach = 4.8f;

        static AutoPilot pilot;
        static PlayerAgent player;
        static bool running;
        static int good;
        static int bad;
        static Vector2 steer;

        internal static void Register()
        {
            pilot = null;
            player = null;
            running = false;
            good = 0;
            bad = 0;
            steer = Vector2.zero;
            Mode("revLuta", () => Whole(Solo()));
            Mode("revFotos", () => Whole(Pictures()));
            Mode("revRede", () => Whole(Game.isServer ? Hosted() : Guested()));
            AutoPilot.ShareMode("revRede");
        }

        static void Mode(string flag, System.Func<IEnumerator> script) => AutoPilot.RegisterMode(flag, (current, agent, t) =>
        {
            GameInput.simulatedMove = steer;
            if (t < 2f || running) return;
            running = true;
            pilot = current;
            player = agent;
            pilot.Once("timeout");
            current.StartCoroutine(script());
        });

        static IEnumerator Whole(IEnumerator script)
        {
            while (Game.isServer && (GroundLoot.instance == null || !GroundLoot.instance.isPopulated)) yield return null;
            AutoPilot71FOGO.Adopt(pilot, player);
            yield return script;
            steer = Vector2.zero;
            pilot.Note($"REVISAO total: {good} OK, {bad} FALHA");
            yield return new WaitForSeconds(0.5f);
            pilot.Leave();
        }

        static void Check(bool condition, string text)
        {
            if (condition) good++;
            else bad++;
            Tell((condition ? "OK " : "FALHA ") + text);
        }

        static void Tell(string text)
        {
            pilot.Note(text);
            System.IO.File.AppendAllText(System.IO.Path.Combine(pilot.shotFolder, Game.isServer ? "revisao.txt" : "revisao_cliente.txt"), text + "\n");
        }

        static WaitForSeconds Wait(float seconds) => new WaitForSeconds(seconds);

        static ushort maskItem => Game.items.IndexOf(Deadzone.maskId);

        static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);

        static void Quiet()
        {
            foreach (EnemyCamp camp in Object.FindObjectsByType<EnemyCamp>()) camp.enabled = false;
            foreach (DeadzoneHorde horde in Object.FindObjectsByType<DeadzoneHorde>()) horde.enabled = false;
            Game.enemies.roamerInterval = 100000f;
            Game.enemies.roamerFirstDelay = 100000f;
            AutoPilot71MASCARA.Calm();
        }

        static IEnumerator Solo()
        {
            player.vitals.godMode = true;
            Quiet();
            yield return Exits();
            yield return Riding();
            yield return Quench();
            yield return Bushes();
            yield return Stones();
            yield return Skull();
            yield return Refunds();
            yield return Arenas();
        }

        static IEnumerator Exits()
        {
            player.inventory.ServerClear();
            yield return AutoPilot71MASCARA.Wear(player, 0.5f);
            player.inventory.ServerAdd(GasMask.Used(maskItem, 1f));
            player.inventory.ServerAdd(GasMask.Used(maskItem, 1f));
            yield return Wait(0.3f);
            int cells = 0;
            foreach (InventoryModel.Grid page in player.inventory.model.pages) foreach (GridItem item in page.items) if (item.stack.item == maskItem) cells += item.stack.amount == 1 ? 1 : 100;
            Check(cells == 2, $"duas máscaras iguais ficam em dois lugares ({cells})");
            GasMask.TrySpare(player, out ItemLocation at);
            player.inventory.RequestUseRpc(at);
            yield return Wait(0.3f);
            int half = 0;
            foreach (InventoryModel.Grid page in player.inventory.model.pages) foreach (GridItem item in page.items) if (item.stack.item == maskItem && item.stack.data == 900) half++;
            Check(Mathf.Approximately(AutoPilot71MASCARA.LeftOf(player), 180f) && half == 1, $"trocar no rosto: nova com {AutoPilot71MASCARA.LeftOf(player):0} s, a usada volta para a bolsa com 90 s ({half})");
            player.inventory.ServerClear();
            yield return AutoPilot71MASCARA.Wear(player, 0.25f);
            player.inventory.RequestDropRpc(ItemLocation.AtEquip(EquipSlot.Mask), 1);
            yield return Wait(0.8f);
            WorldItem fallen = null;
            foreach (WorldItem item in WorldItem.all) if (item != null && item.stack.Value.item == maskItem) fallen = item;
            Check(fallen != null && fallen.stack.Value.data == 1350 && AutoPilot71MASCARA.LeftOf(player) < 0f, $"largada no chão com 45 s: {(fallen != null ? GasMask.Left(fallen.stack.Value) : -1f):0} s");
            if (fallen != null) fallen.RequestPickupRpc();
            yield return Wait(0.5f);
            Check(Mathf.Approximately(AutoPilot71MASCARA.LeftOf(player), 45f), $"pega de volta com {AutoPilot71MASCARA.LeftOf(player):0} s");
            var box = new InventoryModel.Grid(6, 4, Game.items);
            bool stored = player.inventory.model.Move(ItemLocation.AtEquip(EquipSlot.Mask), new ItemLocation { kind = LocationKind.Container, x = 0, y = 0 }, 1, null, box);
            Check(stored && box.TryGetAt(0, 0, out GridItem kept) && kept.stack.data == 1350, $"guardada numa caixa mantém os 45 s ({stored})");
            player.inventory.ServerClear();
            yield return AutoPilot71MASCARA.Wear(player, 0.4f);
            player.vitals.godMode = false;
            DamageSystem.Apply(player.vitals, new DamageInfo(9000f, player.transform.position, Vector3.up, DamageSource.Debug));
            yield return Wait(1f);
            float inBag = -1f;
            foreach (DeathBag bag in DeathBag.all) foreach (GridItem item in bag.EnsureGrid().items) if (item.stack.item == maskItem) inBag = GasMask.Left(item.stack);
            Check(!player.isAlive && Mathf.Abs(inBag - 72f) < 0.2f, $"quem morre deixa a máscara com {inBag:0} s na bolsa");
            Game.session.RespawnPlayer(player, false);
            yield return Wait(1f);
            player.vitals.godMode = true;
            Check(player.isAlive && !AutoPilot71MASCARA.TryMask(player, out _), "renasce sem máscara");
        }

        static IEnumerator Riding()
        {
            AutoPilot71MASCARA.FreeStand(24f, 88f, out Vector3 inside);
            player.motor.Teleport(inside, 0f);
            yield return Wait(0.8f);
            Vehicle car = VehicleSystem.instance.ServerSpawnAdmin("carro", player.transform);
            yield return Wait(1.2f);
            if (car != null) player.seat.ServerEnter(car, 0);
            yield return Wait(0.8f);
            player.inventory.ServerClear();
            yield return AutoPilot71MASCARA.Wear(player, 9f / GasMask.life);
            bool seated = player.seat != null && player.seat.isSeated;
            player.vitals.godMode = false;
            float from = AutoPilot71MASCARA.LeftOf(player);
            float began = Time.time;
            yield return Wait(5f);
            float spent = from - AutoPilot71MASCARA.LeftOf(player);
            float passed = Time.time - began;
            yield return Wait(5.5f);
            Check(seated && Mathf.Abs(spent - passed) < 1.2f && !AutoPilot71MASCARA.TryMask(player, out _), $"dentro do carro na zona: gastou {spent:0.0} s em {passed:0.0} s e quebrou no fim (sentado {seated}, dentro {Deadzone.Irradiates(player.transform.position)})");
            player.vitals.godMode = true;
            if (car != null)
            {
                player.seat.ServerLeaveTo(car.transform.position + car.transform.right * 3f + Vector3.up * 0.5f, 0f);
                yield return Wait(0.5f);
                car.NetworkObject.Despawn(true);
            }
            yield return Wait(0.5f);
        }

        static bool Lake(out Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            for (int i = 0; i < 4000; i++)
            {
                float angle = i * 2.399963f;
                float distance = terrain.islandRadius * 1.05f * Mathf.Sqrt(i / 4000f);
                spot = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                float level = terrain.WaterLevelAt(spot.x, spot.z);
                float depth = level - terrain.GetHeight(spot.x, spot.z);
                spot.y = level - 1f;
                if (depth > 2f && depth < 5f) return true;
            }
            spot = Vector3.zero;
            return false;
        }

        static IEnumerator BurnOut(System.Action<float> done, float limit)
        {
            float began = Time.time;
            while (FireSystem.instance.IsBurning(player.vitals) && Time.time - began < limit) yield return null;
            done(Time.time - began);
        }

        static IEnumerator Quench()
        {
            Vector3 field = AutoPilot71FOGO.Field(out float yaw);
            player.motor.Teleport(field, yaw);
            yield return Wait(1f);
            float dry = 0f;
            float wet = 0f;
            float swum = 0f;
            Fire.ServerIgniteTarget(player.vitals, 5f, 6f, DamageInfo.noClient);
            yield return BurnOut(seconds => dry = seconds, 12f);
            AutoPilot6CLIMA.Force(WeatherKind.Rain, 100f);
            yield return Wait(1.5f);
            bool raining = Weather.isRaining;
            Fire.ServerIgniteTarget(player.vitals, 5f, 6f, DamageInfo.noClient);
            yield return BurnOut(seconds => wet = seconds, 12f);
            AutoPilot6CLIMA.Force(WeatherKind.Clear, 0f);
            Check(!raining || wet < dry * 0.5f, $"fogo de 6 s dura {dry:0.0} s no seco e {wet:0.0} s na chuva (chovendo {raining})");
            bool lake = Lake(out Vector3 water);
            Fire.ServerIgniteTarget(player.vitals, 5f, 8f, DamageInfo.noClient);
            yield return Wait(0.5f);
            if (lake) player.motor.Teleport(water, 0f);
            yield return BurnOut(seconds => swum = seconds, 12f);
            Check(lake && swum < 1.2f, $"água apaga em {swum:0.0} s (água achada {lake})");
            player.motor.Teleport(field, yaw);
            yield return Wait(0.6f);
            player.vitals.godMode = false;
            Fire.ServerIgniteTarget(player.vitals, 5f, 9f, DamageInfo.noClient);
            yield return Wait(0.8f);
            DamageSystem.Apply(player.vitals, new DamageInfo(9000f, field, Vector3.up, DamageSource.Debug));
            yield return Wait(0.3f);
            bool gone = !FireSystem.instance.IsBurning(player.vitals);
            Game.session.RespawnPlayer(player, false);
            yield return Wait(1f);
            Check(gone && !FireSystem.instance.IsBurning(player.vitals) && (FireView.current == null || FireView.current.selfPower <= 0f), "morrer apaga o fogo e quem renasce não continua queimando");
            player.vitals.godMode = true;
        }

        static bool Hillside(float from, float to, int skip, out Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            var near = new List<Obstacle>();
            for (int i = 0; i < 6000; i++)
            {
                float angle = i * 2.399963f;
                float distance = terrain.islandRadius * 0.85f * Mathf.Sqrt((i + 40f) / 6040f);
                spot = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                float steep = Mathf.Acos(terrain.GetNormal(spot.x, spot.z).y) * Mathf.Rad2Deg;
                if (steep < from || steep > to || !terrain.IsLand(spot.x, spot.z) || Game.pois.IsInsidePoi(spot, 10f) || terrain.IsCaveFootprint(spot.x, spot.z) || Deadzone.Contains(spot, 10f)) continue;
                terrain.QueryObstacles(spot, 2f, near);
                if (near.Count > 0 || skip-- > 0) continue;
                spot.y = terrain.GetHeight(spot.x, spot.z);
                return true;
            }
            spot = Vector3.zero;
            return false;
        }

        static float Slope(Vector3 spot) => Mathf.Acos(Game.terrain.GetNormal(spot.x, spot.z).y) * Mathf.Rad2Deg;

        static IEnumerator Bushes()
        {
            GameObject prefab = Game.resources.plantedBushPrefab != null ? Game.resources.plantedBushPrefab : Game.terrain.plantedBushPrefab;
            var seed = prefab.GetComponent<PlantedBush>();
            float first = seed.firstRipenTime;
            float again = seed.regrowTime;
            seed.firstRipenTime = 1.2f;
            seed.regrowTime = 1.5f;
            float worst = float.MinValue;
            float steepest = 0f;
            int count = 0;
            bool cycled = true;
            for (int i = 0; i < 5; i++)
            {
                if (!Hillside(8f + i * 5f, 13f + i * 5f, i, out Vector3 spot)) continue;
                player.motor.Teleport(spot + Vector3.up * 0.2f, 0f);
                yield return Wait(0.3f);
                Game.resources.ServerPlantBush(spot);
                yield return Wait(1.6f);
                PlantedBush bush = null;
                foreach (PlantedBush one in Object.FindObjectsByType<PlantedBush>()) if (Flat(one.transform.position - spot).magnitude < 0.6f) bush = one;
                if (bush == null) continue;
                Vector3 place = bush.transform.position;
                bool ripe = bush.ripe.Value;
                bush.Interact(player);
                yield return Wait(0.6f);
                bool picked = !bush.ripe.Value;
                yield return Wait(1.6f);
                cycled &= ripe && picked && bush.ripe.Value && bush.transform.position == place;
                float gap = AutoPilot71NATUREZA.GapOf(Game.terrain, bush.body.TryGetComponent(out MeshFilter filter) ? filter : bush.GetComponentInChildren<MeshFilter>());
                worst = Mathf.Max(worst, gap);
                steepest = Mathf.Max(steepest, Slope(spot));
                count++;
            }
            seed.firstRipenTime = first;
            seed.regrowTime = again;
            Check(count > 0 && worst < 0.03f && cycled, $"{count} arbustos plantados em ladeira de até {steepest:0}°: maior vão {worst:0.00} m, colhe, cresce e não sai do lugar ({cycled})");
        }

        static IEnumerator Stones()
        {
            TerrainGenerator terrain = Game.terrain;
            var chosen = new List<ResourceNode>();
            var kinds = new HashSet<string>();
            foreach (ResourceNode node in terrain.resourceNodes)
            {
                if (chosen.Count >= 14) break;
                if (node == null || node.isDepleted || node.transform.parent != terrain.propsRoot || Slope(node.transform.position) < 10f || Slope(node.transform.position) > 30f) continue;
                if (kinds.Contains(node.name + "2") || !kinds.Add(node.name) && !kinds.Add(node.name + "2")) continue;
                chosen.Add(node);
            }
            int stuck = 0;
            int moved = 0;
            string names = string.Empty;
            foreach (ResourceNode node in chosen)
            {
                Vector3 place = node.transform.position;
                Quaternion turn = node.transform.rotation;
                node.SetDepleted(true);
                yield return Wait(0.2f);
                node.SetDepleted(false, true);
                if ((node.transform.position - place).sqrMagnitude > 1e-6f || Quaternion.Angle(node.transform.rotation, turn) > 0.1f) moved++;
                for (int k = 0; k < 2; k++)
                {
                    Vector3 way = Quaternion.Euler(0f, k * 180f + 40f, 0f) * Vector3.forward;
                    Vector3 stand = place - way * (node.Shape().extents.magnitude * 0.7f + 1f);
                    stand.y = terrain.GetHeight(stand.x, stand.z) + 0.1f;
                    player.motor.Teleport(stand, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                    yield return Wait(0.15f);
                    steer = Vector2.up;
                    yield return Wait(0.9f);
                    Vector3 pushed = player.transform.position;
                    float best = 0f;
                    for (int d = 0; d < 4 && best < 0.9f; d++)
                    {
                        steer = d == 0 ? Vector2.down : d == 1 ? Vector2.left : d == 2 ? Vector2.right : Vector2.up;
                        yield return Wait(0.45f);
                        best = Mathf.Max(best, Flat(player.transform.position - pushed).magnitude);
                    }
                    steer = Vector2.zero;
                    if (best >= 0.9f) continue;
                    stuck++;
                    names += " " + node.name;
                }
            }
            Check(chosen.Count > 5 && stuck == 0 && moved == 0, $"{chosen.Count} pedras e troncos afundados em ladeira: {stuck} vezes preso{names}; {moved} saíram do lugar ao sumir e voltar");
            if (chosen.Count == 0) yield break;
            int flung = 0;
            int rides = 0;
            foreach (ResourceNode node in terrain.resourceNodes)
            {
                if (rides >= 3) break;
                if (node == null || node.transform.parent != terrain.propsRoot || node.kind != ResourceKind.Stone && node.kind != ResourceKind.Metal || Slope(node.transform.position) < 5f || Slope(node.transform.position) > 18f) continue;
                Vector3 way = Vector3.forward;
                Vector3 stand = node.transform.position - way * 14f;
                if (!terrain.IsLand(stand.x, stand.z) || Slope(stand) > 14f || Physics.CheckCapsule(stand + Vector3.up * 2f, node.transform.position - way * 4f + Vector3.up * 2f, 1.2f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                player.motor.Teleport(new Vector3(stand.x, terrain.GetHeight(stand.x, stand.z) + 0.2f, stand.z), 0f);
                yield return Wait(0.4f);
                Vehicle car = VehicleSystem.instance.ServerSpawnAdmin("carro", player.transform);
                yield return Wait(1f);
                if (car == null) continue;
                Vector3 aim = Flat(node.transform.position - car.transform.position);
                car.transform.rotation = Quaternion.LookRotation(aim);
                if (car.TryGetComponent(out Rigidbody frame)) frame.rotation = car.transform.rotation;
                player.seat.ServerEnter(car, 0);
                yield return Wait(0.5f);
                rides++;
                steer = Vector2.up;
                float up = 0f;
                for (float until = Time.time + 3.5f; Time.time < until;)
                {
                    up = Mathf.Max(up, car.velocity.y);
                    yield return null;
                }
                steer = Vector2.zero;
                float depth = terrain.GetHeight(car.transform.position.x, car.transform.position.z) - car.transform.position.y;
                if (up > 9f || depth > 1.5f) flung++;
                Tell($"carro contra {node.name}: subida mais rápida {up:0.0} m/s, vida {car.health01:0.00}");
                player.seat.ServerLeaveTo(car.transform.position + car.transform.right * 3f + Vector3.up * 0.5f, 0f);
                yield return Wait(0.3f);
                if (car != null && car.IsSpawned) car.NetworkObject.Despawn(true);
                yield return Wait(0.3f);
            }
            Check(rides > 0 && flung == 0, $"{rides} batidas de carro em pedra afundada: {flung} arremessos");
        }

        sealed class Tries
        {
            public int rays;
            public int before;
            public int after;
            public int body;
            public Vector3 mean;
        }

        static bool First(Vector3 eye, Vector3 way, Enemy enemy, out RaycastHit hit)
        {
            RaycastHit[] hits = Physics.RaycastAll(eye, way, 9f, Layers.enemyMask, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            for (int i = 0; i < hits.Length; i++)
            {
                hit = hits[i];
                if (!Enemy.IsOuterFrame(hits, i, hits.Length)) return hit.collider.GetComponentInParent<Enemy>() == enemy;
            }
            hit = default;
            return false;
        }

        static IEnumerator Skull()
        {
            Vector3 field = AutoPilot71FOGO.Field(out float yaw);
            player.motor.Teleport(field, yaw);
            yield return Wait(0.8f);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            Vector3 spot = field + way * reach;
            spot.y = Game.terrain.SurfaceHeight(spot.x, spot.z) + 0.1f;
            Enemy brute = Game.enemies.ServerSpawn("mutante_brutal", spot, 1f, true);
            if (brute == null)
            {
                Check(false, "sem Colosso");
                yield break;
            }
            brute.ServerFace(-way);
            brute.leashRange = 0f;
            BoxCollider hump = brute.GetComponentInChildren<BoxCollider>(true);
            CapsuleCollider trunk = brute.GetComponentInChildren<CapsuleCollider>(true);
            var rest = new Vector3(0f, 2.12f, 0.22f);
            UndeadBody body = brute.GetComponent<UndeadBody>();
            var book = new SortedDictionary<string, Tries>();
            yield return Wait(1f);
            foreach (byte stage in new byte[] { 0, 1, 3, 2, 5, 17, 19, 18, 23, 16 })
            {
                player.motor.Teleport(field, yaw);
                brute.Relocate(spot);
                brute.FaceNow(-way);
                brute.special.ServerStage(stage);
                bool bare = body.weakSpot != null || stage >= 16 || stage == 5;
                float seconds = stage == 0 || stage == 16 ? 1f : (stage & 15) == 7 ? 0.55f : 0.72f;
                yield return Wait(0.06f);
                for (float until = Time.time + seconds; Time.time < until;)
                {
                    yield return new WaitForEndOfFrame();
                    if (brute == null || !brute.isAlive) break;
                    if ((brute.special.phase.Value & 15) != (stage & 15) && stage != 0 && stage != 16) break;
                    string key = $"{(bare ? "coração" : "cabeça")} fase {stage & 15}{(stage >= 16 ? " em fúria" : string.Empty)}";
                    if (!book.TryGetValue(key, out Tries tries)) book[key] = tries = new Tries();
                    Vector3 mark = bare ? body.weakSpot != null ? body.weakSpot.position : brute.transform.TransformPoint(brute.headCenter) : body.head.TransformPoint(body.skull);
                    Vector3 carried = hump.center;
                    Vector3 slid = trunk.center;
                    for (int side = -2; side <= 2; side++)
                    {
                        Vector3 eye = brute.transform.position + Quaternion.Euler(0f, side * 20f, 0f) * brute.transform.forward * reach + Vector3.up * 1.6f;
                        Vector3 line = (mark - eye).normalized;
                        tries.rays++;
                        tries.mean += brute.transform.InverseTransformPoint(mark);
                        Physics.SyncTransforms();
                        if (First(eye, line, brute, out RaycastHit hit) && brute.IsHeadshot(hit.point)) tries.after++;
                        else if (hit.collider is CapsuleCollider) tries.body++;
                        hump.center = rest;
                        trunk.center = new Vector3(0f, 1.3f, 0f);
                        Physics.SyncTransforms();
                        if (First(eye, line, brute, out hit) && brute.IsHeadshot(hit.point)) tries.before++;
                        hump.center = carried;
                        trunk.center = slid;
                    }
                }
            }
            foreach (KeyValuePair<string, Tries> pair in book)
            {
                Tries tries = pair.Value;
                float share = tries.after / (float)tries.rays;
                Check(share > 0.85f, $"Colosso, {pair.Key}: mirar no ponto fraco conta {share * 100f:0}% (antes {tries.before * 100f / tries.rays:0}%), tronco na frente {tries.body * 100f / tries.rays:0}%, ponto em {tries.mean / tries.rays:F2}, {tries.rays} tiros");
            }
            brute.NetworkObject.Despawn(true);
            yield return Wait(0.3f);
        }

        static string Captured()
        {
            var save = new WorldSave();
            typeof(MoleSystem).GetMethod("OnCapturing", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(MoleSystem.instance, new object[] { save });
            return save.moleState ?? string.Empty;
        }

        static IEnumerator Refunds()
        {
            MoleSystem drill = MoleSystem.instance;
            bool sent = false;
            MoleData mole = default;
            foreach (CaveLayout cave in Game.terrain.caves)
            {
                foreach (CaveChamber chamber in cave.chambers)
                {
                    if (sent || !MoleScout.Settle(chamber.center + Vector3.up, out Vector3 floor, out CaveLayout found) || MoleScout.Blocked(floor, found) != null || !MoleScout.Find(found, floor, floor, out MoleRoute route)) continue;
                    mole = drill.ServerLaunch(player.OwnerClientId, found, floor, route);
                    sent = true;
                }
            }
            if (!sent)
            {
                Tell("nenhuma caverna aceitou a Toupeira neste mapa");
                yield break;
            }
            string name = player.displayName;
            yield return Wait(2f);
            bool early = Captured().Contains(name);
            while (drill.clock - mole.time < MolePlan.warning - 0.5f) yield return null;
            bool late = Captured().Contains(name);
            while (drill.clock - mole.time < MolePlan.warning + 1f) yield return null;
            string open = Captured();
            Check(early && late && !open.Contains(name), $"Toupeira: fechar o mundo devolve o marcador antes de furar ({early}, {late}) e não devolve depois que ela entrou: '{open}'");
            float until = Time.time + 60f;
            while (drill.moles.Count > 0 && drill.clock - mole.time < MolePlan.BlastAt(drill.PathOf(mole).run) + 1f && Time.time < until) yield return null;
        }

        static int Prizes(Vector3 center)
        {
            int count = 0;
            foreach (WorldItem item in WorldItem.all) if (item != null && Flat(item.transform.position - center).magnitude < 45f) count++;
            return count;
        }

        static void Strike(Enemy enemy, PlayerAgent who, float amount) => DamageSystem.Apply(enemy, new DamageInfo(amount, enemy.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, who.OwnerClientId, 0));

        static List<Enemy> Champions()
        {
            var found = new List<Enemy>();
            foreach (Enemy enemy in Game.enemies.active) if (enemy != null && enemy.isAlive && enemy.isChampion) found.Add(enemy);
            return found;
        }

        static IEnumerator Duel(ChallengeAltar altar, PlayerAgent fighter, string title)
        {
            Vector3 stand = altar.transform.position + altar.transform.rotation * Quaternion.Euler(0f, 60f, 0f) * Vector3.forward * 12f;
            stand.y = Game.terrain.GetHeight(stand.x, stand.z) + 0.2f;
            fighter.ServerTeleport(stand, 0f);
            yield return Wait(1f);
            int before = Prizes(altar.transform.position);
            AltarSystem.instance.forcedRoll = 0.5f;
            AltarSystem.instance.ServerActivate(altar, fighter);
            yield return Wait(altar.summonTime + 0.6f);
            List<Enemy> giants = Champions();
            bool began = altar.phase == AltarState.Active && giants.Count == 3;
            int rage = 0;
            float hurt = 0f;
            void Feel(DamageInfo info) => hurt += info.attackerKind == AttackerKind.Enemy ? info.amount : 0f;
            GameEvents.localDamaged += Feel;
            fighter.vitals.godMode = false;
            for (int k = 0; k < giants.Count; k++)
            {
                float until = Time.time + 14f;
                while (giants[k] != null && giants[k].isAlive && Time.time < until)
                {
                    if (fighter.isAlive) fighter.vitals.ServerHeal(500f);
                    if (Flat(fighter.transform.position - altar.transform.position).magnitude > 26f) fighter.ServerTeleport(stand, 0f);
                    Strike(giants[k], fighter, giants[k].healthMax.Value * 0.09f);
                    yield return Wait(0.35f);
                }
                yield return Wait(0.5f);
                foreach (Enemy one in Champions()) rage = Mathf.Max(rage, one.rage);
            }
            yield return Wait(1f);
            fighter.vitals.godMode = true;
            GameEvents.localDamaged -= Feel;
            int left = 0;
            foreach (Enemy enemy in Game.enemies.active) if (enemy != null && enemy.isAlive && Flat(enemy.transform.position - altar.transform.position).magnitude < 60f) left++;
            int prize = Prizes(altar.transform.position) - before;
            int day = Game.world.day.Value;
            Check(began && altar.phase == AltarState.Cooling && altar.alive.Value == 0 && altar.readyDay.Value == day + AltarSystem.cooldownDays && prize > 0 && left == 0, $"{title} ({altar.guardianName}): começou {began}, fúria {rage}, dano sentido {hurt:0}, terminou {altar.phase}, {prize} prêmios no chão, {left} inimigos sobrando, reacende no dia {altar.readyDay.Value} (hoje {day})");
        }

        static IEnumerator Arenas()
        {
            for (int i = 0; i < ChallengeAltar.all.Count; i++)
            {
                yield return Duel(ChallengeAltar.all[i], player, "altar " + i);
                AutoPilot71MASCARA.Calm();
                if (!player.isAlive) Game.session.RespawnPlayer(player, false);
                yield return Wait(0.5f);
            }
        }
    }
}
