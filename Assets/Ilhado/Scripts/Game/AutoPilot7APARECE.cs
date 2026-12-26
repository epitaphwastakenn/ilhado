using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot7APARECE
    {
        struct Seat
        {
            public string label;
            public Vector3 feet;
            public float yaw;
        }

        static readonly VultoKind[] kinds = { VultoKind.Glimpse, VultoKind.Window, VultoKind.Balcony, VultoKind.Cave, VultoKind.Ridge, VultoKind.Scope, VultoKind.Lightning };

        static readonly List<Seat> seats = new List<Seat>();
        static AutoPilot pilot;
        static PlayerAgent player;
        static System.Random random;
        static bool started;
        static bool wantAim;
        static bool wantFire;
        static Vector2 wantMove;
        static float yaw;
        static float pitch;
        static float goalYaw;
        static float goalPitch;
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            seats.Clear();
            pilot = null;
            player = null;
            random = null;
            started = false;
            wantAim = false;
            passed = failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("vultoChance", (current, agent, t) => Drive(current, agent, t, Chances));
            AutoPilot.RegisterMode("vultoProva", (current, agent, t) => Drive(current, agent, t, Prove));
            AutoPilot.RegisterMode("vultoFilme", (current, agent, t) => Drive(current, agent, t, Film));
            AutoPilot.RegisterMode("vultoPedido", (current, agent, t) => Drive(current, agent, t, Orders));
            AutoPilot.RegisterMode("vultoNatural", (current, agent, t) => Drive(current, agent, t, Natural));
            AutoPilot.RegisterMode("vultoLente", (current, agent, t) => Drive(current, agent, t, Lens));
            AutoPilot.RegisterMode("vultoReacao", (current, agent, t) => Drive(current, agent, t, React));
            RegisterMore();
        }

        static void Drive(AutoPilot current, PlayerAgent agent, float t, System.Func<IEnumerator> run)
        {
            GameInput.simulatedAim = wantAim;
            GameInput.simulatedFire = wantFire;
            GameInput.simulatedMove = wantMove;
            GameInput.simulatedSprint = wantMove.y > 0f;
            if (t < 2f || started) return;
            started = true;
            pilot = current;
            player = agent;
            random = new System.Random(current.worldSeed * 131 + (int)Number("-vultoSorte", 5));
            VultoDirector.hurried = true;
            current.StartCoroutine(Whole(run));
        }

        internal static bool wandering;

        internal static IEnumerator Wander(AutoPilot current, PlayerAgent agent)
        {
            pilot = current;
            player = agent;
            random = new System.Random(current.worldSeed * 77 + (int)agent.OwnerClientId);
            yaw = goalYaw = agent.motor.yaw;
            pitch = goalPitch = 0f;
            wandering = true;
            float nextTurn = 0f;
            float walkUntil = 0f;
            float restUntil = 0f;
            float speed = 90f;
            while (wandering && player != null)
            {
                if (Time.time > restUntil && Time.time > walkUntil)
                {
                    if (wantMove.y > 0f) restUntil = Time.time + Between(1f, 4f);
                    else walkUntil = Time.time + Between(2f, 6f);
                    wantMove = wantMove.y > 0f ? Vector2.zero : Vector2.up;
                }
                if (Time.time > nextTurn)
                {
                    nextTurn = Time.time + Between(0.7f, 2.6f);
                    goalYaw = yaw + Between(-1f, 1f) * (wantMove.y > 0f ? 40f : 120f);
                    goalPitch = Between(-6f, 9f);
                    speed = Between(40f, 210f);
                }
                if (wantMove.y > 0f && Shore()) nextTurn = Time.time + 1f;
                if (!UiFocus.gameplayBlocked) Aim(speed);
                yield return null;
            }
            wantMove = Vector2.zero;
        }

        internal static void Push()
        {
            GameInput.simulatedMove = wantMove;
        }

        static bool Shore()
        {
            Vector3 feet = player.transform.position;
            Vector3 ahead = feet + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 14f;
            if (!player.motor.isSwimming && Game.terrain.SurfaceHeight(ahead.x, ahead.z) > Game.terrain.seaLevel + 0.5f) return false;
            goalYaw = Yaw(-feet) + Between(-20f, 20f);
            return true;
        }

        static IEnumerator Whole(System.Func<IEnumerator> run)
        {
            Time.captureFramerate = (int)Number("-vultoQuadros", 60);
            player.vitals.godMode = true;
            if (player.cameraRig.viewModelCamera != null) player.cameraRig.viewModelCamera.enabled = false;
            if (player.cameraRig.isThirdPerson != Has("-vultoTerceira")) player.cameraRig.SetThirdPerson(Has("-vultoTerceira"));
            AutoPilot6CLIMA.Force(WeatherKind.Clear, 0f);
            Clock(false, 0.4f);
            Calm();
            yield return Equip("awp");
            CollectSeats();
            Say($"lugares {seats.Count}, tela {player.cameraRig.worldCamera.pixelWidth}x{player.cameraRig.worldCamera.pixelHeight}, campo {player.cameraRig.worldCamera.fieldOfView:0}");
            if (Has("-vultoPeso")) StartScale();
            pilot.StartCoroutine(Overhear(pilot));
            yield return run();
            SayScale();
            VultoEye lens = VultoDirector.current.eye;
            if (lens.askCount > 0) Say($"lente: {lens.askCount} olhadas, sem lugar {lens.crowded}, vazias {lens.blank}, perdidas {lens.broken}");
            Say("VULTO total OK=" + passed + " FALHA=" + failed);
            Time.captureFramerate = 0;
            pilot.Leave();
        }

        static bool Has(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static string Text(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static float Number(string flag, float fallback) => float.TryParse(Text(flag, null), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float value) ? value : fallback;

        static void Say(string text)
        {
            if (pilot != null) pilot.Note(text);
            string folder = pilot != null ? pilot.shotFolder : Text("-shots", ".");
            File.AppendAllText(Path.Combine(folder, "vulto.txt"), text + "\n");
        }

        static void Check(bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            Say((ok ? "OK    " : "FALHA ") + text);
        }

        static List<VultoKind> Chosen()
        {
            var chosen = new List<VultoKind>();
            string text = Text("-vultoTipos", null);
            foreach (VultoKind kind in kinds)
            {
                if (text == null || System.Array.IndexOf(text.Split(','), kind.ToString()) >= 0) chosen.Add(kind);
            }
            return chosen;
        }

        static float Between(float low, float high) => low + (float)random.NextDouble() * (high - low);

        static void Calm()
        {
            if (Game.enemies == null) return;
            Game.enemies.ServerKillAll(player.transform.position, 700f);
        }

        internal static void Clock(bool night, float phase)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static IEnumerator Equip(string gun)
        {
            player.inventory.ServerClear();
            yield return null;
            DebugCheats.Give(player, gun, 1);
            yield return null;
            ushort index = Game.items.IndexOf(gun);
            int slot = player.inventory.model.Equipped(EquipSlot.Primary).item == index ? 1 : player.inventory.model.Equipped(EquipSlot.Secondary).item == index ? 2 : 3;
            if (slot == 3) player.inventory.RequestBindHotbarRpc(3, index);
            player.inventory.RequestSelectRpc((byte)slot);
            float limit = Time.time + 3f;
            while (Time.time < limit && (player.weapon.heldItem == null || player.weapon.heldItem.id != gun || player.weapon.drawProgress01 < 1f)) yield return null;
            DebugCheats.Give(player, player.weapon.heldWeapon != null && player.weapon.heldWeapon.ammoItem != null ? player.weapon.heldWeapon.ammoItem.id : "municao_762", 60);
        }

        static IEnumerator Scope(float zoom)
        {
            wantAim = true;
            float limit = Time.time + 3f;
            while (!player.weapon.scopeView && Time.time < limit) yield return null;
            limit = Time.time + 3f;
            while (!Mathf.Approximately(player.weapon.scopeZoom, zoom) && Time.time < limit)
            {
                GameInput.simulatedZoom = player.weapon.scopeZoom < zoom ? 1 : -1;
                yield return new WaitForSeconds(0.08f);
            }
            yield return new WaitForSeconds(0.4f);
        }

        static bool Stand(Vector3 around, out Vector3 feet)
        {
            TerrainGenerator terrain = Game.terrain;
            feet = around;
            feet.y = terrain.SurfaceHeight(around.x, around.z);
            if (feet.y < terrain.seaLevel + 0.6f || terrain.IsCaveFootprint(around.x, around.z) || terrain.shape.pondCount > 0 && terrain.shape.InPond(around.x, around.z, 2f)) return false;
            if (!Physics.Raycast(feet + Vector3.up * 1.5f, Vector3.down, out RaycastHit hit, 3f, Layers.groundMask, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.8f) return false;
            feet = hit.point;
            return !Physics.CheckCapsule(feet + Vector3.up * 0.6f, feet + Vector3.up * 1.7f, 0.42f, Layers.groundMask | Layers.vehicleHullMask, QueryTriggerInteraction.Ignore);
        }

        static void CollectSeats()
        {
            seats.Clear();
            float reach = Game.terrain.islandRadius * 0.82f;
            var towns = new List<PoiInfo>();
            foreach (PoiInfo info in Game.pois.pois)
            {
                if (info.kind != PoiKind.DeadZone && info.kind != PoiKind.BossArena && info.kind != PoiKind.Trader) towns.Add(info);
            }
            towns.Sort((a, b) => b.radius.CompareTo(a.radius));
            for (int guard = 0; guard < 900 && seats.Count < 10 && towns.Count > 0; guard++)
            {
                PoiInfo town = towns[guard % Mathf.Min(6, towns.Count)];
                Vector2 spot = Circle() * town.radius * 0.95f;
                if (Stand(town.position + new Vector3(spot.x, 0f, spot.y), out Vector3 feet)) seats.Add(new Seat { label = "lugar " + town.kind, feet = feet, yaw = Between(0f, 360f) });
            }
            for (int guard = 0; guard < 900 && seats.Count < 20; guard++)
            {
                Vector2 spot = Circle() * reach;
                if (Stand(new Vector3(spot.x, 0f, spot.y), out Vector3 feet) && !Game.pois.IsInsidePoi(feet, 0f)) seats.Add(new Seat { label = "mato", feet = feet, yaw = Between(0f, 360f) });
            }
            for (int k = 0; k < 5; k++)
            {
                var best = new Seat { label = "alto", feet = Vector3.down * 999f, yaw = Between(0f, 360f) };
                for (int i = 0; i < 60; i++)
                {
                    Vector2 spot = Circle() * reach;
                    if (Stand(new Vector3(spot.x, 0f, spot.y), out Vector3 feet) && feet.y > best.feet.y) best.feet = feet;
                }
                if (best.feet.y > -900f) seats.Add(best);
            }
            int caves = 0;
            for (int guard = 0; guard < 1500 && caves < 5 && Game.terrain.caves.Count > 0; guard++)
            {
                CaveLayout cave = Game.terrain.caves[guard % Game.terrain.caves.Count];
                CaveMouth mouth = cave.mouths[guard % cave.mouths.Count];
                Vector3 way = Quaternion.Euler(0f, Between(-45f, 45f), 0f) * new Vector3(mouth.outward.x, 0f, mouth.outward.y);
                Vector3 place = mouth.position + way * Between(18f, 40f);
                if (!Stand(place, out Vector3 feet) || Mathf.Abs(feet.y - mouth.position.y) > 9f || Physics.Linecast(feet + Vector3.up * 1.6f, mouth.position + Vector3.up * 1.4f, VultoViewer.sightMask, QueryTriggerInteraction.Ignore)) continue;
                seats.Add(new Seat { label = "caverna", feet = feet, yaw = Yaw(mouth.position - feet) + Between(-70f, 70f) });
                caves++;
            }
        }

        static Vector2 Circle()
        {
            float angle = Between(0f, Mathf.PI * 2f);
            return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * Mathf.Sqrt((float)random.NextDouble());
        }

        static float Yaw(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

        static float Pitch(Vector3 way) => -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg;

        static IEnumerator Sit(Seat seat)
        {
            if (VultoScene.isPlaying)
            {
                yield return new WaitForSeconds(0.4f);
                VultoScene.current.Stop();
                yield return null;
            }
            player.ServerTeleport(seat.feet + Vector3.up * 0.05f, seat.yaw);
            yaw = goalYaw = seat.yaw;
            pitch = goalPitch = 0f;
            for (int i = 0; i < 20; i++)
            {
                player.motor.Face(yaw, pitch);
                yield return null;
            }
            Calm();
        }

        static Camera Eye() => player != null && player.cameraRig != null ? player.cameraRig.worldCamera : Game.session.menuCamera;

        static void Aim(float speed)
        {
            float step = speed * Time.deltaTime;
            yaw = Mathf.MoveTowardsAngle(yaw, goalYaw, step);
            pitch = Mathf.MoveTowards(pitch, goalPitch, step);
            player.motor.Face(yaw, pitch);
        }

        static void LookAt(Vector3 point)
        {
            Vector3 way = point - player.cameraRig.worldCamera.transform.position;
            goalYaw = Yaw(way);
            goalPitch = Pitch(way);
        }

        static IEnumerator Chances()
        {
            var viewer = new VultoViewer();
            var lens = new VultoEye();
            if (!lens.Open())
            {
                Check(false, "lente nao abriu");
                yield break;
            }
            var spots = new VultoSpots(viewer, lens);
            float limit = Number("-vultoLimite", 10f);
            int most = (int)Number("-vultoLugares", 30);
            foreach (VultoKind kind in Chosen())
            {
                if (kind == VultoKind.Scope) yield return Scope(6f);
                if (kind == VultoKind.Lightning)
                {
                    Clock(true, 0.4f);
                    AutoPilot6CLIMA.Force(WeatherKind.Storm, 60f);
                    yield return new WaitForSeconds(2f);
                }
                int hits = 0;
                int tried = 0;
                float total = 0f;
                float worst = 0f;
                string misses = string.Empty;
                for (int s = 0; s < seats.Count && tried < most; s++)
                {
                    tried++;
                    yield return Sit(seats[s]);
                    float began = Time.time;
                    float nextTurn = 0f;
                    float speed = 130f;
                    bool found = false;
                    while (!found && Time.time < began + limit)
                    {
                        IEnumerator search = null;
                        while (Time.time < began + limit)
                        {
                            if (Time.time > nextTurn)
                            {
                                bool scoped = kind == VultoKind.Scope;
                                nextTurn = Time.time + Between(0.8f, 2f);
                                goalYaw = (scoped ? seats[s].yaw + Between(-35f, 35f) : yaw + Between(-130f, 130f));
                                goalPitch = scoped ? Between(0f, 12f) : Between(-4f, 6f);
                                speed = scoped ? Between(6f, 22f) : Between(60f, 190f);
                            }
                            Aim(speed);
                            yield return new WaitForEndOfFrame();
                            viewer.Refresh(player, player.cameraRig.worldCamera, Time.deltaTime);
                            if (search == null) search = spots.Search(kind);
                            double sliced = Time.realtimeSinceStartupAsDouble;
                            bool alive = true;
                            while (alive && Time.realtimeSinceStartupAsDouble - sliced < 0.00025)
                            {
                                alive = search.MoveNext();
                                if (spots.waiting) break;
                            }
                            if (alive) continue;
                            search = null;
                            if (!spots.success) continue;
                            found = true;
                            break;
                        }
                        if (search != null) spots.Stop();
                    }
                    if (found)
                    {
                        hits++;
                        float spent = Time.time - began;
                        total += spent;
                        worst = Mathf.Max(worst, spent);
                    }
                    else misses += $" {seats[s].label}({spots.refusal})";
                }
                Say($"CHANCE {kind}: {hits}/{tried} lugares, media {(hits > 0 ? total / hits : 0f):0.0} s, pior {worst:0.0} s; contas {string.Join(" ", spots.tally)}; sem lugar em:{misses}");
                System.Array.Clear(spots.tally, 0, spots.tally.Length);
                wantAim = false;
            }
            lens.Close();
        }
    }
}
