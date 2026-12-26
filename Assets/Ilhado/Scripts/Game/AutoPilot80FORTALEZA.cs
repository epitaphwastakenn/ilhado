using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80FORTALEZA
    {
        const string bossId = "fortaleza_viva";

        static partial void Assemble();

        public static void Register()
        {
            Assemble();
            AutoPilot.RegisterMode("fortaleza80", (pilot, player, t) => Begin(pilot, t, () => All(pilot, player)));
            AutoPilot.RegisterMode("fortaleza80rede", (pilot, player, t) => Begin(pilot, t, () => NetworkManager.Singleton.IsServer ? Host(pilot, player) : Guest(pilot, player)));
            AutoPilot.ShareMode("fortaleza80rede");
        }

        static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (t < 4f || !pilot.Once("fortaleza80")) return;
            pilot.Once("timeout");
            pilot.StartCoroutine(routine());
        }

        static IEnumerator All(AutoPilot pilot, PlayerAgent player)
        {
            foreach (string name in Arg("-provas", "tiras,sobe,reliquia").Split(','))
            {
                switch (name)
                {
                    case "tiras":
                        yield return Strips(pilot, player);
                        break;
                    case "sobe":
                        yield return Climb(pilot, player);
                        break;
                    case "reliquia":
                        yield return Relic(pilot, player);
                        break;
                    case "ruina":
                        yield return Ruin(pilot, player);
                        break;
                    case "anda":
                        yield return Walk(pilot, player);
                        break;
                }
                FortalezaViva.forcedMove = null;
                Time.captureDeltaTime = 0f;
                GameInput.simulatedMove = Vector2.zero;
                GameInput.simulatedSprint = false;
                foreach (BossBase boss in new List<BossBase>(BossBase.all)) if (boss != null && boss.isAlive) boss.ServerVanish();
                yield return new WaitForSeconds(1f);
            }
            pilot.Leave();
        }

        static string Arg(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        static bool Flag(string key) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), key) >= 0;

        static bool ticking;

        static IEnumerator Clock()
        {
            ticking = true;
            while (ticking)
            {
                float missing = Time.deltaTime - Time.unscaledDeltaTime;
                NetworkManager network = NetworkManager.Singleton;
                if (Time.captureDeltaTime > 0f && network != null && network.NetworkTimeSystem != null) network.NetworkTimeSystem.Advance(missing);
                yield return null;
            }
        }

        static FortalezaViva Spawn(PlayerAgent player, Vector3 arena, float distance)
        {
            Vector3 spot = arena + new Vector3(0f, 0f, -distance);
            spot.y = BossWorld.TerrainHeight(spot) + 0.4f;
            player.ServerTeleport(spot, 0f);
            return Game.bosses.ServerSpawnDebug(bossId, arena) as FortalezaViva;
        }

        static Vector3 Around(FortalezaViva castle, float yaw, float distance, float height)
        {
            Vector3 eye = castle.transform.position + Quaternion.Euler(0f, castle.transform.eulerAngles.y + yaw, 0f) * Vector3.forward * distance;
            eye.y = Mathf.Max(castle.transform.position.y + height, BossWorld.TerrainHeight(eye) + 1.6f);
            return eye;
        }

        static IEnumerator Strips(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            if (Flag("-noite")) Game.world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - Game.world.dayLength.Value - 0.2f * Game.world.nightLength.Value;
            string wanted = Arg("-cenas", "chegada,retrato,ponte,balistas,sino,desmonte,sentada,furia,folego,morte");
            float step = float.Parse(Arg("-passo", "0.24"), System.Globalization.CultureInfo.InvariantCulture);
            Vector3 arena = Game.pois.bossArena;
            Time.captureDeltaTime = 1f / 30f;
            pilot.StartCoroutine(Clock());
            FortalezaViva castle = Spawn(player, arena, 20f);
            if (castle == null || castle.bossId != bossId)
            {
                pilot.Note("FALHA sem a fortaleza");
                yield break;
            }
            if (wanted.Contains("chegada")) yield return Film(pilot, castle, "a_chegada", 8.9f, 0.4f, 24f, 29f, 6f);
            while (castle.isIntro) yield return null;
            if (wanted.Contains("retrato")) yield return Portraits(pilot, castle, "b_retrato");
            foreach (string move in new[] { "ponte", "balistas", "sino", "desmonte", "sentada" })
            {
                if (!wanted.Contains(move)) continue;
                yield return Move(pilot, player, castle, move, step);
            }
            if (wanted.Contains("furia") || wanted.Contains("folego"))
            {
                castle.ServerSetHealth01(0.45f);
                FortalezaViva.forcedMove = "nada";
                float limit = Time.time + 6f;
                while (castle.animState.Value != 21 && Time.time < limit) yield return null;
                yield return Film(pilot, castle, "h_furia", 4.2f, 0.28f, 24f, 30f, 6f);
                yield return Portraits(pilot, castle, "i_fase2");
                if (wanted.Contains("folego")) yield return Move(pilot, player, castle, "folego", step);
            }
            if (wanted.Contains("morte"))
            {
                castle.ServerKill();
                yield return Film(pilot, castle, "z_morte", 11.4f, 0.55f, 30f, 32f, 7f);
            }
            ticking = false;
            pilot.Note("OK tiras da fortaleza");
        }

        static IEnumerator Move(AutoPilot pilot, PlayerAgent player, FortalezaViva castle, string move, float step)
        {
            FortalezaViva.forcedMove = "nada";
            float calm = Time.time + 1.2f;
            while (Time.time < calm || castle.animState.Value != BossBase.animIdle && Time.time < calm + 9f) yield return null;
            Vector3 stand = castle.transform.position + castle.transform.forward * (move == "sentada" ? 2f : 15f) + castle.transform.right * (move == "desmonte" ? 7f : 0f);
            stand.y = BossWorld.TerrainHeight(stand) + 0.3f;
            player.ServerTeleport(stand, castle.transform.eulerAngles.y + 180f);
            yield return null;
            int before = castle.moveCount;
            FortalezaViva.forcedMove = move;
            float limit = Time.time + 9f;
            while (castle.moveCount == before && Time.time < limit) yield return null;
            FortalezaViva.forcedMove = "nada";
            if (castle.currentMove != move) pilot.Note("FALHA golpe " + move + " não saiu, veio " + castle.currentMove);
            yield return Film(pilot, castle, "c_" + move, move == "sino" ? 6.6f : move == "desmonte" ? 8.6f : move == "folego" ? 8f : move == "balistas" ? 5f : 5.4f, step * (move == "desmonte" || move == "folego" ? 1.4f : 1f), move == "ponte" ? 44f : move == "desmonte" ? -34f : 28f, 28f, 6.5f);
        }

        static IEnumerator Film(AutoPilot pilot, FortalezaViva castle, string name, float seconds, float step, float yaw, float distance, float height)
        {
            float start = Time.time;
            float next = 0f;
            int index = 0;
            Vector3 focus = castle.transform.position;
            Vector3 eye = Around(castle, yaw, distance, height);
            while (Time.time - start < seconds && castle != null)
            {
                float t = Time.time - start;
                if (t >= next)
                {
                    next += step;
                    pilot.DroneShot($"{name}_{index++:00}", eye, focus + Vector3.up * 9.5f, 74f, 900f);
                }
                yield return null;
            }
        }

        static IEnumerator Portraits(AutoPilot pilot, FortalezaViva castle, string name)
        {
            FortalezaViva.forcedMove = "nada";
            float calm = Time.time + 1.5f;
            while (Time.time < calm) yield return null;
            Vector3 focus = castle.transform.position + Vector3.up * 11f;
            pilot.DroneShot(name + "_0frente", Around(castle, 6f, 30f, 6f), focus, 66f, 900f);
            pilot.DroneShot(name + "_1tresquartos", Around(castle, 38f, 30f, 11f), focus, 66f, 900f);
            pilot.DroneShot(name + "_2lado", Around(castle, 92f, 30f, 9f), focus, 66f, 900f);
            pilot.DroneShot(name + "_3costas", Around(castle, 192f, 30f, 11f), focus, 66f, 900f);
            pilot.DroneShot(name + "_4jogador", Around(castle, -11f, 23f, 1.7f), focus, 76f, 900f);
            pilot.DroneShot(name + "_5rosto", Around(castle, 8f, 27f, 9f), castle.transform.position + castle.transform.forward * 5f + Vector3.up * 11.5f, 42f, 900f);
            pilot.DroneShot(name + "_6cima", Around(castle, 30f, 26f, 34f), castle.transform.position + Vector3.up * 9f, 56f, 900f);
            yield return null;
        }

        static readonly Vector3[] route = { new Vector3(0f, 1.1f, 13.6f), new Vector3(0f, 1.1f, 7.2f), new Vector3(-1.2f, 1.1f, 3.6f), new Vector3(-3.2f, 1.2f, 2.5f), new Vector3(-3.2f, 4.7f, -1.7f), new Vector3(-2.3f, 4.7f, -1.8f), new Vector3(3.3f, 9f, -1.8f), new Vector3(3.3f, 9f, -3.3f), new Vector3(2.45f, 9f, -4.5f) };

        static IEnumerator Climb(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            FortalezaViva.forcedMove = "nada";
            FortalezaViva castle = Spawn(player, Game.pois.bossArena, 20f);
            while (castle.isIntro) yield return null;
            yield return new WaitForSeconds(1f);
            yield return Ascend(pilot, player, castle, true);
        }

        static IEnumerator Ascend(AutoPilot pilot, PlayerAgent player, FortalezaViva castle, bool server)
        {
            float limit;
            if (server)
            {
                Vector3 stand = castle.transform.position + castle.transform.forward * 14f + castle.transform.right * 5.5f;
                stand.y = BossWorld.TerrainHeight(stand) + 0.3f;
                player.ServerTeleport(stand, castle.transform.eulerAngles.y + 180f);
                yield return new WaitForSeconds(0.5f);
                FortalezaViva.forcedMove = "ponte";
            }
            limit = Time.time + 25f;
            while (castle.animState.Value != 6 && Time.time < limit) yield return null;
            if (server) FortalezaViva.forcedMove = "nada";
            yield return new WaitForSeconds(0.5f);
            float health = castle.health01;
            float started = Time.time;
            for (int i = 0; i < route.Length; i++)
            {
                limit = Time.time + 6f;
                while (Time.time < limit)
                {
                    Vector3 goal = castle.corpo.TransformPoint(route[i]);
                    if (i == 0) goal = castle.bridge.TransformPoint(new Vector3(0f, 0.2f, 6.9f));
                    Vector3 way = goal - player.transform.position;
                    way.y = 0f;
                    if (way.magnitude < 0.55f) break;
                    player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -8f);
                    GameInput.simulatedMove = new Vector2(0f, 1f);
                    GameInput.simulatedSprint = i > 1 && i != 3 && i != 5;
                    yield return null;
                }
                bool arrived = Time.time < limit;
                pilot.Note($"{(arrived ? "OK" : "FALHA")} trecho {i}: {castle.Locate(player.transform.position)} no convés={player.motor.isOnDeck} altura {player.transform.position.y - castle.transform.position.y:0.0} aos {Time.time - started:0.0}s");
                if (!arrived)
                {
                    GameInput.simulatedMove = Vector2.zero;
                    pilot.Shot("subida_parou_" + i);
                    yield break;
                }
                if (i == 1 || i == 3 || i == 6) pilot.Shot("subida_" + i);
            }
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedSprint = false;
            pilot.Note($"OK subiu até o sino em {Time.time - started:0.0}s");
            if (server) yield return Ride(pilot, player, castle);
            Vector3 aim = castle.bellPoint - player.eyePosition;
            player.motor.Face(Mathf.Atan2(aim.x, aim.z) * Mathf.Rad2Deg, -Mathf.Asin(aim.normalized.y) * Mathf.Rad2Deg);
            yield return new WaitForSeconds(0.4f);
            Vector3 bell = castle.bellPoint - player.eyePosition;
            player.motor.Face(Mathf.Atan2(bell.x, bell.z) * Mathf.Rad2Deg, -Mathf.Asin(bell.normalized.y) * Mathf.Rad2Deg);
            yield return new WaitForSeconds(0.2f);
            pilot.Shot("no_sino");
            pilot.Note("aviso na tela: " + (player.interactor != null ? player.interactor.currentPrompt : "sem"));
            GameInput.SimulatePress(GameButton.Interact);
            limit = Time.time + 4f;
            while (castle.animState.Value != 18 && Time.time < limit) yield return null;
            pilot.Note($"{(castle.animState.Value == 18 ? "OK" : "FALHA")} tocar o sino derruba o castelo; vida {health:0.000} -> {castle.health01:0.000}");
            yield return new WaitForSeconds(1.6f);
            pilot.Shot("castelo_de_joelhos");
            pilot.Note($"no convés depois da queda={player.motor.isOnDeck} lugar={castle.Locate(player.transform.position)} vida do jogador {player.vitals.effectiveHealth:0}");
        }

        static IEnumerator Ride(AutoPilot pilot, PlayerAgent player, FortalezaViva castle)
        {
            Vector3 from = castle.corpo.InverseTransformPoint(player.transform.position);
            Vector3 world = castle.transform.position;
            float worst = 0f;
            int lost = 0;
            int frames = 0;
            float until = Time.time + 7f;
            Vector3 home = castle.transform.position;
            while (Time.time < until)
            {
                castle.MoveTowards(home + new Vector3(0f, 0f, 60f), 1f, Time.deltaTime);
                castle.SetAnimState(BossBase.animMove);
                yield return null;
                frames++;
                if (!player.motor.isOnDeck) lost++;
                worst = Mathf.Max(worst, (castle.corpo.InverseTransformPoint(player.transform.position) - from).magnitude);
            }
            castle.SetAnimState(BossBase.animIdle);
            pilot.Note($"{(worst < 0.4f && lost * 20 < frames ? "OK" : "FALHA")} parado no convés por 7 s com o castelo andando {(castle.transform.position - world).magnitude:0.0} m: escorregou {worst:0.00} m, fora do convés em {lost} de {frames} quadros");
        }

        static void SetHour(WorldState world, float hour)
        {
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - world.dayLength.Value * (hour - 6f) / 12f;
        }

        static IEnumerator Ruin(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            WorldState world = Game.world;
            string[] before = world.map.bosses;
            world.map.bosses = new[] { bossId };
            Vector3 arena = Game.pois.bossArena;
            Vector3 away = arena.magnitude > 60f ? -arena.normalized : Vector3.forward;
            Vector3 far = arena + new Vector3(away.x, 0f, away.z).normalized * 200f;
            far.y = BossWorld.TerrainHeight(far) + 0.5f;
            player.ServerTeleport(far, 0f);
            yield return new WaitForSeconds(7f);
            world.day.Value = Mathf.Max(1, world.bossIntervalDays.Value);
            SetHour(world, 9.5f);
            float limit = Time.time + 12f;
            while (FortalezaRuina.current == null && Time.time < limit) yield return null;
            Vector4 mark = Game.bosses.ruin.Value;
            pilot.Note($"{(FortalezaRuina.current != null ? "OK" : "FALHA")} ruína de pé desde a manhã do dia de chefe em ({mark.x:0}, {mark.z:0}), chefe ativo={Game.bosses.activeBoss != null}");
            if (FortalezaRuina.current == null) yield break;
            var spot = new Vector3(mark.x, mark.y, mark.z);
            float yaw = mark.w - 1f;
            Vector3 Beside(float turn, float distance, float height)
            {
                Vector3 eye = spot + Quaternion.Euler(0f, yaw + turn, 0f) * Vector3.forward * distance;
                eye.y = Mathf.Max(spot.y + height, BossWorld.TerrainHeight(eye) + 1.7f);
                return eye;
            }
            Vector3 stand = Beside(14f, 36f, 0f) - Vector3.up * 1.2f;
            float toward = yaw + 14f + 180f;
            player.ServerTeleport(stand, toward);
            yield return new WaitForSeconds(1.2f);
            pilot.DroneShot("ruina_0frente", Beside(8f, 27f, 3f), spot + Vector3.up * 7f, 68f, 900f);
            pilot.DroneShot("ruina_1lado", Beside(70f, 28f, 7f), spot + Vector3.up * 6f, 66f, 900f);
            pilot.DroneShot("ruina_2longe", Beside(20f, 62f, 9f), spot + Vector3.up * 7f, 56f, 900f);
            player.motor.Face(toward + 45f, 0f);
            yield return new WaitForSeconds(2.6f);
            pilot.DroneShot("ruina_3espia", Beside(16f, 17f, 6f), spot + Quaternion.Euler(0f, yaw, 0f) * new Vector3(3.9f, 6.4f, 6f), 40f, 900f);
            player.motor.Face(toward, 0f);
            yield return new WaitForSeconds(0.6f);
            pilot.DroneShot("ruina_4disfarca", Beside(16f, 17f, 6f), spot + Quaternion.Euler(0f, yaw, 0f) * new Vector3(3.9f, 6.4f, 6f), 40f, 900f);
            player.ServerTeleport(Beside(0f, 9.4f, 0f) - Vector3.up * 1.2f, yaw + 180f);
            yield return new WaitForSeconds(1f);
            player.motor.Face(yaw + 180f, 0f);
            yield return new WaitForSeconds(0.3f);
            pilot.Note("aviso na porta: " + (player.interactor != null ? player.interactor.currentPrompt : "sem"));
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(2.2f);
            pilot.Shot("ruina_5porta");
            player.ServerTeleport(stand, toward);
            SetHour(world, 16.98f);
            limit = Time.time + 12f;
            while (Game.bosses.omen.Value == 0 && Time.time < limit) yield return null;
            pilot.Note($"recado das 17h: {BossOmens.TextOf(Game.bosses.omen.Value)}");
            yield return new WaitForSeconds(0.5f);
            pilot.DroneShot("ruina_6recado", Beside(8f, 27f, 3f), spot + Vector3.up * 7f, 68f, 900f);
            yield return new WaitForSeconds(3f);
            pilot.DroneShot("ruina_7acesa", Beside(8f, 27f, 3f), spot + Vector3.up * 7f, 68f, 900f);
            SetHour(world, 17.99f);
            limit = Time.time + 20f;
            while (Game.bosses.activeBoss == null && Time.time < limit) yield return null;
            var castle = Game.bosses.activeBoss as FortalezaViva;
            pilot.Note(castle == null ? "FALHA a ruína não acordou" : $"{(BossBase.PlanarDistance(castle.transform.position, spot) < 0.2f && FortalezaRuina.current == null ? "OK" : "FALHA")} a ruína virou o chefe no mesmo lugar, diferença {BossBase.PlanarDistance(castle.transform.position, spot):0.00} m, progresso {castle.introProgress:0.00}");
            for (int i = 0; i < 8; i++)
            {
                pilot.DroneShot("ruina_8acorda_" + i, Beside(8f, 30f, 3f), spot + Vector3.up * 9f, 72f, 900f);
                yield return new WaitForSeconds(0.65f);
            }
            world.map.bosses = before;
        }

        static IEnumerator Walk(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            FortalezaViva.forcedMove = "nada";
            Vector3 arena = Game.pois.bossArena;
            FortalezaViva castle = Spawn(player, arena, 20f);
            while (castle.isIntro) yield return null;
            Time.captureDeltaTime = 1f / 30f;
            pilot.StartCoroutine(Clock());
            Vector3 way = castle.transform.forward;
            float start = Time.time;
            float next = 0f;
            int index = 0;
            while (Time.time - start < 9f)
            {
                float t = Time.time - start;
                castle.SetAnimState(BossBase.animMove);
                if (t < 5f) castle.MoveTowards(castle.transform.position + way * 60f, 1f, Time.deltaTime);
                else castle.MoveTowards(castle.transform.position + castle.transform.right * 40f + way * 20f, 1.3f, Time.deltaTime);
                if (t >= next)
                {
                    next += 0.3f;
                    Vector3 eye = castle.transform.position + Quaternion.Euler(0f, castle.transform.eulerAngles.y + 78f, 0f) * Vector3.forward * 30f;
                    eye.y = Mathf.Max(castle.transform.position.y + 5f, BossWorld.TerrainHeight(eye) + 1.7f);
                    pilot.DroneShot($"anda_{index++:00}", eye, castle.transform.position + Vector3.up * 8f, 66f, 900f);
                }
                yield return null;
            }
            castle.SetAnimState(BossBase.animIdle);
            ticking = false;
            pilot.Note($"andou {BossBase.PlanarDistance(castle.transform.position, arena):0} m");
        }

        static IEnumerator Host(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            FortalezaViva.forcedMove = "nada";
            Vector3 arena = Game.pois.bossArena;
            Vector3 spot = arena + new Vector3(24f, 0f, -14f);
            spot.y = BossWorld.TerrainHeight(spot) + 0.4f;
            player.ServerTeleport(spot, 0f);
            float limit = Time.time + 60f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            yield return new WaitForSeconds(6f);
            PlayerAgent guest = Game.players.Find(item => item != null && item != player);
            if (guest == null)
            {
                pilot.Note("FALHA sem convidado");
                pilot.Leave();
                yield break;
            }
            guest.vitals.godMode = true;
            DebugCheats.Give(guest, "reliquia_" + bossId, 1);
            var castle = Game.bosses.ServerSpawnDebug(bossId, arena) as FortalezaViva;
            while (castle.isIntro) yield return null;
            castle.SetTarget(guest);
            Vector3 stand = castle.transform.position + castle.transform.forward * 14f + castle.transform.right * 5.5f;
            stand.y = BossWorld.TerrainHeight(stand) + 0.3f;
            guest.ServerTeleport(stand, castle.transform.eulerAngles.y + 180f);
            yield return new WaitForSeconds(1f);
            FortalezaViva.forcedMove = "ponte";
            limit = Time.time + 40f;
            bool rang = false;
            float health = castle.health01;
            int heard = 0;
            while (Time.time < limit && !rang && guest != null)
            {
                castle.SetTarget(guest);
                if (castle.animState.Value == 6) FortalezaViva.forcedMove = "nada";
                rang = castle.animState.Value == 18;
                if (heard < 12 && Time.time > limit - 38f + heard * 3f) pilot.Note($"convidado visto pelo anfitrião em {castle.Locate(guest.transform.position)}, estado {castle.animState.Value}, {++heard}");
                yield return null;
            }
            pilot.Note($"{(rang ? "OK" : "FALHA")} convidado tocou o sino; vida {health:0.000} -> {castle.health01:0.000}");
            yield return new WaitForSeconds(4f);
            pilot.Shot("anfitriao_ve");
            yield return new WaitForSeconds(6f);
            pilot.Leave();
        }

        static IEnumerator Guest(AutoPilot pilot, PlayerAgent player)
        {
            yield return GuestClimb(pilot, player);
            yield return new WaitForSeconds(2f);
            pilot.Leave();
        }

        static IEnumerator GuestClimb(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 80f;
            FortalezaViva castle = null;
            while (castle == null && Time.time < limit)
            {
                foreach (BossBase boss in BossBase.all) if (boss is FortalezaViva found) castle = found;
                yield return null;
            }
            if (castle == null)
            {
                pilot.Note("FALHA convidado não viu o castelo");
                yield break;
            }
            while (castle.isIntro) yield return null;
            pilot.Note("OK convidado vê o castelo de pé");
            yield return Ascend(pilot, player, castle, false);
            Vector3 from = castle.corpo.InverseTransformPoint(player.transform.position);
            yield return new WaitForSeconds(2f);
            pilot.Note($"escorregou {(castle.corpo.InverseTransformPoint(player.transform.position) - from).magnitude:0.00} m parado no castelo caído");
        }

        static IEnumerator Relic(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Vector3 arena = Game.pois.bossArena;
            Vector3 spot = arena + new Vector3(0f, 0f, -6f);
            spot.y = BossWorld.TerrainHeight(spot) + 0.4f;
            player.ServerTeleport(spot, 0f);
            pilot.GiveKit(player);
            DebugCheats.Give(player, "reliquia_" + bossId, 1);
            yield return new WaitForSeconds(1.5f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(1.5f);
            pilot.Note($"{(player.stats.Has(StatId.BellToll) ? "OK" : "FALHA")} relíquia equipada: BellToll {player.stats.Get(StatId.BellToll)}");
            var dummies = new List<Enemy>();
            for (int i = 0; i < 3; i++)
            {
                Enemy dummy = Game.enemies.ServerSpawn("brutamonte", spot + new Vector3((i - 1) * 2f, 0f, 5f + (i == 1 ? 0f : 1f)), 4f);
                if (dummy != null) dummies.Add(dummy);
            }
            yield return new WaitForSeconds(0.6f);
            foreach (DamageSource source in new[] { DamageSource.Bullet, DamageSource.Melee })
            {
                float wait = Time.time + 14f;
                while (!BellToll.IsReady(player.OwnerClientId) && Time.time < wait) yield return null;
                var before = dummies.ConvertAll(item => item != null && item.isAlive ? item.health.Value : 0f);
                Enemy first = dummies[1];
                var hit = new DamageInfo(5f, first.center, Vector3.forward, source).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0);
                DamageSystem.Apply(first, hit);
                yield return new WaitForSeconds(0.12f);
                pilot.DroneShot("reliquia_" + source, spot + new Vector3(5f, 3f, -1f), first.center, 60f, 900f);
                yield return new WaitForSeconds(0.4f);
                string report = string.Empty;
                for (int i = 0; i < dummies.Count; i++) report += $" {before[i] - (dummies[i] != null && dummies[i].isAlive ? dummies[i].health.Value : 0f):0}";
                pilot.Note($"dano por alvo com {source} (esperado 40, 45, 40):{report}");
                DamageSystem.Apply(first, hit);
                yield return new WaitForSeconds(0.2f);
                pilot.Note($"{(BellToll.IsReady(player.OwnerClientId) ? "FALHA" : "OK")} descanso de {BellToll.rest} s depois do dobre");
            }
        }
    }
}
