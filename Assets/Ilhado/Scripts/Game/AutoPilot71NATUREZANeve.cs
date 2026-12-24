using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71NATUREZA
    {
        static readonly string[] trunkNames = { "Tronco Caido", "Tronco Caido Nevado", "Tronco Seco", "Toco", "Toco Nevado", "Ipe Rosa", "Ipe Amarelo", "Arvore", "Arvore Alta", "Arvore Antiga", "Sumauma", "Palmeira", "Betula", "Betula Dourada", "Pinheiro Morto", "Arvore Seca Nevada", "Pinheiro Alto", "Pinheiro Antigo Nevado", "Arvore Seca", "Arvore Seca Grande", "Arvore de Josue", "Acacia", "Cacto", "Pedra", "Rochedo", "Pedra da Tundra", "Rochedo Nevado", "Rocha com Metal", "Rocha com Metal da Tundra", "Arbusto Nevado de Frutinhas", "Arbusto de Frutinhas" };

        static IEnumerator Trunks(AutoPilot pilot, PlayerAgent player, TerrainGenerator terrain)
        {
            Noon();
            bool first = true;
            for (int n = 0; n < trunkNames.Length; n++)
            {
                Transform chosen = null;
                float best = float.MaxValue;
                for (int i = 0; i < terrain.propsRoot.childCount; i++)
                {
                    Transform prop = terrain.propsRoot.GetChild(i);
                    if (prop.name != trunkNames[n]) continue;
                    float slope = 1f - terrain.GetNormal(prop.position.x, prop.position.z).y;
                    float score = Mathf.Abs(slope - 0.03f) * 4000f + prop.position.magnitude;
                    if (score >= best) continue;
                    best = score;
                    chosen = prop;
                }
                if (chosen == null) continue;
                bool tree = trunkNames[n].StartsWith("Ar") && !trunkNames[n].StartsWith("Arbusto") || trunkNames[n].StartsWith("Pinheiro") || trunkNames[n].StartsWith("Ipe") || trunkNames[n].StartsWith("Bet") || trunkNames[n].StartsWith("Pal") || trunkNames[n] == "Sumauma" || trunkNames[n] == "Acacia" || trunkNames[n] == "Cacto";
                float away = trunkNames[n] == "Sumauma" || trunkNames[n] == "Arvore Antiga" ? 6f : trunkNames[n].StartsWith("Rochedo") ? 7f : tree ? 3.2f : 3f;
                Vector3 sun = RenderSettings.sun != null ? -RenderSettings.sun.transform.forward : Vector3.forward;
                Vector3 way = Quaternion.Euler(0f, 40f, 0f) * new Vector3(sun.x, 0f, sun.z).normalized;
                Vector3 eye = chosen.position + way * away;
                eye.y = terrain.GetHeight(eye.x, eye.z) + 1.65f;
                player.ServerTeleport(eye + way * 3f + Vector3.up * 0.3f, 0f);
                yield return new WaitForSeconds(first ? 3f : 0.9f);
                first = false;
                pilot.DroneShot($"t{n:00}_{trunkNames[n].Replace(' ', '_')}", eye, chosen.position + Vector3.up * (tree ? 1.3f : 0.3f), 60f, 900f);
            }
        }

        static IEnumerator Walk(AutoPilot pilot, PlayerAgent player, TerrainGenerator terrain)
        {
            Noon();
            var random = new System.Random(5);
            int taken = 0;
            for (int attempt = 0; attempt < 6000 && taken < 9; attempt++)
            {
                float x = ((float)random.NextDouble() - 0.5f) * terrain.islandRadius * 1.6f;
                float z = ((float)random.NextDouble() - 0.5f) * terrain.islandRadius * 1.6f;
                float steep = Mathf.Acos(terrain.GetNormal(x, z).y) * Mathf.Rad2Deg;
                float woods = terrain.ForestAt(x, z);
                if (!terrain.IsLand(x, z) || steep < 13f || steep > 27f || Game.pois.IsInsidePoi(new Vector3(x, 0f, z), 12f) || terrain.IsCaveFootprint(x, z)) continue;
                if (taken % 3 == 0 ? woods < 0.5f : woods > 0.45f) continue;
                Vector3 uphill = -Downhill(terrain, new Vector3(x, 0f, z));
                Vector3 look = Quaternion.Euler(0f, taken % 2 == 0 ? 55f : -50f, 0f) * uphill;
                var eye = new Vector3(x, terrain.GetHeight(x, z) + 1.65f, z);
                player.ServerTeleport(eye - look * 3f + Vector3.up * 0.3f, 0f);
                yield return new WaitForSeconds(taken == 0 ? 3f : 1f);
                Vector3 far = eye + look * 9f;
                far.y = terrain.GetHeight(far.x, far.z) + 0.5f;
                pilot.DroneShot($"p{taken:00}", eye, far, 62f, 900f);
                taken++;
            }
        }

        static void Clearing(TerrainGenerator terrain, out Vector3 field, out float yaw)
        {
            field = Vector3.zero;
            yaw = 0f;
            var near = new List<Obstacle>();
            float best = float.MinValue;
            var random = new System.Random(3);
            for (int attempt = 0; attempt < 4000; attempt++)
            {
                float x = ((float)random.NextDouble() - 0.5f) * terrain.islandRadius * 1.4f;
                float z = ((float)random.NextDouble() - 0.5f) * terrain.islandRadius * 1.4f;
                if (!terrain.IsLand(x, z) || terrain.GetNormal(x, z).y < 0.985f || terrain.ForestAt(x, z) > 0.12f || terrain.IsCaveFootprint(x, z) || Game.pois.IsInsidePoi(new Vector3(x, 0f, z), 25f)) continue;
                terrain.QueryObstacles(new Vector3(x, 0f, z), 12f, near);
                float score = -near.Count - terrain.ForestAt(x, z) * 10f;
                if (score <= best) continue;
                best = score;
                field = new Vector3(x, terrain.GetHeight(x, z), z);
            }
        }

        internal static IEnumerator Snow(AutoPilot pilot, PlayerAgent player, TerrainGenerator terrain)
        {
            Noon();
            if (player.cameraRig != null && !player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            Clearing(terrain, out Vector3 field, out float yaw);
            player.ServerTeleport(field + Vector3.up * 0.3f, yaw);
            yield return new WaitForSeconds(2f);
            WeatherKind kind = terrain.biome == Biome.Desert ? WeatherKind.Sandstorm : WeatherKind.Snow;
            AutoPilot6CLIMA.Force(kind, 118f);
            Vector3 ahead = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            Vector3 side = new Vector3(ahead.z, 0f, -ahead.x);
            Vector3 spot = field + ahead * 6f + side * 4f;
            spot.y = terrain.GetHeight(spot.x, spot.z) + 0.6f;
            Vehicle prefab = VehicleSystem.instance.PrefabOf("carro");
            if (prefab != null) VehicleSystem.instance.Spawn("carro", spot, Quaternion.Euler(0f, yaw + 60f, 0f), prefab.paints.Length > 0 ? prefab.paints[0] : default);
            string[] beasts = terrain.map.campEnemies;
            for (int i = 0; i < beasts.Length; i++)
            {
                Vector3 place = field + ahead * (3.4f + i) - side * (1.8f + i * 1.6f);
                place.y = terrain.GetHeight(place.x, place.z) + 0.2f;
                Game.enemies.ServerSpawn(beasts[i], place, 1f);
            }
            yield return new WaitForSeconds(0.4f);
            AutoPilot5ST.FreezeEnemies();
            yield return new WaitForSeconds(2f);
            foreach (string stance in new[] { "pe", "deitado" })
            {
                if (stance == "deitado") GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(1.6f);
                pilot.Note($"natureza neve: {stance}, deitado {player.motor.isProne}, cobertura {Shader.GetGlobalVector("_WxWet")}, máscara {WeatherLook.dusting}");
                Vector3 body = player.transform.position;
                pilot.DroneShot("s_" + stance + "_perto", body - ahead * 1.6f + side * 1.5f + Vector3.up * 1.1f, body - ahead * 0.2f + Vector3.up * 0.3f, 60f, 900f);
                pilot.DroneShot("s_" + stance + "_longe", body - ahead * 4.5f + Vector3.up * 2.2f, body + ahead * 3f, 62f, 900f);
                pilot.Shot("s_" + stance + "_olhos");
                yield return new WaitForSeconds(0.5f);
            }
        }
    }
}
