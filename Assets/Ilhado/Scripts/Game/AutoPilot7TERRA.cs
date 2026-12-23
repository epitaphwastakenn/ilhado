using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot7TERRA
    {
        const float labHeight = 300f;

        static Vector2 move;
        static bool brake;
        static bool firing;
        static bool aiming;
        static bool looking;
        static Vector3 lookPoint;
        static int passed;
        static int failed;
        static bool started;
        static readonly List<GameObject> lab = new List<GameObject>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Register()
        {
            move = Vector2.zero;
            brake = false;
            firing = false;
            aiming = false;
            looking = false;
            started = false;
            passed = 0;
            failed = 0;
            lab.Clear();
            Mode("terraArma", Weapons, null);
            Mode("terraNet", NetHost, NetGuest);
            Mode("terraFotos", Photos, null);
            Mode("terraPista", Track, null);
            Mode("terraTanque", Tank, null);
            Mode("terraMissil", Rockets, null);
            Mode("terraMundo", World, null);
            Mode("terraCampo", Field, null);
            Mode("terraSaida", Yard, null);
            Mode("terraRevisao", Review, null);
            Mode("terraVolta", Back, null);
            Mode("terraTarde", LateHost, LateGuest);
        }

        static void Mode(string flag, System.Func<AutoPilot, PlayerAgent, IEnumerator> host, System.Func<AutoPilot, PlayerAgent, IEnumerator> guest)
        {
            AutoPilot.RegisterMode(flag, (pilot, player, t) =>
            {
                if (!started && t > 2f)
                {
                    started = true;
                    var run = Game.isHost ? host : guest;
                    if (run != null) pilot.StartCoroutine(run(pilot, player));
                }
                GameInput.simulatedMove = move;
                GameInput.simulatedRise = brake;
                GameInput.simulatedFire = firing;
                GameInput.simulatedAim = aiming;
                if (looking) Look(player);
            });
            if (guest != null) AutoPilot.ShareMode(flag);
        }

        static void Look(PlayerAgent player)
        {
            Vector3 eye = player.cameraRig != null ? player.cameraRig.transform.position : player.eyePosition;
            Vector3 way = lookPoint - eye;
            player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Asin(Mathf.Clamp(way.normalized.y, -1f, 1f)) * Mathf.Rad2Deg);
        }

        static void Check(AutoPilot pilot, string name, bool ok, string detail)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK " : "FALHA ") + name + ": " + detail);
        }

        static void End(AutoPilot pilot)
        {
            move = Vector2.zero;
            brake = false;
            firing = false;
            aiming = false;
            looking = false;
            pilot.Note("TERRA total OK=" + passed + " FALHA=" + failed);
            foreach (GameObject box in lab) Object.Destroy(box);
            lab.Clear();
            pilot.Leave();
        }

        static GameObject Slab(string name, Vector3 center, Vector3 size, Quaternion rotation)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.layer = Layers.world;
            box.transform.SetPositionAndRotation(center, rotation);
            box.transform.localScale = size;
            if (Game.terrain != null && Game.terrain.terrainMaterial != null) box.GetComponent<Renderer>().sharedMaterial = Game.terrain.terrainMaterial;
            lab.Add(box);
            Physics.SyncTransforms();
            return box;
        }

        static void Noon()
        {
            if (Game.world == null) return;
            Game.world.SkipToDay();
            Game.world.cycleAnchor.Value -= Game.world.dayLength.Value * 0.42f;
        }

        static IEnumerator Snap(AutoPilot pilot, string name)
        {
            yield return new WaitForEndOfFrame();
            pilot.Shot(name);
            yield return null;
        }

        static IEnumerator Photograph(AutoPilot pilot, PlayerAgent player, string name, Vector3 position, Vector3 target, float fov = 50f)
        {
            PlayerCameraRig rig = player.cameraRig;
            rig.enabled = false;
            if (rig.viewModelCamera != null) rig.viewModelCamera.cullingMask = 0;
            rig.transform.SetPositionAndRotation(position, Quaternion.LookRotation(target - position));
            rig.worldCamera.transform.localRotation = Quaternion.identity;
            float before = rig.worldCamera.fieldOfView;
            rig.worldCamera.fieldOfView = fov;
            if (player.model != null)
            {
                player.model.SetHeadless(false);
                player.model.SetFirstPersonMode(player.seat.isSeated && player.seat.vehicle.enclosed);
            }
            yield return null;
            yield return new WaitForEndOfFrame();
            pilot.Shot(name);
            yield return null;
            rig.worldCamera.fieldOfView = before;
            rig.enabled = true;
        }

        static IEnumerator Board(AutoPilot pilot, PlayerAgent player, Vehicle vehicle, int seat = 0)
        {
            player.motor.Teleport(vehicle.transform.TransformPoint(new Vector3(-vehicle.shape.extents.x - 1.1f, 0.2f, 0.2f)), vehicle.transform.eulerAngles.y + 90f);
            yield return new WaitForSeconds(0.4f);
            vehicle.Interact(player);
            float start = Time.time;
            while (!player.seat.isSeated && Time.time - start < 3f) yield return null;
            for (int i = 0; i < vehicle.seats.Length && player.seat.isSeated && player.seat.index != seat; i++)
            {
                yield return new WaitForSeconds(0.5f);
                GameInput.SimulatePress(GameButton.Rotate);
                yield return new WaitForSeconds(0.4f);
            }
            yield return new WaitForSeconds(0.3f);
        }

        static Vehicle Make(string kind, Vector3 position, float yaw, bool armed)
        {
            Biome biome = Game.terrain != null ? Game.terrain.biome : Biome.Island;
            Swatch coat = biome == Biome.Desert ? Swatch.ClothKhaki : biome == Biome.Tundra ? Swatch.ClothWhite : Swatch.ClothOlive;
            Vehicle vehicle = VehicleSystem.instance.Spawn(kind, position, Quaternion.Euler(0f, yaw, 0f), coat);
            if (vehicle == null) return null;
            vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
            if (armed && vehicle.armament != null) vehicle.armament.ServerFill();
            return vehicle;
        }

        static StructurePiece Wall(PlayerAgent player, string id, Vector3 position, float yaw)
        {
            BuildPiece piece = Game.building != null && Game.building.catalog != null ? Game.building.catalog.Find(id) : null;
            return piece != null ? Game.building.ServerSpawnFor(piece, position, Quaternion.Euler(0f, yaw, 0f), player) : null;
        }

        static IEnumerator Weapons(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            Vehicle apc = Make("apc", new Vector3(0f, labHeight + 0.1f, 0f), 0f, false);
            Check(pilot, "blindado existe", apc != null && apc.armament != null, apc != null ? apc.displayName + ", " + apc.seats.Length + " lugares" : "sem prefab");
            if (apc == null || apc.armament == null)
            {
                End(pilot);
                yield break;
            }
            yield return new WaitForSeconds(1.5f);
            yield return Board(pilot, player, apc);
            Check(pilot, "entra de motorista", player.seat.isDriver, "lugar " + player.seat.index);
            yield return new WaitForSeconds(0.5f);
            GameInput.SimulatePress(GameButton.Rotate);
            yield return new WaitForSeconds(0.7f);
            Check(pilot, "troca para artilheiro", player.seat.index == 1 && apc.armament.current != null && !apc.isDriven, "lugar " + player.seat.index);
            Vector3 target = new Vector3(60f, labHeight + 1.2f, 90f);
            GameObject wall = Slab("Alvo", target, new Vector3(6f, 6f, 1f), Quaternion.Euler(0f, 34f, 0f));
            lookPoint = target;
            looking = true;
            yield return new WaitForSeconds(2.4f);
            VehicleTurret turret = apc.armament.turrets[0];
            float gap = Vector3.Angle(turret.pivot.forward, target - turret.pivot.position);
            Check(pilot, "torre acompanha a mira", gap < 2.5f, "erro " + gap.ToString("F2") + " graus");
            int before = apc.armament.rounds.Value[0];
            firing = true;
            yield return new WaitForSeconds(0.5f);
            firing = false;
            Check(pilot, "sem municao nao atira", before == 0 && apc.armament.rounds.Value[0] == 0 && Game.projectiles.activeServer == 0, "cargas " + before);
            DebugCheats.Give(player, "municao_30mm", 30);
            yield return new WaitForSeconds(0.4f);
            GameInput.SimulatePress(GameButton.Reload);
            yield return new WaitForSeconds(0.5f);
            Check(pilot, "carrega do inventario", apc.armament.rounds.Value[0] == 30 && player.inventory.model.Count(Game.items.IndexOf("municao_30mm")) == 0, "cargas " + apc.armament.rounds.Value[0]);
            yield return Snap(pilot, "arma_terceira");
            Vehicle prey = Make("carro", target - Quaternion.Euler(0f, 34f, 0f) * Vector3.forward * 8f + Vector3.down, 80f, false);
            yield return new WaitForSeconds(1.2f);
            lookPoint = prey.center;
            aiming = true;
            yield return new WaitForSeconds(0.9f);
            yield return Snap(pilot, "arma_mira");
            float health = prey.health.Value;
            firing = true;
            yield return new WaitForSeconds(0.35f);
            yield return Snap(pilot, "arma_tiro");
            yield return new WaitForSeconds(0.5f);
            Vector3 side = apc.transform.TransformPoint(new Vector3(-7f, 3f, 6f));
            yield return Photograph(pilot, player, "arma_lado", side, apc.transform.TransformPoint(new Vector3(0f, 2.2f, 1f)), 56f);
            yield return new WaitForSeconds(0.4f);
            firing = false;
            yield return new WaitForSeconds(0.6f);
            int spent = 30 - apc.armament.rounds.Value[0];
            Check(pilot, "atira e gasta", spent >= 4 && spent <= 14, "gastou " + spent);
            Check(pilot, "tiro acerta o carro", prey.health.Value < health, "lataria " + health.ToString("F0") + " -> " + prey.health.Value.ToString("F0"));
            aiming = false;
            looking = false;
            int[] saved = apc.armament.ServerCapture();
            apc.armament.ServerRestore(new[] { 7 });
            Check(pilot, "guarda e devolve cargas", saved[0] == 30 - spent && apc.armament.rounds.Value[0] == 7, "guardou " + saved[0]);
            float hull = apc.health.Value;
            DamageSystem.Apply(apc, new DamageInfo(100f, apc.center, Vector3.forward, DamageSource.Bullet));
            float light = hull - apc.health.Value;
            hull = apc.health.Value;
            DamageSystem.Explode(apc.transform.TransformPoint(new Vector3(2.4f, 0.8f, 0f)), 5f, 250f, 100f, new DamageInfo(0f, apc.center, Vector3.up, DamageSource.Explosion));
            float blast = hull - apc.health.Value;
            Check(pilot, "blindagem", light < 9f && blast > 100f, "tiro de 100 tirou " + light.ToString("F1") + ", explosao de 250 tirou " + blast.ToString("F0"));
            GameInput.SimulatePress(GameButton.Rotate);
            yield return new WaitForSeconds(0.7f);
            Check(pilot, "volta a dirigir", player.seat.isDriver, "lugar " + player.seat.index);
            player.seat.ServerLeave(apc.CurrentPose());
            yield return new WaitForSeconds(0.8f);
            foreach ((string id, int amount) in new[] { ("municao_30mm", 24), ("obus_tanque", 2), ("missil_tatico", 1) }) DebugCheats.Give(player, id, amount);
            yield return new WaitForSeconds(0.6f);
            Check(pilot, "aviso de carregar", apc.GetPrompt(player).Contains("Carregar"), apc.GetPrompt(player));
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(1.2f);
            yield return Snap(pilot, "arma_inventario");
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.3f);
            apc.Interact(player);
            yield return new WaitForSeconds(0.7f);
            Check(pilot, "carrega por fora", apc.armament.rounds.Value[0] == 31 && !player.seat.isSeated, "cargas " + apc.armament.rounds.Value[0] + ", aviso " + apc.GetPrompt(player));
            Object.Destroy(wall);
            End(pilot);
        }

        static IEnumerator NetHost(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            Slab("Alvo", new Vector3(60f, labHeight + 3f, 120f), new Vector3(12f, 8f, 1f), Quaternion.Euler(0f, 28f, 0f));
            Vehicle apc = Make("apc", new Vector3(0f, labHeight + 0.1f, 0f), 0f, true);
            yield return new WaitForSeconds(1.2f);
            yield return Board(pilot, player, apc);
            float limit = Time.time + 80f;
            PlayerAgent guest = null;
            while (Time.time < limit && (guest == null || !guest.isIdentified))
            {
                guest = Game.players.FirstOrDefault(one => one != null && one != player && one.IsSpawned);
                yield return null;
            }
            yield return new WaitForSeconds(6f);
            Check(pilot, "convidado entrou no mundo", guest != null, guest != null ? guest.displayName : "ninguem");
            if (guest == null)
            {
                End(pilot);
                yield break;
            }
            guest.ServerTeleport(apc.transform.TransformPoint(new Vector3(-2.6f, 0.2f, 0f)), 90f);
            yield return new WaitForSeconds(1.5f);
            guest.seat.ServerEnter(apc, 1);
            yield return new WaitForSeconds(3f);
            Check(pilot, "convidado na torre", guest.seat.isSeated && guest.seat.index == 1, "lugar " + guest.seat.index);
            VehicleTurret turret = apc.armament.turrets[0];
            yield return new WaitForSeconds(3f);
            float yaw = Mathf.Abs(Mathf.DeltaAngle(0f, turret.yawNow));
            Check(pilot, "torre segue o convidado", yaw > 8f, "giro " + yaw.ToString("F1"));
            int before = apc.armament.rounds.Value[0];
            yield return new WaitForSeconds(4f);
            Check(pilot, "tiros do convidado contam", apc.armament.rounds.Value[0] < before, "cargas " + before + " -> " + apc.armament.rounds.Value[0]);
            move = Vector2.up;
            yield return new WaitForSeconds(3f);
            Check(pilot, "anda com artilheiro remoto", apc.speed > 4f && guest.seat.isSeated, "a " + apc.speed.ToString("F1") + " m/s");
            move = Vector2.zero;
            yield return new WaitForSeconds(2f);
            yield return NetLauncher(pilot, player, guest);
            End(pilot);
        }

        static IEnumerator NetLauncher(AutoPilot pilot, PlayerAgent player, PlayerAgent guest)
        {
            var truck = Make("caminhao_misseis", new Vector3(-60f, labHeight + 0.1f, 0f), 0f, true) as VehicleLauncher;
            if (truck == null)
            {
                pilot.Note("sem lancador nesta build");
                yield break;
            }
            yield return new WaitForSeconds(1.5f);
            guest.seat.ServerLeave(guest.seat.vehicle.CurrentPose());
            yield return new WaitForSeconds(0.6f);
            guest.seat.ServerEnter(truck, 1);
            float limit = Time.time + 14f;
            while (!truck.isErect && Time.time < limit) yield return null;
            Check(pilot, "convidado escolheu o alvo e o braco subiu", truck.aimed.Value && truck.isErect, "alvo " + truck.target.Value + ", braco " + truck.lift01.ToString("F2"));
            limit = Time.time + 8f;
            while (truck.armament.rounds.Value[0] == 2 && Time.time < limit) yield return null;
            VehicleMissile missile = Object.FindAnyObjectByType<VehicleMissile>();
            Check(pilot, "convidado lancou", truck.armament.rounds.Value[0] == 1 && missile != null, "cargas " + truck.armament.rounds.Value[0]);
            float fired = Time.time;
            Vector3 last = Vector3.zero;
            while (missile != null && missile.IsSpawned && Time.time - fired < 22f)
            {
                last = missile.transform.position;
                yield return null;
            }
            Check(pilot, "missil do convidado chega", Vector3.Distance(last, truck.target.Value) < 30f, "voou " + (Time.time - fired).ToString("F1") + " s, a " + Vector3.Distance(last, truck.target.Value).ToString("F1") + " m do alvo");
        }

        static IEnumerator NetGuest(AutoPilot pilot, PlayerAgent player)
        {
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            Slab("Alvo", new Vector3(60f, labHeight + 3f, 120f), new Vector3(12f, 8f, 1f), Quaternion.Euler(0f, 28f, 0f));
            float limit = Time.time + 60f;
            while (!player.seat.isSeated && Time.time < limit) yield return null;
            Check(pilot, "sentou na torre", player.seat.isSeated && player.seat.vehicle.armament.current != null, "lugar " + player.seat.index);
            if (!player.seat.isSeated)
            {
                End(pilot);
                yield break;
            }
            VehicleArmament arms = player.seat.vehicle.armament;
            lookPoint = new Vector3(60f, labHeight + 3f, 120f);
            looking = true;
            yield return new WaitForSeconds(5f);
            float gap = Vector3.Angle(arms.turrets[0].pivot.forward, lookPoint - arms.turrets[0].pivot.position);
            Check(pilot, "mira do convidado", gap < 3f, "erro " + gap.ToString("F2"));
            int before = arms.rounds.Value[0];
            firing = true;
            yield return new WaitForSeconds(2.5f);
            firing = false;
            yield return new WaitForSeconds(1f);
            Check(pilot, "convidado gasta municao", arms.rounds.Value[0] < before && arms.stations[0].pending == 0, "cargas " + before + " -> " + arms.rounds.Value[0]);
            yield return Snap(pilot, "net_torre");
            looking = false;
            limit = Time.time + 25f;
            while (Time.time < limit && !(player.seat.isSeated && player.seat.vehicle is VehicleLauncher)) yield return null;
            if (player.seat.isSeated && player.seat.vehicle is VehicleLauncher truck)
            {
                yield return new WaitForSeconds(1f);
                Vector3 goal = truck.transform.position + new Vector3(140f, 0f, 160f);
                goal.y = Game.terrain.GetHeight(goal.x, goal.z);
                truck.TargetRpc(goal);
                limit = Time.time + 14f;
                while (!(truck.isErect && truck.WeaponBlock(0) == null) && Time.time < limit) yield return null;
                Check(pilot, "braco erguido no convidado", truck.isErect, "aviso " + truck.WeaponBlock(0));
                yield return new WaitForSeconds(0.5f);
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return new WaitForSeconds(3f);
                VehicleMissile missile = Object.FindAnyObjectByType<VehicleMissile>();
                float height = missile != null ? missile.transform.position.y - truck.transform.position.y : 0f;
                yield return new WaitForSeconds(1f);
                float later = missile != null ? missile.transform.position.y - truck.transform.position.y : 0f;
                Check(pilot, "convidado ve o missil subir", missile != null && later > height + 3f, "altura " + height.ToString("F0") + " -> " + later.ToString("F0"));
                yield return new WaitForSeconds(14f);
            }
            pilot.Note("TERRA convidado OK=" + passed + " FALHA=" + failed);
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            Slab("Patio", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(80f, 1f, 80f), Quaternion.identity);
            foreach (string kind in new[] { "apc", "tanque", "caminhao_misseis" })
            {
                if (VehicleSystem.instance.PrefabOf(kind) == null) continue;
                Vehicle vehicle = Make(kind, new Vector3(0f, labHeight + 0.1f, 0f), 20f, true);
                yield return new WaitForSeconds(1.2f);
                yield return Board(pilot, player, vehicle);
                yield return new WaitForSeconds(1f);
                yield return Snap(pilot, kind + "_perseguicao");
                yield return Around(pilot, player, vehicle, kind);
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.7f);
                yield return Snap(pilot, kind + "_cabine");
                foreach (int post in vehicle.seats.Length > 2 ? new[] { 1, 2, 5 } : new[] { 1 })
                {
                    player.seat.ServerLeave(vehicle.CurrentPose());
                    yield return new WaitForSeconds(0.5f);
                    player.seat.ServerEnter(vehicle, post);
                    yield return new WaitForSeconds(1f);
                    yield return Snap(pilot, kind + "_lugar" + post);
                }
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.4f);
                player.seat.ServerLeave(vehicle.CurrentPose());
                yield return new WaitForSeconds(0.4f);
                vehicle.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
            End(pilot);
        }

        static IEnumerator Around(AutoPilot pilot, PlayerAgent player, Vehicle vehicle, string name)
        {
            Transform body = vehicle.transform;
            float size = vehicle.shape.size.z;
            Vector3 middle = body.TransformPoint(vehicle.shape.center);
            foreach ((string side, Vector3 way) in new[] { ("frente", new Vector3(-0.7f, 0.28f, 0.95f)), ("lado", new Vector3(1.1f, 0.2f, 0.1f)), ("tras", new Vector3(0.6f, 0.35f, -1f)), ("cima", new Vector3(-0.4f, 1.1f, 0.5f)) }) yield return Photograph(pilot, player, name + "_" + side, middle + body.TransformDirection(way) * size * 1.25f, middle, 46f);
        }
    }
}
