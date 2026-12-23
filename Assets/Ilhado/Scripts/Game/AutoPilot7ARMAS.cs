using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(1000)]
    public class ArmasNetClient : MonoBehaviour
    {
        void Start() => StartCoroutine(AutoPilot5W.ArmasClientScript());

        void Update() => AutoPilot5W.TickClient();
    }

    public static partial class AutoPilot5W
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterArmas()
        {
            AutoPilot.RegisterMode("a7Trilho", (pilot, player, t) => Drive(pilot, player, t, RailProof));
            AutoPilot.RegisterMode("a7Chumbo", (pilot, player, t) => Drive(pilot, player, t, PelletProof));
            AutoPilot.RegisterMode("a7Besta", (pilot, player, t) => Drive(pilot, player, t, BowProof));
            AutoPilot.RegisterMode("a7Prova", (pilot, player, t) => Drive(pilot, player, t, ArmasReview));
            AutoPilot.RegisterMode("a7Rede", (pilot, player, t) => Drive(pilot, player, t, ArmasNetTest));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-a7Rede") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var holder = new GameObject("ArmasNetClient");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<ArmasNetClient>();
        }

        static StructurePiece Rival(string id, Vector3 position, PlayerAgent player, float health = 0f)
        {
            StructurePiece wall = Wall(id, position, player);
            if (wall == null) return null;
            wall.ownerName.Value = "Rival";
            wall.groupId.Value = 0;
            if (health > 0f) wall.health.Value = health;
            return wall;
        }

        static GameObject Block(Vector3 center, Vector3 size, Color color)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = "BlocoDeTeste";
            block.layer = Layers.structure;
            block.transform.position = center;
            block.transform.localScale = size;
            WeaponDummy.Paint(block, color);
            return block;
        }

        static void Rail(PlayerAgent player, Vector3 origin, Vector3 direction)
        {
            ushort index = Game.items.IndexOf("railgun");
            Physics.SyncTransforms();
            ProjectileSpec spec = WeaponController.BuildSpec(Game.items.Get(index).weapon, index, null, origin, direction, player.OwnerClientId);
            Game.projectiles.SpawnServer(spec);
            Game.projectiles.SpawnVisual(spec);
        }

        static void Near(float value, float wanted, float slack, string text) => Expect(Mathf.Abs(value - wanted) <= slack, $"{text}: {value:0.0} (esperado {wanted:0.0})");

        static IEnumerator RailProof(AutoPilot pilot, PlayerAgent player)
        {
            Game.world.pvp.Value = true;
            Vector3 feet = BuildRange(player, 120f);
            Listen(player);
            var gray = new Color(0.55f, 0.56f, 0.58f, 1f);
            Block(feet + new Vector3(0f, 1.5f, 7.5f), new Vector3(3f, 3f, 3f), gray);
            Block(feet + new Vector3(0f, 1.5f, 13f), new Vector3(3f, 3f, 2f), gray);
            Block(feet + new Vector3(0f, 1.5f, 14f), new Vector3(3f, 3f, 2f), gray);
            AimPlate before = Target(feet, 0f, 4f);
            AimPlate middle = Target(feet, 0f, 11f);
            AimPlate after = Target(feet, 0f, 17f);
            var walls = new List<StructurePiece>();
            string[] ids = { "parede_madeira", "parede_pedra", "parede_metal" };
            for (int i = 0; i < ids.Length; i++) walls.Add(Rival(ids[i], feet + new Vector3(0f, 0f, 20f + i * 3f), player));
            AimPlate last = Target(feet, 0f, 40f);
            yield return new WaitForSeconds(0.6f);
            var health = new float[3];
            for (int i = 0; i < 3; i++) health[i] = walls[i].health.Value;
            yield return Equip(player, "railgun", "mod_bala_explosiva");
            wantAim = true;
            yield return Face(player, last.transform.position, 0.8f);
            yield return Hold(1.2f);
            yield return new WaitForSeconds(0.5f);
            wantAim = false;
            float damage = before.amount > 0f ? 160f : 0f;
            Expect(before.hits > 0 && middle.hits > 0 && after.hits > 0 && last.hits > 0, $"railgun acertou atras de tudo: {before.hits}/{middle.hits}/{after.hits}/{last.hits}");
            for (int i = 0; i < 3; i++) Near(walls[i].health.Value, health[i], 0.01f, "vida da " + ids[i] + " com railgun e bala explosiva");
            before.Clear();
            middle.Clear();
            after.Clear();
            last.Clear();
            Rail(player, feet + new Vector3(0f, 1.2f, 0f), Vector3.forward);
            Near(before.amount, damage, 0.5f, "antes da parede");
            Near(middle.amount, damage * 0.8f, 0.5f, "depois de 3 m solidos");
            Near(after.amount, damage * 0.64f, 0.5f, "depois de 6 m, com blocos sobrepostos contados uma vez");
            float meters = 3f * Mathf.Log(last.amount / damage) / Mathf.Log(0.8f);
            Expect(last.amount < after.amount && meters > 6.2f && meters < 7.6f, $"depois das tres paredes: {last.amount:0.0}, {meters - 6f:0.00} m de paredes");
            for (int i = 0; i < 3; i++) Near(walls[i].health.Value, health[i], 0.01f, "vida da " + ids[i]);
            pilot.DroneShot("trilho_frente", feet + new Vector3(4.5f, 3f, 15f), feet + new Vector3(0f, 1.2f, 22f), 60f, 300f);
            pilot.DroneShot("trilho_costas", feet + new Vector3(4f, 2.6f, 32f), feet + new Vector3(0f, 1.2f, 24f), 55f, 300f);
            yield return new WaitForSeconds(0.3f);
            RailDoor(player);
            yield return RailHill(pilot, player);
            yield return RailVehicleProof(pilot, player);
        }

        static void RailDoor(PlayerAgent player)
        {
            for (int i = 0; i < 400; i++)
            {
                WorldDoor door = Game.pois.DoorAt(i);
                if (door == null) break;
                if (door.doorway.military) continue;
                BoxCollider box = door.Box(0);
                Vector3 size = Vector3.Scale(box.size, box.transform.lossyScale);
                Vector3 way = Mathf.Abs(size.x) < Mathf.Abs(size.z) ? box.transform.right : box.transform.forward;
                Vector3 middle = box.bounds.center;
                AimPlate plate = AimPlate.Create("Alvo", middle + way * 1.2f, Vector3.one * 0.4f, Color.red);
                float full = WorldDoors.instance.Health(i);
                Rail(player, middle - way * 1.2f, way);
                Near(WorldDoors.instance.Health(i), full, 0.01f, "vida da porta do mundo");
                Expect(plate.hits == 1 && plate.amount > 150f, $"alvo atras da porta levou {plate.amount:0.0}");
                Object.Destroy(plate.gameObject);
                return;
            }
            Expect(false, "nenhuma porta civil no mapa");
        }

        static IEnumerator RailHill(AutoPilot pilot, PlayerAgent player)
        {
            TerrainGenerator terrain = Game.terrain;
            for (int i = 0; i < 20000; i++)
            {
                float angle = i * 2.39996f;
                float distance = 40f + i % 500;
                var from = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                Vector3 way = Quaternion.Euler(0f, i * 73f % 360f, 0f) * Vector3.forward;
                from.y = terrain.GetHeight(from.x, from.z) + 1.4f;
                if (from.y < terrain.seaLevel + 3f) continue;
                float inside = 0f;
                float leave = 0f;
                int crossings = 0;
                bool buried = false;
                for (float d = 0f; d < 70f; d += 0.1f)
                {
                    Vector3 at = from + way * d;
                    bool under = terrain.GetHeight(at.x, at.z) > at.y;
                    if (under) inside += 0.1f;
                    if (buried && !under) leave = d;
                    if (under != buried) crossings++;
                    buried = under;
                }
                Vector3 end = from + way * (leave + 2f);
                if (crossings != 2 || buried || inside < 6f || inside > 20f || terrain.IsCaveFootprint(from.x, from.z) || terrain.IsCaveFootprint(end.x, end.z)) continue;
                player.motor.Teleport(from - Vector3.up * 1.3f, Quaternion.LookRotation(way).eulerAngles.y);
                yield return new WaitForSeconds(1.5f);
                AimPlate plate = AimPlate.Create("Alvo", end, Vector3.one * 0.6f, Color.red);
                Rail(player, from + way * 0.4f, way);
                float meters = plate.amount > 0f ? 3f * Mathf.Log(plate.amount / 160f) / Mathf.Log(0.8f) : -1f;
                Expect(plate.hits == 1 && meters > inside - 0.8f && meters < inside + 6f, $"morro com {inside:0.0} m de terra: alvo levou {plate.amount:0.0}, {meters:0.0} m contados com o que ha no caminho");
                pilot.DroneShot("trilho_morro", end + way * 7f + Vector3.up * 2f, end - way * 3f, 60f, 400f);
                yield return new WaitForSeconds(0.4f);
                Object.Destroy(plate.gameObject);
                yield break;
            }
            Expect(false, "nenhum morro para atravessar");
        }

        static IEnumerator RailVehicleProof(AutoPilot pilot, PlayerAgent player)
        {
            yield return Stage(player);
            Vehicle car = VehicleSystem.instance.ServerSpawnAdmin(VehicleSystem.instance.prefabs[0].kind, player.transform);
            if (car == null)
            {
                Expect(false, "sem veiculo");
                yield break;
            }
            yield return new WaitForSeconds(2f);
            float full = car.health.Value;
            Vector3 middle = car.transform.position + Vector3.up * 1.35f;
            Vector3 way = Vector3.ProjectOnPlane(middle - player.transform.position, Vector3.up).normalized;
            AimPlate plate = AimPlate.Create("Alvo", middle + way * 3.4f, Vector3.one * 0.5f, Color.red);
            Rail(player, middle - way * 3.4f, way);
            Expect(car.health.Value < full && plate.hits == 1 && plate.amount < 159f, $"veiculo perdeu {full - car.health.Value:0.0} e o alvo atras levou {plate.amount:0.0}");
            pilot.DroneShot("trilho_carro", middle + way * 5f + Vector3.up * 1.8f, middle, 60f, 300f);
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator ArmasReview(AutoPilot pilot, PlayerAgent player)
        {
            Game.world.pvp.Value = true;
            Vector3 feet = BuildRange(player, 60f);
            Listen(player);
            yield return new WaitForSeconds(0.6f);
            yield return BurnProof(player, feet);
            yield return BoltDoorProof(pilot, player, feet);
            yield return Stage(player);
            yield return RailTree(pilot, player);
            yield return RailCave(pilot, player);
            yield return Stage(player);
            SetClock(false, 0.5f);
            yield return HeldShots(pilot, player, "dia");
            SetClock(true, 0.5f);
            yield return new WaitForSeconds(1f);
            yield return HeldShots(pilot, player, "noite");
        }

        static IEnumerator BurnProof(PlayerAgent player, Vector3 feet)
        {
            float plain = 0f;
            foreach (int extra in new[] { 0, 1, 2 })
            {
                const float full = 5000f;
                var row = new List<StructurePiece>();
                for (int i = -2; i <= 2; i++) row.Add(Rival("parede_madeira", feet + new Vector3(i * 3f, 0f, 38f), player, full));
                var mods = new List<string> { "mod_bala_fogo" };
                for (int i = 0; i < extra; i++) mods.Add("mod_chumbo_grosso");
                yield return Equip(player, "pistola", mods.ToArray());
                yield return Face(player, row[2].center, 0.6f);
                foreach (StructurePiece wall in row) wall.health.Value = full;
                yield return Trigger(player);
                yield return new WaitForSeconds(6f);
                float loss = 0f;
                int burnt = 0;
                foreach (StructurePiece wall in row)
                {
                    float lost = full - wall.health.Value;
                    loss += lost;
                    if (lost > 3f) burnt++;
                    wall.NetworkObject.Despawn(true);
                }
                if (extra == 0) plain = loss;
                Expect(loss > 0f && loss <= plain * 1.05f + 0.1f, $"bala incendiaria com {player.stats.GetInt(StatId.ExtraPellets)} projeteis a mais: fileira de paredes perdeu {loss:0.0} (sem mods {plain:0.0}), {burnt} queimadas");
                yield return new WaitForSeconds(0.3f);
            }
        }

        static IEnumerator BoltDoorProof(AutoPilot pilot, PlayerAgent player, Vector3 feet)
        {
            var root = new GameObject("PortaDeTeste");
            root.transform.position = feet + new Vector3(0f, 1.6f, 8f);
            GameObject leaf = Block(root.transform.position, new Vector3(2f, 3f, 0.2f), new Color(0.5f, 0.36f, 0.22f, 1f));
            leaf.transform.SetParent(root.transform, true);
            yield return Equip(player, "besta");
            yield return Face(player, leaf.transform.position, 0.6f);
            yield return Trigger(player);
            yield return new WaitForSeconds(0.6f);
            StuckBolt bolt = Object.FindAnyObjectByType<StuckBolt>();
            bool stuck = bolt != null && bolt.transform.IsChildOf(root.transform);
            Expect(stuck || !CombatLibrary.canRender, "virote acompanha peca esticada que se mexe");
            root.transform.rotation = Quaternion.Euler(0f, 55f, 0f);
            pilot.DroneShot("virote_porta", root.transform.position + new Vector3(-1.6f, 0.5f, -2.6f), root.transform.position, 50f, 200f);
            yield return new WaitForSeconds(0.4f);
            Object.Destroy(root);
        }

        static IEnumerator RailTree(AutoPilot pilot, PlayerAgent player)
        {
            foreach (Collider collider in Physics.OverlapSphere(player.transform.position, 90f, Layers.shootMask, QueryTriggerInteraction.Ignore))
            {
                ResourceNode node = collider.GetComponentInParent<ResourceNode>();
                if (node == null || node.kind != ResourceKind.Wood) continue;
                Vector3 trunk = node.transform.position + Vector3.up * 1.2f;
                foreach (Vector3 way in new[] { Vector3.forward, Vector3.right, Vector3.back, Vector3.left })
                {
                    if (!Physics.Raycast(trunk - way * 5f, way, out RaycastHit hit, 5f, Layers.shootMask, QueryTriggerInteraction.Ignore) || hit.collider.GetComponentInParent<ResourceNode>() != node || Physics.CheckSphere(trunk + way * 3f, 0.5f, Layers.shootMask, QueryTriggerInteraction.Ignore)) continue;
                    AimPlate plate = AimPlate.Create("Alvo", trunk + way * 3f, Vector3.one * 0.6f, Color.red);
                    Rail(player, trunk - way * 5f, way);
                    float meters = plate.amount > 0f ? 3f * Mathf.Log(plate.amount / 160f) / Mathf.Log(0.8f) : -1f;
                    Expect(plate.hits == 1 && meters > 0.05f && meters < 4f, $"atras da arvore o alvo levou {plate.amount:0.0} ({meters:0.00} m de tronco)");
                    pilot.DroneShot("trilho_arvore", trunk - way * 3f + Vector3.Cross(way, Vector3.up) * 3f + Vector3.up, trunk, 60f, 300f);
                    yield return new WaitForSeconds(0.4f);
                    Object.Destroy(plate.gameObject);
                    yield break;
                }
            }
            Expect(false, "nenhuma arvore livre por perto");
        }

        static IEnumerator RailCave(AutoPilot pilot, PlayerAgent player)
        {
            TerrainGenerator terrain = Game.terrain;
            foreach (CaveLayout cave in terrain.caves)
            {
                foreach (CaveMouth mouth in cave.mouths)
                {
                    for (float depth = 14f; depth < 60f; depth += 2f)
                    {
                        Vector3 spot = mouth.position - new Vector3(mouth.outward.x, 0f, mouth.outward.y) * depth;
                        spot.y = terrain.GetHeight(spot.x, spot.z) + 1.4f;
                        if (!terrain.IsInsideCave(spot)) continue;
                        float top = terrain.SurfaceHeight(spot.x, spot.z);
                        if (top - spot.y < 6f) continue;
                        player.motor.Teleport(spot - Vector3.up * 1.2f, 0f);
                        yield return new WaitForSeconds(2f);
                        if (!Physics.Raycast(spot, Vector3.up, out RaycastHit roof, 60f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                        float rock = top - roof.point.y;
                        if (rock < 1f) continue;
                        AimPlate plate = AimPlate.Create("Alvo", new Vector3(spot.x, top + 6f, spot.z), Vector3.one, Color.red);
                        Rail(player, spot, Vector3.up);
                        float meters = plate.amount > 0f ? 3f * Mathf.Log(plate.amount / 160f) / Mathf.Log(0.8f) : -1f;
                        Expect(plate.hits == 1 && meters > rock - 1f && meters < rock + 5f, $"de dentro da caverna, {rock:0.0} m de teto: alvo la fora levou {plate.amount:0.0} ({meters:0.0} m contados)");
                        Object.Destroy(plate.gameObject);
                        yield break;
                    }
                }
            }
            Expect(false, "nenhuma caverna serviu");
        }

        static IEnumerator HeldShots(AutoPilot pilot, PlayerAgent player, string tag)
        {
            StructurePiece wall = Wall("parede_madeira", OnStage(0f, 0f, 9f), player);
            foreach (string gun in new[] { "besta", "railgun" })
            {
                yield return Equip(player, gun);
                yield return Face(player, wall.center, 0.6f);
                Picture(gun + "_quadril_" + tag);
                yield return new WaitForSeconds(0.4f);
                if (gun == "besta") yield return Trigger(player);
                else yield return Hold(1.2f);
                yield return null;
                Picture(gun + "_tiro_" + tag);
                yield return new WaitForSeconds(0.5f);
                player.cameraRig.SetThirdPerson(true);
                yield return new WaitForSeconds(2.2f);
                if (gun == "besta") yield return Trigger(player);
                else yield return Hold(1.2f);
                yield return null;
                Picture(gun + "_terceira_" + tag);
                yield return new WaitForSeconds(0.5f);
                pilot.DroneShot(gun + "_parede_" + tag, wall.center + new Vector3(1.2f, 0.7f, 0f) + (player.eyePosition - wall.center).normalized * 2.2f, wall.center, 50f, 200f);
                yield return new WaitForSeconds(0.4f);
                player.cameraRig.SetThirdPerson(false);
                yield return new WaitForSeconds(0.4f);
            }
            wall.NetworkObject.Despawn(true);
        }

        static IEnumerator GuestRaid(PlayerAgent player, PlayerAgent guest, Vector3 feet)
        {
            const float full = 5000f;
            player.ServerTeleport(feet + new Vector3(0f, 0.1f, 14f), 180f);
            StructurePiece wall = Rival("parede_madeira", feet + new Vector3(0f, 0f, 6f), player, full);
            yield return new WaitForSeconds(1.5f);
            player.vitals.health.Value = 2000f;
            yield return Hand(guest, "railgun");
            wall.health.Value = full;
            player.vitals.health.Value = 2000f;
            float limit = Time.time + 20f;
            while (player.vitals.health.Value >= 1999f && Time.time < limit) yield return null;
            float lost = 2000f - player.vitals.health.Value;
            Expect(lost > 60f && wall.health.Value >= full, $"railgun do visitante atraves da parede: anfitriao perdeu {lost:0.0}, parede perdeu {full - wall.health.Value:0.00}");
            float plain = 0f;
            foreach (int extra in new[] { 0, 3 })
            {
                var mods = new string[extra];
                for (int i = 0; i < extra; i++) mods[i] = "mod_chumbo_grosso";
                yield return Hand(guest, "carabina_sks", mods);
                limit = Time.time + 6f;
                int ammo = guest.inventory.heldStack.data;
                wall.health.Value = full;
                int spent = 0;
                while (spent < 4 && Time.time < limit + 14f)
                {
                    yield return null;
                    int now = guest.inventory.heldStack.data;
                    if (now < ammo) spent += ammo - now;
                    ammo = now;
                }
                yield return new WaitForSeconds(0.15f);
                float loss = (full - wall.health.Value) / Mathf.Max(1, spent);
                if (extra == 0) plain = loss;
                Expect(spent >= 4 && loss > 0f && Mathf.Abs(loss - plain) < plain * 0.03f, $"carabina do visitante com {guest.stats.GetInt(StatId.ExtraPellets)} projeteis a mais: parede perdeu {loss:0.00} por disparo em {spent} (sem mods {plain:0.00})");
            }
        }

        static IEnumerator PelletProof(AutoPilot pilot, PlayerAgent player)
        {
            Game.world.pvp.Value = true;
            Vector3 feet = BuildRange(player, 60f);
            Listen(player);
            yield return new WaitForSeconds(0.6f);
            var sets = new[] { new string[0], new[] { "mod_chumbo_grosso" }, new[] { "mod_chumbo_grosso", "mod_chumbo_grosso" }, new[] { "mod_chumbo_grosso", "mod_chumbo_grosso", "mod_chumbo_grosso" }, new[] { "mod_chumbo_grosso", "mod_tiro_duplo" }, new[] { "mod_chumbo_grosso", "mod_tiro_duplo", "reliquia_rei_gosma" } };
            foreach (string gun in new[] { "pistola", "escopeta_pump", "fuzil_m4", "bazuca_quadrupla" })
            {
                if (!gun.StartsWith(Option("-so", ""))) continue;
                bool rocket = gun == "bazuca_quadrupla";
                foreach (bool explosive in new[] { false, true })
                {
                    if (rocket && explosive) continue;
                    float plain = 0f;
                    foreach (string[] set in sets)
                    {
                        const float full = 5000f;
                        var mods = new List<string>(set);
                        if (explosive && mods.Count > 2 && !mods.Contains("reliquia_rei_gosma")) continue;
                        StructurePiece wall = Rival("parede_madeira", feet + new Vector3(0f, 0f, rocket ? 7f : 3f), player, full);
                        if (explosive) mods.Add("mod_bala_explosiva");
                        yield return Equip(player, gun, mods.ToArray());
                        yield return Face(player, wall.center, 0.5f);
                        wall.health.Value = full;
                        int fired = shots;
                        int flying = 0;
                        for (int i = 0; i < 3; i++)
                        {
                            yield return Trigger(player);
                            flying = Mathf.Max(flying, Game.projectiles.activeServer);
                            yield return new WaitForSeconds(1.1f);
                        }
                        int used = shots - fired;
                        float loss = (full - wall.health.Value) / Mathf.Max(1, used);
                        if (set.Length == 0) plain = loss;
                        string label = $"{gun}{(explosive ? " explosiva" : "")} com {(set.Length == 0 ? "nada" : string.Join(" + ", set))}";
                        Expect(used >= 3 && loss > 0f && Mathf.Abs(loss - plain) <= plain * (rocket || explosive ? 0.12f : 0.02f), $"{label}: parede perdeu {loss:0.00} por disparo em {used} disparos (sem mods {plain:0.00}), +{player.stats.GetInt(StatId.ExtraPellets)} projeteis, duplo a cada {player.stats.GetInt(StatId.DoubleShotEvery)}, raio {player.stats.Get(StatId.ExplosionRadius):0.0}, ate {flying} no ar");
                        wall.NetworkObject.Despawn(true);
                        yield return null;
                    }
                }
            }
        }

        static IEnumerator BowProof(AutoPilot pilot, PlayerAgent player)
        {
            yield return Stage(player);
            SetClock(false, 0.5f);
            Listen(player);
            var cast = new List<Enemy>();
            yield return Cast("mumia", cast);
            foreach (Enemy enemy in cast) enemy.ApplySlow(100f, 90f);
            yield return Equip(player, "besta");
            DebugCheats.Give(player, "virote", 20);
            WeaponDefinition weapon = player.weapon.heldWeapon;
            Expect(weapon.hitscan && Mathf.Abs(weapon.damage * weapon.headshotMultiplier - 75f) < 0.01f, $"besta: {weapon.damage:0} no corpo, x{weapon.headshotMultiplier:0.0} na cabeca, instantanea {weapon.hitscan}");
            Enemy victim = cast[0];
            wantAim = true;
            foreach (bool head in new[] { true, false })
            {
                Vector3 point = head ? victim.transform.TransformPoint(victim.headCenter) : victim.transform.position + Vector3.up * victim.height * 0.45f;
                victim.health.Value = victim.maxHealth;
                yield return Face(player, point, 0.9f);
                float full = victim.health.Value;
                yield return Trigger(player);
                yield return null;
                yield return null;
                Near(full - victim.health.Value, head ? 75f : 30f, 0.6f, head ? "virote na cabeca" : "virote no corpo");
                Picture(head ? "besta_tiro_cabeca" : "besta_tiro_corpo");
                yield return new WaitForSeconds(0.6f);
                pilot.DroneShot(head ? "besta_presa_cabeca" : "besta_presa_corpo", point + (player.eyePosition - point).normalized * 2f + victim.transform.right * 1.3f, point, 50f, 200f);
                yield return new WaitForSeconds(2.4f);
            }
            wantAim = false;
            StructurePiece wall = Wall("parede_madeira", OnStage(-5f, 0f, 9f), player);
            yield return Face(player, wall.center, 0.8f);
            yield return Trigger(player);
            yield return new WaitForSeconds(0.7f);
            pilot.DroneShot("besta_presa_parede", wall.center + (player.eyePosition - wall.center).normalized * 1.8f + wall.transform.right * 0.5f, wall.center, 50f, 200f);
            yield return new WaitForSeconds(2.2f);
            Vector3 ground = OnStage(3f, 0f, 6f);
            yield return Face(player, ground, 0.8f);
            yield return Trigger(player);
            yield return new WaitForSeconds(0.7f);
            pilot.DroneShot("besta_presa_chao", ground + new Vector3(1.4f, 1f, 1.2f), ground, 50f, 200f);
            Expect(!CombatLibrary.canRender || Object.FindObjectsByType<StuckBolt>(FindObjectsInactive.Exclude).Length == 4, $"virotes presos: {Object.FindObjectsByType<StuckBolt>(FindObjectsInactive.Exclude).Length} de 4");
            yield return new WaitForSeconds(0.4f);
            yield return BowNoise(player);
        }

        static IEnumerator BowNoise(PlayerAgent player)
        {
            FieldInfo interest = typeof(Enemy).GetField("interestUntil", hidden);
            foreach (string gun in new[] { "besta", "pistola" })
            {
                Game.enemies.ServerKillAll(stagePosition, 90f);
                yield return Equip(player, gun);
                yield return Face(player, OnStage(0f, 40f, 30f), 0.6f);
                Enemy listener = Game.enemies.ServerSpawn("mumia", OnStage(0f, 0f, -13f), 60f);
                listener.transform.rotation = Quaternion.LookRotation(listener.transform.position - player.transform.position);
                float limit = Time.time + 2f;
                while (!listener.isAwake && Time.time < limit) yield return null;
                float before = (float)interest.GetValue(listener);
                yield return Trigger(player);
                yield return null;
                bool heard = (float)interest.GetValue(listener) > before;
                Expect(heard == (gun == "pistola"), $"criatura a 13 m, de costas, {(heard ? "ouviu" : "nao ouviu")} o tiro de {gun} ({listener.mood}, {before:0.0} -> {(float)interest.GetValue(listener):0.0}, acordada {listener.isAwake})");
            }
        }

        static IEnumerator ArmasNetTest(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 200f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            Vector3 feet = BuildRange(null, 100f, netHeight);
            ArmasBackdrop(feet);
            Game.world.SetPvp(true);
            player.vitals.godMode = true;
            player.ServerTeleport(feet + new Vector3(0f, 0.1f, 14f), 180f);
            float settled = 0f;
            PlayerAgent guest = null;
            limit = Time.time + 200f;
            while (settled < 3f && Time.time < limit)
            {
                guest = Other(player);
                bool there = guest != null && Vector3.Distance(guest.transform.position, feet) < 3f;
                settled = there ? settled + 0.5f : 0f;
                if (!there && guest != null) guest.ServerTeleport(feet + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.5f);
            }
            if (settled < 3f || guest == null)
            {
                Expect(false, "cliente nao chegou na pista");
                yield break;
            }
            guest.vitals.godMode = true;
            player.vitals.godMode = false;
            player.vitals.baseMaxHealth = 2000f;
            player.vitals.spawnProtection = 0f;
            yield return null;
            player.vitals.health.Value = 2000f;
            yield return Hand(guest, "besta");
            DebugCheats.Give(guest, "virote", 20);
            var losses = new List<float>();
            float known = player.vitals.health.Value;
            limit = Time.time + 25f;
            while (losses.Count < 3 && Time.time < limit)
            {
                yield return null;
                float now = player.vitals.health.Value;
                if (now < known - 5f) losses.Add(known - now);
                known = now;
            }
            pilot.DroneShot("rede_visitante", feet + new Vector3(1.8f, 1.9f, 2.4f), feet + new Vector3(0f, 1.3f, 0f), 50f, 200f);
            yield return new WaitForSeconds(0.4f);
            pilot.DroneShot("rede_anfitriao", feet + new Vector3(0.9f, 1.8f, 12.6f), feet + new Vector3(0f, 1.6f, 14f), 50f, 200f);
            Expect(losses.Count == 3 && losses.TrueForAll(loss => Mathf.Abs(loss - 75f) < 1.5f), "visitante acerta a cabeca do anfitriao: " + string.Join(" / ", losses.ConvertAll(loss => loss.ToString("0.0"))));
            player.ServerTeleport(feet + new Vector3(5f, 0.1f, 9f), -90f);
            yield return new WaitForSeconds(9f);
            int seen = Object.FindObjectsByType<StuckBolt>(FindObjectsInactive.Exclude).Length;
            Expect(seen >= 1, $"anfitriao ve {seen} virotes do visitante presos");
            pilot.DroneShot("rede_virotes", feet + new Vector3(2.5f, 2.2f, 16f), feet + new Vector3(0f, 1.6f, 19.8f), 55f, 200f);
            yield return new WaitForSeconds(0.4f);
            yield return GuestRaid(player, guest, feet);
        }

        static void ArmasBackdrop(Vector3 feet) => Block(feet + new Vector3(0f, 2f, 20f), new Vector3(6f, 4f, 0.4f), new Color(0.6f, 0.52f, 0.4f, 1f));

        public static IEnumerator ArmasClientScript()
        {
            while (Game.session == null || Game.session.state != SessionState.InGame || Game.localPlayer == null || !Game.worldReady || !Game.localPlayer.IsSpawned || Game.localPlayer.transform.position.y < netHeight - 20f) yield return null;
            PlayerAgent player = Game.localPlayer;
            var autopilot = Object.FindAnyObjectByType<AutoPilot>();
            if (autopilot != null) autopilot.enabled = false;
            scripted = true;
            Vector3 feet = BuildRange(null, 100f, netHeight);
            ArmasBackdrop(feet);
            Listen(player);
            while (player != null && player.IsSpawned)
            {
                PlayerAgent host = Other(player);
                string gun = player.weapon.heldItem != null ? player.weapon.heldItem.id : "";
                if (gun != "besta" && gun != "railgun" && gun != "carabina_sks" || host == null)
                {
                    yield return null;
                    continue;
                }
                wantAim = true;
                bool facing = Mathf.Abs(host.transform.position.x - feet.x) < 1.5f;
                yield return Face(player, facing ? host.transform.position + Vector3.up * 1.6f : feet + new Vector3(0f, 1.6f, 19.8f), 0.8f);
                while (player != null && player.IsSpawned && player.weapon.ammoInMagazine <= 0) yield return null;
                yield return new WaitForSeconds(0.6f);
                if (player == null || !player.IsSpawned) yield break;
                if (gun == "railgun") yield return Hold(1.3f);
                else yield return Trigger(player, 4f);
                yield return new WaitForSeconds(0.3f);
            }
        }
    }
}
