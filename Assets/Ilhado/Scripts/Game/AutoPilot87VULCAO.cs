using System.Collections;
using System.Globalization;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot87VULCAO
    {
        const float wholeSeconds = 210f;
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
            AutoPilot.RegisterMode("vulcaoFotos", (pilot, player, t) => Drive(pilot, player, t, Photos));
            AutoPilot.RegisterMode("vulcaoFilme", (pilot, player, t) => Drive(pilot, player, t, Film));
            AutoPilot.RegisterMode("vulcaoProva", (pilot, player, t) => Drive(pilot, player, t, Prove));
            AutoPilot.RegisterMode("vulcaoRede", (pilot, player, t) => Drive(pilot, player, t, Game.isHost ? Host : Guest));
            AutoPilot.ShareMode("vulcaoRede");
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
            pilot.Note("VULCAO total OK=" + passed + " FALHA=" + failed);
            pilot.Leave();
        }

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static void Clock(string hour)
        {
            WorldState world = Game.world;
            float time = hour == "noite" ? world.dayLength.Value + 0.5f * world.nightLength.Value : (hour == "tarde" ? 0.9f : 0.42f) * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static double anchor;

        static void Stage(float age, float heading = 77f)
        {
            WeatherSystem weather = WeatherSystem.instance;
            weather.ServerRestore(null, false);
            weather.now.Value = new WeatherNow { kind = WeatherKind.Eruption, start = weather.clock - age, duration = wholeSeconds, strength = 1f, heading = heading };
            anchor = weather.now.Value.start;
        }

        static Vector3 Ground(Vector3 point)
        {
            point.y = Mathf.Max(Game.terrain.SurfaceHeight(point.x, point.z), Game.terrain.seaLevel);
            return point;
        }

        static bool Seat(float distance, out Vector3 seat)
        {
            seat = Volcano.vent;
            float best = float.MinValue;
            for (int i = 0; i < 90; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 4f, 0f) * Vector3.forward;
                Vector3 at = Ground(Volcano.vent + way * distance);
                if (!Game.terrain.IsLand(at.x, at.z) || at.magnitude > Game.terrain.boundaryRadius || Game.pois.IsInsidePoi(at, 4f)) continue;
                Vector3 eye = at + Vector3.up * 1.7f;
                if (Physics.CheckSphere(eye, 0.6f, Layers.groundMask)) continue;
                float score = 0f;
                for (float t = 0.03f; t < 0.95f; t += 0.03f)
                {
                    Vector3 spot = Vector3.Lerp(eye, Volcano.vent + Vector3.up * 8f, t);
                    if (Game.terrain.SurfaceHeight(spot.x, spot.z) > spot.y) score -= 1f;
                }
                Vector3 look = (Volcano.vent + Vector3.up * 25f - eye).normalized;
                if (Physics.Raycast(eye, look, 45f, Layers.groundMask)) score -= 7f;
                for (float t = 3f; t < 36f; t += 5f) if (Physics.CheckSphere(eye + look * t, 1.4f, Layers.groundMask)) score -= 1.5f;
                if (Volcano.LavaGap(at) < 6f) score -= 20f;
                if (score <= best) continue;
                best = score;
                seat = at;
            }
            return best > float.MinValue;
        }

        static void Face(PlayerAgent player, Vector3 seat, Vector3 target)
        {
            Vector3 way = target - seat - Vector3.up * 1.7f;
            player.motor.Teleport(seat + Vector3.up * 0.2f, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
            player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg);
        }

        static IEnumerator Look(PlayerAgent player, Vector3 seat, Vector3 target, float seconds)
        {
            Face(player, seat, target);
            float until = Time.time + seconds;
            while (Time.time < until)
            {
                Vector3 way = target - player.cameraRig.worldCamera.transform.position;
                player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg);
                yield return null;
            }
        }

        static bool Bank(int index, float share, float away, out Vector3 seat, out Vector3 aim)
        {
            seat = aim = Volcano.vent;
            if (Volcano.flows.Count == 0) return false;
            VolcanoFlow flow = Volcano.flows[index % Volcano.flows.Count];
            float along = flow.length * share;
            Vector3 spot = flow.At(along, out Vector3 way);
            Vector3 side = new Vector3(-way.z, 0f, way.x).normalized;
            for (int k = 0; k < 2; k++)
            {
                Vector3 at = Ground(spot + side * ((k == 0 ? 1f : -1f) * (flow.Half(along) + away)) + way.normalized * (away * 0.8f));
                if (Physics.CheckSphere(at + Vector3.up * 1.7f, 0.5f, Layers.groundMask)) continue;
                seat = at;
                aim = flow.At(Mathf.Min(flow.length, along + (share > 0.8f ? -10f : 16f)), out _) + Vector3.up * 0.5f;
                return true;
            }
            return false;
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            if (!WeatherSystem.canErupt)
            {
                pilot.Note("sem vulcao neste mapa");
                End(pilot);
                yield break;
            }
            pilot.Note($"vulcao em {Volcano.vent}, cratera {Volcano.crater:0} m, fundo {Volcano.floor:0}, borda {Volcano.brim:0}");
            foreach (PoiInfo poi in Game.pois.pois) if (Volcano.Distance(poi.position) < Volcano.crater + 40f) pilot.Note($"lugar no cume: {poi.name} {poi.kind} a {Volcano.Distance(poi.position):0} m do centro, raio {poi.radius:0}");
            foreach (string hour in Option("-vulcaoHoras", "dia,noite").Split(','))
            {
                Clock(hour);
                Stage(80f);
                yield return new WaitForSeconds(0.5f);
                pilot.Note($"rios {Volcano.flows.Count}: {string.Join(", ", Volcano.flows.ConvertAll(flow => Mathf.RoundToInt(flow.length) + " m"))}, jazidas {Volcano.deposits.Count}");
                foreach (float distance in new[] { 620f, 330f, 170f })
                {
                    if (!Seat(distance, out Vector3 seat)) continue;
                    if (distance > 600f)
                    {
                        Stage(20f);
                        yield return Look(player, seat, Volcano.vent + Vector3.up * 60f, 4f);
                        pilot.Shot($"{hour}_{distance:000}_aviso");
                        yield return new WaitForSeconds(0.2f);
                        Stage(33f);
                        yield return Look(player, seat, Volcano.vent + Vector3.up * 60f, 3.2f);
                        pilot.Shot($"{hour}_{distance:000}_estouro");
                        yield return new WaitForSeconds(0.2f);
                        Stage(50f);
                        yield return Look(player, seat, Volcano.vent + Vector3.up * 60f, 1f);
                    }
                    else Stage(110f);
                    yield return Look(player, seat, Volcano.vent + Vector3.up * (distance > 200f ? 55f : 30f), 7f);
                    pilot.Shot($"{hour}_{distance:000}");
                    pilot.Note($"{hour} {distance:0} m cinza={Volcano.Ash(seat):0.00} neblina={RenderSettings.fogDensity:0.0000} no chao={player.motor.isGrounded}");
                    yield return new WaitForSeconds(0.2f);
                }
                Stage(150f);
                yield return new WaitForSeconds(0.4f);
                foreach (float share in new[] { 0.35f, 0.62f, 0.93f })
                {
                    if (!Bank(0, share, 9f, out Vector3 seat, out Vector3 aim)) continue;
                    yield return Look(player, seat, aim, 3.2f);
                    pilot.Shot($"{hour}_lava_{share * 100f:00}");
                    yield return new WaitForSeconds(0.2f);
                }
                Stage(wholeSeconds + 80f);
                yield return new WaitForSeconds(0.6f);
                for (int i = 0; i < 2 && i < Volcano.deposits.Count; i++)
                {
                    Vector3 rock = Volcano.deposits[i].position;
                    Vector3 away = Ground(rock + (rock - Volcano.vent).normalized * 3.2f);
                    yield return Look(player, away, rock + Vector3.up * 0.5f, 4f);
                    pilot.Shot($"{hour}_obsidiana_{i}");
                    yield return new WaitForSeconds(0.2f);
                }
            }
            End(pilot);
        }

        static IEnumerator Film(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            WeatherSystem.instance.now.Value = default;
            Clock(Option("-vulcaoHoras", "tarde"));
            if (!WeatherSystem.canErupt || !Seat(float.Parse(Option("-vulcaoDistancia", "300"), CultureInfo.InvariantCulture), out Vector3 seat))
            {
                End(pilot);
                yield break;
            }
            Stage(26f);
            yield return Look(player, seat, Volcano.vent + Vector3.up * 45f, 2.5f);
            var film = AutoPilotFilme.Begin(pilot, "vulcao", 30, true, 1280, 720);
            yield return film.Ready();
            yield return Look(player, seat, Volcano.vent + Vector3.up * 45f, 22f);
            Stage(120f);
            if (Bank(0, 0.62f, 9f, out Vector3 bank, out Vector3 aim)) yield return Look(player, bank, aim, 7f);
            if (Bank(1, 0.93f, 9f, out bank, out aim)) yield return Look(player, bank, aim, 7f);
            film.End();
            yield return new WaitForSeconds(1f);
            End(pilot);
        }

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player)
        {
            WeatherSystem weather = WeatherSystem.instance;
            Clock("dia");
            if (!WeatherSystem.canErupt)
            {
                weather.ServerBegin(WeatherKind.Eruption, 1f, 200f, 0f);
                yield return new WaitForSeconds(0.5f);
                Check(pilot, weather.now.Value.kind != WeatherKind.Eruption && !Volcano.isLive, "mapa sem vulcao recusa a erupcao");
                End(pilot);
                yield break;
            }
            player.vitals.godMode = true;
            Check(pilot, Volcano.brim > Volcano.floor + 3f && Volcano.crater > 15f && Volcano.crater < 80f, $"cratera achada: raio {Volcano.crater:0} m, fundo {Volcano.floor:0}, borda {Volcano.brim:0}");
            int least = 9;
            float closest = float.MaxValue;
            float trader = float.MaxValue;
            for (int i = 0; i < 12; i++)
            {
                Stage(100f, i * 31f);
                yield return null;
                yield return null;
                least = Mathf.Min(least, Volcano.flows.Count);
                foreach (VolcanoFlow flow in Volcano.flows)
                {
                    foreach (Vector3 spot in flow.points)
                    {
                        foreach (PoiInfo poi in Game.pois.pois) if (Volcano.Distance(spot) > Volcano.crater + 8f) closest = Mathf.Min(closest, Vector3.ProjectOnPlane(poi.position - spot, Vector3.up).magnitude - poi.radius);
                    }
                }
                foreach (VolcanoBomb bomb in Volcano.bombs) if (bomb.size > 0f && Game.pois.IsSafeZone(bomb.land)) trader = 0f;
            }
            Check(pilot, least >= 1, $"12 sorteios: pelo menos {least} rios de lava");
            Check(pilot, closest > 4f, $"lava nunca entra num lugar do mapa: folga de {closest:0} m");
            Check(pilot, trader > 0f, "nenhuma pedra cai na area do comerciante");

            float shield = Time.time + 25f;
            while (player.vitals.isProtected && Time.time < shield) yield return null;
            Stage(140f);
            yield return new WaitForSeconds(0.5f);
            bool banked = Bank(0, 0.5f, 6f, out Vector3 bank, out _);
            VolcanoFlow river = Volcano.flows[0];
            Vector3 inside = Ground(river.At(river.length * 0.5f, out _));
            Vector3 hut = Ground(river.At(river.length * 0.34f, out _));
            StructurePiece wood = Game.building.ServerSpawnFor(Game.building.catalog.Find("parede_madeira"), hut, Quaternion.identity, player);
            StructurePiece stone = Game.building.ServerSpawnFor(Game.building.catalog.Find("parede_pedra"), Ground(hut + Vector3.right * 1.5f), Quaternion.identity, player);
            float woodFrom = wood != null ? wood.health.Value : 0f;
            float stoneFrom = stone != null ? stone.health.Value : 0f;
            player.vitals.godMode = false;
            player.vitals.health.Value = 100f;
            player.motor.Teleport(bank + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(1.2f);
            float dry = player.vitals.health.Value;
            player.motor.Teleport(inside + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(1.6f);
            float burnt = player.vitals.health.Value;
            pilot.Note($"pe={player.transform.position:F1} alvo={inside:F1} chao={Game.terrain.SurfaceHeight(player.transform.position.x, player.transform.position.z):0.0} noLago={Volcano.InLava(player.transform.position)} deus={player.vitals.godMode} protegido={player.vitals.isProtected} sentado={player.seat != null && player.seat.isLinked}");
            player.vitals.godMode = true;
            player.motor.Teleport(bank + Vector3.up * 0.2f, 0f);
            Check(pilot, banked && dry > 98f, $"na margem, a 6 m, nao queima: vida {dry:0}");
            pilot.Note($"folga={Volcano.LavaGap(inside):0.0} frente={Volcano.front:0.00} queima={Volcano.burns} dentro={Volcano.InLava(inside)}");
            Check(pilot, burnt < 80f && burnt > 20f, $"dentro da lava queima: vida {burnt:0} em 1,6 s");
            Enemy victim = Game.enemies.ServerSpawn("lobo", inside, 40f);
            float beast = victim != null ? victim.health.Value : 0f;
            float soaked = 0f;
            float lowest = beast;
            float watch = Time.time + 9f;
            while (Time.time < watch)
            {
                if (victim != null && victim.isAlive && Volcano.InLava(victim.transform.position)) soaked += Time.deltaTime;
                lowest = victim == null || !victim.isAlive ? 0f : Mathf.Min(lowest, victim.health.Value);
                yield return null;
            }
            Check(pilot, lowest < beast, $"criatura na lava tambem queima: vida {beast:0} -> {lowest:0}, {soaked:0.0} s dentro, a {(victim != null ? Volcano.LavaGap(victim.transform.position) : 0f):0} m em {(victim != null ? victim.transform.position : inside):F0}, soltei em {inside:F0}");
            Check(pilot, wood == null || wood.isAlive && wood.health.Value >= woodFrom * 0.25f && wood.health.Value < woodFrom, $"madeira no caminho perde vida e nunca cai: {woodFrom:0} -> {(wood != null ? wood.health.Value : 0f):0}");
            Check(pilot, stone == null || stone.health.Value == stoneFrom, "pedra nao perde nada");

            foreach (ChallengeAltar one in ChallengeAltar.all) if (one != null && Volcano.Distance(one.transform.position) < Volcano.crater) Check(pilot, !one.CanInteract(player), "altar da cratera fechado durante a erupcao: " + one.GetPrompt(player));
            int hits = weather.bombHits;
            float close = float.MaxValue;
            VolcanoBomb next = default;
            foreach (VolcanoBomb bomb in Volcano.bombs) if (bomb.size > 0.8f && bomb.launch > Volcano.age + 3f && bomb.land.y > Game.terrain.seaLevel + 1f && Volcano.LavaGap(bomb.land) > 8f && bomb.launch < close) { close = bomb.launch; next = bomb; }
            player.motor.Teleport(next.land + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(next.hitAt - Volcano.age - 0.8f);
            player.vitals.godMode = false;
            player.vitals.health.Value = 100f;
            player.motor.Teleport(next.land + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(1.4f);
            Check(pilot, player.vitals.health.Value < 75f, $"pedra em cima do jogador: vida {player.vitals.health.Value:0}");
            player.vitals.godMode = true;
            Check(pilot, weather.bombHits > hits + 3, $"{weather.bombHits - hits} pedras cairam nesse tempo");

            WorldSave captured = null;
            System.Action<WorldSave> capture = save => captured = save;
            Stage(wholeSeconds + 120f, 77f);
            yield return new WaitForSeconds(0.6f);
            Check(pilot, Volcano.depositsReady && !Volcano.isAngry && Volcano.cool > 0.99f, $"esfriou: {Volcano.deposits.Count} jazidas prontas");
            ChallengeAltar altar = null;
            foreach (ChallengeAltar one in ChallengeAltar.all) if (one != null && Volcano.Distance(one.transform.position) < Volcano.crater) altar = one;
            if (altar != null) Check(pilot, !Volcano.Drowns(altar.transform.position) && Volcano.lakeHeight < altar.transform.position.y, $"altar da cratera livre depois: lava a {Volcano.lakeHeight:0} m, altar a {altar.transform.position.y:0} m");
            else pilot.Note("sem altar na cratera deste mundo");
            Vector3 rock = Volcano.deposits[0].position;
            player.motor.Teleport(Ground(rock + Vector3.right * 1.6f) + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(0.5f);
            weather.ChipRpc(0);
            yield return new WaitForSeconds(0.6f);
            Check(pilot, !weather.Mined(0), "sem picareta nao sai nada");
            DebugCheats.Give(player, "picareta", 1);
            yield return new WaitForSeconds(0.4f);
            for (int slot = 0; slot < 9 && !WeatherSystem.CanChip(player); slot++)
            {
                player.inventory.RequestSelectRpc((byte)slot);
                yield return new WaitForSeconds(0.5f);
            }
            weather.ChipRpc(0);
            yield return new WaitForSeconds(0.8f);
            int got = Count(player);
            Check(pilot, weather.Mined(0) && got >= 2, $"com picareta: {got} obsidianas");
            weather.ChipRpc(0);
            yield return new WaitForSeconds(0.6f);
            Check(pilot, Count(player) == got, "a mesma pedra nao rende duas vezes");
            Vector3 before = Volcano.deposits[3].position;
            Game.save.capturing += capture;
            Game.save.SaveSilently();
            Game.save.capturing -= capture;
            weather.now.Value = default;
            weather.mined.Value = 0;
            yield return new WaitForSeconds(0.5f);
            bool cleared = !Volcano.isLive;
            weather.ServerRestore(captured.weatherState, false);
            yield return new WaitForSeconds(0.6f);
            Check(pilot, cleared && Volcano.isLive && weather.Mined(0) && Vector3.Distance(Volcano.deposits[3].position, before) < 0.1f, "salvar e voltar mantem a lava e as pedras ja quebradas");
            Stage(wholeSeconds + VolcanoPlan.linger + 2f);
            yield return new WaitForSeconds(0.6f);
            Check(pilot, !Volcano.isLive, "some sozinho dez minutos depois");
            End(pilot);
        }

        static int Count(PlayerAgent player) => player.inventory.ServerCount(Game.items.IndexOf(VolcanoDeposit.itemId));

        static Vector3 Mark() => Volcano.flows.Count > 0 ? Volcano.flows[0].points[Volcano.flows[0].points.Count - 1] : Vector3.zero;

        static IEnumerator Host(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            float limit = Time.time + 90f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            yield return new WaitForSeconds(4f);
            foreach (PlayerAgent other in Game.players) DebugCheats.Give(other, "picareta", 1);
            Stage(60f);
            yield return new WaitForSeconds(2f);
            pilot.Note($"REDE dono rios={Volcano.flows.Count} fim={Mark():F1} pedra40={Volcano.bombs[40].land:F1} jazida={Volcano.deposits[4].position:F1}");
            yield return new WaitForSeconds(8f);
            Stage(wholeSeconds + 90f);
            yield return new WaitForSeconds(32f);
            Check(pilot, WeatherSystem.instance.Mined(2), "o convidado quebrou a jazida 2");
            End(pilot);
        }

        static IEnumerator Guest(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 60f;
            while (!Volcano.isLive && Time.time < limit) yield return null;
            yield return new WaitForSeconds(2f);
            Check(pilot, Volcano.isLive, "convidado ve a erupcao");
            pilot.Note($"REDE convidado rios={Volcano.flows.Count} fim={Mark():F1} pedra40={Volcano.bombs[40].land:F1} jazida={Volcano.deposits[4].position:F1}");
            while (!Volcano.depositsReady && Time.time < limit + 40f) yield return null;
            yield return new WaitForSeconds(1f);
            Vector3 rock = Volcano.deposits[2].position;
            player.motor.Teleport(Ground(rock + Vector3.right * 1.6f) + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(3f);
            for (int slot = 0; slot < 9 && !WeatherSystem.CanChip(player); slot++)
            {
                player.inventory.RequestSelectRpc((byte)slot);
                yield return new WaitForSeconds(0.7f);
            }
            WeatherSystem.instance.ChipRpc(2);
            yield return new WaitForSeconds(3f);
            Check(pilot, Count(player) >= 2, $"convidado recebeu {Count(player)} obsidianas");
            End(pilot);
        }
    }
}
