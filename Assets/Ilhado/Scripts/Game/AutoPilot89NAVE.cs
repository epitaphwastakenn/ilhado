using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot89NAVE
    {
        static AutoPilot pilot;
        static PlayerAgent me;
        static int passed;
        static int failed;
        static Vector2 stick;
        static bool brake;
        static bool sprint;
        static bool crouch;
        static bool aim;

        public static void Register()
        {
            BoatLab.Begin();
            passed = 0;
            failed = 0;
            stick = Vector2.zero;
            brake = sprint = crouch = aim = false;
            Mode("naveProva", Prove, false);
            Mode("naveRede", Pair, true);
            Mode("naveFotos", Photos, false);
            Mode("naveVolta", Back, false);
        }

        static void Mode(string flag, System.Func<IEnumerator> run, bool shared)
        {
            AutoPilot.RegisterMode(flag, (owner, player, t) =>
            {
                GameInput.simulatedMove = stick;
                GameInput.simulatedRise = brake;
                GameInput.simulatedSprint = sprint;
                GameInput.simulatedCrouch = crouch;
                GameInput.simulatedAim = aim;
                if (t < 2f || !owner.Once(flag)) return;
                pilot = owner;
                me = player;
                owner.Once("timeout");
                owner.StartCoroutine(run());
            });
            if (shared) AutoPilot.ShareMode(flag);
        }

        static void Check(bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
            Debug.Log("[NAVE] " + (ok ? "OK    " : "FALHA ") + text);
        }

        static WaitForSeconds Wait(float seconds) => new WaitForSeconds(seconds);

        public static bool FindSea(out Vector3 point, out float yaw) => OpenWater(60f, 2.6f, out point, out yaw);

        static IEnumerator End()
        {
            stick = Vector2.zero;
            pilot.Note($"NAVE total OK={passed} FALHA={failed}");
            yield return Wait(0.5f);
            pilot.Leave();
        }

        static bool OpenWater(float least, float depth, out Vector3 point, out float yaw)
        {
            point = default;
            yaw = 0f;
            TerrainGenerator terrain = Game.terrain;
            float best = -1f;
            for (int i = 0; i < 720; i++)
            {
                float angle = i * 2.39996f;
                float away = terrain.boundaryRadius * (0.55f + 0.38f * (i / 720f));
                var spot = new Vector3(Mathf.Cos(angle) * away, terrain.seaLevel, Mathf.Sin(angle) * away);
                if (SeaMap.DepthAt(spot) < depth) continue;
                for (int t = 0; t < 2; t++)
                {
                    Vector3 way = new Vector3(-spot.z, 0f, spot.x).normalized * (t == 0 ? 1f : -1f);
                    float run = 0f;
                    while (run < 220f && SeaMap.DepthAt(spot + way * run) > depth && new Vector2(spot.x + way.x * run, spot.z + way.z * run).magnitude < terrain.boundaryRadius - 12f) run += 6f;
                    float score = run;
                    if (score <= best) continue;
                    best = score;
                    point = spot;
                    yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
                }
            }
            return best >= least;
        }

        static bool Lane(float yaw, float length, out Vector3 start)
        {
            TerrainGenerator terrain = Game.terrain;
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            start = default;
            for (int i = 0; i < 900; i++)
            {
                float angle = i * 2.39996f;
                float away = SeaMap.limit * (0.5f + 0.4f * (i / 900f));
                var spot = new Vector3(Mathf.Cos(angle) * away, terrain.seaLevel, Mathf.Sin(angle) * away);
                bool clear = true;
                for (float run = -20f; run <= length && clear; run += 10f)
                {
                    for (float side = -20f; side <= 60f && clear; side += 20f)
                    {
                        Vector3 point = spot + turn * new Vector3(side, 0f, run);
                        clear = SeaMap.DepthAt(point) > 3.5f && point.magnitude < SeaMap.limit - 100f;
                    }
                }
                if (!clear || Physics.CheckBox(spot + turn * new Vector3(20f, 0.5f, length * 0.5f), new Vector3(40f, 2f, length * 0.5f + 10f), turn, Layers.groundMask | Layers.vehicleMask)) continue;
                start = spot;
                return true;
            }
            return false;
        }

        static IEnumerator Board(VehicleBoat boat, int seat)
        {
            me.motor.Teleport(boat.transform.position + Vector3.up * (boat.spec.board + 0.3f), 0f);
            yield return Wait(0.3f);
            if (Game.isServer) me.seat.ServerEnter(boat, seat);
            yield return Wait(0.5f);
        }

        struct Ride
        {
            public float top;
            public float lowest;
            public float highest;
            public float tilt;
            public float shake;
            public float air;
            public float sunk;
        }

        static Ride ride;

        static IEnumerator Watch(VehicleBoat boat, float seconds)
        {
            ride = new Ride { lowest = 99f, highest = -99f };
            float before = boat.velocity.y;
            float paceBefore = 0f;
            for (float t = 0f; t < seconds && boat != null; t += Time.deltaTime)
            {
                Vector3 here = boat.transform.position;
                float gap = here.y - VehicleBoat.SurfaceAt(here.x, here.z);
                ride.top = Mathf.Max(ride.top, boat.speed);
                ride.lowest = Mathf.Min(ride.lowest, gap);
                ride.highest = Mathf.Max(ride.highest, gap);
                ride.tilt = Mathf.Max(ride.tilt, Vector3.Angle(boat.transform.up, Vector3.up));
                float pace = Time.deltaTime > 0f ? (boat.velocity.y - before) / Time.deltaTime : 0f;
                ride.shake = Mathf.Max(ride.shake, Mathf.Abs(pace - paceBefore));
                paceBefore = pace;
                before = boat.velocity.y;
                ride.air = Mathf.Max(ride.air, boat.airSeconds);
                yield return null;
            }
        }

        static string Report() => $"topo {ride.top:0.0} m/s, casco {ride.lowest:0.00} a {ride.highest:0.00} m da onda, inclina {ride.tilt:0} graus, no ar {ride.air:0.0} s";

        static IEnumerator Prove()
        {
            VehicleSystem system = VehicleSystem.instance;
            Check(system != null && system.PrefabOf(BoatBook.row) != null, "prefabs de barco no jogo");
            if (system == null || system.PrefabOf(BoatBook.row) == null)
            {
                yield return End();
                yield break;
            }
            int berths = SeaMap.berths.Count;
            int placed = 0;
            foreach (VehicleBoat boat in VehicleBoat.boats) placed++;
            pilot.Note($"vagas {berths}, barcos no mundo {placed}, limite {SeaMap.limit:0} m, onda no mar {WaterSurface.growth}");
            foreach (VehicleBoat boat in VehicleBoat.boats) pilot.Note($"  {boat.kind} em {boat.transform.position:0} fundo {SeaMap.DepthAt(boat.transform.position):0.0} amarra {boat.hold.Value.mode}");
            Check(placed > 0, "barcos nasceram nos cais e praias");
            if (!OpenWater(60f, 2.6f, out Vector3 sea, out float yaw)) Check(false, "nenhum mar aberto");
            pilot.Note($"raia em {sea:0} rumo {yaw:0}");
            me.vitals.godMode = true;
            string only = AutoPilot.Arg(System.Environment.GetCommandLineArgs(), "-naveSo", string.Empty);
            for (int i = 0; i < BoatBook.all.Length; i++) if (Wants(only, BoatBook.all[i].kind)) yield return Trial(BoatBook.all[i], sea, yaw);
            if (Wants(only, "tempestade")) yield return Storm(sea, yaw);
            if (Wants(only, "remo")) yield return Row(sea, yaw);
            if (Wants(only, "conves")) yield return Crew(sea, yaw);
            if (Wants(only, "salvar")) yield return Save(sea, yaw);
            yield return End();
        }

        static bool Wants(string only, string part) => string.IsNullOrEmpty(only) || only.Contains(part);

        static IEnumerator Trial(BoatSpec spec, Vector3 sea, float yaw)
        {
            pilot.Note("== " + spec.title);
            stick = Vector2.zero;
            var boat = (VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(spec.kind, sea, yaw);
            Check(boat != null, spec.kind + " na água");
            if (boat == null) yield break;
            if (spec.kind == BoatBook.row) boat.ServerFitMotor(10f);
            yield return Wait(1f);
            yield return Watch(boat, 3f);
            Check(ride.highest < 0.5f && ride.lowest > -0.5f && ride.tilt < 20f, spec.kind + " parado boia: " + Report());
            yield return Board(boat, 0);
            Check(me.seat.isDriver && boat.driver == me, spec.kind + " no leme");
            if (boat.isSail)
            {
                Vector3 wind = SeaWind.Now();
                float side = Mathf.Atan2(wind.x, wind.z) * Mathf.Rad2Deg + 85f;
                float other = side - 170f;
                bool clear = Lane(side, 190f, out Vector3 start) || Lane(side = other, 190f, out start);
                if (!clear) start = boat.transform.position;
                pilot.Note($"  raia do veleiro {(clear ? "livre" : "SEM espaço")} em {start:0} rumo {side:0}, vento {wind:0.0}");
                boat.ServerPlace(start, Quaternion.Euler(0f, side, 0f), Vector3.zero);
            }
            stick = Vector2.up;
            float seconds = spec.kind == BoatBook.trawler || spec.kind == BoatBook.sail ? 12f : 7f;
            yield return Watch(boat, seconds);
            Check(ride.top > spec.top * (boat.isSail ? 0.35f : 0.75f), spec.kind + " acelera: " + Report() + $" (alvo {spec.top})");
            Check(ride.tilt < 50f && ride.lowest > -spec.draft - 0.9f, spec.kind + " firme na onda");
            float heading = boat.transform.eulerAngles.y;
            stick = new Vector2(1f, 0.8f);
            yield return Watch(boat, 2.5f);
            float turned = Mathf.DeltaAngle(heading, boat.transform.eulerAngles.y);
            Check(turned > 18f, $"{spec.kind} curva {turned:0} graus em 2,5 s, {boat.speed:0.0} m/s");
            stick = Vector2.zero;
            brake = true;
            float from = boat.speed;
            yield return Wait(3f);
            brake = false;
            pilot.Note($"  freia de {from:0.0} para {boat.speed:0.0} m/s em 3 s");
            yield return Hold(boat);
            yield return Beach(boat);
            yield return Hurt(boat);
            stick = Vector2.zero;
            if (me.seat.isSeated) me.seat.ServerLeaveTo(sea + Vector3.up * 20f, 0f);
            yield return Wait(0.3f);
            if (boat != null && boat.IsSpawned) boat.NetworkObject.Despawn(true);
            yield return Wait(0.3f);
        }

        static IEnumerator Hold(VehicleBoat boat)
        {
            for (float t = 0f; t < 12f && boat.speed > 2.5f; t += Time.deltaTime)
            {
                stick = new Vector2(0f, boat.forwardSpeed > 0f ? -1f : 1f);
                yield return null;
            }
            stick = Vector2.zero;
            crouch = true;
            yield return Wait(0.2f);
            crouch = false;
            yield return Wait(2f);
            Vector3 place = boat.transform.position;
            bool held = boat.hold.Value.isFixed;
            stick = Vector2.up;
            yield return Wait(3f);
            stick = Vector2.zero;
            float away = Vector3.Distance(place, boat.transform.position);
            Check(held && away < 6f, $"{boat.kind} âncora {boat.hold.Value.mode}: saiu {away:0.0} m com o acelerador no fundo");
            crouch = true;
            yield return Wait(0.2f);
            crouch = false;
            yield return Wait(0.5f);
            Check(!boat.hold.Value.isFixed, boat.kind + " solta a âncora");
        }

        static IEnumerator Beach(VehicleBoat boat)
        {
            Vector3 sand = default;
            Vector3 inland = default;
            bool found = false;
            for (int i = 0; i < 120 && !found; i++)
            {
                Vector3 outward = Quaternion.Euler(0f, i * 31f, 0f) * Vector3.forward;
                for (float away = Game.terrain.boundaryRadius - 10f; away > 60f; away -= 2f)
                {
                    Vector3 spot = outward * away;
                    if (SeaMap.DepthAt(spot) > boat.spec.draft + 0.5f) continue;
                    if (SeaMap.DepthAt(spot) < -0.1f || SeaMap.DepthAt(spot - outward * 8f) > 0.6f || Physics.CheckBox(spot + outward * 9f + Vector3.up * 3.4f, new Vector3(6f, 2.6f, 17f), Quaternion.LookRotation(outward), Layers.groundMask | Layers.vehicleMask)) break;
                    sand = spot + outward * (boat.spec.length * 0.5f + 7f);
                    inland = -outward;
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                pilot.Note("  sem praia livre para encalhar");
                yield break;
            }
            sand.y = Game.terrain.seaLevel;
            boat.ServerPlace(sand, Quaternion.LookRotation(inland), inland * 5f);
            stick = Vector2.up;
            bool stuck = false;
            for (float t = 0f; t < 6f; t += Time.deltaTime)
            {
                stuck |= boat.isAground;
                yield return null;
            }
            Vector3 stop = boat.transform.position;
            stick = Vector2.down;
            float free = 0f;
            for (; free < 12f; free += Time.deltaTime)
            {
                if (Vector3.Distance(boat.transform.position, stop) > 5f && !boat.isAground) break;
                yield return null;
            }
            stick = Vector2.zero;
            Check(stuck && free < 6f, $"{boat.kind} encalhou ({stuck}) e saiu de ré em {free:0.0} s (até 6), fundo {SeaMap.DepthAt(stop):0.0}");
        }

        static IEnumerator Hurt(VehicleBoat boat)
        {
            if (!OpenWater(40f, 3f, out Vector3 spot, out float yaw)) yield break;
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.layer = Layers.world;
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            wall.transform.SetPositionAndRotation(spot + turn * Vector3.forward * 30f, turn);
            wall.transform.localScale = new Vector3(20f, 8f, 1f);
            boat.ServerPlace(spot, turn, turn * Vector3.forward * boat.spec.top * 0.9f);
            float before = boat.health.Value;
            stick = Vector2.up;
            yield return Wait(5f);
            stick = Vector2.zero;
            float after = boat != null && boat.IsSpawned ? boat.health.Value : 0f;
            Check(after < before && after > 0f, $"{boat.kind} bate a {boat.spec.top * 0.9f:0} m/s: casco {before:0} para {after:0}");
            Object.Destroy(wall);
            float hurt = boat.health.Value;
            boat.ServerRepair(boat.maxHealth * Vehicle.kitShare);
            Check(boat.health.Value > hurt || hurt >= boat.maxHealth, boat.kind + " conserta");
        }

        static IEnumerator Storm(Vector3 sea, float yaw)
        {
            pilot.Note("== Tempestade");
            WeatherSystem.instance.ServerBegin(WeatherKind.Storm, 1f, 160f, 40f);
            for (float t = 0f; t < 40f && WaterSurface.storm < 0.9f; t += Time.deltaTime) yield return null;
            float low = 99f;
            float high = -99f;
            foreach (string kind in new[] { BoatBook.speed, BoatBook.trawler, BoatBook.row })
            {
                var boat = (VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(kind, sea, yaw);
                if (kind == BoatBook.row) boat.ServerFitMotor(10f);
                yield return Wait(0.5f);
                yield return Board(boat, 0);
                stick = Vector2.up;
                for (float t = 0f; t < 1f; t += Time.deltaTime) yield return null;
                yield return Watch(boat, 9f);
                float level = WaterSurface.HeightAt(sea) - Game.terrain.seaLevel;
                for (int i = 0; i < 400; i++)
                {
                    float h = WaterSurface.HeightAt(sea.x + i * 0.7f, sea.z + i * 0.3f) - Game.terrain.seaLevel;
                    if (h < -100f) continue;
                    low = Mathf.Min(low, h);
                    high = Mathf.Max(high, h);
                }
                Check(ride.tilt < 60f && !boat.isTipped && boat.isRunnable, kind + " na tempestade: " + Report() + $", casco {boat.health01:0.00}");
                stick = Vector2.zero;
                me.seat.ServerLeaveTo(sea + Vector3.up * 20f, 0f);
                yield return Wait(0.2f);
                boat.NetworkObject.Despawn(true);
            }
            Check(WaterSurface.storm > 0.8f && high - low < 4.5f, $"força {WaterSurface.storm:0.00}, onda de {low:0.00} a {high:0.00} m");
            WeatherSystem.instance.ServerEnd();
        }

        static IEnumerator Row(Vector3 sea, float yaw)
        {
            pilot.Note("== Remo");
            var boat = (VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(BoatBook.row, sea, yaw);
            yield return Wait(0.5f);
            yield return Board(boat, 0);
            stick = Vector2.up;
            yield return Wait(4f);
            Vector3 from = boat.transform.position;
            yield return Wait(6f);
            float plain = Vector3.Distance(from, boat.transform.position) / 6f;
            for (float t = 0f; t < 8f; t += Time.deltaTime)
            {
                stick = boat.strokePhase > 0.55f && boat.strokePhase < 0.93f ? Vector2.zero : Vector2.up;
                yield return null;
            }
            from = boat.transform.position;
            for (float t = 0f; t < 6f; t += Time.deltaTime)
            {
                stick = boat.strokePhase > 0.55f && boat.strokePhase < 0.93f ? Vector2.zero : Vector2.up;
                yield return null;
            }
            float timed = Vector3.Distance(from, boat.transform.position) / 6f;
            Check(plain > 1.6f && timed > plain * 1.1f, $"remo {plain:0.00} m/s segurando, {timed:0.00} m/s no ritmo ({boat.rhythm01:0.00})");
            stick = Vector2.zero;
            me.seat.ServerLeaveTo(sea + Vector3.up * 20f, 0f);
            yield return Wait(0.2f);
            boat.NetworkObject.Despawn(true);
        }

        static IEnumerator Crew(Vector3 sea, float yaw)
        {
            foreach (string kind in new[] { BoatBook.trawler, BoatBook.sail })
            {
                pilot.Note("== Convés " + kind);
                var boat = (VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(kind, sea, yaw);
                yield return Wait(1f);
                yield return Board(boat, 0);
                me.seat.ServerLeave(boat.CurrentPose());
                yield return Wait(0.8f);
                Check(boat.localAboard && !me.motor.isSwimming, $"levantou no convés: a bordo {boat.localAboard}, pé {boat.transform.InverseTransformPoint(me.transform.position):0.00}");
                boat.ServerHold(BoatHold.loose, default);
                Vector3 local = boat.transform.InverseTransformPoint(me.transform.position);
                float worst = 0f;
                float drop = 0f;
                Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
                for (float t = 0f; t < 8f; t += Time.deltaTime)
                {
                    boat.Wake();
                    Vector3 wanted = boat.transform.forward * Mathf.Min(boat.spec.top, t * 2f);
                    boat.body.linearVelocity = new Vector3(wanted.x, boat.body.linearVelocity.y, wanted.z);
                    boat.body.angularVelocity = new Vector3(boat.body.angularVelocity.x, 0.25f, boat.body.angularVelocity.z);
                    Vector3 now = boat.transform.InverseTransformPoint(me.transform.position);
                    worst = Mathf.Max(worst, new Vector2(now.x - local.x, now.z - local.z).magnitude);
                    drop = Mathf.Max(drop, Mathf.Abs(now.y - local.y));
                    yield return null;
                }
                Check(boat.localAboard && worst < 0.35f && drop < 0.5f, $"parado de pé a {boat.speed:0.0} m/s em curva: escorrega {worst:0.00} m, pula {drop:0.00} m");
                float least = 99f;
                bool fell = false;
                Vector3 lost = Vector3.zero;
                for (float t = 0f; t < 6f; t += Time.deltaTime)
                {
                    stick = new Vector2(Mathf.Sin(t * 2f), Mathf.Cos(t * 2f));
                    boat.body.linearVelocity = new Vector3(boat.transform.forward.x * 5f, boat.body.linearVelocity.y, boat.transform.forward.z * 5f);
                    if (!fell) lost = boat.transform.InverseTransformPoint(me.transform.position);
                    fell |= me.motor.isSwimming || !boat.localAboard;
                    least = Mathf.Min(least, boat.transform.InverseTransformPoint(me.transform.position).y);
                    yield return null;
                }
                stick = Vector2.zero;
                Check(!fell, $"andando no convés em movimento não cai (menor altura {least:0.00}, último ponto a bordo {lost:0.00})");
                if (kind == BoatBook.trawler)
                {
                    boat.netDown.Value = true;
                    Check(boat.ServerCatch() && !(boat.holdTrunk != null ? boat.holdTrunk : boat.trunk).isEmpty, "rede põe peixe no baú");
                    boat.sleeper.Value = BuildingSystem.ToFixed32(me.displayName);
                    Vector3? bed = Game.building.FindBed(me.displayName);
                    Check(bed.HasValue && Vector3.Distance(bed.Value, boat.transform.position) < 9f, "cama do barco é ponto de renascer");
                }
                me.motor.Teleport(boat.stands[0].position + Vector3.up * 0.1f, 0f);
                boat.ServerHold(BoatHold.anchored, boat.transform.position);
                boat.body.linearVelocity = Vector3.zero;
                GameObject pier = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pier.layer = Layers.world;
                pier.transform.SetPositionAndRotation(boat.transform.position + boat.transform.right * (boat.spec.beam * 0.5f + 2.4f) + Vector3.up * 0.6f, Quaternion.Euler(0f, boat.transform.eulerAngles.y, 0f));
                pier.transform.localScale = new Vector3(3f, 0.4f, 16f);
                yield return Wait(1f);
                string prompt = boat.GetPrompt(me);
                bool could = prompt == "[E] Desembarcar";
                for (int i = 0; i < boat.stands.Length && !could; i++)
                {
                    me.motor.Teleport(boat.stands[i].position + Vector3.up * 0.1f, 0f);
                    yield return Wait(0.5f);
                    prompt = boat.GetPrompt(me);
                    could = prompt == "[E] Desembarcar";
                }
                boat.Interact(me);
                yield return Wait(0.6f);
                Check(could && !boat.localAboard && !me.motor.isSwimming, $"desembarca no píer: \"{prompt}\", a bordo {boat.localAboard}, nadando {me.motor.isSwimming}");
                Object.Destroy(pier);
                me.motor.Teleport(sea + Vector3.up * 20f, 0f);
                yield return Wait(0.3f);
                boat.NetworkObject.Despawn(true);
                yield return Wait(0.2f);
            }
        }

        static IEnumerator Save(Vector3 sea, float yaw)
        {
            pilot.Note("== Salvar");
            var boat = (VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(BoatBook.row, sea, yaw);
            boat.ServerFitMotor(7f);
            boat.ServerHold(BoatHold.anchored, sea);
            boat.trunk.ServerAdd(new ItemStack(Game.items.IndexOf("madeira"), 5));
            yield return Wait(0.5f);
            var state = new VehicleSave { kind = boat.kind, fuel = boat.fuel.Value, storage = boat.ServerCaptureStorage() };
            boat.ServerCapture(state);
            string text = JsonUtility.ToJson(state);
            VehicleSave read = JsonUtility.FromJson<VehicleSave>(text);
            var other = (VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(BoatBook.row, sea + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 12f, yaw);
            other.ServerRestoreStorage(read.storage);
            other.ServerRestore(read);
            Check(other.motorFitted.Value && Mathf.Abs(other.fuel.Value - 7f) < 0.2f && other.hold.Value.mode == BoatHold.anchored && !other.trunk.isEmpty, $"motor {other.motorFitted.Value}, gasolina {other.fuel.Value:0.0}, âncora {other.hold.Value.mode}, baú cheio {!other.trunk.isEmpty}");
        }

        static IEnumerator Back()
        {
            yield return Wait(4f);
            int count = 0;
            foreach (VehicleBoat boat in VehicleBoat.boats)
            {
                count++;
                Check(boat.isRunnable && !boat.isTipped && !boat.isAground, $"{boat.kind} inteiro na vaga, casco {boat.health01:0.00}, a {Vector3.Angle(boat.transform.up, Vector3.up):0} graus");
                pilot.Note($"{boat.kind} {boat.spotKey} em {boat.transform.position:0} motor {boat.motorFitted.Value} amarra {boat.hold.Value.mode}");
            }
            Check(count > 0, count + " barcos no mundo carregado");
            yield return End();
        }
    }
}
