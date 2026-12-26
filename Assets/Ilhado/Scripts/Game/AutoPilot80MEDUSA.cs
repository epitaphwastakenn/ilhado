using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80MEDUSA
    {
        const float step = 1f / 30f;

        struct Lens
        {
            public Vector3 eye;
            public Vector3 focus;
            public float fov;
        }

        public static void Register()
        {
            AutoPilot.RegisterMode("medusa", (pilot, player, t) => { if (t > 2f && pilot.Once("medusa")) pilot.StartCoroutine(Run(pilot, player)); });
            AutoPilot.RegisterMode("medusaRede", (pilot, player, t) => { if (t > 2f && pilot.Once("medusaRede")) pilot.StartCoroutine(Game.isHost ? NetHost(pilot, player) : NetGuest(pilot, player)); });
            AutoPilot.ShareMode("medusaRede");
            AutoPilot.RegisterMode("medusaLuta", (pilot, player, t) => { if (t > 2f && pilot.Once("medusaLuta")) pilot.StartCoroutine(Duel(pilot, player)); });
        }

        static string Arg(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        static bool Has(string key) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), key) >= 0;

        static IEnumerator Clock()
        {
            while (true)
            {
                NetworkManager network = NetworkManager.Singleton;
                if (Time.captureDeltaTime > 0f && network != null && network.NetworkTimeSystem != null) network.NetworkTimeSystem.Advance(Time.deltaTime - Time.unscaledDeltaTime);
                yield return null;
            }
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            pilot.StartCoroutine(Clock());
            if (Has("-medusaEscura")) Game.world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - Game.world.dayLength.Value - 0.3f * Game.world.nightLength.Value;
            yield return new WaitForSeconds(1f);
            Time.captureDeltaTime = step;
            foreach (string scene in Arg("-cenas", "retrato").Split(','))
            {
                pilot.Note("cena " + scene);
                switch (scene)
                {
                    case "retrato":
                        yield return Portrait(pilot, player);
                        break;
                    case "chegada":
                        yield return Arrival(pilot, player);
                        break;
                    case "nado":
                        yield return Swim(pilot, player);
                        break;
                    case "morte":
                        yield return Death(pilot, player);
                        break;
                    case "tiro":
                        yield return Shots(pilot, player);
                        break;
                    case "reliquia":
                        yield return Relic(pilot, player);
                        break;
                    default:
                        yield return Move(pilot, player, scene);
                        break;
                }
                Sweep();
                yield return new WaitForSeconds(0.6f);
            }
            Time.captureDeltaTime = 0f;
            pilot.Note("OK medusa");
            pilot.Leave();
        }

        static void Sweep()
        {
            IReadOnlyList<BossBase> list = BossBase.all;
            for (int i = list.Count - 1; i >= 0; i--) if (list[i] != null && list[i].IsSpawned) list[i].ServerVanish();
        }

        static Vector3 Ground(Vector3 point)
        {
            point.y = BossWorld.TerrainHeight(point);
            return point;
        }

        static void Stand(PlayerAgent player, Vector3 offset)
        {
            Vector3 spot = Ground(Game.pois.bossArena + offset);
            Vector3 way = Game.pois.bossArena - spot;
            player.ServerTeleport(spot + Vector3.up * 0.3f, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
        }

        static MedusaLume Spawn(AutoPilot pilot, Vector3 offset)
        {
            var boss = Game.bosses.ServerSpawnDebug("medusa_lume", Game.pois.bossArena + offset) as MedusaLume;
            if (boss == null) pilot.Note("FALHA sem medusa");
            else Tune(boss);
            return boss;
        }

        static void Tune(MedusaLume boss)
        {
            string path = Arg("-ajuste", null);
            if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path)) return;
            Material[] loaded = Resources.FindObjectsOfTypeAll<Material>();
            foreach (string line in System.IO.File.ReadAllLines(path))
            {
                string[] parts = line.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 3) continue;
                float[] values = new float[parts.Length - 2];
                for (int i = 0; i < values.Length; i++) float.TryParse(parts[i + 2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out values[i]);
                if (parts[0] == "luz")
                {
                    foreach (MedusaSkin skin in Resources.FindObjectsOfTypeAll<MedusaSkin>())
                    {
                        if (parts[1] == "halo") skin.haloPower = values[0];
                        else skin.emberPower = values[0];
                    }
                    continue;
                }
                foreach (Material material in loaded)
                {
                    if (material.name != parts[0]) continue;
                    if (values.Length == 1) material.SetFloat(parts[1], values[0]);
                    else material.SetColor(parts[1], new Color(values[0], values[1], values.Length > 2 ? values[2] : 0f, values.Length > 3 ? values[3] : 1f));
                }
            }
        }

        static IEnumerator Ready(MedusaLume boss)
        {
            while (boss != null && boss.isIntro) yield return null;
        }

        static Lens From(Vector3 center, float angle, float distance, float height, float look, float fov)
        {
            Vector3 eye = center + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * distance;
            eye.y = Mathf.Max(BossWorld.TerrainHeight(eye) + 0.6f, Ground(center).y + height);
            return new Lens { eye = eye, focus = Ground(center) + Vector3.up * look, fov = fov };
        }

        static void Take(AutoPilot pilot, string name, Lens lens) => pilot.DroneShot(name, lens.eye, lens.focus, lens.fov, 900f);

        static IEnumerator Film(AutoPilot pilot, string name, float seconds, int count, System.Func<Lens> lens)
        {
            float start = Time.time;
            for (int i = 0; i < count; i++)
            {
                float at = start + seconds * i / Mathf.Max(1, count - 1);
                while (Time.time < at - 0.001f) yield return null;
                Take(pilot, $"{name}_{i:00}", lens());
            }
        }

        static IEnumerator Portrait(AutoPilot pilot, PlayerAgent player)
        {
            Stand(player, new Vector3(0f, 0f, -16f));
            MedusaLume boss = Spawn(pilot, Vector3.zero);
            if (boss == null) yield break;
            yield return Ready(boss);
            boss.StopAllCoroutines();
            boss.animState.Value = BossBase.animIdle;
            yield return new WaitForSeconds(3f);
            Vector3 center = boss.transform.position;
            Take(pilot, "a_frente", From(center, 180f, 27f, 5f, 8.2f, 42f));
            Take(pilot, "a_tres_quartos", From(center, 140f, 19f, 11f, 9f, 48f));
            Take(pilot, "a_lado", From(center, 90f, 24f, 7f, 8.4f, 44f));
            Take(pilot, "a_costas", From(center, 0f, 24f, 9f, 8.4f, 44f));
            Take(pilot, "a_jogador", From(center, 195f, 14f, 1.7f, 7.6f, 66f));
            Take(pilot, "a_baixo", From(center, 200f, 5f, 1.7f, 8.6f, 84f));
            Take(pilot, "a_cima", From(center, 150f, 18f, 23f, 7f, 48f));
            Take(pilot, "a_longe", From(center, 170f, 46f, 1.8f, 8f, 40f));
            Count(pilot, boss);
            yield return null;
        }

        static void Count(AutoPilot pilot, BossBase boss)
        {
            long triangles = 0;
            int parts = 0;
            foreach (MeshFilter filter in boss.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh == null) continue;
                parts++;
                triangles += filter.sharedMesh.GetIndexCount(0) / 3;
            }
            pilot.Note($"medusa: {parts} malhas, {triangles} triangulos");
        }

        static IEnumerator Arrival(AutoPilot pilot, PlayerAgent player)
        {
            Stand(player, new Vector3(0f, 0f, -22f));
            MedusaLume boss = Spawn(pilot, Vector3.zero);
            if (boss == null) yield break;
            Vector3 center = boss.transform.position;
            yield return Film(pilot, "b_chegada", 6.4f, 12, () => From(center, 152f, 33f, 2.2f, 13f, 64f));
        }

        static IEnumerator Swim(AutoPilot pilot, PlayerAgent player)
        {
            Stand(player, new Vector3(0f, 0f, -26f));
            MedusaLume boss = Spawn(pilot, new Vector3(0f, 0f, 14f));
            if (boss == null) yield break;
            yield return Ready(boss);
            boss.wantedMove = "nado";
            yield return new WaitForSeconds(1f);
            yield return Film(pilot, "c_nado", 4.4f, 16, () => From(boss.transform.position, 100f, 27f, 7f, 8f, 44f));
        }

        static IEnumerator Move(AutoPilot pilot, PlayerAgent player, string scene)
        {
            Stand(player, new Vector3(2f, 0f, -14f));
            MedusaLume boss = Spawn(pilot, Vector3.zero);
            if (boss == null) yield break;
            yield return Ready(boss);
            bool furious = scene.EndsWith("2");
            string move = scene.TrimEnd('2');
            if (furious || move == "tres_sinos")
            {
                boss.ServerSetHealth01(0.45f);
                yield return new WaitForSeconds(3.2f);
            }
            boss.wantedTide = move == "mare_ar" ? 1 : 0;
            if (move == "mare_ar") move = "mare";
            boss.wantedMove = move;
            float limit = Time.time + 9f;
            while (boss.currentMove != move && Time.time < limit) yield return null;
            Vector3 center = Ground(boss.transform.position);
            float seconds = move == "ciranda" ? 9.6f : move == "tres_sinos" ? 14.5f : move == "mare" ? 5.4f : 8f;
            int count = move == "tres_sinos" ? 20 : 16;
            float start = Time.time;
            if (move == "tres_sinos") center = Ground(boss.choir.Value.center);
            for (int i = 0; i < count; i++)
            {
                float at = start + seconds * i / (count - 1);
                while (Time.time < at - 0.001f)
                {
                    Watch(player, boss);
                    yield return null;
                }
                Take(pilot, $"d_{scene}_alto_{i:00}", From(center, 195f, 36f, 21f, 3f, 58f));
                Take(pilot, $"d_{scene}_olho_{i:00}", new Lens { eye = player.eyePosition, focus = Vector3.Lerp(boss.transform.position, center, 0.55f) + Vector3.up * 1.5f, fov = 78f });
                if (i % 4 == 2) pilot.Shot($"d_{scene}_tela_{i:00}");
            }
        }

        static void Watch(PlayerAgent player, MedusaLume boss)
        {
            Vector3 way = boss.transform.position + Vector3.down * 2f - player.eyePosition;
            player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg);
        }

        static IEnumerator Death(AutoPilot pilot, PlayerAgent player)
        {
            Stand(player, new Vector3(0f, 0f, -20f));
            MedusaLume boss = Spawn(pilot, Vector3.zero);
            if (boss == null) yield break;
            yield return Ready(boss);
            yield return new WaitForSeconds(1f);
            Vector3 center = boss.transform.position;
            boss.ServerKill();
            yield return Film(pilot, "e_morte", 7.9f, 16, () => From(center, 146f, 26f, 4f, 7f, 58f));
        }

        static IEnumerator Relic(AutoPilot pilot, PlayerAgent player)
        {
            Stand(player, new Vector3(0f, 0f, -10f));
            DebugCheats.Give(player, "reliquia_medusa_lume", 1);
            yield return new WaitForSeconds(0.5f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(1f);
            pilot.Note($"reliquia flutua={player.stats.Has(StatId.JellyFloat)}");
            player.ServerTeleport(Ground(player.transform.position) + Vector3.up * 14f, 0f);
            GameInput.SimulateHold(GameButton.Jump, true);
            float from = player.transform.position.y;
            float began = Time.time;
            yield return new WaitForSeconds(0.4f);
            for (int i = 0; i < 6; i++)
            {
                Vector3 spot = player.transform.position;
                Vector3 eye = spot + Quaternion.Euler(0f, 30f + i * 20f, 0f) * Vector3.forward * 4.2f + Vector3.up * 1.2f;
                pilot.DroneShot($"f_pluma_{i}", eye, spot + Vector3.up * 1.7f, 55f, 900f);
                yield return new WaitForSeconds(0.35f);
            }
            pilot.Note($"flutuando={player.motor.isFloating} velocidade={player.motor.velocity.y:0.00} caiu {from - player.transform.position.y:0.0} m em {Time.time - began:0.0} s");
            pilot.Shot("f_pluma_tela");
            GameInput.SimulateHold(GameButton.Jump, false);
            GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(1.6f);
            player.ServerTeleport(Ground(player.transform.position) + Vector3.up * 14f, 0f);
            GameInput.SimulateHold(GameButton.Jump, true);
            yield return new WaitForSeconds(1.1f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 spot = player.transform.position;
                pilot.DroneShot($"f_pluma_terceira_{i}", spot + Quaternion.Euler(0f, 20f + i * 80f, 0f) * Vector3.forward * 5f + Vector3.up * 1.4f, spot + Vector3.up * 1.6f, 50f, 900f);
                if (i == 1) pilot.Shot("f_pluma_costas");
                yield return new WaitForSeconds(0.3f);
            }
            GameInput.SimulateHold(GameButton.Jump, false);
            GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(1.5f);
            foreach (string blade in new[] { "machado", "faca", "espada_longa" }) yield return Blade(pilot, player, blade);
        }

        static IEnumerator Blade(AutoPilot pilot, PlayerAgent player, string id)
        {
            if (Game.items.Find(id) == null)
            {
                pilot.Note("sem a arma " + id);
                yield break;
            }
            player.inventory.ServerClear();
            DebugCheats.Give(player, id, 1);
            DebugCheats.Give(player, "reliquia_medusa_lume", 1);
            yield return new WaitForSeconds(0.4f);
            pilot.EquipAll(player);
            player.inventory.RequestSelectRpc(0);
            yield return new WaitForSeconds(1.2f);
            Vector3 spot = Ground(Game.pois.bossArena + new Vector3(0f, 0f, -11f));
            var group = new List<Enemy>();
            foreach (Vector3 offset in new[] { new Vector3(0f, 0f, 1.7f), new Vector3(4f, 0f, 4f), new Vector3(-4f, 0f, 5f) })
            {
                Enemy dummy = Game.enemies.ServerSpawn("gosma", Ground(spot + offset), 12f);
                if (dummy == null) continue;
                dummy.moveSpeed = 0f;
                group.Add(dummy);
            }
            int sparks = Game.projectiles.jellySparks;
            int leaps = Game.projectiles.jellyLeaps;
            for (int i = 0; i < 6; i++)
            {
                player.ServerTeleport(spot + Vector3.up * 1.9f, 0f);
                GameInput.SimulateHold(GameButton.Jump, true);
                float end = Time.time + 0.9f;
                while (Time.time < end)
                {
                    foreach (Enemy dummy in group) if (dummy != null && dummy.isAlive) dummy.Daze(1f);
                    if (group.Count > 0 && group[0] != null)
                    {
                        Vector3 way = group[0].center - player.eyePosition;
                        player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg);
                    }
                    GameInput.simulatedFireFrame = Time.frameCount;
                    if (i == 2 && end - Time.time < 0.45f && pilot.Once("blade" + id)) pilot.Shot("g_golpe_" + id);
                    yield return null;
                }
            }
            GameInput.SimulateHold(GameButton.Jump, false);
            sparks = Game.projectiles.jellySparks - sparks;
            pilot.Note($"{(sparks > 0 ? "OK    " : "FALHA ")}{id} no ar soltou {sparks} faiscas e {Game.projectiles.jellyLeaps - leaps} saltos");
            foreach (Enemy dummy in group) if (dummy != null && dummy.IsSpawned) dummy.ServerVanish();
        }
    }
}
