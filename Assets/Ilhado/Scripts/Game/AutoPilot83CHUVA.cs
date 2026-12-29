using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot83CHUVA
    {
        const float step = 1.5f;

        internal static void Register() => AutoPilot.RegisterMode("chuvaDentro", (pilot, player, t) => { if (t > 2f && pilot.Once("chuvaDentro")) pilot.StartCoroutine(Walk(pilot, player)); });

        static IEnumerator Walk(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            WeatherSystem.instance.ServerBegin(WeatherKind.Rain, 1f, 900f, 35f);
            int failed = 0;
            var stands = new List<AbismoStand>(AbismoPlaces.stands);
            foreach (AbismoStand stand in stands)
            {
                GameObject prefab = AbismoLibrary.PieceFor(stand.id);
                AbismoSet set = prefab != null ? prefab.GetComponent<AbismoSet>() : null;
                if (set == null || set.areas.Length == 0) continue;
                Quaternion turn = Quaternion.Euler(0f, stand.yaw, 0f);
                player.ServerTeleport(stand.position + turn * set.areas[0].position + Vector3.up * 0.2f, 0f);
                yield return new WaitForSeconds(4f);
                RenderTexture source = Shader.GetGlobalTexture("_WxRoof") as RenderTexture;
                Vector4 area = Shader.GetGlobalVector("_WxRoofArea");
                if (source == null || area.w < 0.5f)
                {
                    pilot.Note($"FALHA {stand.id} sem mapa de tetos");
                    failed++;
                    continue;
                }
                var copy = new Texture2D(source.width, source.height, TextureFormat.RFloat, false, true);
                RenderTexture held = RenderTexture.active;
                RenderTexture.active = source;
                copy.ReadPixels(new Rect(0f, 0f, source.width, source.height), 0, 0);
                copy.Apply();
                RenderTexture.active = held;
                int seen = 0;
                int wet = 0;
                foreach (AbismoSet.Area room in set.areas)
                {
                    Quaternion facing = turn * Quaternion.Euler(0f, room.yaw, 0f);
                    for (float x = -room.size.x * 0.5f + 0.4f; x <= room.size.x * 0.5f - 0.4f; x += step)
                    {
                        for (float z = -room.size.z * 0.5f + 0.4f; z <= room.size.z * 0.5f - 0.4f; z += step)
                        {
                            Vector3 point = stand.position + turn * room.position + facing * new Vector3(x, 0f, z);
                            float u = (point.x - area.x) * area.z;
                            float v = (point.z - area.y) * area.z;
                            if (u < 0.01f || v < 0.01f || u > 0.99f || v > 0.99f) continue;
                            seen++;
                            int column = Mathf.FloorToInt(u * source.width);
                            int row = Mathf.FloorToInt(v * source.height);
                            float roof = copy.GetPixel(column, row).r;
                            float other = copy.GetPixel(column, source.height - 1 - row).r;
                            if (roof > point.y + 1.9f) continue;
                            wet++;
                            if (wet <= 6) pilot.Note($"MOLHA {stand.id} {room.name} {point}: teto {roof:0.0}, espelhado {other:0.0}");
                        }
                    }
                }
                Object.Destroy(copy);
                if (wet > 0) failed++;
                pilot.Note($"{(wet > 0 ? "FALHA" : "OK")} {stand.id}: {wet} de {seen} pontos internos com chuva, desenhos {WeatherSystem.instance.look.roofs.drawCount}");
            }
            pilot.Note($"FIM chuvaDentro falhas {failed} em {stands.Count} lugares");
            pilot.Leave();
        }
    }
}
