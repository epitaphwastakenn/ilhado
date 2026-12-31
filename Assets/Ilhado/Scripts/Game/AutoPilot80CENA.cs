using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80CENA
    {
        static AutoPilot pilot;
        static PlayerAgent player;
        static int passed;
        static int failed;

        public static void Register()
        {
            AutoPilot.RegisterMode("cena80", (current, agent, t) => Drive(current, agent, t, Show()));
            AutoPilot.RegisterMode("cena80Bancada", (current, agent, t) => Drive(current, agent, t, Bench()));
            AutoPilot.RegisterMode("cena80Rede", (current, agent, t) => Drive(current, agent, t, Game.isServer ? Watching() : Visiting()));
            AutoPilot.ShareMode("cena80Rede");
            AutoPilot.RegisterMode("cena80Prova", (current, agent, t) => Drive(current, agent, t, Prove()));
        }

        static void Drive(AutoPilot current, PlayerAgent agent, float t, IEnumerator run)
        {
            if (t < 1.5f || !current.Once("cena80")) return;
            pilot = current;
            player = agent;
            current.Once("timeout");
            current.StartCoroutine(run);
        }

        static bool Has(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static string Text(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static float Number(string flag, float fallback) => float.TryParse(Text(flag, null), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float value) ? value : fallback;

        static void Check(bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static float Yaw(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

        static void Calm()
        {
            if (Game.enemies != null) Game.enemies.ServerKillAll(player.transform.position, 900f);
        }

        static bool Stand(Vector3 around, out Vector3 feet)
        {
            TerrainGenerator terrain = Game.terrain;
            feet = around;
            feet.y = terrain.SurfaceHeight(around.x, around.z);
            if (feet.y < terrain.seaLevel + 0.8f) return false;
            if (!Physics.Raycast(feet + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 4f, Layers.groundMask, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.93f) return false;
            feet = hit.point;
            return !Physics.CheckCapsule(feet + Vector3.up * 0.6f, feet + Vector3.up * 1.7f, 0.5f, Layers.groundMask | Layers.vehicleHullMask, QueryTriggerInteraction.Ignore);
        }

        static bool Scene(int luck, float gap, out Vector3 feet, out Vector3 way)
        {
            var random = new System.Random(luck * 97 + 11);
            float reach = Game.terrain.islandRadius * 0.8f;
            feet = way = Vector3.zero;
            float best = float.MinValue;
            for (int i = 0; i < 2600; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float far = Mathf.Sqrt((float)random.NextDouble()) * reach;
                if (!Stand(new Vector3(Mathf.Sin(angle) * far, 0f, Mathf.Cos(angle) * far), out Vector3 here)) continue;
                if (Deadzone.exists && Deadzone.Contains(here, 60f)) continue;
                Vector3 look = Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f) * Vector3.forward;
                bool open = true;
                float drop = 0f;
                for (float at = 1f; at < gap + 8f && open; at += 1f)
                {
                    open = Stand(here + look * at, out Vector3 next) && Mathf.Abs(next.y - here.y) < 0.7f + at * 0.05f;
                    drop = Mathf.Max(drop, Mathf.Abs(next.y - here.y));
                }
                if (!open || Physics.Raycast(here + Vector3.up * 1.6f, look, gap + 26f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                float view = 0f;
                for (int k = -4; k <= 4; k++)
                {
                    Vector3 side = Quaternion.Euler(0f, k * 9f, 0f) * look;
                    for (float at = 60f; at < 420f; at += 45f) view += Mathf.Clamp((Game.terrain.SurfaceHeight(here.x + side.x * at, here.z + side.z * at) - here.y) / at, -0.05f, 0.25f);
                    view += Game.terrain.ForestAt(here.x + side.x * 34f, here.z + side.z * 34f) * 0.5f;
                }
                view += here.y * 0.02f - drop * 0.8f;
                if (view <= best) continue;
                best = view;
                feet = here;
                way = look;
            }
            return best > float.MinValue;
        }

        static IEnumerator Settle(Vector3 feet, float yaw, float seconds)
        {
            player.ServerTeleport(feet + Vector3.up * 0.05f, yaw);
            float until = Time.time + seconds;
            while (Time.time < until)
            {
                player.motor.Face(yaw, 1f);
                yield return null;
            }
        }

        static IEnumerator Outfit()
        {
            if (Has("-cenaMaos")) yield break;
            pilot.GiveKit(player);
            yield return new WaitForSeconds(0.5f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(0.5f);
            Game.ui.CloseAll();
            player.inventory.RequestSelectRpc(1);
            yield return new WaitForSeconds(1.4f);
        }

        static void Hour()
        {
            float hour = Number("-cenaHora", 0.62f);
            AutoPilot7APARECE.Clock(hour >= 1f, hour >= 1f ? hour - 1f : hour);
            AutoPilot6CLIMA.Force(System.Enum.TryParse(Text("-cenaClima", "Clear"), out WeatherKind kind) ? kind : WeatherKind.Clear, 60f);
        }

        static IEnumerator Show()
        {
            AutoPilot5ST.FreezeEnemies();
            Calm();
            Hour();
            GameSettings.thirdPerson = Has("-cenaTerceira");
            player.cameraRig.SetThirdPerson(Has("-cenaTerceira"));
            yield return Outfit();
            float gap = Number("-cenaDistancia", 17f);
            if (!Scene((int)Number("-cenaLugar", 1f), gap, out Vector3 feet, out Vector3 way))
            {
                pilot.Note("FALHA sem lugar");
                pilot.Leave();
                yield break;
            }
            float yaw = Yaw(way);
            yield return Settle(feet, yaw, 3f);
            Calm();
            string[] size = Text("-cenaTela", "1920x1080").Split('x');
            AutoPilotFilme film = null;
            bool filming = !Has("-cenaSemFilme");
            if (filming)
            {
                film = AutoPilotFilme.Begin(pilot, Text("-cenaNome", "cena"), (int)Number("-cenaQuadros", 60f), true, int.Parse(size[0]), int.Parse(size[1]));
                yield return film.Ready();
            }
            float began = Time.time;
            var beats = new List<string>();
            VultoScene.traced = name =>
            {
                beats.Add($"{name}={Time.time - began:0.00}");
                pilot.Note($"cena {name} em {Time.time - began:0.00}");
            };
            bool lurking = Has("-cenaAtras");
            Stand(feet + way * gap, out Vector3 place);
            if (lurking) VultoDirector.Force(VultoKind.Break, null);
            else if (!VultoDirector.current.Pose(place, way)) pilot.Note("FALHA sem figura");
            float early = Number("-cenaAntes", 2.6f);
            float turn = yaw;
            while (!VultoScene.isPlaying && Time.time - began < 40f)
            {
                float t = Time.time - began;
                VultoActor figure = VultoDirector.current.figure;
                if (lurking)
                {
                    if (figure != null && t > 5f) turn += 150f * Time.deltaTime;
                    player.motor.Face(turn, 2f);
                }
                else
                {
                    Vector3 aim = figure != null ? figure.transform.position + Vector3.up * 1.45f - player.cameraRig.worldCamera.transform.position : way;
                    turn = Mathf.LerpAngle(turn, Yaw(aim) + (t < early ? 7f * Mathf.Sin(t * 1.1f) : 0f), 1f - Mathf.Exp(-5f * Time.deltaTime));
                    float pitch = -Mathf.Atan2(aim.y, new Vector2(aim.x, aim.z).magnitude) * Mathf.Rad2Deg;
                    player.motor.Face(turn, pitch);
                    GameInput.simulatedMove = t > early * 0.4f ? Vector2.up : Vector2.zero;
                    GameInput.simulatedSprint = t > early;
                }
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedSprint = false;
            pilot.Note($"comecou em {Time.time - began:0.00}, distancia {(VultoScene.current.figure != null ? Vector3.Distance(VultoScene.current.figure.transform.position, player.transform.position) : -1f):0.00}");
            float limit = Time.time + 80f;
            float still = 0f;
            string part = string.Empty;
            float partBegan = 0f;
            int partFrames = 0;
            while (Time.time < limit && still < 1.6f)
            {
                string beat = VultoScene.current.beat;
                if (beat != part)
                {
                    if (partFrames > 0) pilot.Note($"ritmo {part}: {partFrames / Mathf.Max(0.01f, Time.realtimeSinceStartup - partBegan):0} fps");
                    part = beat;
                    partBegan = Time.realtimeSinceStartup;
                    partFrames = 0;
                }
                partFrames++;
                still = VultoScene.isPlaying ? 0f : still + Time.deltaTime;
                yield return null;
            }
            if (film != null) film.End();
            File.WriteAllLines(Path.Combine(pilot.shotFolder, "tempos.txt"), beats);
            pilot.Note($"depois: vida {player.vitals.health.Value:0}, perna {player.vitals.isLegBroken}, preso {UiFocus.captive}, camera {player.cameraRig.worldCamera.cullingMask:X} {player.cameraRig.worldCamera.clearFlags}, abafado {EarVeil.gain:0.00}, hud {Game.ui.hudCanvas.enabled}");
            VultoScene.traced = null;
            pilot.Leave();
        }

        static void Adjust(object target, string[] lines)
        {
            foreach (string line in lines)
            {
                int at = line.IndexOf('=');
                if (at < 1) continue;
                System.Reflection.FieldInfo field = target.GetType().GetField(line.Substring(0, at).Trim(), System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                if (field == null) continue;
                string[] parts = line.Substring(at + 1).Split(',');
                var numbers = new float[4];
                for (int i = 0; i < parts.Length && i < 4; i++) float.TryParse(parts[i].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out numbers[i]);
                if (field.FieldType == typeof(float)) field.SetValue(target, numbers[0]);
                else if (field.FieldType == typeof(Vector2)) field.SetValue(target, new Vector2(numbers[0], numbers[1]));
                else if (field.FieldType == typeof(Vector3)) field.SetValue(target, new Vector3(numbers[0], numbers[1], numbers[2]));
                else if (field.FieldType == typeof(Vector4)) field.SetValue(target, new Vector4(numbers[0], numbers[1], numbers[2], numbers[3]));
            }
        }

        static float Setting(string[] lines, string name, float fallback)
        {
            foreach (string line in lines)
            {
                if (line.StartsWith(name + "=") && float.TryParse(line.Substring(name.Length + 1), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float value)) return value;
            }
            return fallback;
        }

        static IEnumerator Bench()
        {
            AutoPilot5ST.FreezeEnemies();
            Calm();
            player.vitals.godMode = true;
            yield return Outfit();
            string desk = Text("-cenaMesa", pilot.shotFolder);
            float patience = Number("-cenaEspera", 150f);
            for (int take = 1; take < 60; take++)
            {
                string file = Path.Combine(desk, $"t{take:00}.txt");
                float limit = Time.realtimeSinceStartup + patience;
                while (!File.Exists(file) && Time.realtimeSinceStartup < limit) yield return new WaitForSecondsRealtime(0.25f);
                if (!File.Exists(file)) break;
                yield return new WaitForSecondsRealtime(0.15f);
                string[] lines = File.ReadAllLines(file);
                float hour = Setting(lines, "hora", 0.62f);
                AutoPilot7APARECE.Clock(hour >= 1f, hour >= 1f ? hour - 1f : hour);
                AutoPilot6CLIMA.Force((WeatherKind)(int)Setting(lines, "clima", 0f), 60f);
                player.cameraRig.SetThirdPerson(Setting(lines, "terceira", 0f) > 0f);
                float gap = Setting(lines, "distancia", 4f);
                if (!Scene((int)Setting(lines, "lugar", 1f), 17f, out Vector3 feet, out Vector3 way)) continue;
                yield return Settle(feet, Yaw(way), Setting(lines, "assenta", 1.2f));
                Calm();
                VultoScene.tuned = tune => Adjust(tune, lines);
                Stand(feet + way * gap + Vector3.Cross(Vector3.up, way) * Setting(lines, "lado", 0f), out Vector3 place);
                var film = AutoPilotFilme.Begin(pilot, $"t{take:00}", (int)Setting(lines, "quadros", 24f), Setting(lines, "som", 0f) > 0f, (int)Setting(lines, "largura", 960f), (int)Setting(lines, "altura", 540f));
                yield return film.Ready();
                float began = Time.time;
                var beats = new List<string>();
                VultoScene.traced = name => beats.Add($"{name}={Time.time - began:0.00}");
                VultoDirector.current.Pose(place, way);
                float until = Setting(lines, "ate", 90f);
                bool started = false;
                float still = 0f;
                float turn = Yaw(way);
                while (still < Setting(lines, "resto", 0.4f) && Time.time - began < until + 10f)
                {
                    if (!started && VultoDirector.current.figure != null)
                    {
                        Vector3 aim = VultoDirector.current.figure.transform.position + Vector3.up * 1.4f - player.cameraRig.worldCamera.transform.position;
                        turn = Mathf.LerpAngle(turn, Yaw(aim), 0.3f);
                        player.motor.Face(turn + Setting(lines, "desvio", 0f), -Mathf.Atan2(aim.y, new Vector2(aim.x, aim.z).magnitude) * Mathf.Rad2Deg);
                        if (Time.time - began > 0.4f)
                        {
                            GameInput.simulatedMove = Vector2.up;
                            GameInput.simulatedSprint = true;
                        }
                    }
                    if (VultoScene.isPlaying)
                    {
                        started = true;
                        GameInput.simulatedMove = Vector2.zero;
                        GameInput.simulatedSprint = false;
                        if (VultoScene.current.seconds > until) VultoScene.current.Stop();
                    }
                    else if (started) still += Time.deltaTime;
                    yield return null;
                }
                GameInput.simulatedMove = Vector2.zero;
                GameInput.simulatedSprint = false;
                film.End();
                File.WriteAllLines(Path.Combine(desk, $"t{take:00}.pronto"), beats);
                yield return new WaitForSecondsRealtime(0.2f);
            }
            VultoScene.tuned = null;
            VultoScene.traced = null;
            pilot.Leave();
        }

        struct Before
        {
            public int mask;
            public CameraClearFlags clear;
            public float health;
            public float food;
            public float water;
            public Vector3 place;
            public int cameras;
            public int textures;
        }

        static Before Take()
        {
            Camera world = player.cameraRig.worldCamera;
            return new Before { mask = world.cullingMask, clear = world.clearFlags, health = player.vitals.health.Value, food = player.vitals.food.Value, water = player.vitals.water.Value, place = player.transform.position, cameras = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include).Length, textures = Resources.FindObjectsOfTypeAll<RenderTexture>().Length };
        }

        static void Clean(string name, Before before)
        {
            Camera world = player != null && player.cameraRig != null ? player.cameraRig.worldCamera : null;
            Check(!VultoScene.isPlaying && !UiFocus.captive, name + ": cena fora e controles de volta");
            if (world != null) Check(world.cullingMask == before.mask && world.clearFlags == before.clear && !player.cameraRig.held, $"{name}: camera devolvida {world.cullingMask:X} {world.clearFlags}");
            if (player != null) Check(!player.motor.detached && !player.motor.pinned, name + ": corpo solto");
            Check(Mathf.Abs(EarVeil.gain - 1f) < 0.7f && (EarVeil.ambience > 0.3f || EarVeil.isActive), $"{name}: som de volta, ganho {EarVeil.gain:0.00}");
            Check(Game.ui.hudCanvas.enabled && Game.ui.noticesCanvas.enabled, name + ": HUD de volta");
            Check(GameObject.Find("Cena") == null, name + ": nada sobrou no mundo");
        }

        static IEnumerator Fresh()
        {
            AutoPilot7APARECE.Clock(false, 0.5f);
            if (!Scene(Random.Range(1, 40), 12f, out Vector3 feet, out Vector3 way)) yield break;
            yield return Settle(feet, Yaw(way), 1.2f);
            Calm();
            ahead = way;
            origin = feet;
        }

        static Vector3 ahead;
        static Vector3 origin;

        static IEnumerator Start(float distance)
        {
            Stand(origin + ahead * distance, out Vector3 place);
            VultoDirector.current.Pose(place, ahead);
            float limit = Time.time + 12f;
            while (!VultoScene.isPlaying && Time.time < limit)
            {
                VultoActor figure = VultoDirector.current.figure;
                if (figure != null)
                {
                    Vector3 aim = figure.transform.position + Vector3.up * 1.4f - player.cameraRig.worldCamera.transform.position;
                    player.motor.Face(Yaw(aim), -Mathf.Atan2(aim.y, new Vector2(aim.x, aim.z).magnitude) * Mathf.Rad2Deg);
                }
                GameInput.simulatedMove = Vector2.up;
                GameInput.simulatedSprint = true;
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedSprint = false;
        }

        static IEnumerator Prove()
        {
            Time.captureFramerate = 24;
            AutoPilot5ST.FreezeEnemies();
            AutoPilot6CLIMA.Force(WeatherKind.Clear, 60f);
            Calm();
            player.cameraRig.SetThirdPerson(false);
            string only = Text("-cenaSo", "inteira,abortos,tipos,teclas");
            if (only.Contains("inteira")) yield return Whole();
            if (only.Contains("painel")) yield return Panel();
            if (only.Contains("carro")) yield return Riding();
            if (only.Contains("inimigo")) yield return Hunted();
            if (only.Contains("pedido")) yield return Forced();
            if (only.Contains("teclas")) yield return Keys();
            if (only.Contains("abortos")) yield return Aborts();
            if (only.Contains("tipos")) yield return Kinds();
            pilot.Note($"CENA total OK={passed} FALHA={failed}");
            if (only.Contains("saida"))
            {
                yield return Fresh();
                yield return Start(6f);
                Check(VultoScene.isPlaying, "saida: comecou");
                yield return new WaitForSeconds(Number("-cenaSaida", 12f));
                Time.captureFramerate = 0;
                Game.session.Leave();
                float limit = Time.realtimeSinceStartup + 20f;
                while (Game.session.state != SessionState.Menu && Time.realtimeSinceStartup < limit) yield return null;
                yield return null;
                yield return null;
                Check(Game.session.state == SessionState.Menu && !VultoScene.isPlaying && !UiFocus.captive && GameObject.Find("Cena") == null && EarVeil.gain == 1f, $"saida para o menu no meio: estado {Game.session.state}, ganho {EarVeil.gain:0.00}");
                pilot.Note($"CENA total OK={passed} FALHA={failed}");
            }
            Time.captureFramerate = 0;
            pilot.Leave();
        }

        static IEnumerator Whole()
        {
            yield return Fresh();
            player.vitals.food.Value = 71f;
            player.vitals.water.Value = 64f;
            player.vitals.health.Value = 82f;
            Before before = Take();
            yield return Start(10f);
            Check(VultoScene.isPlaying, "inteira: comecou ao chegar perto");
            if (!VultoScene.isPlaying) yield break;
            yield return new WaitForSeconds(3f);
            Check(player.vitals.isAway, "servidor sabe que ele saiu");
            foreach (DamageSource source in new[] { DamageSource.Bullet, DamageSource.Fall, DamageSource.Radiation, DamageSource.Poison }) player.vitals.ApplyDamage(new DamageInfo(40f, player.transform.position, Vector3.down, source));
            player.vitals.ServerBreakLeg(20f);
            player.motor.ServerKnock(Vector3.forward * 12f);
            player.motor.ServerToss(Vector3.up * 20f);
            Vector3 stood = player.transform.position;
            float highest = 0f;
            float limit = Time.time + 75f;
            bool moved = false;
            float peak = 0f;
            while (VultoScene.isPlaying && Time.time < limit)
            {
                if (!moved && (player.transform.position - stood).magnitude > 20f)
                {
                    moved = true;
                    peak = player.transform.position.y - Game.terrain.SurfaceHeight(player.transform.position.x, player.transform.position.z);
                }
                highest = Mathf.Max(highest, player.motor.velocity.magnitude);
                yield return null;
            }
            Check(moved && peak > 11f, $"jogado do ceu a {peak:0} m do chao, a {(player.transform.position - before.place).magnitude:0} m do lugar antigo");
            yield return new WaitForSeconds(3f);
            Check(Mathf.Abs(player.vitals.health.Value - before.health) < 2.5f && player.isAlive, $"vida igual {before.health:0.0} -> {player.vitals.health.Value:0.0}");
            Check(!player.vitals.isLegBroken, "perna inteira");
            Check(Mathf.Abs(player.vitals.food.Value - before.food) < 1f && Mathf.Abs(player.vitals.water.Value - before.water) < 1f, $"fome e sede iguais {player.vitals.food.Value:0.0} {player.vitals.water.Value:0.0}");
            Check(!player.vitals.isAway, "servidor sabe que ele voltou");
            Before after = Take();
            Check(after.cameras == before.cameras, $"cameras {before.cameras} -> {after.cameras}");
            pilot.Note($"texturas {before.textures} -> {after.textures}, velocidade maxima {highest:0}");
            Clean("inteira", before);
        }

        static bool Straight()
        {
            Stand(origin + ahead * 3f, out Vector3 place);
            VultoActor figure = VultoActor.Create(place, Yaw(-ahead));
            figure.Show(true);
            return VultoScene.Begin(figure, player);
        }

        static IEnumerator Riding()
        {
            yield return Fresh();
            Before before = Take();
            Vehicle car = VehicleSystem.instance.ServerSpawnAdmin("carro", player.transform);
            yield return new WaitForSeconds(1.5f);
            if (car == null || !player.seat.ServerEnter(car, 0))
            {
                Check(false, "carro: nao entrou");
                yield break;
            }
            yield return new WaitForSeconds(1.5f);
            Check(player.seat.isSeated && Straight(), "carro: comecou sentado ao volante");
            float limit = Time.time + 80f;
            while (VultoScene.isPlaying && Time.time < limit) yield return null;
            yield return new WaitForSeconds(3f);
            Check(!player.seat.isSeated && player.isAlive && (player.transform.position - before.place).magnitude > 60f, $"carro: saiu do carro e caiu longe, {(player.transform.position - before.place).magnitude:0} m");
            Clean("carro", before);
        }

        static IEnumerator Hunted()
        {
            yield return Fresh();
            Before before = Take();
            float health = player.vitals.health.Value;
            player.vitals.ServerShield(0f);
            yield return new WaitForSeconds(9f);
            var pack = new List<Enemy>();
            for (int i = 0; i < 3; i++)
            {
                Stand(origin + Quaternion.Euler(0f, 90f + i * 70f, 0f) * ahead * 7f, out Vector3 near);
                pack.Add(Game.enemies.ServerSpawn(Game.world.map.roamerEnemies[0], near, 3f));
            }
            yield return new WaitForSeconds(0.8f);
            health = player.vitals.health.Value;
            Check(Straight(), "inimigo: comecou com inimigos em volta");
            yield return new WaitForSeconds(2f);
            float least = player.vitals.health.Value;
            int hunting = 0;
            for (float left = 14f; left > 0f; left -= Time.deltaTime)
            {
                least = Mathf.Min(least, player.vitals.health.Value);
                hunting = 0;
                foreach (Enemy enemy in pack) if (enemy != null && enemy.target == player) hunting++;
                yield return null;
            }
            Check(least > health - 25f && hunting == 0, $"inimigo: vida {health:0} -> {least:0}, cacando {hunting}");
            float mid = player.vitals.health.Value;
            yield return new WaitForSeconds(4f);
            Check(player.vitals.health.Value >= mid - 0.01f, "inimigo: nenhum dano durante a cena");
            VultoScene.current.Stop();
            Calm();
            yield return new WaitForSeconds(16f);
            Clean("inimigo", before);
        }

        static PlayerAgent Guest()
        {
            foreach (PlayerAgent one in Game.players) if (one != null && one != player && one.isIdentified) return one;
            return null;
        }

        static IEnumerator Watching()
        {
            AutoPilot5ST.FreezeEnemies();
            PlayerAgent guest = null;
            float limit = Time.time + 60f;
            while (guest == null && Time.time < limit)
            {
                guest = Guest();
                yield return null;
            }
            if (guest == null)
            {
                Check(false, "rede: ninguem entrou");
                pilot.Leave();
                yield break;
            }
            while (guest.vitals.isProtected && !guest.vitals.isAway) yield return null;
            Calm();
            limit = Time.time + 60f;
            while (!guest.vitals.isAway && Time.time < limit) yield return null;
            Check(guest.vitals.isAway, "rede: anfitriao recebeu a saida do visitante");
            Vector3 stood = guest.transform.position;
            float health = guest.vitals.health.Value;
            yield return new WaitForSeconds(1f);
            for (int i = 0; i < 5; i++) guest.vitals.ApplyDamage(new DamageInfo(30f, guest.transform.position, Vector3.down, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
            guest.motor.ServerToss(Vector3.up * 18f);
            guest.motor.ServerKnock(Vector3.right * 14f);
            yield return new WaitForSeconds(2f);
            Check(Mathf.Abs(guest.vitals.health.Value - health) < 0.1f, $"rede: visitante nao leva dano, {health:0} -> {guest.vitals.health.Value:0}");
            Check((guest.transform.position - stood).magnitude < 2.5f, $"rede: visitante parado no lugar, andou {(guest.transform.position - stood).magnitude:0.0} m");
            limit = Time.time + 70f;
            while (guest.vitals.isAway && Time.time < limit) yield return null;
            float height = guest.transform.position.y - Game.terrain.SurfaceHeight(guest.transform.position.x, guest.transform.position.z);
            Check(!guest.vitals.isAway && height > 11f, $"rede: voltou do ceu, {height:0} m do chao");
            bool tumbled = false;
            limit = Time.time + 12f;
            while (Time.time < limit)
            {
                tumbled |= guest.motor.isTossed;
                yield return null;
            }
            height = guest.transform.position.y - Game.terrain.SurfaceHeight(guest.transform.position.x, guest.transform.position.z);
            Check(tumbled && guest.isAlive && !guest.vitals.isLegBroken && guest.vitals.health.Value > health - 1f, $"rede: anfitriao viu o tombo, pousou a {height:0.0} m, vida {guest.vitals.health.Value:0}, perna {guest.vitals.isLegBroken}");
            pilot.Note($"CENA total OK={passed} FALHA={failed}");
            yield return new WaitForSeconds(4f);
            pilot.Leave();
        }

        static IEnumerator Visiting()
        {
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(12f);
            origin = player.transform.position;
            ahead = Quaternion.Euler(0f, player.motor.yaw, 0f) * Vector3.forward;
            Before before = Take();
            bool began = Straight();
            Check(began, "rede: visitante comecou");
            float limit = Time.time + 90f;
            float next = 0f;
            int shot = 0;
            while (VultoScene.isPlaying && Time.time < limit)
            {
                if (Time.time > next)
                {
                    next = Time.time + 3f;
                    pilot.Shot($"rede_{shot++:00}_{VultoScene.current.beat}");
                }
                yield return null;
            }
            yield return new WaitForSeconds(3f);
            Check((player.transform.position - before.place).magnitude > 60f, $"rede: visitante caiu longe, {(player.transform.position - before.place).magnitude:0} m");
            Clean("rede", before);
            pilot.Note($"CENA total OK={passed} FALHA={failed}");
            yield return new WaitForSeconds(16f);
            pilot.Leave();
        }

        static IEnumerator Panel()
        {
            const System.Reflection.BindingFlags all = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
            typeof(VultoKey).GetProperty("unlocked", all).SetValue(null, true);
            Game.ui.ToggleAdmin();
            yield return new WaitForSeconds(0.5f);
            Game.ui.admin.ShowPage(AdminPage.Vulto);
            var choice = (MenuChoice)typeof(AdminScreen).GetField("vultoChoice", all).GetValue(Game.ui.admin);
            choice.Pick(8);
            yield return new WaitForSeconds(0.6f);
            Check(choice.value == 8, "painel: a opcao nova existe");
            pilot.Shot("painel");
            yield return null;
            Game.ui.CloseAll();
            typeof(VultoKey).GetProperty("unlocked", all).SetValue(null, false);
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator Forced()
        {
            foreach (bool third in new[] { false, true })
            {
                yield return Fresh();
                player.cameraRig.SetThirdPerson(third);
                yield return new WaitForSeconds(8f);
                VultoState state = VultoState.None;
                VultoDirector.Force(VultoKind.Break, value => state = value);
                float turn = player.motor.yaw;
                float limit = Time.time + 30f;
                float nearest = 99f;
                while (VultoDirector.current.figure == null && Time.time < limit) yield return null;
                Check(VultoDirector.current.figure != null, $"pedido terceira={third}: apareceu, estado {state}, humor {VultoDirector.current.mood}");
                if (VultoDirector.current.figure == null) continue;
                Vector3 toward = VultoDirector.current.figure.transform.position - player.transform.position;
                nearest = toward.magnitude;
                yield return null;
                yield return null;
                yield return null;
                Check(!VultoDirector.current.isSeen, $"pedido terceira={third}: nasceu fora da tela, a {nearest:0.0} m");
                yield return new WaitForSeconds(2f);
                Check(!VultoScene.isPlaying, "pedido: enquanto nao olha, nada acontece");
                while (!VultoScene.isPlaying && Time.time < limit)
                {
                    turn += 170f * Time.deltaTime;
                    player.motor.Face(turn, 3f);
                    yield return null;
                }
                Check(VultoScene.isPlaying && state == VultoState.Happened, $"pedido terceira={third}: ao virar comecou, estado {state}");
                yield return new WaitForSeconds(3f);
                if (VultoScene.isPlaying) VultoScene.current.Stop();
                yield return new WaitForSeconds(16f);
            }
            player.cameraRig.SetThirdPerson(false);
        }

        static IEnumerator Keys()
        {
            yield return Fresh();
            Before before = Take();
            yield return Start(6f);
            if (!VultoScene.isPlaying) Check(false, "teclas: nao comecou");
            float yaw = player.motor.yaw;
            Vector3 place = player.transform.position;
            foreach (GameButton button in new[] { GameButton.Pause, GameButton.Inventory, GameButton.Map, GameButton.Chat, GameButton.Group, GameButton.Perspective, GameButton.Build, GameButton.Jump, GameButton.Flashlight, GameButton.Interact })
            {
                GameInput.SimulatePress(button);
                GameInput.simulatedMove = Vector2.up;
                yield return null;
                yield return null;
                yield return null;
                if (Game.ui.anyScreenOpen || Game.ui.isTyping || !VultoScene.isPlaying) Check(false, "teclas: " + button + " abriu alguma coisa");
            }
            GameInput.ClearSimulation();
            Game.ui.HandleEscape();
            Game.ui.OpenInventory();
            Game.ui.ToggleAdmin();
            yield return null;
            Check(!Game.ui.anyScreenOpen && VultoScene.isPlaying, "teclas: nada abre durante a cena");
            Check(new Vector2(player.transform.position.x - place.x, player.transform.position.z - place.z).magnitude < 3f && Mathf.Abs(Mathf.DeltaAngle(yaw, player.motor.yaw)) < 0.1f, "teclas: nao anda nem vira");
            Check(!VultoDirector.Force(VultoKind.Break, null), "teclas: outra ordem durante a cena e recusada");
            VultoScene.current.Stop();
            yield return new WaitForSeconds(1f);
            yield return new WaitForSeconds(4f);
            Clean("teclas", before);
        }

        static IEnumerator Aborts()
        {
            foreach (float at in new[] { 0.1f, 3f, 9f, 17f, 26f, 33f })
            {
                yield return Fresh();
                Before before = Take();
                yield return Start(5f);
                if (!VultoScene.isPlaying)
                {
                    Check(false, $"aborto {at}: nao comecou");
                    continue;
                }
                yield return new WaitForSeconds(at);
                string beat = VultoScene.current.beat;
                VultoScene.current.Stop();
                yield return null;
                yield return new WaitForSeconds(4.5f);
                Clean($"aborto em {at:0.0} s ({beat})", before);
                Check(player.isAlive && !player.vitals.isAway, $"aborto em {at:0.0} s: vivo e de volta no servidor");
                yield return new WaitForSeconds(14f);
            }
            yield return Fresh();
            Before last = Take();
            yield return Start(5f);
            yield return new WaitForSeconds(8f);
            player.vitals.ApplyDamage(new DamageInfo(99999f, player.transform.position, Vector3.down, DamageSource.Debug));
            yield return new WaitForSeconds(3f);
            Check(!player.isAlive && !VultoScene.isPlaying && !UiFocus.captive, "morte no meio: cena sai e a tela de morte vem");
            player.RequestRespawnRpc(false);
            yield return new WaitForSeconds(3f);
            Check(player.isAlive, "renasceu");
            Clean("morte", last);
        }

        static IEnumerator Kinds()
        {
            foreach (VultoKind kind in new[] { VultoKind.Glimpse, VultoKind.Window, VultoKind.Lightning, VultoKind.Scope, VultoKind.Balcony, VultoKind.Ridge, VultoKind.Cave })
            {
                yield return Fresh();
                Before before = Take();
                Vector3 place = origin + ahead * 1.6f;
                Stand(place, out place);
                player.motor.Face(Yaw(-ahead), 0f);
                yield return null;
                yield return null;
                var path = new List<Vector3> { place, place + ahead * 2f, place + ahead * 6f };
                bool staged = VultoDirector.current.Stage(kind, path);
                bool began = false;
                float limit = Time.time + 1.2f;
                while (Time.time < limit && !began)
                {
                    player.motor.Face(Yaw(ahead), 4f);
                    yield return null;
                    began = VultoScene.isPlaying;
                }
                Check(began == (kind != VultoKind.Lightning), $"tipo {kind}: colocado {staged}, a 1,6 m {(began ? "comecou" : "nao comecou")}");
                if (began)
                {
                    yield return new WaitForSeconds(1.5f);
                    VultoScene.current.Stop();
                }
                VultoDirector.current.Unstage();
                yield return new WaitForSeconds(4f);
                Clean("tipo " + kind, before);
                yield return new WaitForSeconds(14f);
            }
        }
    }
}
