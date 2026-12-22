using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6DEADZONE
    {
        struct View
        {
            public string name;
            public Vector3 from;
            public Vector3 to;
            public float field;

            public View(string name, Vector3 from, Vector3 to, float field = 62f)
            {
                this.name = name;
                this.from = from;
                this.to = to;
                this.field = field;
            }
        }

        static View[] ViewsOf(Biome biome)
        {
            if (biome == Biome.Tundra)
            {
                return new[]
                {
                    new View("reator", new Vector3(-14f, 6.5f, 6f), new Vector3(2f, 5f, -26f)),
                    new View("nucleo", new Vector3(-8.5f, 3f, -17.2f), new Vector3(4f, 1.2f, -28f), 72f),
                    new View("controle", new Vector3(25.4f, 2f, 8.8f), new Vector3(31f, 1.2f, -1f), 74f),
                    new View("vestiario", new Vector3(20.8f, 1.9f, 3.8f), new Vector3(20.6f, 1.1f, 10f), 76f),
                    new View("torre", new Vector3(-26f, 1.9f, -8f), new Vector3(-38f, 3f, -19f), 74f),
                    new View("parque", new Vector3(-22f, 4.4f, 42f), new Vector3(-38f, 3.4f, 24f)),
                    new View("lagoa", new Vector3(27f, 4f, 36f), new Vector3(37f, 0.4f, 26f)),
                    new View("patio", new Vector3(4f, 3.4f, 24f), new Vector3(-9f, 1.5f, 4f))
                };
            }
            if (biome == Biome.Desert)
            {
                return new[]
                {
                    new View("cratera", new Vector3(12f, 1.6f, 14f), new Vector3(-2f, -4.5f, -24f)),
                    new View("salao", new Vector3(3.4f, -4.6f, -20.4f), new Vector3(-0.6f, -4.6f, -34f), 74f),
                    new View("jaulas", new Vector3(-8.4f, -5.4f, -32.4f), new Vector3(-14.5f, -6.4f, -41f), 74f),
                    new View("servidores", new Vector3(8.4f, -5.2f, -32f), new Vector3(14.5f, -6.2f, -41f), 74f),
                    new View("casa", new Vector3(-22f, 5f, 21f), new Vector3(-32f, 1.6f, 28f), 58f),
                    new View("silo", new Vector3(24f, 5f, 27f), new Vector3(36f, 4f, 15f)),
                    new View("tunel", new Vector3(-7f, 4.2f, 53f), new Vector3(2f, 0f, 30f)),
                    new View("mezanino", new Vector3(-9f, -2.2f, -29f), new Vector3(-13f, -3.4f, -42f), 74f)
                };
            }
            return new[]
            {
                new View("queda", new Vector3(-13f, 5f, 2f), new Vector3(3f, 1f, -16f)),
                new View("fuselagem", new Vector3(0.2f, 1.9f, 1.4f), new Vector3(0.6f, 1.2f, -14f), 76f),
                new View("caverna", new Vector3(0.4f, 1.2f, -30f), new Vector3(1.4f, 0.4f, -44f), 76f),
                new View("nucleo", new Vector3(-3.4f, 1.6f, -36f), new Vector3(2.4f, 0.2f, -43f), 70f),
                new View("motor", new Vector3(-24f, 4.4f, 30f), new Vector3(-20f, 0.4f, 14f)),
                new View("acampamento", new Vector3(-17f, 3.6f, -1f), new Vector3(-29f, 0.8f, -11f)),
                new View("socorro", new Vector3(-24f, 8f, 46f), new Vector3(-36f, 0.6f, 33f)),
                new View("cauda", new Vector3(-12f, 4f, 48f), new Vector3(5f, 4f, 30f))
            };
        }

        static IEnumerator Wait(float seconds)
        {
            yield return new WaitForSeconds(seconds);
        }

        static void SetClock(bool night, float phase)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static Vector3 Feet(Vector3 local)
        {
            Vector3 point = Deadzone.World(local);
            return EnemyManager.GroundAt(new Vector3(point.x, point.y, point.z)) + Vector3.up * 0.1f;
        }

        static float YawTo(Vector3 from, Vector3 to) => Mathf.Atan2(to.x - from.x, to.z - from.z) * Mathf.Rad2Deg;

        static IEnumerator Stand(PlayerAgent player, Vector3 feet, Vector3 target)
        {
            player.ServerTeleport(feet, YawTo(feet, target));
            yield return Wait(0.5f);
            for (int i = 0; i < 20; i++)
            {
                AutoPilot4B.LookAt(player, target);
                yield return null;
            }
            yield return Wait(0.4f);
        }

        static IEnumerator Mask(AutoPilot pilot, PlayerAgent player)
        {
            player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(Deadzone.maskId), 1));
            yield return Wait(0.6f);
            pilot.EquipAll(player);
            yield return Wait(0.8f);
            pilot.Note("máscara no rosto: " + Deadzone.Wearing(player));
        }

        static IEnumerator Shots(AutoPilot pilot, PlayerAgent player)
        {
            if (!Deadzone.exists || Deadzone.set == null)
            {
                pilot.Note("FALHA sem zona ou sem cenário");
                pilot.Leave();
                yield break;
            }
            player.vitals.godMode = true;
            SetClock(false, 0.32f);
            string tag = Deadzone.biome.ToString().ToLowerInvariant();
            pilot.Note($"zona em {Deadzone.center}, giro {Deadzone.yaw:0}, bioma {tag}");
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            yield return Stand(player, Feet(new Vector3(14f, 0f, 172f)), Deadzone.World(new Vector3(0f, 9f, 0f)));
            yield return Wait(2f);
            pilot.Shot("a1_de_longe");
            yield return Wait(0.3f);
            yield return Stand(player, Feet(new Vector3(3f, 0f, 74f)), Deadzone.World(new Vector3(0f, 3f, 20f)));
            yield return Wait(1.6f);
            pilot.Shot("a2_chegando");
            yield return Wait(0.3f);
            yield return Stand(player, Feet(new Vector3(0f, 0f, 50f)), Deadzone.World(new Vector3(0f, 2.5f, 0f)));
            yield return Wait(3f);
            pilot.Shot("a3_sem_mascara");
            yield return Wait(3.4f);
            pilot.Shot("a4_dose_cheia");
            yield return Mask(pilot, player);
            yield return Wait(2.5f);
            pilot.Shot("a5_com_mascara");
            pilot.DroneShot("b0_aereo", Deadzone.World(new Vector3(50f, 46f, 66f)), Deadzone.World(new Vector3(-2f, 0f, -8f)), 58f, 500f);
            pilot.DroneShot("b0_aereo_limpo", Deadzone.World(new Vector3(50f, 46f, 66f)), Deadzone.World(new Vector3(-2f, 0f, -8f)), 58f, 1500f);
            AutoPilot5ST.FreezeEnemies();
            foreach (View view in ViewsOf(Deadzone.biome))
            {
                Vector3 from = Deadzone.World(view.from);
                Vector3 to = Deadzone.World(view.to);
                Vector3 feet = EnemyManager.GroundAt(from) + Vector3.up * 0.1f;
                if (Mathf.Abs(feet.y - from.y) > 4f) feet.y = from.y - 1.4f;
                yield return Stand(player, feet, to);
                player.motor.Teleport(from + Vector3.down * 1.62f, YawTo(from, to));
                yield return null;
                pilot.DroneShot("c_" + view.name, from, to, view.field, 600f);
            }
            SetClock(true, 0.45f);
            yield return Wait(4f);
            View[] all = ViewsOf(Deadzone.biome);
            foreach (int index in new[] { 0, 1, 2, 7 })
            {
                View view = all[index];
                Vector3 from = Deadzone.World(view.from);
                Vector3 to = Deadzone.World(view.to);
                yield return Stand(player, EnemyManager.GroundAt(from) + Vector3.up * 0.1f, to);
                pilot.DroneShot("d_noite_" + view.name, from, to, view.field, 600f);
            }
            yield return Stand(player, Feet(new Vector3(3f, 0f, 74f)), Deadzone.World(new Vector3(0f, 3f, 20f)));
            yield return Wait(1.5f);
            pilot.Shot("d_noite_chegando");
            SetClock(false, 0.4f);
            yield return Wait(2f);
            Dictionary<string, int> crates = new Dictionary<string, int>();
            foreach (LootCrate crate in Object.FindObjectsByType<LootCrate>())
            {
                if (!Deadzone.Contains(crate.transform.position, 0f)) continue;
                string style = crate.name.Replace("(Clone)", string.Empty);
                crates.TryGetValue(style, out int count);
                crates[style] = count + 1;
                if (count > 1) continue;
                Vector3 front = crate.transform.position - crate.transform.forward * 1.9f + Vector3.up * 1.35f;
                yield return Stand(player, crate.transform.position - crate.transform.forward * 1.5f + Vector3.up * 0.1f, crate.transform.position + Vector3.up * 0.4f);
                pilot.DroneShot("e_caixa_" + style + count, front, crate.transform.position + Vector3.up * 0.4f, 52f, 300f);
            }
            foreach (KeyValuePair<string, int> pair in crates) pilot.Note($"caixas {pair.Key}: {pair.Value}");
            GameInput.SimulatePress(GameButton.Map);
            yield return Wait(1.6f);
            pilot.Shot("f_mapa");
            yield return Wait(0.4f);
            Game.ui.CloseAll();
            Summary(pilot, "dzShots");
            pilot.Leave();
        }

        static IEnumerator Mobs(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            SetClock(false, 0.3f);
            yield return Mask(pilot, player);
            Vector3 center = Deadzone.World(new Vector3(0f, 0f, 38f));
            Vector3 ahead = Quaternion.Euler(0f, Deadzone.yaw, 0f) * Vector3.forward;
            Vector3 right = Quaternion.Euler(0f, Deadzone.yaw, 0f) * Vector3.right;
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) if (enemy.IsSpawned) enemy.ServerVanish();
            yield return Wait(1.5f);
            yield return Stand(player, EnemyManager.GroundAt(center + ahead * 16f), center);
            string[] ids = { "zumbi", "zumbi", "zumbi", "zumbi_corredor", "zumbi_inchado", "mutante_brutal" };
            var line = new List<Enemy>();
            for (int i = 0; i < ids.Length; i++)
            {
                Vector3 spot = EnemyManager.GroundAt(center + right * ((i - 2.3f) * 2.1f + (i == 5 ? 0.9f : 0f)));
                Enemy enemy = Game.enemies.ServerSpawn(ids[i], spot, 1f);
                if (enemy == null)
                {
                    Check(pilot, false, "criatura ausente: " + ids[i]);
                    continue;
                }
                enemy.ServerFace(ahead);
                enemy.special.ServerStage(0);
                enemy.aggroRange = 0f;
                line.Add(enemy);
            }
            yield return Wait(0.6f);
            foreach (Enemy enemy in line) enemy.enabled = false;
            yield return Wait(0.8f);
            Vector3 middle = center + right * 1.3f + Vector3.up * 1.2f;
            pilot.DroneShot("m1_fila", middle + ahead * 9.5f + Vector3.up * 0.8f, middle, 58f, 400f);
            for (int i = 0; i < line.Count; i++)
            {
                Vector3 at = line[i].transform.position + Vector3.up * line[i].height * 0.62f;
                pilot.DroneShot("m2_" + i + "_" + line[i].enemyId, at + ahead * (1.4f + line[i].height * 0.75f) + right * 0.7f, at, 46f, 300f);
            }
            for (int i = 0; i < line.Count; i++)
            {
                Vector3 at = line[i].transform.position + Vector3.up * line[i].height * 0.55f;
                pilot.DroneShot("m3_costas_" + i, at - ahead * (1.4f + line[i].height * 0.85f) + right * 1.1f, at, 46f, 300f);
                if (i == 0) i = 2;
            }
            foreach (Enemy enemy in line)
            {
                enemy.enabled = true;
                enemy.ServerVanish();
            }
            yield return Wait(1.2f);
            yield return Film(pilot, player, "zumbi", center, ahead, right, 0, 8f, 10, 0.32f, null);
            yield return Film(pilot, player, "zumbi", center, ahead, right, 1, 5.4f, 9, 0.24f, null);
            yield return Film(pilot, player, "zumbi", center, ahead, right, 3, 9f, 8, 0.2f, null);
            yield return Film(pilot, player, "zumbi_corredor", center, ahead, right, 0, 15f, 12, 0.12f, null);
            yield return Film(pilot, player, "zumbi_inchado", center, ahead, right, 0, 9f, 10, 0.26f, null);
            yield return Film(pilot, player, "mutante_brutal", center, ahead, right, 0, 6f, 12, 0.26f, null);
            yield return Film(pilot, player, "mutante_brutal", center, ahead, right, 22, 10f, 11, 0.24f, null);
            yield return Film(pilot, player, "zumbi", center, ahead, right, 0, 4f, 9, 0.16f, enemy => enemy.ServerKill());
            yield return Film(pilot, player, "mutante_brutal", center, ahead, right, 16, 8f, 9, 0.24f, enemy => enemy.ServerKill());
            Summary(pilot, "dzMobs");
            pilot.Leave();
        }

        static int reel;

        static IEnumerator Film(AutoPilot pilot, PlayerAgent player, string id, Vector3 center, Vector3 ahead, Vector3 right, int stage, float distance, int frames, float step, System.Action<Enemy> act)
        {
            reel++;
            Vector3 spot = EnemyManager.GroundAt(center - ahead * 3f);
            yield return Stand(player, EnemyManager.GroundAt(spot + ahead * distance), spot + Vector3.up);
            Enemy enemy = Game.enemies.ServerSpawn(id, spot, 1f);
            if (enemy == null) yield break;
            enemy.ServerFace(ahead);
            enemy.special.ServerStage((byte)stage);
            yield return Wait(stage == 1 ? 1.2f : 0.45f);
            enemy.ServerHunt(player);
            if (stage == 0 || stage == 16) yield return Wait(act != null ? 0.6f : 1.1f);
            if (act != null) act(enemy);
            for (int i = 0; i < frames && enemy != null; i++)
            {
                Vector3 at = enemy.transform.position + Vector3.up * enemy.height * 0.55f;
                float back = 2.4f + enemy.height * 1.35f;
                pilot.DroneShot($"n{reel}_{id}_{stage}_{i:00}", at + right * back + ahead * back * 0.45f + Vector3.up * 0.5f, at + ahead * 0.5f, 50f, 300f);
                yield return Wait(step);
            }
            if (enemy != null && enemy.IsSpawned && enemy.isAlive) enemy.ServerVanish();
            yield return Wait(1f);
        }
    }
}
