using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot71GARAGEMRevisao
    {
        const float labHeight = 300f;
        static readonly string[] kinds = { "colheitadeira", "trator", "carro", "picape", "jipe", "caminhao", "caminhao_misseis", "apc", "tanque", "helicoptero", "heli_militar", "heli_carga" };

        sealed class Trial
        {
            public string name;
            public string kind;
            public int seat;
            public string twist = string.Empty;
        }

        static Keyboard keyboard;
        static int passed;
        static int failed;
        static int running;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            keyboard = null;
            passed = 0;
            failed = 0;
            running = 0;
        }

        internal static void Register()
        {
            Mode("garagemLugares", Seats);
            AutoPilot.ShareMode("garagemLugares");
            Mode("garagemTelas", Screens);
        }

        static void Mode(string flag, System.Func<AutoPilot, PlayerAgent, IEnumerator> run)
        {
            AutoPilot.RegisterMode(flag, (pilot, player, t) =>
            {
                if (t > 2f && pilot.Once(flag)) pilot.StartCoroutine(run(pilot, player));
            });
        }

        static void Check(AutoPilot pilot, string name, bool ok, string detail)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK " : "FALHA ") + name + ": " + detail);
        }

        static void Hold(bool down) => InputSystem.QueueStateEvent(keyboard, down ? new KeyboardState(Key.F) : new KeyboardState());

        static void Slab()
        {
            GameObject slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slab.layer = Layers.world;
            slab.transform.position = new Vector3(0f, labHeight - 0.5f, 0f);
            slab.transform.localScale = new Vector3(700f, 1f, 400f);
        }

        static void Watch(PlayerAgent player, Vector3 target)
        {
            Vector3 way = target - player.eyePosition;
            if (way.sqrMagnitude < 0.01f) return;
            Vector3 angles = Quaternion.LookRotation(way).eulerAngles;
            player.motor.Face(angles.y, Mathf.DeltaAngle(0f, angles.x));
        }

        static IEnumerator Press(PlayerAgent player)
        {
            while (true)
            {
                yield return null;
                if (player == null || !player.seat.isPosed) continue;
                Vehicle ride = player.seat.vehicle;
                Vector3 chair = player.seat.posture.anchor.position;
                bool roll = ride != null && ride.kind == "jipe" && player.seat.isDriver;
                if (roll) GameInput.simulatedMove = new Vector2(0f, 1f);
                yield return new WaitForSeconds(roll ? 2.5f : 0.9f);
                if (!player.seat.isPosed) continue;
                Hold(true);
                float pressed = Time.time;
                while (Time.time - pressed < 0.15f)
                {
                    if (!player.seat.isBusy) Watch(player, ride != null ? ride.NearestPoint(player.eyePosition) : chair);
                    yield return null;
                }
                Hold(false);
                float left = Time.time;
                while (Time.time - left < 0.9f)
                {
                    if (!player.seat.isBusy) Watch(player, ride != null ? ride.NearestPoint(player.eyePosition) : chair);
                    yield return null;
                }
                GameInput.simulatedMove = Vector2.zero;
            }
        }

        static List<Trial> Trials()
        {
            var list = new List<Trial>();
            foreach (string kind in kinds)
            {
                Vehicle prefab = VehicleSystem.instance.PrefabOf(kind);
                for (int i = 0; i < prefab.seats.Length; i++) list.Add(new Trial { name = kind + " lugar " + i, kind = kind, seat = i, twist = kind == "jipe" && i == 0 ? "andando" : string.Empty });
            }
            list.Add(new Trial { name = "passageiro com o carro andando", kind = "carro", seat = 1, twist = "empurrado" });
            list.Add(new Trial { name = "carro capotado, motorista", kind = "carro", twist = "capotado" });
            list.Add(new Trial { name = "picape capotada, passageiro", kind = "picape", seat = 1, twist = "capotado" });
            list.Add(new Trial { name = "porta na parede, motorista", kind = "carro", twist = "parede" });
            list.Add(new Trial { name = "porta na parede, passageiro", kind = "picape", seat = 1, twist = "parede" });
            list.Add(new Trial { name = "carro na água rasa", kind = "carro", twist = "raso" });
            list.Add(new Trial { name = "trator na água funda", kind = "trator", twist = "fundo" });
            list.Add(new Trial { name = "cadeira", kind = "cadeira_madeira", twist = "movel" });
            list.Add(new Trial { name = "sofá", kind = "sofa", seat = 1, twist = "movel" });
            list.AddRange(Extras());
            return list;
        }

        static List<Trial> Extras()
        {
            return new List<Trial>
            {
                new Trial { name = "motorista com o carro andando", kind = "carro", twist = "empurrado" },
                new Trial { name = "f18 na pista, lugar 0", kind = "f18", twist = "terra" },
                new Trial { name = "f18 na pista, lugar 1", kind = "f18", seat = 1, twist = "terra" },
                new Trial { name = "b2 na pista, lugar 1", kind = "b2", seat = 1, twist = "terra" }
            };
        }

        static bool Sea(float depth, float turn, out Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            for (float angle = turn; angle < turn + 360f; angle += 5f)
            {
                Vector3 way = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                for (float distance = 250f; distance < terrain.boundaryRadius - 15f; distance += 2f)
                {
                    spot = way * distance;
                    float below = terrain.seaLevel - terrain.GetHeight(spot.x, spot.z);
                    if (below < depth || below > depth + 0.6f || terrain.IsCaveFootprint(spot.x, spot.z)) continue;
                    spot.y = terrain.GetHeight(spot.x, spot.z) + 0.3f;
                    return true;
                }
            }
            spot = Vector3.zero;
            return false;
        }

        static void Sit(PlayerAgent rider, StructurePiece piece, int seat)
        {
            const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
            typeof(PlayerSeat).GetField("chairFrom", hidden).SetValue(rider.seat, rider.transform.position);
            var link = (Unity.Netcode.NetworkVariable<SeatLink>)typeof(PlayerSeat).GetField("chairLink", hidden).GetValue(rider.seat);
            link.Value = new SeatLink { vehicle = piece.NetworkObjectId, seat = (byte)seat };
        }

        static IEnumerator Serve(AutoPilot pilot, PlayerAgent rider, List<Trial> list, int first, float lane, string who)
        {
            running++;
            for (int n = 0; n < list.Count && rider != null; n++)
            {
                Trial trial = list[(n + first) % list.Count];
                var spot = new Vector3(-200f, labHeight + 0.1f, lane);
                Quaternion turn = Quaternion.identity;
                var props = new List<GameObject>();
                bool found = true;
                if (trial.twist == "raso") found = Sea(1.2f, lane, out spot);
                if (trial.twist == "fundo") found = Sea(7f, lane, out spot);
                if (trial.twist == "terra")
                {
                    float yaw = 0f;
                    found = AirStrip.all.Count > 0;
                    if (found)
                    {
                        spot = AirStrip.all[0].middle;
                        yaw = AirStrip.all[0].yaw;
                    }
                    else found = VehicleSystem.FindStrip(out spot, out yaw);
                    turn = Quaternion.Euler(0f, yaw, 0f);
                    spot += turn * new Vector3(0f, 0.1f, lane > 0f ? 45f : 0f);
                }
                if (!found)
                {
                    Check(pilot, who + " " + trial.name, false, "sem lugar para testar");
                    continue;
                }
                Vehicle vehicle = null;
                StructurePiece piece = null;
                if (trial.twist == "movel")
                {
                    piece = Game.building.ServerSpawnFor(Game.data.buildCatalog.Find(trial.kind), spot, turn, rider);
                    rider.ServerTeleport(spot + new Vector3(0f, 0.1f, 1.4f), 180f);
                }
                else
                {
                    vehicle = VehicleSystem.instance.Spawn(trial.kind, spot, turn, Swatch.ClothRed);
                    vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
                }
                if (trial.twist == "capotado") vehicle.ServerPlace(spot + Vector3.up * (vehicle.shape.max.y + 0.2f), Quaternion.Euler(0f, 0f, 180f), Vector3.zero);
                if (trial.twist == "parede")
                {
                    float side = vehicle.seats[trial.seat].anchor.localPosition.x < 0f ? -1f : 1f;
                    GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    wall.layer = Layers.world;
                    wall.transform.position = spot + new Vector3(side * (vehicle.shape.extents.x + 0.3f), 2f, 0f);
                    wall.transform.localScale = new Vector3(0.2f, 4f, 16f);
                    props.Add(wall);
                }
                yield return new WaitForSeconds(trial.twist == "capotado" || trial.twist == "terra" ? 2f : 0.7f);
                bool sat = false;
                float pace = 0f;
                if (vehicle != null) rider.seat.ServerEnter(vehicle, trial.seat);
                else Sit(rider, piece, trial.seat);
                float start = Time.time;
                yield return null;
                sat = rider.seat.isBusy;
                while (rider != null && rider.seat.isBusy && Time.time - start < 6f)
                {
                    if (vehicle != null) pace = vehicle.speed;
                    if (trial.twist == "empurrado" && vehicle.simulates) vehicle.body.linearVelocity = new Vector3(0f, vehicle.body.linearVelocity.y, 9f);
                    yield return null;
                }
                if (rider == null) break;
                float took = Time.time - start;
                bool outside = !rider.seat.isBusy;
                float until = Time.time + 1.3f;
                while (Time.time < until)
                {
                    if (rider.seat.isBusy) outside = false;
                    yield return null;
                }
                Physics.SyncTransforms();
                Vector3 feet = rider.transform.position;
                Collider[] inside = Physics.OverlapCapsule(feet + Vector3.up * 0.45f, feet + Vector3.up * 1.4f, 0.2f, Layers.groundMask | Layers.vehicleHullMask, QueryTriggerInteraction.Ignore);
                bool wet = trial.twist == "raso" || trial.twist == "fundo";
                bool firm = wet || trial.twist == "terra" ? feet.y > Game.terrain.GetHeight(feet.x, feet.z) - 0.5f : feet.y > labHeight - 0.3f;
                bool locked = vehicle != null && vehicle.isLocked;
                Check(pilot, who + " " + trial.name, sat && outside && inside.Length == 0 && firm && !locked && rider.isAlive, "sentou " + sat + ", ficou fora " + outside + " em " + took.ToString("F1") + " s, a " + (pace * 3.6f).ToString("F0") + " km/h, preso em " + (inside.Length > 0 ? inside[0].name : "nada") + ", no lugar " + firm + ", trancou " + locked + ", a " + Vector3.Distance(feet, vehicle != null ? vehicle.transform.position : spot).ToString("F1") + " m");
                foreach (GameObject prop in props) Object.Destroy(prop);
                if (rider.seat.isBusy) rider.seat.ServerLeaveTo(new Vector3(-180f, labHeight + 0.1f, lane), 0f);
                else rider.ServerTeleport(new Vector3(-180f, labHeight + 0.1f, lane), 0f);
                yield return new WaitForSeconds(0.3f);
                if (vehicle != null && vehicle.IsSpawned) vehicle.NetworkObject.Despawn(true);
                if (piece != null) piece.ServerDestroy(false);
                yield return new WaitForSeconds(0.2f);
            }
            running--;
        }

        static IEnumerator Seats(AutoPilot pilot, PlayerAgent player)
        {
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            keyboard = InputSystem.AddDevice<Keyboard>("TesteTeclado");
            Slab();
            pilot.StartCoroutine(Press(player));
            if (!Game.isHost) yield break;
            player.vitals.godMode = true;
            yield return Returns(pilot, player);
            List<Trial> list = Trials();
            player.ServerTeleport(new Vector3(-180f, labHeight + 0.1f, 60f), 0f);
            yield return new WaitForSeconds(1f);
            pilot.StartCoroutine(Serve(pilot, player, list, 0, 60f, "anfitrião"));
            float limit = Time.time + 60f;
            PlayerAgent guest = null;
            while (guest == null && Time.time < limit)
            {
                guest = Game.players.FirstOrDefault(one => one != player && one.IsSpawned && one.isIdentified);
                yield return null;
            }
            if (guest == null) Check(pilot, "convidado", false, "não entrou");
            else
            {
                guest.vitals.godMode = true;
                yield return new WaitForSeconds(4f);
                guest.ServerTeleport(new Vector3(-180f, labHeight + 0.1f, -60f), 0f);
                yield return new WaitForSeconds(2f);
                yield return Serve(pilot, guest, list, list.Count / 2, -60f, "convidado");
            }
            while (running > 0) yield return null;
            pilot.Note("REVISAO total OK=" + passed + " FALHA=" + failed);
            pilot.Leave();
        }

        static IList Entries() => (IList)typeof(VehicleSystem).GetField("entries", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(VehicleSystem.instance);

        static bool Sight(Vector3 target, out Vector3 stand)
        {
            for (int i = 0; i < 400; i++)
            {
                Vector3 at = target + Quaternion.Euler(0f, i * 37f, 0f) * Vector3.forward * (150f + i * 0.4f);
                at.y = Game.terrain.GetHeight(at.x, at.z) + 0.1f;
                stand = at;
                if (at.y > Game.terrain.seaLevel + 0.5f && !Game.pois.IsInsidePoi(at, 4f) && !Game.terrain.IsCaveFootprint(at.x, at.z)) return true;
            }
            stand = target;
            return false;
        }

        static IEnumerator Returns(AutoPilot pilot, PlayerAgent player)
        {
            object entry = null;
            FieldInfo spotField = null;
            FieldInfo liveField = null;
            Vector3 stand = Vector3.zero;
            Vector3 target = Vector3.zero;
            foreach (object one in Entries())
            {
                spotField = one.GetType().GetField("spot");
                liveField = one.GetType().GetField("live");
                target = ((VehicleSpot)spotField.GetValue(one)).position;
                if (liveField.GetValue(one) as Vehicle == null || !Sight(target, out stand)) continue;
                entry = one;
                break;
            }
            if (entry == null)
            {
                Check(pilot, "volta sem ninguém ver", false, "nenhuma vaga com vista livre");
                yield break;
            }
            float yaw = Quaternion.LookRotation(target - stand).eulerAngles.y;
            player.ServerTeleport(stand, yaw);
            yield return new WaitForSeconds(1f);
            var live = (Vehicle)liveField.GetValue(entry);
            string kind = live.kind;
            VehicleSystem.instance.ServerDestroyed(live);
            live.NetworkObject.Despawn(true);
            entry.GetType().GetField("returnsAt").SetValue(entry, Time.timeAsDouble);
            yield return null;
            float until = Time.time + 7f;
            bool shown = false;
            while (Time.time < until)
            {
                player.motor.Face(yaw, 0f);
                shown |= liveField.GetValue(entry) as Vehicle != null;
                yield return null;
            }
            Check(pilot, "não aparece à vista", !shown, kind + " a " + Vector3.Distance(stand, target).ToString("F0") + " m, olhando");
            until = Time.time + 7f;
            while (Time.time < until && liveField.GetValue(entry) as Vehicle == null)
            {
                player.motor.Face(yaw + 180f, 0f);
                yield return null;
            }
            Check(pilot, "volta de costas", liveField.GetValue(entry) as Vehicle != null, kind);
        }

        static void Rekey(string from, string to)
        {
            GameInput.Binding binding = GameInput.Bindings.FirstOrDefault(one => !one.pad && one.defaultPath.EndsWith("/" + from, System.StringComparison.OrdinalIgnoreCase));
            if (binding != null) GameInput.Rebind(binding, "<Keyboard>/" + to);
        }

        static void Resize(AutoPilot pilot, int width, int height)
        {
            FieldInfo field = typeof(AutoPilot).GetField("capture", BindingFlags.NonPublic | BindingFlags.Instance);
            var texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            texture.Create();
            Game.pixels.screenCamera.targetTexture = texture;
            field.SetValue(pilot, texture);
        }

        static IEnumerator Screens(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            keyboard = InputSystem.AddDevice<Keyboard>("TesteTeclado");
            Slab();
            yield return Returns(pilot, player);
            Vector3 home = player.transform.position;
            Coroutine press = pilot.StartCoroutine(Press(player));
            yield return Serve(pilot, player, Extras(), 0, 60f, "anfitrião");
            pilot.StopCoroutine(press);
            player.ServerTeleport(home, 0f);
            yield return new WaitForSeconds(2f);
            Game.world.SkipToDay();
            Game.world.cycleAnchor.Value -= Game.world.dayLength.Value * 0.42f;
            GameInput.KeepBindingsInSession();
            GameInput.ReloadBindings();
            GameSettings.vehicleKeys = true;
            pilot.GiveKit(player);
            yield return new WaitForSeconds(6f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            var sizes = new[] { new Vector2Int(1024, 768), new Vector2Int(1280, 720), new Vector2Int(3440, 1440) };
            var shots = new[] { ("heli_militar", 0), ("heli_carga", 0), ("f18", 0), ("carro", 1), ("tanque", 1) };
            for (int round = 0; round < 2; round++)
            {
                foreach ((string kind, int seat) in shots)
                {
                    if (round == 1 && kind != "heli_carga" && kind != "carro") continue;
                    Vehicle vehicle = VehicleSystem.instance.ServerSpawnAdmin(kind, player.transform);
                    if (vehicle == null)
                    {
                        Check(pilot, kind, false, "sem espaço");
                        continue;
                    }
                    yield return new WaitForSeconds(0.6f);
                    player.seat.ServerEnter(vehicle, seat);
                    Game.ui.hud.Notify("Aviso de teste para ver a pilha da direita", UiTheme.accent);
                    Game.ui.hud.Notify("Outro aviso de teste, um pouco mais comprido que o primeiro", UiTheme.good);
                    foreach (Vector2Int size in sizes)
                    {
                        Resize(pilot, size.x, size.y);
                        yield return new WaitForSeconds(1.2f);
                        yield return new WaitForEndOfFrame();
                        pilot.Shot((round == 0 ? "padrao_" : "trocadas_") + kind + seat + "_" + size.x);
                    }
                    pilot.Note(kind + " " + seat + ": " + System.Text.RegularExpressions.Regex.Replace(vehicle.SeatHints(seat), "<[^>]*>", string.Empty));
                    player.seat.ServerLeave(vehicle.CurrentPose());
                    yield return new WaitForSeconds(0.4f);
                    vehicle.NetworkObject.Despawn(true);
                    yield return new WaitForSeconds(0.3f);
                }
                Rekey("f", "rightBracket");
                Rekey("v", "pageDown");
                Rekey("leftShift", "rightCtrl");
                Rekey("w", "upArrow");
                Rekey("a", "numpad4");
            }
            pilot.Leave();
        }
    }
}
