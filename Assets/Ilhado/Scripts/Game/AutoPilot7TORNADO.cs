using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot7TORNADO
    {
        static bool started;
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            started = false;
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("tornadoFotos", (pilot, player, t) => Drive(pilot, player, t, Photos));
            AutoPilot.RegisterMode("tornadoFilme", (pilot, player, t) => Drive(pilot, player, t, Film));
            AutoPilot.RegisterMode("tornadoProva", (pilot, player, t) => Drive(pilot, player, t, System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-tornadoPassa") >= 0 ? Pass : Prove));
            AutoPilot.RegisterMode("tornadoRevisa", (pilot, player, t) => Drive(pilot, player, t, Review));
            AutoPilot.RegisterMode("tornadoRede", (pilot, player, t) => Drive(pilot, player, t, Game.isHost ? Host : Guest));
            AutoPilot.ShareMode("tornadoRede");
        }

        static void Drive(AutoPilot pilot, PlayerAgent player, float t, System.Func<AutoPilot, PlayerAgent, IEnumerator> routine)
        {
            if (t < 2f || started) return;
            started = true;
            pilot.StartCoroutine(routine(pilot, player));
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void End(AutoPilot pilot)
        {
            pilot.Note("TORNADO total OK=" + passed + " FALHA=" + failed);
            pilot.Leave();
        }

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static IEnumerator Until(System.Func<bool> ready, float limit)
        {
            float end = Time.time + limit;
            while (!ready() && Time.time < end) yield return null;
        }

        static Vector3 Ground(Vector3 point)
        {
            point.y = Mathf.Max(Game.terrain.SurfaceHeight(point.x, point.z), Game.terrain.seaLevel);
            return point;
        }

        internal static void Stage(Vector3 spot, Vector3 way, float age, float speed)
        {
            WeatherSystem weather = WeatherSystem.instance;
            weather.ServerBegin(WeatherKind.Tornado, 1f, 200f, 0f);
            Vector2 middle = new Vector2(spot.x, spot.z) - new Vector2(way.x, way.z) * TornadoPlan.Travel(age, speed);
            var plan = new TornadoNow { start = weather.clock - age, speed = speed, phase = 1.3f };
            for (int i = 0; i < TornadoPlan.stops; i++) plan[i] = middle + new Vector2(way.x, way.z) * ((i - 1) * TornadoPlan.stride);
            weather.route.Value = plan;
            weather.now.Value = new WeatherNow { kind = WeatherKind.Tornado, start = plan.start, duration = 200f, strength = 1f, heading = 30f };
        }

        internal static void Calm()
        {
            WeatherSystem.instance.now.Value = default;
        }

        static void Clock(string hour)
        {
            WorldState world = Game.world;
            float time = hour == "noite" ? world.dayLength.Value + 0.5f * world.nightLength.Value : (hour == "tarde" ? 0.9f : 0.42f) * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static bool Open(Vector3 from, Vector3 to)
        {
            for (float t = 0.04f; t < 0.94f; t += 0.03f)
            {
                Vector3 at = Vector3.Lerp(from, to, t);
                if (Game.terrain.SurfaceHeight(at.x, at.z) > at.y) return false;
            }
            return true;
        }

        static bool Seat(Vector3 tornado, float distance, out Vector3 seat)
        {
            seat = tornado;
            float best = float.MinValue;
            for (int i = 0; i < 72; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 5f, 0f) * Vector3.forward;
                Vector3 at = Ground(tornado + way * distance);
                if (!Game.terrain.IsLand(at.x, at.z) || at.magnitude > Game.terrain.boundaryRadius) continue;
                Vector3 eye = at + Vector3.up * 1.7f;
                if (Physics.CheckSphere(eye, 0.6f, Layers.groundMask | Layers.worldMask)) continue;
                float score = Open(eye, tornado + Vector3.up * 3f) ? 6f : Open(eye, tornado + Vector3.up * 30f) ? 3f : 0f;
                if (!Physics.Raycast(eye, (tornado + Vector3.up * 40f - eye).normalized, Mathf.Min(40f, distance * 0.7f), Layers.groundMask | Layers.worldMask)) score += 2f;
                score -= Crowded(at, Vector3.ProjectOnPlane(tornado - at, Vector3.up).normalized) * 1.5f;
                if (Doomed(at)) score -= 40f;
                score += Random.value;
                if (score <= best) continue;
                best = score;
                seat = at;
            }
            return best > float.MinValue;
        }

        internal static Vector3 Meadow(float forest = 0.45f)
        {
            Vector3 best = Vector3.zero;
            float score = float.MinValue;
            for (int i = 0; i < 500; i++)
            {
                Vector2 spot = Random.insideUnitCircle * (Game.terrain.islandRadius * 0.6f);
                var at = new Vector3(spot.x, 0f, spot.y);
                if (!Game.terrain.IsLand(spot.x, spot.y) || Game.pois.IsInsidePoi(at, 25f) || Doomed(at) || Game.terrain.GetNormal(spot.x, spot.y).y < 0.96f) continue;
                float value = -Mathf.Abs(Game.terrain.ForestAt(spot.x, spot.y) - forest) * 6f + Random.value;
                if (value <= score) continue;
                score = value;
                best = Ground(at);
            }
            return best;
        }

        static bool Doomed(Vector3 at) => Game.pois.TryFind(PoiKind.DeadZone, out PoiInfo zone) && Vector3.ProjectOnPlane(zone.position - at, Vector3.up).magnitude < zone.radius + 60f;

        static float Crowded(Vector3 seat, Vector3 way)
        {
            FireSystem fires = FireSystem.instance;
            if (fires == null || !fires.isReady) return 0f;
            float block = 0f;
            for (float t = -4f; t < 60f; t += 8f)
            {
                fires.plants.Near(seat + way * t, 8f, crowns);
                for (int i = 0; i < crowns.Count; i++)
                {
                    Vector3 offset = Vector3.ProjectOnPlane(crowns[i].position - seat, Vector3.up);
                    float along = Vector3.Dot(offset, way);
                    if (along < -5f || crowns[i].height < 2f) continue;
                    float side = (offset - way * along).magnitude;
                    if (side < crowns[i].crown + 1.2f + Mathf.Max(0f, along) * 0.06f) block += 8f / (8f + Mathf.Max(0f, along));
                }
            }
            return block;
        }

        static readonly List<BurnPlant> crowns = new List<BurnPlant>();

        static Vector3 Site(string place)
        {
            if (place == "cidade" && Game.pois.TryFind(PoiKind.Town, out PoiInfo town)) return Ground(town.position + new Vector3(town.radius * 0.8f, 0f, 0f));
            if (place == "mar")
            {
                for (float r = Game.terrain.islandRadius * 0.6f; r < Game.terrain.boundaryRadius + 60f; r += 4f)
                {
                    Vector3 at = Quaternion.Euler(0f, 200f, 0f) * Vector3.forward * r;
                    if (Game.terrain.GetHeight(at.x, at.z) < Game.terrain.seaLevel - 2f) return Ground(at + at.normalized * 45f);
                }
            }
            return Meadow();
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            foreach (string place in Option("-tornadoLugar", "campo").Split(',')) yield return Shoot(pilot, player, Site(place), place);
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-tornadoFim") >= 0) yield return Unfold(pilot, player);
            End(pilot);
        }

        static IEnumerator Shoot(AutoPilot pilot, PlayerAgent player, Vector3 spot, string place)
        {
            player.vitals.godMode = true;
            float age = Number(Option("-tornadoIdade", "80"));
            foreach (string hour in Option("-tornadoHoras", "dia").Split(','))
            {
                Clock(hour);
                foreach (string text in Option("-tornadoDistancias", "600,250,90,45,20").Split(','))
                {
                    float distance = Number(text);
                    if (!Seat(spot, distance, out Vector3 seat)) continue;
                    Stage(spot, Vector3.right, age, 0.02f);
                    Vector3 way = spot - seat;
                    player.motor.Teleport(seat + Vector3.up * 0.2f, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                    yield return new WaitForSeconds(distance > 300f ? 4f : 2.4f);
                    player.motor.Teleport(seat + Vector3.up * 0.2f, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                    float tilt = distance > 300f ? 7f : distance > 120f ? 15f : distance > 30f ? 18f : 14f;
                    player.motor.AddRecoil(tilt, 0f);
                    yield return new WaitForSeconds(0.8f);
                    pilot.Shot($"{place}_{hour}_{distance:000}");
                    pilot.Note($"{place} {hour} {distance:0} m pe={Tornado.foot} forca={Tornado.force:0.00} puxao={Tornado.Grip(player.transform.position):0.00} neblina={RenderSettings.fogDensity:0.0000} luz={RenderSettings.ambientSkyColor.linear.maxColorComponent:0.0000}+{Game.dayNight.sun.intensity:0.0000} arvores={WeatherSystem.instance.felledCount}");
                    yield return new WaitForSeconds(0.3f);
                }
            }
        }

        static IEnumerator Film(AutoPilot pilot, PlayerAgent player)
        {
            yield return Unfold(pilot, player);
            End(pilot);
        }

        static IEnumerator Unfold(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Vector3 spot = Site("campo");
            Clock(Option("-tornadoHoras", "dia").Split(',')[0]);
            if (!Seat(spot, 260f, out Vector3 seat)) seat = spot + Vector3.forward * 260f;
            Vector3 way = spot - seat;
            float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            player.motor.Teleport(seat + Vector3.up * 0.2f, yaw);
            yield return new WaitForSeconds(1f);
            Calm();
            yield return new WaitForSeconds(1f);
            Vector3 along = way.normalized;
            foreach (float age in new[] { 6f, 16f, 21f, 25f, 29f, 34f })
            {
                Stage(spot, along, age, 0.02f);
                player.motor.Teleport(seat + Vector3.up * 0.2f, yaw);
                player.motor.AddRecoil(16f, 0f);
                yield return new WaitForSeconds(age < 7f ? 3f : 1.6f);
                pilot.Shot($"filme_{age:000}");
                yield return new WaitForSeconds(0.2f);
            }
            foreach (float age in new[] { 201f, 206f, 210f, 214f })
            {
                Stage(spot, along, age, 0.02f);
                yield return new WaitForSeconds(1.2f);
                pilot.Shot($"filme_{age:000}");
                yield return new WaitForSeconds(0.2f);
            }
        }

        static IEnumerator Pass(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 field = Meadow(0.2f);
            Clock("dia");
            player.motor.Teleport(field + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(2f);
            StructurePiece wood = Game.building.ServerSpawnFor(Game.building.catalog.Find("parede_madeira"), Ground(field + new Vector3(0f, 0f, 9f)), Quaternion.identity, player);
            float before = wood != null ? wood.health.Value : 0f;
            Stage(field, Vector3.right, 45f, 6.7f);
            TornadoNow plan = WeatherSystem.instance.route.Value;
            for (int i = 0; i < TornadoPlan.stops; i++) plan[i] -= new Vector2(95f, 0f);
            WeatherSystem.instance.route.Value = plan;
            float peak = 0f;
            float health = 100f;
            bool flew = false;
            Vector3 start = player.transform.position;
            float began = Time.time;
            int frame = 0;
            while (Time.time - began < 34f)
            {
                flew |= player.motor.isTossed;
                peak = Mathf.Max(peak, player.transform.position.y - start.y);
                health = player.vitals.health.Value;
                if (Time.time - began > frame * 3f)
                {
                    pilot.Shot($"passa_{frame:00}");
                    pilot.Note($"  {Time.time - began:0}s funil a {Tornado.Distance(player.transform.position):0} m, andou {Tornado.velocity.magnitude:0.0} m/s, jogador +{player.transform.position.y - start.y:0} vida {health:0}");
                    frame++;
                }
                yield return null;
            }
            Check(pilot, flew && peak > 8f && player.isAlive, $"passando por cima: subiu {peak:0} m, parou a {Vector3.Distance(start, player.transform.position):0} m, vida {health:0}");
            Check(pilot, wood != null && wood.isAlive && wood.health.Value < before, $"parede de madeira no caminho: {before:0} -> {(wood != null ? wood.health.Value : 0f):0}");
            End(pilot);
        }

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player)
        {
            WeatherSystem weather = WeatherSystem.instance;
            Clock("dia");
            int count = 0;
            for (int i = 0; i < 2000; i++)
            {
                if (WeatherPlan.Pick(Game.terrain.biome, WeatherKind.Clear, false, true, (i + 0.5f) / 2000f) == WeatherKind.Tornado) count++;
                if (WeatherPlan.Pick(Game.terrain.biome, WeatherKind.Clear, true, true, (i + 0.5f) / 2000f) == WeatherKind.Tornado) count += 100000;
            }
            Check(pilot, count > 100 && count < 600, "sorteio: " + count / 20f + "% dos eventos, nunca no dia 1");

            float nearestTrader = float.MaxValue;
            float nearestPlayer = 0f;
            for (int i = 0; i < 25; i++)
            {
                weather.ServerBegin(WeatherKind.Tornado, 1f, 200f, 0f);
                float least = float.MaxValue;
                for (float s = 22f; s < weather.now.Value.duration; s += 1f)
                {
                    Vector2 at = TornadoPlan.At(weather.route.Value, s);
                    var point = new Vector3(at.x, 0f, at.y);
                    least = Mathf.Min(least, Vector3.ProjectOnPlane(player.transform.position - point, Vector3.up).magnitude);
                    if (Game.pois.TryFind(PoiKind.Trader, out PoiInfo trader)) nearestTrader = Mathf.Min(nearestTrader, Vector3.ProjectOnPlane(trader.position - point, Vector3.up).magnitude);
                }
                nearestPlayer = Mathf.Max(nearestPlayer, least);
            }
            Check(pilot, nearestTrader > 55f && nearestPlayer < 140f, $"25 rotas: mercador a {nearestTrader:0} m no minimo, jogador a {nearestPlayer:0} m no maximo");

            Vector3 field = Meadow(0.2f);
            Calm();
            player.motor.Teleport(field + Vector3.right * 34f + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(1.5f);
            Stage(field, Vector3.right, 60f, 0.02f);
            yield return new WaitForSeconds(0.6f);
            Vector3 before = player.transform.position;
            yield return new WaitForSeconds(1f);
            float dragged = Vector3.ProjectOnPlane(player.transform.position - before, Vector3.up).magnitude;
            Check(pilot, dragged > 1.5f && dragged < 11f, $"a 34 m o vento arrasta {dragged:0.0} m por segundo");

            Vector3 park = Ground(field + new Vector3(8f, 0f, 6f));
            Vehicle car = VehicleSystem.instance.Spawn("carro", park + Vector3.up * 0.4f, Quaternion.identity, default);
            Vehicle truck = VehicleSystem.instance.Spawn("caminhao", Ground(field + new Vector3(-12f, 0f, 8f)) + Vector3.up * 0.5f, Quaternion.identity, default);
            if (car != null) car.ServerSetup(car.maxHealth, car.tankLiters);
            if (truck != null) truck.ServerSetup(truck.maxHealth, truck.tankLiters);
            Vector3 carFrom = car != null ? car.transform.position : park;
            Vector3 truckFrom = truck != null ? truck.transform.position : park;
            string prey = Game.terrain.biome == Biome.Tundra ? "lobo" : Game.terrain.biome == Biome.Desert ? "escorpiao" : "lobo";
            Enemy victim = Game.enemies.ServerSpawn(prey, field + new Vector3(4f, 0f, -5f), 40f);
            WorldItem item = WorldItem.ServerSpawn(new ItemStack(Game.items.IndexOf("madeira"), 7), field + new Vector3(-3f, 0.5f, 3f));
            Vector3 itemFrom = item != null ? item.transform.position : field;
            BuildCatalog catalog = Game.building.catalog;
            StructurePiece wood = Game.building.ServerSpawnFor(catalog.Find("parede_madeira"), Ground(field + new Vector3(15f, 0f, -12f)), Quaternion.identity, player);
            StructurePiece stone = Game.building.ServerSpawnFor(catalog.Find("parede_pedra"), Ground(field + new Vector3(15f, 0f, -15f)), Quaternion.identity, player);
            float woodFrom = wood != null ? wood.health.Value : 0f;
            float stoneFrom = stone != null ? stone.health.Value : 0f;
            player.vitals.godMode = false;
            player.vitals.health.Value = 100f;
            player.motor.Teleport(field + new Vector3(7f, 0.2f, 0f), 0f);
            Vector3 start = player.transform.position;
            float peak = 0f;
            float carPeak = 0f;
            float truckPeak = 0f;
            float enemyPeak = 0f;
            float enemyHealth = victim != null ? victim.health.Value : 0f;
            float enemyLow = enemyHealth;
            Vector3 enemyFrom = victim != null ? victim.transform.position : field;
            bool flew = false;
            float landed = -1f;
            float noted = 0f;
            float began = Time.time;
            while (Time.time - began < 16f)
            {
                flew |= player.motor.isTossed;
                if (Time.time - began > noted + 0.5f)
                {
                    noted = Time.time - began;
                    Tornado.Compass(player.transform.position, out _, out _, out float gapNow);
                    pilot.Note($"  {noted:0.0}s jogador +{player.transform.position.y - Tornado.foot.y:0.0} raio {gapNow:0} gira={player.motor.isWhirling} chao={player.motor.isGrounded} deitado={player.motor.toss.isDown} vel={player.motor.velocity} | carro {(car != null ? car.center.y - Tornado.foot.y : 0f):0.0} raio {(car != null ? Tornado.Distance(car.center) : 0f):0} parado={(car != null && car.isParked)} v={(car != null ? car.body.linearVelocity : Vector3.zero)} | item {(item != null ? Tornado.Distance(item.transform.position) : -1f):0}");
                    if (noted < 5f) pilot.Shot($"voo_{Mathf.RoundToInt(noted * 10f):00}");
                }
                peak = Mathf.Max(peak, player.transform.position.y - start.y);
                if (flew && !player.motor.isTossed && landed < 0f) landed = Time.time - began;
                if (car != null) carPeak = Mathf.Max(carPeak, car.transform.position.y - carFrom.y);
                if (truck != null) truckPeak = Mathf.Max(truckPeak, truck.transform.position.y - truckFrom.y);
                if (victim != null) enemyPeak = Mathf.Max(enemyPeak, victim.transform.position.y - enemyFrom.y);
                if (victim != null) enemyLow = Mathf.Min(enemyLow, victim.health.Value);
                if (landed > 0f && Time.time - began > 11f) break;
                yield return null;
            }
            float thrown = Vector3.ProjectOnPlane(player.transform.position - start, Vector3.up).magnitude;
            Check(pilot, flew && peak > 10f && thrown > 15f, $"jogador arremessado: subiu {peak:0} m, caiu a {thrown:0} m em {landed:0.0} s");
            Check(pilot, player.isAlive && player.vitals.health.Value > 5f && player.vitals.health.Value < 99f, $"sobrevive com {player.vitals.health.Value:0} de vida");
            Check(pilot, car != null && carPeak > 2.5f && car.isRunnable, $"carro voou {carPeak:0.0} m e ficou com {(car != null ? car.health.Value / car.maxHealth * 100f : 0f):0}%");
            Check(pilot, truck != null && truckPeak < carPeak * 0.5f, $"caminhao de 4,2 t resistiu: {truckPeak:0.0} m");
            Check(pilot, victim == null || !victim.isAlive || enemyPeak > 4f && enemyLow < enemyHealth - 40f, $"criatura {prey}: subiu {enemyPeak:0} m, vida {enemyHealth:0} -> {enemyLow:0} no pior momento");
            Check(pilot, item != null && Vector3.Distance(item.transform.position, itemFrom) > 8f && Mathf.Abs(item.transform.position.y - Ground(item.transform.position).y) < 3f, $"item solto foi parar a {(item != null ? Vector3.Distance(item.transform.position, itemFrom) : 0f):0} m");
            Check(pilot, wood != null && wood.health.Value < woodFrom && wood.isAlive, $"madeira perde pouco: {woodFrom:0} -> {(wood != null ? wood.health.Value : 0f):0} em 12 s parado em cima");
            Check(pilot, stone != null && stone.health.Value == stoneFrom, "pedra nao perde nada");
            Check(pilot, weather.felledCount > 0, "arvores arrancadas: " + weather.felledCount);

            Calm();
            player.vitals.godMode = true;
            if (AutoPilot6CLIMA.Seat("dentro", out Vector3 room, out float roomYaw))
            {
                player.motor.Teleport(room + Vector3.up * 0.1f, roomYaw);
                yield return new WaitForSeconds(1.5f);
                player.vitals.godMode = false;
                Vector3 seat = player.transform.position;
                Stage(room, Vector3.right, 60f, 0.02f);
                yield return new WaitForSeconds(3f);
                Check(pilot, !player.motor.isTossed && Vector3.Distance(seat, player.transform.position) < 0.7f && Tornado.Exposure(seat) < 0.05f, $"dentro de uma casa do mapa o funil passa por cima: exposicao {Tornado.Exposure(seat):0.0}, saiu do lugar {Vector3.Distance(seat, player.transform.position):0.0} m");
                player.vitals.godMode = true;
            }
            if (Game.terrain.caves.Count > 0 && AutoPilot6CLIMA.Seat("caverna", out Vector3 cave, out float caveYaw))
            {
                Calm();
                player.motor.Teleport(cave, caveYaw);
                yield return new WaitForSeconds(1.5f);
                player.vitals.godMode = false;
                Vector3 seat = player.transform.position;
                Stage(Ground(cave), Vector3.right, 60f, 0.02f);
                yield return new WaitForSeconds(3f);
                Check(pilot, !player.motor.isTossed && Vector3.Distance(seat, player.transform.position) < 0.7f, $"na caverna: exposicao {Tornado.Exposure(seat):0.0}, saiu do lugar {Vector3.Distance(seat, player.transform.position):0.0} m");
                player.vitals.godMode = true;
            }

            weather.ServerBegin(WeatherKind.Tornado, 1f, 200f, 0f);
            yield return new WaitForSeconds(2f);
            WorldSave captured = null;
            System.Action<WorldSave> capture = save => captured = save;
            Game.save.capturing += capture;
            Game.save.SaveSilently();
            Game.save.capturing -= capture;
            TornadoNow kept = weather.route.Value;
            Calm();
            yield return new WaitForSeconds(0.4f);
            bool gone = !Tornado.isLive;
            weather.ServerRestore(captured != null ? captured.weatherState : null, false);
            yield return new WaitForSeconds(0.4f);
            TornadoNow back = weather.route.Value;
            Check(pilot, gone && Tornado.isLive && (back[3] - kept[3]).magnitude < 0.1f && (back[15] - kept[15]).magnitude < 0.1f && Mathf.Abs(back.speed - kept.speed) < 0.01f, $"salvo e retomado no mesmo caminho, idade {weather.age:0.0}");
            End(pilot);
        }

        static BuildPiece PieceOf(PieceKind kind, BuildTier tier)
        {
            foreach (BuildPiece piece in Game.building.catalog.pieces)
            {
                if (piece != null && piece.kind == kind && piece.tier == tier) return piece;
            }
            return null;
        }

        static List<StructurePiece> House(Vector3 site, BuildTier tier, PlayerAgent player, out Vector3 floor)
        {
            var made = new List<StructurePiece>();
            float top = float.MinValue;
            for (int x = -1; x <= 1; x++)
            {
                for (int z = -1; z <= 1; z++) top = Mathf.Max(top, Game.terrain.SurfaceHeight(site.x + x * 2f, site.z + z * 2f));
            }
            var origin = new Vector3(site.x, top + 0.2f, site.z);
            void Raise(PieceKind kind, Vector3 offset, float yaw)
            {
                BuildPiece piece = PieceOf(kind, tier);
                StructurePiece built = piece != null ? Game.building.ServerSpawnFor(piece, origin + offset, Quaternion.Euler(0f, yaw, 0f), player) : null;
                if (built != null) made.Add(built);
            }
            for (int x = 0; x < 2; x++)
            {
                for (int z = 0; z < 2; z++)
                {
                    Raise(PieceKind.Foundation, new Vector3(x * 3f - 1.5f, 0f, z * 3f - 1.5f), 0f);
                    Raise(PieceKind.Floor, new Vector3(x * 3f - 1.5f, BuildingSystem.storeyHeight, z * 3f - 1.5f), 0f);
                }
                Raise(PieceKind.Wall, new Vector3(x * 3f - 1.5f, 0f, 3f), 0f);
                Raise(x == 0 ? PieceKind.Doorway : PieceKind.Wall, new Vector3(x * 3f - 1.5f, 0f, -3f), 180f);
                Raise(PieceKind.Wall, new Vector3(3f, 0f, x * 3f - 1.5f), 90f);
                Raise(PieceKind.Wall, new Vector3(-3f, 0f, x * 3f - 1.5f), 270f);
            }
            floor = origin;
            return made;
        }

        static void Walk(Vector3 field, float back)
        {
            Stage(field, Vector3.right, 45f, 6.7f);
            TornadoNow plan = WeatherSystem.instance.route.Value;
            for (int i = 0; i < TornadoPlan.stops; i++) plan[i] -= new Vector2(back, 0f);
            WeatherSystem.instance.route.Value = plan;
        }

        static IEnumerator Review(AutoPilot pilot, PlayerAgent player)
        {
            Clock("dia");
            player.vitals.godMode = true;
            Game.ui.ToggleAdmin();
            yield return new WaitForSecondsRealtime(0.8f);
            Game.ui.admin.ShowPage(AdminPage.Server);
            yield return new WaitForSecondsRealtime(0.8f);
            pilot.Shot("painel_servidor");
            yield return new WaitForSecondsRealtime(0.3f);
            Game.ui.admin.Close();

            Vector3 field = Meadow(0.15f);
            player.motor.Teleport(field + Vector3.up * 0.3f, 0f);
            yield return new WaitForSeconds(1.5f);
            List<StructurePiece> stone = House(field + Vector3.forward * 5f, BuildTier.Stone, player, out Vector3 room);
            List<StructurePiece> wood = House(field + Vector3.back * 7f, BuildTier.Wood, player, out Vector3 cabin);
            Game.resources.ServerClearUnderStructures();
            yield return new WaitForSeconds(0.5f);
            StructurePiece table = Game.building.ServerSpawnFor(Game.building.catalog.Find("mesa_madeira") ?? Game.building.catalog.Find("mesa_redonda"), room + new Vector3(1.6f, 0.05f, 1.6f), Quaternion.identity, player);
            StructurePiece leaf = Game.building.ServerSpawnFor(Game.building.catalog.Find("porta_madeira"), room + new Vector3(-1.5f, 0f, -3f), Quaternion.Euler(0f, 180f, 0f), player);
            player.motor.Teleport(room + new Vector3(0.4f, 0.3f, 0.6f), 200f);
            yield return new WaitForSeconds(1f);
            player.vitals.godMode = false;
            player.vitals.health.Value = 100f;
            float full = 0f;
            foreach (StructurePiece piece in wood) full += piece.health.Value;
            float hard = 0f;
            foreach (StructurePiece piece in stone) hard += piece.health.Value;
            Vector3 seat = player.transform.position;
            Walk(field, 80f);
            float worst = 0f;
            float moved = 0f;
            bool flew = false;
            float began = Time.time;
            int frame = 0;
            while (Time.time - began < 24f)
            {
                flew |= player.motor.isTossed;
                worst = Mathf.Max(worst, Tornado.Exposure(player.transform.position));
                moved = Mathf.Max(moved, Vector3.Distance(seat, player.transform.position));
                if (Time.time - began > frame * 4f + 2f) pilot.Shot($"base_{frame++:00}");
                yield return null;
            }
            int standing = 0;
            float left = 0f;
            foreach (StructurePiece piece in wood)
            {
                if (piece == null || !piece.isAlive) continue;
                standing++;
                left += piece.health.Value;
            }
            float solid = 0f;
            foreach (StructurePiece piece in stone) solid += piece != null && piece.isAlive ? piece.health.Value : 0f;
            Check(pilot, !flew && worst < 0.05f && moved < 0.5f && player.vitals.health.Value > 99f, $"dentro da base de pedra ({stone.Count} pecas, movel {(table != null ? table.pieceId : "nenhum")}, porta {(leaf != null ? leaf.pieceId : "nenhuma")}): exposicao {worst:0.0}, andou {moved:0.0} m, vida {player.vitals.health.Value:0}");
            Check(pilot, wood.Count > 10 && standing == wood.Count && left < full * 0.95f && left > full * 0.5f, $"base de madeira: {standing} de {wood.Count} pecas em pe, vida {left / full * 100f:0}%");
            Check(pilot, stone.Count > 10 && Mathf.Approximately(solid, hard), $"base de pedra: vida {hard:0} -> {solid:0}");
            player.vitals.godMode = true;
            player.motor.Teleport(field + new Vector3(14f, 0.4f, 0f), 200f);
            yield return new WaitForSeconds(1f);
            pilot.Shot("base_depois");
            yield return new WaitForSeconds(0.3f);

            Calm();
            Vector3 lawn = Meadow(0.15f);
            player.motor.Teleport(lawn + new Vector3(8f, 0.3f, 0f), 0f);
            yield return new WaitForSeconds(1.5f);
            StructurePiece stool = Game.building.ServerSpawnFor(Game.building.catalog.Find("cadeira_madeira"), Ground(lawn + new Vector3(8f, 0f, 1.4f)), Quaternion.identity, player);
            yield return new WaitForSeconds(0.5f);
            if (stool != null && stool.TryGetComponent(out Furniture chair)) player.seat.AskSit(chair);
            yield return new WaitForSeconds(0.8f);
            bool sat = player.seat.isSitting;
            player.vitals.godMode = false;
            player.vitals.health.Value = 100f;
            Stage(lawn, Vector3.right, 60f, 0.02f);
            flew = false;
            float peak = 0f;
            float floorY = player.transform.position.y;
            for (began = Time.time; Time.time - began < 9f;)
            {
                flew |= player.motor.isTossed;
                peak = Mathf.Max(peak, player.transform.position.y - floorY);
                yield return null;
            }
            Check(pilot, sat && flew && peak > 8f && player.isAlive, $"sentado={sat} numa cadeira ao relento: voou={flew} {peak:0} m, vida {player.vitals.health.Value:0}");

            Calm();
            player.vitals.godMode = true;
            yield return new WaitForSeconds(0.5f);
            Vector3 park = Ground(lawn + new Vector3(9f, 0f, -4f));
            player.motor.Teleport(park + new Vector3(3f, 0.3f, 0f), 0f);
            yield return new WaitForSeconds(1.2f);
            Vehicle car = VehicleSystem.instance.Spawn("carro", park + Vector3.up * 0.5f, Quaternion.identity, default);
            car.ServerSetup(car.maxHealth, car.tankLiters);
            yield return new WaitForSeconds(0.8f);
            player.seat.ServerEnter(car, 0);
            yield return new WaitForSeconds(1f);
            bool drove = player.seat.isDriver;
            player.vitals.godMode = false;
            player.vitals.health.Value = 100f;
            floorY = car.center.y;
            peak = 0f;
            Stage(lawn, Vector3.right, 60f, 0.02f);
            frame = 0;
            for (began = Time.time; Time.time - began < 14f;)
            {
                if (car != null) peak = Mathf.Max(peak, car.center.y - floorY);
                yield return null;
                if (Time.time - began < frame * 1.2f + 1f || frame > 3) continue;
                yield return new WaitForEndOfFrame();
                pilot.Shot($"motorista_{frame++}");
            }
            Check(pilot, drove && peak > 2.5f && player.isAlive && car != null && car.isRunnable, $"dirigindo={drove}: carro subiu {peak:0.0} m, ficou com {(car != null ? car.health01 * 100f : 0f):0}%, motorista com {player.vitals.health.Value:0}");
            player.vitals.godMode = true;
            Calm();
            if (player.seat.isSeated) player.seat.ServerLeave(car.CurrentPose());
            yield return new WaitForSeconds(0.6f);

            Vector3 hill = Slope();
            player.motor.Teleport(hill + new Vector3(45f, 1f, 0f), 270f);
            yield return new WaitForSeconds(1.5f);
            var goods = new List<WorldItem>();
            for (int i = 0; i < 12; i++) goods.Add(WorldItem.ServerSpawn(new ItemStack(Game.items.IndexOf("madeira"), 3), Ground(hill + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * 6f) + Vector3.up * 0.4f));
            var homes = new List<Vector3>();
            foreach (WorldItem one in goods) homes.Add(one.transform.position);
            Stage(hill, Vector3.right, 60f, 0.02f);
            yield return new WaitForSeconds(6f);
            int gone = 0;
            int buried = 0;
            float deepest = 0f;
            for (int i = 0; i < goods.Count; i++)
            {
                if (goods[i] == null) continue;
                Vector3 at = goods[i].transform.position;
                if (Vector3.Distance(at, homes[i]) > 8f) gone++;
                float under = Game.terrain.GetHeight(at.x, at.z) - at.y;
                deepest = Mathf.Max(deepest, under);
                if (under > 0.4f) buried++;
            }
            Check(pilot, gone > 6 && buried == 0, $"na ladeira: {gone} de {goods.Count} itens voaram, {buried} enterrados, pior {deepest:0.0} m");
            End(pilot);
        }

        static Vector3 Slope()
        {
            Vector3 best = Meadow();
            float steep = 1f;
            for (int i = 0; i < 900; i++)
            {
                Vector2 spot = Random.insideUnitCircle * (Game.terrain.islandRadius * 0.7f);
                if (!Game.terrain.IsLand(spot.x, spot.y) || Game.terrain.IsCaveFootprint(spot.x, spot.y) || Game.pois.IsInsidePoi(new Vector3(spot.x, 0f, spot.y), 25f)) continue;
                float flat = Game.terrain.GetNormal(spot.x, spot.y).y;
                if (flat >= steep || flat < 0.8f) continue;
                steep = flat;
                best = Ground(new Vector3(spot.x, 0f, spot.y));
            }
            return best;
        }

        static IEnumerator Host(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Clock("dia");
            Vector3 wood = Meadow(0.6f);
            Walk(wood, 120f);
            pilot.Note($"rota: aos 70 s em {TornadoPlan.At(WeatherSystem.instance.route.Value, 70f)}");
            yield return Until(() => Game.players.Count > 1, 90f);
            yield return new WaitForSeconds(12f);
            PlayerAgent guest = null;
            foreach (PlayerAgent one in Game.players) if (one != player) guest = one;
            if (guest == null)
            {
                Check(pilot, false, "ninguem entrou");
                End(pilot);
                yield break;
            }
            Vector3 field = Meadow(0.15f);
            float peak = 0f;
            bool flew = false;
            for (int round = 0; round < 9 && peak < 12f && guest != null; round++)
            {
                Stage(field, Vector3.right, 62f, 0.02f);
                guest.ServerTeleport(field + new Vector3(6f, 0.4f, 0f), 0f);
                for (float t = 0f; t < 11f && guest != null; t += Time.deltaTime)
                {
                    flew |= guest.motor.isTossed;
                    if (flew) peak = Mathf.Max(peak, guest.transform.position.y - field.y);
                    yield return null;
                }
            }
            Check(pilot, flew && peak > 8f, $"visitante arremessado visto do anfitriao: subiu {peak:0} m");
            pilot.Note($"pe={Tornado.foot} idade={WeatherSystem.instance.age:0.0}");
            yield return new WaitForSeconds(5f);
            End(pilot);
        }

        static IEnumerator Guest(AutoPilot pilot, PlayerAgent player)
        {
            yield return Until(() => Tornado.isLive && Tornado.force > 0.5f, 90f);
            yield return new WaitForSeconds(2f);
            int bald = 0;
            foreach (ResourceNode node in Object.FindObjectsByType<ResourceNode>()) if (node.isStripped) bald++;
            Check(pilot, Tornado.isLive, $"visitante ve o tornado: pe={Tornado.foot} idade={WeatherSystem.instance.age:0.0}, aos 70 s em {TornadoPlan.At(WeatherSystem.instance.route.Value, 70f)}, arvores peladas {bald}");
            Vector3 aim = Tornado.foot - player.transform.position;
            player.motor.Face(Mathf.Atan2(aim.x, aim.z) * Mathf.Rad2Deg, -12f);
            yield return new WaitForSeconds(0.5f);
            pilot.Shot("chegada");
            float peak = 0f;
            float floor = player.transform.position.y;
            bool rode = false;
            for (float t = 0f; t < 90f && peak < 12f; t += Time.deltaTime)
            {
                if (player == null) break;
                if (Tornado.Distance(player.transform.position) < 60f)
                {
                    if (!rode && player.motor.isWhirling) pilot.Shot("girando");
                    rode |= player.motor.isWhirling;
                    peak = Mathf.Max(peak, player.transform.position.y - Tornado.foot.y);
                }
                yield return null;
            }
            Check(pilot, rode && peak > 8f && player.isAlive, $"visitante girou no funil: subiu {peak:0} m, vida {player.vitals.health.Value:0}");
            yield return new WaitForSeconds(4f);
            End(pilot);
        }
    }
}
