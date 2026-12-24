using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot7AR
    {
        static Vector2 move;
        static bool rise;
        static bool sink;
        static bool boost;
        static bool firing;
        static bool aiming;
        static int passed;
        static int failed;
        static bool started;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Register()
        {
            Still();
            started = false;
            passed = 0;
            failed = 0;
            Mode("arVoo", Flight, null);
            Mode("arFotos", Photos, null);
            Mode("arGancho", Hook, null);
            Mode("arGanchoNet", HookHost, HookGuest);
            Mode("arArmas", Weapons, null);
            Mode("arVooNet", FlyHost, FlyGuest);
            Mode("arTarde", LateHost, LateGuest);
            Mode("arMundo", World, null);
            Mode("arSementes", Seeds, null);
            Mode("arLab", Lab, null);
            Mode("dupla", EveningHost, EveningGuest);
            Mode("duplaB", DuelHost, DuelGuest);
            Mode("arMissil", Missiles, null);
            Mode("arGuarda", Stored, null);
            Mode("arEstradas", Roads, null);
            Mode("arMissilNet", MissileHost, MissileGuest);
            Mode("telas", Screens, null);
            Mode("parque", Park, null);
            Register71();
        }

        static void Still()
        {
            move = Vector2.zero;
            rise = false;
            sink = false;
            boost = false;
            firing = false;
            aiming = false;
        }

        static void Mode(string flag, System.Func<AutoPilot, PlayerAgent, IEnumerator> host, System.Func<AutoPilot, PlayerAgent, IEnumerator> guest)
        {
            AutoPilot.RegisterMode(flag, (pilot, player, t) =>
            {
                if (!started && t > 2f)
                {
                    started = true;
                    System.Func<AutoPilot, PlayerAgent, IEnumerator> run = Game.isHost ? host : guest;
                    if (run != null) pilot.StartCoroutine(run(pilot, player));
                }
                GameInput.simulatedMove = move;
                GameInput.simulatedRise = rise;
                GameInput.simulatedCrouch = sink;
                GameInput.simulatedSprint = boost;
                GameInput.simulatedFire = firing;
                GameInput.simulatedAim = aiming;
            });
            if (guest != null) AutoPilot.ShareMode(flag);
        }

        static void Check(AutoPilot pilot, string name, bool ok, string detail)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK " : "FALHA ") + name + ": " + detail);
            Debug.Log("[AR] " + (ok ? "OK " : "FALHA ") + name + ": " + detail);
        }

        static void End(AutoPilot pilot)
        {
            Still();
            pilot.Note("AR total OK=" + passed + " FALHA=" + failed);
            pilot.Leave();
        }

        static IEnumerator Until(System.Func<bool> ready, float limit)
        {
            float start = Time.time;
            while (!ready() && Time.time - start < limit) yield return null;
        }

        static void Noon()
        {
            if (Game.world == null) return;
            Game.world.SkipToDay();
            Game.world.cycleAnchor.Value -= Game.world.dayLength.Value * 0.42f;
        }

        static void Face(PlayerAgent player, Vector3 target)
        {
            Vehicle ride = player.seat.isSeated ? player.seat.vehicle : null;
            Vector3 way = target - (ride != null ? ride.center : player.eyePosition);
            player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Asin(Mathf.Clamp(way.normalized.y, -1f, 1f)) * Mathf.Rad2Deg);
        }

        static IEnumerator Board(AutoPilot pilot, PlayerAgent player, Vehicle vehicle, int seat = 0)
        {
            player.ServerTeleport(vehicle.transform.TransformPoint(new Vector3(-vehicle.shape.extents.x - 1.2f, 0.3f, vehicle.shape.center.z)), vehicle.transform.eulerAngles.y + 90f);
            yield return new WaitForSeconds(0.5f);
            player.seat.ServerEnter(vehicle, seat);
            yield return Until(() => player.seat.isSeated, 3f);
            if (!player.seat.isSeated) pilot.Note("nao sentou em " + vehicle.displayName);
        }

        static Vehicle Make(string kind, Vector3 position, float yaw)
        {
            Vehicle prefab = VehicleSystem.instance.PrefabOf(kind);
            if (prefab == null) return null;
            Swatch paint = prefab.paints.Length > 0 ? prefab.paints[0] : default;
            Vehicle made = VehicleSystem.instance.Spawn(kind, position, Quaternion.Euler(0f, yaw, 0f), paint);
            if (made == null) return null;
            made.ServerSetup(made.maxHealth, made.tankLiters);
            if (made.armament != null) made.armament.ServerFill();
            return made;
        }

        static IEnumerator Snap(AutoPilot pilot, string name)
        {
            yield return new WaitForEndOfFrame();
            pilot.Shot(name);
            yield return null;
        }

        static void Drone(AutoPilot pilot, string name, Vehicle around, Vector3 offset, float fov = 50f)
        {
            Quaternion level = Quaternion.Euler(0f, around.transform.eulerAngles.y, 0f);
            pilot.DroneShot(name, around.center + level * offset, around.center, fov, 900f);
        }

        static bool Strip(out Vector3 start, out float yaw)
        {
            if (AirStrip.all.Count > 0)
            {
                start = AirStrip.all[0].start;
                yaw = AirStrip.all[0].yaw;
                return true;
            }
            return VehicleSystem.FindStrip(out start, out yaw);
        }

        static IEnumerator Flight(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            player.vitals.godMode = true;
            if (!Strip(out Vector3 start, out float yaw))
            {
                Check(pilot, "pista", false, "nenhuma");
                End(pilot);
                yield break;
            }
            foreach (string kind in new[] { "f16", "f18", "b2" })
            {
                Still();
                var jet = Make(kind, start + Vector3.up * 0.1f, yaw) as VehicleJet;
                Check(pilot, kind + " existe", jet != null, jet != null ? jet.displayName : "sem prefab");
                if (jet == null) continue;
                yield return new WaitForSeconds(1.2f);
                Drone(pilot, kind + "_parado", jet, new Vector3(9f, 3.5f, 11f) * (kind == "b2" ? 1.7f : 1f));
                yield return Board(pilot, player, jet);
                yield return new WaitForSeconds(0.6f);
                player.motor.Face(yaw, 2f);
                yield return Until(() => jet.spool > 0.95f, 6f);
                Vector3 from = jet.transform.position;
                float began = Time.time;
                move = new Vector2(0f, 1f);
                yield return Until(() => !jet.isLanded, 9f);
                float run = Vector3.Distance(from, jet.transform.position);
                Check(pilot, kind + " decola", !jet.isLanded, $"em {run:0} m e {Time.time - began:0.0} s, vida {jet.health01:0.00}");
                yield return new WaitForSeconds(1.2f);
                Drone(pilot, kind + "_decolando", jet, new Vector3(11f, 2f, 12f) * (kind == "b2" ? 1.6f : 1f));
                yield return Snap(pilot, kind + "_tela_decola");
                float low = 999f;
                yield return Until(() => jet == null || jet.altitude > 45f, 12f);
                Check(pilot, kind + " sobe", jet != null && jet.altitude > 40f, jet != null ? $"altura {jet.altitude:0} m, {jet.speed:0} m/s" : "caiu");
                if (jet == null) continue;
                Vector3 kept = jet.SavePosition();
                Check(pilot, kind + " salvo em voo", Vector3.Distance(kept, from) < 4f, $"guardado a {kept.y - Game.terrain.GetHeight(kept.x, kept.z):0.0} m do chao, a {Vector3.Distance(kept, from):0.0} m de onde saiu");
                float turned = 0f;
                float last = jet.heading;
                began = Time.time;
                move = Vector2.zero;
                while (jet != null && Time.time - began < 5f)
                {
                    player.motor.Face(jet.heading + 90f, 0f);
                    turned += Mathf.Abs(Mathf.DeltaAngle(last, jet.heading));
                    last = jet.heading;
                    low = Mathf.Min(low, jet.altitude);
                    if (Time.time - began > 2f && Time.time - began < 2f + Time.deltaTime * 1.5f) Drone(pilot, kind + "_curva", jet, new Vector3(-10f, 5f, 13f) * (kind == "b2" ? 1.6f : 1f));
                    yield return null;
                }
                yield return Snap(pilot, kind + "_tela_curva");
                Check(pilot, kind + " curva", jet != null && turned > 90f, $"{turned / 5f:0} graus/s, altura minima {low:0}, inclinado {(jet != null ? jet.bank : 0f):0}");
                if (jet == null) continue;
                boost = true;
                move = new Vector2(0f, 1f);
                Vector3 home = Vector3.up * 60f;
                began = Time.time;
                while (jet != null && Time.time - began < 5f)
                {
                    Face(player, home + Vector3.up * 20f);
                    yield return null;
                }
                Check(pilot, kind + " turbo", jet != null && jet.speed > jet.fastSpeed, jet != null ? $"{jet.speed:0} m/s" : "caiu");
                if (jet != null) Drone(pilot, kind + "_turbo", jet, new Vector3(-7f, 2.5f, -13f) * (kind == "b2" ? 1.6f : 1f));
                yield return Snap(pilot, kind + "_tela_turbo");
                boost = false;
                move = Vector2.zero;
                low = 999f;
                began = Time.time;
                while (jet != null && jet.isRunnable && Time.time - began < 7f)
                {
                    player.motor.Face(jet.heading, 35f);
                    low = Mathf.Min(low, jet.altitude);
                    yield return null;
                }
                Check(pilot, kind + " olhar para o chao nao derruba", jet != null && jet.isRunnable && !jet.isLanded, $"altura minima {low:0.0}, vida {(jet != null ? jet.health01 : 0f):0.00}");
                if (jet == null || !jet.isRunnable) continue;
                began = Time.time;
                while (jet != null && jet.isRunnable && Time.time - began < 24f)
                {
                    player.motor.Face(Mathf.Atan2(jet.transform.position.x, jet.transform.position.z) * Mathf.Rad2Deg, -4f);
                    if (jet.isLost) break;
                    yield return null;
                }
                float away = jet != null ? new Vector2(jet.transform.position.x, jet.transform.position.z).magnitude : 0f;
                yield return new WaitForSeconds(7f);
                float back = jet != null ? new Vector2(jet.transform.position.x, jet.transform.position.z).magnitude : 0f;
                Check(pilot, kind + " borda do mapa", jet != null && jet.isRunnable && away < Game.terrain.boundaryRadius + 400f, $"chegou a {away:0} m, depois {back:0} m");
                if (jet == null || !jet.isRunnable) continue;
                yield return Approach(pilot, player, jet, start, yaw, kind);
                Still();
                if (player.seat.isSeated) player.seat.ServerLeave(player.seat.vehicle.CurrentPose());
                yield return new WaitForSeconds(0.6f);
                if (jet != null && jet.IsSpawned) jet.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
            End(pilot);
        }

        static IEnumerator Approach(AutoPilot pilot, PlayerAgent player, VehicleJet jet, Vector3 start, float yaw, string kind)
        {
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            Vector3 gate = start - way * 330f + Vector3.up * 62f;
            float began = Time.time;
            while (jet != null && jet.isRunnable && Time.time - began < 45f)
            {
                Face(player, gate);
                Vector3 gap = gate - jet.transform.position;
                gap.y = 0f;
                if (gap.magnitude < 70f) break;
                yield return null;
            }
            if (jet == null || !jet.isRunnable)
            {
                Check(pilot, kind + " pousa", false, "caiu indo para a pista");
                yield break;
            }
            began = Time.time;
            bool shot = false;
            Vector3 touch = start + way * 14f + Vector3.up;
            while (jet != null && jet.isRunnable && !jet.isLanded && Time.time - began < 40f)
            {
                float left = Vector3.Dot(touch - jet.transform.position, way);
                if (left > 30f) Face(player, touch);
                else player.motor.Face(yaw, 3f);
                move = left < 230f ? new Vector2(0f, -1f) : Vector2.zero;
                if (!shot && jet.altitude < 9f)
                {
                    shot = true;
                    Drone(pilot, kind + "_pousando", jet, new Vector3(10f, 2f, 14f) * (kind == "b2" ? 1.6f : 1f));
                    yield return Snap(pilot, kind + "_tela_pouso");
                }
                yield return null;
            }
            bool down = jet != null && jet.isRunnable && jet.isLanded;
            Vector3 side = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            float aside = down ? Vector3.Dot(jet.transform.position - start, side) : 999f;
            float along = down ? Vector3.Dot(jet.transform.position - start, way) : 999f;
            Check(pilot, kind + " pousa", down, down ? $"a {along:0} m do comeco da pista, {aside:0.0} m do meio, vida {jet.health01:0.00}" : "nao pousou, altura " + (jet != null ? jet.altitude.ToString("0") : "caiu"));
            if (!down) yield break;
            move = new Vector2(0f, -1f);
            yield return Until(() => jet == null || jet.speed < 1f, 12f);
            float stop = jet != null ? Vector3.Dot(jet.transform.position - start, way) : 999f;
            Check(pilot, kind + " freia", jet != null && jet.speed < 1.5f && jet.isRunnable, $"parou a {stop:0} m, vida {(jet != null ? jet.health01 : 0f):0.00}");
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            player.vitals.godMode = true;
            if (Game.pois.TryFind(PoiKind.Airfield, out PoiInfo field))
            {
                float yaw = AirStrip.all.Count > 0 ? AirStrip.all[0].yaw - 90f : 0f;
                Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
                player.ServerTeleport(field.position + turn * new Vector3(0f, 0.3f, 10f), yaw + 180f);
                yield return new WaitForSeconds(3f);
                (string name, Vector3 from, Vector3 to, float fov)[] views =
                {
                    ("alto", new Vector3(60f, 95f, 110f), new Vector3(0f, 0f, -6f), 55f), ("cima", new Vector3(0f, 190f, 1f), Vector3.zero, 52f), ("pista", new Vector3(-82f, 7f, -34f), new Vector3(20f, 1f, -34f), 55f), ("patio", new Vector3(28f, 9f, -16f), new Vector3(-24f, 3f, 16f), 62f), ("hangares", new Vector3(-20f, 2.4f, -8f), new Vector3(-24f, 3.4f, 24f), 74f), ("b2", new Vector3(-34f, 3f, 3f), new Vector3(-45f, 2.6f, 22f), 66f), ("caca1", new Vector3(-14f, 2.2f, 8f), new Vector3(-20f, 2f, 21f), 62f), ("caca2", new Vector3(8f, 2.2f, 7f), new Vector3(14.5f, 2f, 21f), 62f), ("helipontos", new Vector3(36f, 6f, -16f), new Vector3(53f, 2f, 3f), 62f), ("torre", new Vector3(14f, 6f, 2f), new Vector3(31f, 6f, 23f), 56f), ("cabine", new Vector3(30.6f, 10.2f, 25.6f), new Vector3(35f, 9.3f, 21f), 82f), ("portao", new Vector3(-12f, 5f, 62f), new Vector3(2f, 2f, 34f), 60f)
                };
                foreach ((string name, Vector3 from, Vector3 to, float fov) in views)
                {
                    pilot.DroneShot("campo_" + name, field.position + turn * from, field.position + turn * to, fov, 900f);
                    yield return null;
                }
                Game.world.cycleAnchor.Value -= Game.world.dayLength.Value * 0.62f;
                yield return new WaitForSeconds(2f);
                pilot.DroneShot("noite_patio", field.position + turn * new Vector3(28f, 9f, -16f), field.position + turn * new Vector3(-24f, 3f, 16f), 62f, 900f);
                pilot.DroneShot("noite_pista", field.position + turn * new Vector3(-82f, 7f, -34f), field.position + turn * new Vector3(20f, 1f, -34f), 55f, 900f);
                Noon();
                yield return new WaitForSeconds(1f);
            }
            else pilot.Note("sem base aerea neste mundo");
            yield return Cabins(pilot, player);
            End(pilot);
        }

        static IEnumerator Cabins(AutoPilot pilot, PlayerAgent player)
        {
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            string[] kinds = { "f16", "f18", "b2", "heli_militar", "heli_carga" };
            for (int i = 0; i < kinds.Length; i++)
            {
                Vehicle made = Make(kinds[i], start + way * 30f + Vector3.up * 0.1f, yaw);
                if (made == null)
                {
                    Check(pilot, kinds[i], false, "sem prefab");
                    continue;
                }
                float size = kinds[i] == "b2" ? 1.8f : kinds[i] == "heli_carga" ? 1.4f : 1f;
                yield return new WaitForSeconds(1.4f);
                Drone(pilot, "modelo_" + kinds[i] + "_frente", made, new Vector3(8f, 3f, 10f) * size, 46f);
                Drone(pilot, "modelo_" + kinds[i] + "_tras", made, new Vector3(-8f, 4f, -10f) * size, 46f);
                yield return Board(pilot, player, made);
                yield return new WaitForSeconds(1f);
                yield return Snap(pilot, "tela_" + kinds[i]);
                Drone(pilot, "piloto_" + kinds[i], made, new Vector3(3.2f, 1.9f, 5.4f) * size, 46f);
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.8f);
                yield return Snap(pilot, "cabine_" + kinds[i]);
                player.motor.Face(yaw - 35f, 24f);
                yield return new WaitForSeconds(0.4f);
                yield return Snap(pilot, "cabine_baixo_" + kinds[i]);
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.3f);
                if (made.seats.Length > 1)
                {
                    player.seat.ServerLeave(made.CurrentPose());
                    yield return new WaitForSeconds(0.5f);
                    yield return Board(pilot, player, made, made.seats.Length - 1);
                    GameInput.SimulatePress(GameButton.Perspective);
                    yield return new WaitForSeconds(0.8f);
                    yield return Snap(pilot, "cabine_outro_" + kinds[i]);
                    GameInput.SimulatePress(GameButton.Perspective);
                    yield return new WaitForSeconds(0.2f);
                }
                if (player.seat.isSeated) player.seat.ServerLeave(made.CurrentPose());
                yield return new WaitForSeconds(0.4f);
                made.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.3f);
            }
        }

        static bool FlatSpot(Vector3 around, float from, out Vector3 spot)
        {
            for (int i = 0; i < 160; i++)
            {
                float angle = i * 2.39996f;
                float distance = from + i * 1.4f;
                spot = new Vector3(around.x + Mathf.Cos(angle) * distance, 0f, around.z + Mathf.Sin(angle) * distance);
                if (!VehicleHeli.PadClear(spot)) continue;
                spot.y = Game.terrain.GetHeight(spot.x, spot.z) + 0.1f;
                return true;
            }
            spot = around;
            return false;
        }

        static IEnumerator Hook(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            var heli = Make("heli_carga", start + way * 20f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
            Check(pilot, "helicoptero de carga", heli != null, "existe");
            if (heli == null)
            {
                End(pilot);
                yield break;
            }
            yield return new WaitForSeconds(1f);
            string[] victims = { "carro", "caminhao", "f16", "helicoptero", "apc" };
            string[] line = System.Environment.GetCommandLineArgs();
            int asked = System.Array.IndexOf(line, "-presas");
            if (asked >= 0 && asked + 1 < line.Length) victims = line[asked + 1].Split(',');
            for (int i = 0; i < victims.Length; i++)
            {
                Vector3 place = start + way * 62f + Vector3.up * 0.1f;
                Vehicle prey = Make(victims[i], place, yaw + 40f);
                if (prey == null) continue;
                yield return new WaitForSeconds(1.2f);
                if (!player.seat.isSeated) yield return Board(pilot, player, heli);
                yield return Until(() => heli.spool > 0.99f, 8f);
                yield return Hover(player, heli, prey, 7.5f, 24f);
                yield return Until(() => heli.target == prey, 4f);
                Check(pilot, victims[i] + " na mira do gancho", heli.target == prey, $"altura {heli.altitude:0.0}");
                yield return Snap(pilot, "gancho_mira_" + victims[i]);
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return Until(() => heli.cargo == prey, 2f);
                Check(pilot, victims[i] + " fisgado", heli.cargo == prey && prey.isTowed, $"dono da simulacao igual={prey.OwnerClientId == heli.OwnerClientId}");
                rise = true;
                yield return Until(() => heli.altitude > 26f, 12f);
                rise = false;
                float bottom = prey.transform.position.y - Game.terrain.GetHeight(prey.transform.position.x, prey.transform.position.z);
                Check(pilot, victims[i] + " no ar", bottom > 10f, $"carga a {bottom:0.0} m do chao");
                Vector3 kept = prey.SavePosition();
                Check(pilot, victims[i] + " salvo no gancho", kept.y - Game.terrain.GetHeight(kept.x, kept.z) < 1f, $"guardado a {kept.y - Game.terrain.GetHeight(kept.x, kept.z):0.0} m do chao");
                player.motor.Face(yaw + 180f * i, 12f);
                yield return new WaitForSeconds(1.5f);
                move = new Vector2(0f, 1f);
                float most = 0f;
                float stretch = 0f;
                float began = Time.time;
                while (Time.time - began < 3.2f)
                {
                    Vector3 rope = heli.winchPoint - prey.roofPoint;
                    most = Mathf.Max(most, Vector3.Angle(Vector3.up, rope));
                    stretch = Mathf.Max(stretch, rope.magnitude);
                    yield return null;
                }
                Drone(pilot, "gancho_voo_" + victims[i], heli, new Vector3(16f, 1f, 12f), 56f);
                yield return Snap(pilot, "gancho_tela_" + victims[i]);
                move = Vector2.zero;
                yield return new WaitForSeconds(3f);
                Vector3 hang = heli.winchPoint - prey.roofPoint;
                float calm = Vector3.Angle(Vector3.up, hang);
                Check(pilot, victims[i] + " balanca", most > 2f && most < 75f && stretch < 9f, $"angulo maximo {most:0}, corda maxima {stretch:0.0} m, parado {calm:0} graus, tombo {Vector3.Angle(prey.transform.up, Vector3.up):0}");
                float before = prey.health01;
                sink = true;
                yield return Until(() => prey.transform.position.y - Game.terrain.GetHeight(prey.transform.position.x, prey.transform.position.z) < 0.8f || prey.speed < 0.1f && heli.altitude < 8f, 30f);
                yield return new WaitForSeconds(0.8f);
                sink = false;
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return Until(() => heli.cargo == null, 2f);
                yield return new WaitForSeconds(1.5f);
                Check(pilot, victims[i] + " solto", heli.cargo == null && !prey.isTowed && prey.isRunnable, $"vida {before:0.00} para {prey.health01:0.00}, dono servidor={prey.IsOwnedByServer}");
                if (prey.IsSpawned) prey.NetworkObject.Despawn(true);
                rise = true;
                yield return new WaitForSeconds(1.5f);
                rise = false;
            }
            End(pilot);
        }

        static IEnumerator Hover(PlayerAgent player, VehicleHeli heli, Vehicle prey, float above, float limit)
        {
            float began = Time.time;
            while (Time.time - began < limit)
            {
                Vector3 winch = heli is VehicleHeliCarga crane ? crane.winchPoint : heli.center;
                Vector3 gap = prey.roofPoint - winch;
                Vector3 flat = new Vector3(gap.x, 0f, gap.z);
                float lift = above - (heli.transform.position.y - prey.transform.position.y);
                rise = lift > 0.8f;
                sink = lift < -0.8f && flat.magnitude < 14f;
                Vector3 local = Quaternion.Inverse(Quaternion.Euler(0f, heli.transform.eulerAngles.y, 0f)) * (flat * 0.16f - new Vector3(heli.velocity.x, 0f, heli.velocity.z) * 0.12f);
                bool clear = heli.altitude > 4f;
                move = clear ? Vector2.ClampMagnitude(new Vector2(local.x, local.z), 1f) : Vector2.zero;
                if (flat.magnitude < 1.3f && Mathf.Abs(lift) < 1.2f && heli.speed < 1.6f) break;
                yield return null;
            }
            Vector2 none = Vector2.zero;
            move = none;
            rise = false;
            sink = false;
        }

        static PlayerAgent Other(PlayerAgent self)
        {
            for (int i = Game.players.Count - 1; i >= 0; i--)
            {
                PlayerAgent candidate = Game.players[i];
                if (candidate != null && candidate != self && candidate.IsSpawned) return candidate;
            }
            return null;
        }

        static IEnumerator HookHost(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            PlayerAgent guest = null;
            yield return Until(() => (guest = Other(player)) != null && guest.isIdentified, 90f);
            yield return new WaitForSeconds(25f);
            Check(pilot, "convidado", guest != null, "entrou");
            if (guest == null)
            {
                End(pilot);
                yield break;
            }
            yield return new WaitForSeconds(3f);
            guest.vitals.godMode = true;
            player.vitals.godMode = true;
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            var heli = Make("heli_carga", start + way * 20f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
            Vehicle car = Make("carro", start + way * 62f + Vector3.up * 0.1f, yaw + 40f);
            yield return new WaitForSeconds(1f);
            guest.ServerTeleport(car.transform.position + car.transform.right * -2f, 0f);
            yield return new WaitForSeconds(1.5f);
            guest.seat.ServerEnter(car, 0);
            yield return new WaitForSeconds(2f);
            Check(pilot, "convidado dirige", car.driver == guest && car.OwnerClientId == guest.OwnerClientId, $"dono {car.OwnerClientId}");
            yield return Board(pilot, player, heli);
            yield return Until(() => heli.spool > 0.99f, 8f);
            yield return Hover(player, heli, car, 7.5f, 26f);
            yield return Until(() => heli.target == car, 4f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Until(() => heli.cargo == car, 3f);
            Check(pilot, "fisga carro com gente", heli.cargo == car && car.OwnerClientId == heli.OwnerClientId && car.driver == guest, $"dono {car.OwnerClientId}, motorista no banco={car.driver == guest}");
            rise = true;
            yield return Until(() => heli.altitude > 28f, 14f);
            rise = false;
            move = new Vector2(0f, 1f);
            yield return new WaitForSeconds(5f);
            float high = car.transform.position.y - Game.terrain.GetHeight(car.transform.position.x, car.transform.position.z);
            Check(pilot, "leva o convidado", high > 8f && Vector3.Distance(guest.transform.position, car.transform.position) < 4f, $"carro a {high:0.0} m, convidado a {Vector3.Distance(guest.transform.position, car.transform.position):0.0} m do carro");
            move = Vector2.zero;
            yield return new WaitForSeconds(3f);
            sink = true;
            yield return Until(() => car.speed < 0.15f && heli.altitude < 9f, 30f);
            sink = false;
            yield return new WaitForSeconds(0.5f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Until(() => heli.cargo == null, 3f);
            bool freed = heli.cargo == null;
            yield return new WaitForSeconds(1.5f);
            Check(pilot, "devolve o volante", car.OwnerClientId == guest.OwnerClientId && car.driver == guest, $"solto={freed} dono {car.OwnerClientId}, motorista={car.driver == guest}, vivo={guest.isAlive}, vida do carro {car.health01:0.00}");
            rise = true;
            yield return new WaitForSeconds(3f);
            rise = false;
            player.seat.ServerLeave(heli.CurrentPose());
            yield return new WaitForSeconds(0.5f);
            if (heli.IsSpawned) heli.NetworkObject.Despawn(true);
            guest.seat.ServerLeave(car.CurrentPose());
            yield return new WaitForSeconds(1f);
            car.NetworkObject.Despawn(true);
            heli = Make("heli_carga", start + way * 20f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
            car = Make("picape", start + way * 62f + Vector3.up * 0.1f, yaw + 40f);
            yield return new WaitForSeconds(1f);
            yield return Board(pilot, player, car);
            guest.ServerTeleport(heli.transform.position + heli.transform.right * -3f, 0f);
            yield return new WaitForSeconds(1.5f);
            guest.seat.ServerEnter(heli, 0);
            yield return Until(() => car.isTowed, 100f);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, "convidado fisga o anfitriao", car.isTowed && car.OwnerClientId == guest.OwnerClientId, $"dono {car.OwnerClientId}");
            float peak = 0f;
            float rough = 0f;
            Vector3 lastMove = car.velocity;
            float began = Time.time;
            while (Time.time - began < 14f)
            {
                peak = Mathf.Max(peak, player.transform.position.y - Game.terrain.GetHeight(player.transform.position.x, player.transform.position.z));
                rough = Mathf.Max(rough, (car.velocity - lastMove).magnitude);
                lastMove = car.velocity;
                yield return null;
            }
            Check(pilot, "anfitriao carregado", peak > 8f, $"chegou a {peak:0.0} m, maior tranco entre quadros {rough:0.0} m/s");
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => !player.seat.isSeated, 3f);
            Check(pilot, "da para pular fora", !player.seat.isSeated && car.isTowed, $"altura {player.transform.position.y - Game.terrain.GetHeight(player.transform.position.x, player.transform.position.z):0.0}");
            yield return new WaitForSeconds(6f);
            End(pilot);
        }

        static IEnumerator HookGuest(AutoPilot pilot, PlayerAgent player)
        {
            yield return Until(() => player.seat.isSeated, 90f);
            Vehicle car = player.seat.vehicle;
            Check(pilot, "convidado sentado", car != null, car != null ? car.displayName : "nada");
            if (car == null) yield break;
            float peak = 0f;
            float rough = 0f;
            Vector3 last = car.velocity;
            float drift = 0f;
            yield return Until(() => car == null || car.isTowed, 60f);
            float began = Time.time;
            while (car != null && car.isTowed && Time.time - began < 60f)
            {
                peak = Mathf.Max(peak, car.transform.position.y - Game.terrain.GetHeight(car.transform.position.x, car.transform.position.z));
                rough = Mathf.Max(rough, (car.velocity - last).magnitude);
                last = car.velocity;
                VehicleHeliCarga by = car.carrier;
                if (by != null && Time.time - began > 3f) drift = Mathf.Max(drift, Vector3.Distance(by.winch.position, car.roofPoint));
                yield return null;
            }
            Check(pilot, "convidado sequestrado", peak > 8f, $"subiu a {peak:0.0} m, corda na tela ate {drift:0.0} m, maior tranco {rough:0.0} m/s");
            yield return Until(() => car == null || car.simulates, 4f);
            Check(pilot, "volante de volta", car != null && car.simulates, "simula=" + (car != null && car.simulates));
            yield return Until(() => player.seat.isSeated && player.seat.vehicle is VehicleHeliCarga, 60f);
            var heli = player.seat.vehicle as VehicleHeliCarga;
            if (heli == null)
            {
                Check(pilot, "convidado pilota", false, "nao sentou");
                yield break;
            }
            yield return Until(() => heli.spool > 0.99f && heli.simulates, 12f);
            Vehicle prey = null;
            foreach (Vehicle other in Vehicle.all) if (other != heli && other.kind == "picape" && other.driver != null) prey = other;
            Check(pilot, "convidado pilota", heli.simulates && prey != null, "alvo " + (prey != null));
            if (prey == null) yield break;
            yield return Hover(player, heli, prey, 7.5f, 30f);
            yield return Until(() => heli.target == prey, 4f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Until(() => heli.cargo == prey, 4f);
            Check(pilot, "convidado fisga", heli.cargo == prey, "carga " + (heli.cargo != null));
            rise = true;
            yield return Until(() => heli.altitude > 24f, 14f);
            rise = false;
            move = new Vector2(0f, 1f);
            yield return new WaitForSeconds(4f);
            move = Vector2.zero;
            yield return new WaitForSeconds(30f);
        }

        static IEnumerator LateHost(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            player.vitals.godMode = true;
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            var heli = Make("heli_carga", start + way * 20f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
            Vehicle car = Make("caminhao", start + way * 62f + Vector3.up * 0.1f, yaw + 40f);
            yield return new WaitForSeconds(1f);
            yield return Board(pilot, player, heli);
            yield return Until(() => heli.spool > 0.99f, 8f);
            yield return Hover(player, heli, car, 7.5f, 26f);
            yield return Until(() => heli.target == car, 4f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Until(() => heli.cargo == car, 3f);
            rise = true;
            yield return Until(() => heli.altitude > 28f, 14f);
            rise = false;
            Check(pilot, "fisgou antes do convidado", heli.cargo == car && Other(player) == null, $"carga {heli.cargo == car}, sozinho {Other(player) == null}");
            PlayerAgent guest = null;
            yield return Until(() => (guest = Other(player)) != null && guest.isIdentified, 150f);
            yield return new WaitForSeconds(40f);
            Check(pilot, "carga segura com a entrada", heli.cargo == car && car.OwnerClientId == heli.OwnerClientId, $"altura {heli.altitude:0}");
            End(pilot);
        }

        static IEnumerator LateGuest(AutoPilot pilot, PlayerAgent player)
        {
            Vehicle found = null;
            float limit = Time.time + 60f;
            while (found == null && Time.time < limit)
            {
                foreach (Vehicle one in Vehicle.all)
                {
                    if (one != null && one.isTowed) found = one;
                }
                yield return null;
            }
            yield return new WaitForSeconds(4f);
            VehicleHeliCarga by = found != null ? found.carrier : null;
            bool linked = by != null && by.cargo == found;
            float rope = linked ? Vector3.Distance(by.winchPoint, found.roofPoint) : -1f;
            Check(pilot, "quem entra depois ve a carga", linked && rope < 16f, $"achou {found != null}, ligado {linked}, corda {rope:0.0} m, altura {(by != null ? by.altitude : -1f):0}");
            yield return new WaitForSeconds(20f);
        }

        static IEnumerator FlyHost(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            PlayerAgent guest = null;
            yield return Until(() => (guest = Other(player)) != null && guest.isIdentified, 90f);
            yield return new WaitForSeconds(25f);
            if (guest == null)
            {
                Check(pilot, "convidado", false, "nao entrou");
                End(pilot);
                yield break;
            }
            yield return new WaitForSeconds(4f);
            guest.vitals.godMode = true;
            Strip(out Vector3 start, out float yaw);
            var jet = Make("f18", start + Vector3.up * 0.1f, yaw) as VehicleJet;
            yield return new WaitForSeconds(1f);
            guest.ServerTeleport(jet.transform.position + jet.transform.right * -3f, 0f);
            yield return new WaitForSeconds(1.5f);
            yield return Board(pilot, player, jet, 1);
            guest.seat.ServerEnter(jet, 0);
            yield return Until(() => !jet.isLandedShown, 30f);
            Check(pilot, "convidado decola", !jet.isLandedShown && jet.OwnerClientId == guest.OwnerClientId, $"dono {jet.OwnerClientId}");
            float began = Time.time;
            float peak = 0f;
            float jerk = 0f;
            int rough = 0;
            int frames = 0;
            Vector3 last = player.transform.position;
            float lastPace = jet.speed;
            float lastStep = Time.deltaTime;
            while (jet != null && Time.time - began < 16f)
            {
                yield return null;
                if (jet == null) break;
                float shown = (player.transform.position - last).magnitude / Mathf.Max(0.0001f, lastStep);
                last = player.transform.position;
                lastStep = Time.deltaTime;
                float change = Mathf.Abs(shown - lastPace);
                lastPace = shown;
                frames++;
                if (change > 6f) rough++;
                jerk = Mathf.Max(jerk, change);
                peak = Mathf.Max(peak, jet.altitude);
            }
            Check(pilot, "carona do convidado", peak > 30f && player.seat.isSeated && Vector3.Distance(player.transform.position, jet.transform.position) < 5f, $"altura {peak:0} m, quadros com salto {rough} de {frames}, maior {jerk:0.0} m/s, trem recolhido {jet.gearOut < 0.1f}");
            VehicleArmament arms = jet.armament;
            int before = arms.rounds.Value[3];
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return new WaitForSeconds(1f);
            Check(pilot, "copiloto dispara", arms.rounds.Value[3] < before, $"misseis {before} para {arms.rounds.Value[3]}");
            float high = jet.altitude;
            yield return Until(() => jet == null || !guest.seat.isLinked, 20f);
            Check(pilot, "convidado ejeta", !guest.seat.isLinked, $"altura do salto {high:0}, convidado a {(guest.transform.position.y - Game.terrain.GetHeight(guest.transform.position.x, guest.transform.position.z)):0} m");
            yield return Until(() => jet == null || !jet.isRunnable, 40f);
            Check(pilot, "aviao sem piloto cai e explode", jet == null || !jet.isRunnable, $"anfitriao vivo={player.isAlive}");
            yield return new WaitForSeconds(2f);
            End(pilot);
        }

        static IEnumerator FlyGuest(AutoPilot pilot, PlayerAgent player)
        {
            yield return Until(() => player.seat.isSeated && player.seat.vehicle is VehicleJet, 120f);
            var jet = player.seat.vehicle as VehicleJet;
            Check(pilot, "convidado no caca", jet != null && player.seat.isDriver, "piloto");
            if (jet == null) yield break;
            yield return Until(() => jet.simulates && jet.spool > 0.95f, 12f);
            player.motor.Face(jet.transform.eulerAngles.y, 2f);
            move = new Vector2(0f, 1f);
            yield return Until(() => !jet.isLanded, 12f);
            Check(pilot, "convidado decola", !jet.isLanded, $"{jet.speed:0} m/s");
            yield return Until(() => jet.altitude > 60f, 14f);
            move = Vector2.zero;
            float began = Time.time;
            while (jet != null && Time.time - began < 12f)
            {
                Face(player, new Vector3(0f, 90f, 0f));
                yield return null;
            }
            Check(pilot, "convidado voa", jet != null && jet.isRunnable && jet.altitude > 20f, $"altura {jet.altitude:0}, {jet.speed:0} m/s");
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.8f);
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => !player.seat.isSeated, 4f);
            Check(pilot, "convidado ejeta", !player.seat.isSeated, $"subiu {player.motor.transform.position.y - (jet != null ? jet.transform.position.y : 0f):0.0} m acima do aviao");
            yield return new WaitForSeconds(20f);
        }

        static IEnumerator Weapons(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            foreach (string kind in new[] { "f16", "heli_militar", "b2" })
            {
                Still();
                Vehicle craft = Make(kind, start + Vector3.up * 0.1f, yaw);
                if (craft == null) continue;
                Vehicle mark = Make("caminhao", start + way * 118f + Vector3.up * 0.1f, yaw + 90f);
                yield return new WaitForSeconds(1f);
                yield return Board(pilot, player, craft);
                yield return new WaitForSeconds(1f);
                VehicleArmament arms = craft.armament;
                for (int i = 0; i < arms.stations.Length; i++)
                {
                    VehicleStation station = arms.stations[i];
                    if (station.seat != player.seat.index) continue;
                    for (int k = 0; k < 6 && arms.currentIndex != i; k++)
                    {
                        arms.Cycle();
                        yield return null;
                    }
                    if (station.kind == VehicleWeaponKind.DumbBomb) continue;
                    int before = arms.rounds.Value[i];
                    float life = mark != null ? mark.health.Value : 0f;
                    Face(player, mark != null ? mark.center : start + way * 100f);
                    yield return new WaitForSeconds(1.2f);
                    yield return Snap(pilot, "arma_" + kind + "_" + i);
                    firing = station.isAutomatic;
                    if (!station.isAutomatic) GameInput.simulatedFireFrame = Time.frameCount;
                    yield return new WaitForSeconds(0.8f);
                    Drone(pilot, "tiro_" + kind + "_" + i, craft, new Vector3(9f, 4f, -10f), 60f);
                    firing = false;
                    yield return new WaitForSeconds(2.5f);
                    Check(pilot, kind + " " + station.title, arms.rounds.Value[i] < before, $"gastou {before - arms.rounds.Value[i]}, alvo {life:0} para {(mark != null ? mark.health.Value : 0f):0}, travado {arms.lockedTarget != 0}");
                }
                if (craft is VehicleJet jet) yield return Bombing(pilot, player, jet, kind);
                Still();
                if (player.seat.isSeated) player.seat.ServerLeave(craft.CurrentPose());
                yield return new WaitForSeconds(0.5f);
                if (craft != null && craft.IsSpawned) craft.NetworkObject.Despawn(true);
                if (mark != null && mark.IsSpawned) mark.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.5f);
            }
            End(pilot);
        }

        static IEnumerator Bombing(AutoPilot pilot, PlayerAgent player, VehicleJet jet, string kind)
        {
            int bay = -1;
            for (int i = 0; i < jet.armament.stations.Length; i++)
            {
                if (jet.armament.stations[i].kind == VehicleWeaponKind.DumbBomb) bay = i;
            }
            if (bay < 0) yield break;
            move = new Vector2(0f, 1f);
            player.motor.Face(jet.heading, 0f);
            yield return Until(() => !jet.isLanded, 9f);
            float began = Time.time;
            while (jet != null && Time.time - began < 7f)
            {
                player.motor.Face(jet.heading, -12f);
                yield return null;
            }
            if (jet == null) yield break;
            for (int k = 0; k < 6 && jet.armament.currentIndex != bay; k++)
            {
                jet.armament.Cycle();
                yield return null;
            }
            move = Vector2.zero;
            began = Time.time;
            while (jet != null && Time.time - began < 5f)
            {
                Face(player, new Vector3(0f, jet.transform.position.y, 0f));
                yield return null;
            }
            int before = jet.armament.rounds.Value[bay];
            yield return Snap(pilot, "bomba_tela_" + kind);
            for (int k = 0; k < 4; k++)
            {
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return new WaitForSeconds(0.5f);
                if (k == 1) Drone(pilot, "bomba_solta_" + kind, jet, new Vector3(14f, -3f, 6f), 60f);
            }
            yield return new WaitForSeconds(3f);
            Check(pilot, kind + " bombas", jet != null && jet.armament.rounds.Value[bay] < before, jet != null ? $"soltou {before - jet.armament.rounds.Value[bay]}" : "caiu");
        }

        static IEnumerator Seeds(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            int fields = 0;
            int linked = 0;
            int worlds = 0;
            bool only = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-soFaixas") >= 0;
            for (int map = 0; map < 3 && !only; map++)
            {
                for (int seed = 1; seed <= 6; seed++)
                {
                    Game.terrain.GenerateWorld(Game.data.Map(map), seed * 37, 3);
                    yield return null;
                    worlds++;
                    bool found = Game.pois.TryFind(PoiKind.Airfield, out PoiInfo field);
                    bool road = false;
                    for (int i = 0; found && i < Game.pois.roadNetwork.lines.Count; i++) road |= Game.pois.roadNetwork.lines[i].startSite == field.index;
                    fields += found ? 1 : 0;
                    linked += road ? 1 : 0;
                    pilot.Note($"mapa {map} semente {seed * 37}: base aerea {(found ? field.position.ToString("0") : "nao")} estrada {road}");
                }
            }
            Check(pilot, "mundos com base aerea", fields >= worlds - 1, $"{fields} de {worlds}, com estrada {linked}");
            for (int generation = 1; generation <= 2; generation++)
            {
                int strips = 0;
                int tried = 0;
                for (int map = 0; map < 3; map++)
                {
                    for (int seed = 1; seed <= 3; seed++)
                    {
                        Game.terrain.GenerateWorld(Game.data.Map(map), seed * 37, generation);
                        yield return null;
                        tried++;
                        float began = Time.realtimeSinceStartup;
                        bool strip = VehicleSystem.FindStrip(out Vector3 start, out float yaw);
                        strips += strip ? 1 : 0;
                        pilot.Note($"geracao {generation} mapa {map} semente {seed * 37}: faixa {strip} {start:0}, {(Time.realtimeSinceStartup - began) * 1000f:0} ms");
                    }
                }
                pilot.Note($"geracao {generation}: faixa plana em {strips} de {tried}");
            }
            End(pilot);
        }

        static IEnumerator World(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(2f);
            bool field = Game.pois.TryFind(PoiKind.Airfield, out PoiInfo info);
            pilot.Note($"mapa {Game.terrain.biome} semente {Game.terrain.seed} geracao {Game.terrain.worldGeneration}: base aerea {(field ? info.name + " em " + info.position.ToString("0") : "nao")}");
            float began = Time.realtimeSinceStartup;
            bool strip = VehicleSystem.FindStrip(out Vector3 start, out float yaw);
            pilot.Note($"faixa plana {strip} em {start:0} rumo {yaw:0}, busca {(Time.realtimeSinceStartup - began) * 1000f:0} ms");
            if (strip) pilot.DroneShot("faixa", start + new Vector3(0f, 26f, 0f) - Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 26f, start + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 45f, 60f, 900f);
            foreach (Vehicle vehicle in Vehicle.all)
            {
                if (!(vehicle is VehicleJet) && !(vehicle is VehicleHeli)) continue;
                pilot.Note($"{vehicle.kind} em {vehicle.transform.position:0.0} inclinado {Vector3.Angle(vehicle.transform.up, Vector3.up):0} vida {vehicle.health01:0.00} tanque {vehicle.fuel01:0.00} chave {vehicle.spotKey}");
                pilot.DroneShot("vaga_" + vehicle.kind + "_" + vehicle.NetworkObjectId, vehicle.center + new Vector3(16f, 9f, 18f), vehicle.center, 50f, 900f);
                yield return null;
            }
            End(pilot);
        }
    }
}
