using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6BASE
    {
        static readonly RaycastHit[] leakHits = new RaycastHit[32];

        static bool Build(string id, Vector3 position, Quaternion rotation, out string reason)
        {
            player.motor.Teleport(position + rotation * new Vector3(0f, 0.2f, -2.6f), rotation.eulerAngles.y);
            Physics.SyncTransforms();
            foreach (string material in new[] { "madeira", "pedra", "metal" })
            {
                if (Count(material) < 60) Supply(material, 200);
            }
            return Game.building.ServerBuild(Piece(id), position, rotation, player, out reason);
        }

        static IEnumerator Caves()
        {
            AutoPilot5ST.FreezeEnemies();
            foreach (string id in new[] { "camiseta", "calca_cargo", "mochila_militar" }) player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), 1));
            yield return Wait(0.8f);
            pilot.EquipAll(player);
            yield return Wait(1f);
            IReadOnlyList<CaveLayout> caves = Game.terrain.caves;
            pilot.Note($"{caves.Count} cavernas no mapa {pilot.mapNumber}, geração {pilot.worldGeneration}");
            int mouths = 0;
            var depths = new[] { 3.5f, 0.6f, -1.6f };
            var closed = new int[depths.Length];
            for (int c = 0; c < caves.Count; c++)
            {
                for (int m = 0; m < caves[c].mouths.Count; m++)
                {
                    mouths++;
                    CaveMouth mouth = caves[c].mouths[m];
                    var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
                    Quaternion facing = Quaternion.LookRotation(outward, Vector3.up);
                    for (int d = 0; d < depths.Length; d++)
                    {
                        ClearAll();
                        yield return Wait(0.25f);
                        Vector3 middle = mouth.position - outward * depths[d];
                        middle.y = Game.terrain.GetHeight(middle.x, middle.z);
                        player.ServerTeleport(middle + outward * 3f + Vector3.up * 0.3f, facing.eulerAngles.y + 180f);
                        yield return Wait(0.35f);
                        float before = Leak(middle, facing, mouth, out _);
                        var refusals = new List<string>();
                        int built = Lock(middle, facing, mouth, refusals);
                        yield return Wait(0.7f);
                        float after = Leak(middle, facing, mouth, out Vector3 hole);
                        bool ok = after <= 0.001f;
                        if (ok) closed[d]++;
                        pilot.Note($"{(ok ? "OK   " : "ABERTA")} caverna {c} boca {m} a {depths[d]:0.0} m: meia largura {mouth.halfWidth:0.0}, altura {mouth.height:0.0}, peças {built}, vão antes {before * 100f:0}%, depois {after * 100f:0}%{(ok ? string.Empty : " furo em " + (Quaternion.Inverse(facing) * (hole - middle)).ToString("0.0"))} {string.Join("; ", refusals.Distinct().Take(4))}");
                        if (m > 0) continue;
                        Vector3 eye = mouth.position + outward * 9f;
                        eye.y = Mathf.Max(Game.terrain.SurfaceHeight(eye.x, eye.z), middle.y) + 2.2f;
                        pilot.DroneShot("caverna_" + c + "_" + d + "_fora", eye, middle + Vector3.up * 1.8f, 62f, 400f);
                        if (d == 0) pilot.DroneShot("caverna_" + c + "_dentro", middle - outward * 6f + Vector3.up * 1.8f, middle + Vector3.up * 1.6f, 70f, 400f);
                    }
                }
            }
            for (int d = 0; d < depths.Length; d++) Check($"bocas trancadas com peças comuns, obra a {depths[d]:0.0} m para dentro", closed[d] == mouths, closed[d] + " de " + mouths);
            yield return Crystals();
        }

        static int Lock(Vector3 middle, Quaternion facing, CaveMouth mouth, List<string> refusals)
        {
            int built = 0;
            Vector3 right = facing * Vector3.right;
            var row = new List<Vector3>();
            var aim = new Ray(middle + Vector3.up * 1.6f, Vector3.down);
            if (!Game.building.TrySnap(Piece("fundacao_pedra"), aim, facing.eulerAngles.y, out Vector3 center, out Quaternion rotation))
            {
                refusals.Add("sem encaixe no centro");
                return 0;
            }
            int side = Mathf.CeilToInt((mouth.halfWidth + 1.5f) / cell);
            for (int i = 0; i <= side * 2; i++)
            {
                int column = i == 0 ? 0 : i % 2 == 1 ? (i + 1) / 2 : -i / 2;
                Vector3 slot = center + right * (column * cell);
                if (Build("fundacao_pedra", slot, rotation, out string reason))
                {
                    built++;
                    row.Add(slot);
                }
                else refusals.Add($"fundação {column}: {reason}");
            }
            int storeys = Mathf.CeilToInt((mouth.height + 1.5f) / storey);
            foreach (Vector3 slot in row)
            {
                for (int level = 0; level < storeys; level++)
                {
                    string id = level == 0 && slot == center ? "batente_pedra" : "parede_pedra";
                    Vector3 place = slot + rotation * new Vector3(0f, level * storey, half);
                    if (Build(id, place, rotation, out string reason)) built++;
                    else refusals.Add($"{id} andar {level}: {reason}");
                    if (id != "batente_pedra") continue;
                    if (Build("porta_metal", place, rotation, out reason)) built++;
                    else refusals.Add("porta: " + reason);
                }
            }
            return built;
        }

        static float Leak(Vector3 middle, Quaternion facing, CaveMouth mouth, out Vector3 hole)
        {
            hole = Vector3.zero;
            Physics.SyncTransforms();
            Vector3 outward = facing * Vector3.forward;
            Vector3 right = facing * Vector3.right;
            int open = 0;
            int total = 0;
            for (float x = -mouth.halfWidth - 2f; x <= mouth.halfWidth + 2f; x += 0.35f)
            {
                for (float y = 0.35f; y <= mouth.height + 1f; y += 0.35f)
                {
                    Vector3 start = middle + right * x + Vector3.up * y - outward * 2.2f;
                    if (!Game.terrain.IsInsideCave(start) || start.y < Game.terrain.GetHeight(start.x, start.z) + 0.3f) continue;
                    total++;
                    int count = Physics.SphereCastNonAlloc(start, 0.24f, outward, leakHits, 5.4f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
                    if (count > 0) continue;
                    open++;
                    hole = start + outward * 2.2f;
                }
            }
            return total > 0 ? open / (float)total : 0f;
        }

        static IEnumerator Crystals()
        {
            ClearAll();
            yield return Wait(0.3f);
            int tried = 0;
            int placed = 0;
            int boxes = 0;
            var reasons = new Dictionary<string, int>();
            foreach (CaveLayout cave in Game.terrain.caves)
            {
                foreach (CaveChamber chamber in cave.chambers)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        Vector3 offset = Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward * (Mathf.Min(chamber.radiusX, chamber.radiusZ) * (0.35f + 0.1f * i));
                        Vector3 spot = Ground(chamber.center + offset);
                        if (!Game.terrain.IsInsideCave(spot + Vector3.up)) continue;
                        tried++;
                        player.motor.Teleport(spot + new Vector3(0f, 0.3f, -3f), 0f);
                        Physics.SyncTransforms();
                        string reason = "sem encaixe";
                        bool ok = Game.building.TrySnap(Piece("fundacao_pedra"), new Ray(spot + Vector3.up * 1.5f, Vector3.down), i * 25f, out Vector3 position, out Quaternion rotation) && Game.building.ValidatePlacement(Piece("fundacao_pedra"), position, rotation, player, false, out reason);
                        if (ok) placed++;
                        else reasons[reason] = reasons.TryGetValue(reason, out int seen) ? seen + 1 : 1;
                        if (Game.building.ValidatePlacement(Piece("caixa_madeira"), spot, Quaternion.identity, player, false, out _)) boxes++;
                    }
                }
            }
            Check("fundações dentro das câmaras", placed >= tried * 0.9f, $"{placed}/{tried}, caixas {boxes}/{tried} {string.Join(" ", reasons.Select(pair => pair.Key + "=" + pair.Value))}");
        }
    }
}
