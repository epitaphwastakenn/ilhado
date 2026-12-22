using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6DEADZONE
    {
        const float labIdle = 240f;

        static float Value(string[] words, int index, float fallback) => words.Length > index && float.TryParse(words[index], NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ? value : fallback;

        static Vector3 Point(string[] words, int index) => new Vector3(Value(words, index, 0f), Value(words, index + 1, 0f), Value(words, index + 2, 0f));

        static IEnumerator Lab(AutoPilot pilot, PlayerAgent player)
        {
            string script = Path.Combine(pilot.shotFolder, "roteiro.txt");
            string diary = Path.Combine(pilot.shotFolder, "lab.txt");
            void Write(string text) => File.AppendAllText(diary, text + "\n");
            Application.logMessageReceived += (message, trace, type) =>
            {
                if (type == LogType.Exception || type == LogType.Error) Write("ERRO " + message + "\n" + trace);
            };
            player.vitals.godMode = true;
            pilot.Once("timeout");
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            Write($"pronto: zona em {Deadzone.center}, giro {Deadzone.yaw:0}, {Deadzone.biome}, cenário {(Deadzone.set != null ? Deadzone.set.name : "nenhum")}");
            DateTime seen = default;
            float idle = 0f;
            bool open = true;
            while (open)
            {
                DateTime stamp = File.Exists(script) ? File.GetLastWriteTimeUtc(script) : seen;
                if (stamp == seen)
                {
                    idle += Time.unscaledDeltaTime;
                    if (idle > labIdle) break;
                    yield return null;
                    continue;
                }
                seen = stamp;
                idle = 0f;
                yield return null;
                string[] lines = File.ReadAllLines(script);
                foreach (string line in lines)
                {
                    string[] words = line.Trim().Split(' ');
                    if (words[0].Length == 0 || words[0][0] == '#') continue;
                    if (words[0] == "sair")
                    {
                        open = false;
                        break;
                    }
                    yield return Obey(pilot, player, words, Write);
                }
                Write("--- fim " + stamp.ToString("HH:mm:ss"));
            }
            Write("fechando");
            pilot.Leave();
        }

        static IEnumerator Obey(AutoPilot pilot, PlayerAgent player, string[] words, Action<string> write)
        {
            switch (words[0])
            {
                case "foto":
                    Vector3 from = Deadzone.World(Point(words, 2));
                    Vector3 to = Deadzone.World(Point(words, 5));
                    for (int i = 0; i < 3; i++)
                    {
                        player.motor.Teleport(from + Vector3.down * 1.62f, YawTo(from, to));
                        for (int k = 0; k < 6; k++)
                        {
                            AutoPilot4B.LookAt(player, to);
                            yield return null;
                        }
                    }
                    player.motor.Teleport(from + Vector3.down * 1.62f, YawTo(from, to));
                    yield return null;
                    pilot.DroneShot(words[1], from, to, Value(words, 8, 66f), 600f);
                    break;
                case "tela":
                    pilot.Shot(words[1]);
                    yield return null;
                    break;
                case "ir":
                    Vector3 feet = Deadzone.World(Point(words, 1));
                    player.motor.Teleport(feet, YawTo(feet, Deadzone.World(Point(words, 4))));
                    yield return Aim(player, Deadzone.World(Point(words, 4)));
                    break;
                case "chao":
                    Vector3 stand = Feet(new Vector3(Value(words, 1, 0f), 0f, Value(words, 2, 0f)));
                    player.motor.Teleport(stand, YawTo(stand, Deadzone.World(Point(words, 3))));
                    yield return Aim(player, Deadzone.World(Point(words, 3)));
                    break;
                case "hora":
                    SetClock(words[1] == "noite", Value(words, 2, 0.4f));
                    yield return Wait(1.2f);
                    break;
                case "espera": yield return Wait(Value(words, 1, 1f)); break;
                case "perspectiva":
                    GameInput.SimulatePress(GameButton.Perspective);
                    yield return Wait(0.7f);
                    break;
                case "mapa":
                    GameInput.SimulatePress(GameButton.Map);
                    yield return Wait(1.4f);
                    break;
                case "fecha": Game.ui.CloseAll(); break;
                case "congela": AutoPilot5ST.FreezeEnemies(); break;
                case "solta":
                    foreach (Enemy enemy in UnityEngine.Object.FindObjectsByType<Enemy>()) enemy.enabled = true;
                    break;
                case "limpa":
                    foreach (Enemy enemy in UnityEngine.Object.FindObjectsByType<Enemy>()) if (enemy.IsSpawned) enemy.ServerVanish();
                    yield return Wait(1.2f);
                    break;
                case "bicho":
                    Enemy born = Game.enemies.ServerSpawn(words[1], EnemyManager.GroundAt(Deadzone.World(Point(words, 2))), 1f);
                    if (born == null) break;
                    born.ServerFace(player.transform.position - born.transform.position);
                    if (words.Length > 5 && born.special != null) born.special.ServerStage((byte)Value(words, 5, 0f));
                    if (words.Length > 6) born.ServerHunt(player);
                    break;
                case "da":
                    DebugCheats.Give(player, words[1], (int)Value(words, 2, 1f));
                    yield return Wait(0.4f);
                    break;
                case "veste":
                    pilot.EquipAll(player);
                    yield return Wait(0.8f);
                    write("máscara no rosto: " + Deadzone.Wearing(player));
                    break;
                case "segura":
                    ushort index = Game.items.IndexOf(words[1]);
                    player.inventory.RequestBindHotbarRpc(3, index);
                    int slot = player.inventory.model.Equipped(EquipSlot.Primary).item == index ? 1 : player.inventory.model.Equipped(EquipSlot.Secondary).item == index ? 2 : 3;
                    player.inventory.RequestSelectRpc((byte)slot);
                    yield return Wait(1.4f);
                    break;
                case "vulneravel": player.vitals.godMode = words[1] == "nao"; break;
                case "estado":
                    write($"posição {Deadzone.Local(player.transform.position)} dose {player.vitals.dose01:0.00} vida {player.vitals.health.Value:0} neblina {RenderSettings.fogDensity:0.0000} {RenderSettings.fogColor} ambiente {RenderSettings.ambientSkyColor} {RenderSettings.ambientEquatorColor} sol {Game.dayNight.sun.intensity:0.00}");
                    break;
                case "luzes":
                    DeadzoneAtmosphere lit = Deadzone.set.GetComponent<DeadzoneAtmosphere>();
                    for (int i = 0; i < lit.lamps.Length; i++) write($"luz {i} {lit.lamps[i].light.name} em {lit.lamps[i].light.transform.localPosition} acesa {lit.lamps[i].light.enabled} força {lit.lamps[i].light.intensity:0.00} de {lit.lamps[i].intensity:0.00} alcance {lit.lamps[i].light.range:0.0} ganho {lit.lamps[i].shade.gain:0.00}");
                    break;
                case "lugares":
                    foreach (LootCrate crate in UnityEngine.Object.FindObjectsByType<LootCrate>()) if (Deadzone.Contains(crate.transform.position, 0f)) write($"caixa {crate.name} em {Deadzone.Local(crate.transform.position)} frente {Deadzone.Local(crate.transform.position + crate.transform.forward)}");
                    foreach (Enemy enemy in UnityEngine.Object.FindObjectsByType<Enemy>()) if (Deadzone.Contains(enemy.transform.position, 20f)) write($"criatura {enemy.enemyId} em {Deadzone.Local(enemy.transform.position)} fase {(enemy.special != null ? enemy.special.phase.Value : 0)}");
                    write($"núcleo {Deadzone.set.core}");
                    break;
                case "ajuste": Tune(words, write); break;
                case "prova":
                    passed = 0;
                    failed = 0;
                    yield return Placement(pilot, player);
                    Tables(pilot);
                    Horde(pilot);
                    yield return Reach(pilot, player);
                    yield return Altitude(pilot, player);
                    yield return Exposure(pilot, player);
                    write($"prova: {passed} OK, {failed} falhas");
                    break;
                default: yield return Roam(pilot, player, words, write); break;
            }
        }

        static IEnumerator Aim(PlayerAgent player, Vector3 target)
        {
            for (int i = 0; i < 24; i++)
            {
                AutoPilot4B.LookAt(player, target);
                yield return null;
            }
            yield return Wait(0.35f);
        }

        static void Tune(string[] words, Action<string> write)
        {
            DeadzoneAtmosphere air = Deadzone.set.GetComponent<DeadzoneAtmosphere>();
            FieldInfo field = typeof(DeadzoneAtmosphere).GetField(words[1], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field == null)
            {
                write("sem campo " + words[1]);
                return;
            }
            if (field.FieldType == typeof(Color)) field.SetValue(air, new Color(Value(words, 2, 0f), Value(words, 3, 0f), Value(words, 4, 0f), 1f));
            else if (field.FieldType == typeof(float)) field.SetValue(air, Value(words, 2, 0f));
            write(words[1] + " = " + field.GetValue(air));
        }
    }
}
