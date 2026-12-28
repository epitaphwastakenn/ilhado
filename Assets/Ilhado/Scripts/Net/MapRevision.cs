using UnityEngine;

namespace Ilhado
{
    public static class MapRevision
    {
        public const int current = 2;
        const int caveGeneration = 4;
        const float bodyRadius = 0.34f;
        const float bodyHeight = 1.8f;

        public static bool IsStale(WorldSave save)
        {
            if (save == null || save.mapRevision >= current || save.worldGeneration != caveGeneration) return false;
            return Game.terrain != null && Game.terrain.isGenerated && Game.terrain.biome == Biome.Cavern;
        }

        public static void Adapt(WorldSave save)
        {
            if (!IsStale(save)) return;
            Physics.SyncTransforms();
            bool rebuilt = save.mapRevision < 1;
            save.doors.Clear();
            save.doorCount = 0;
            if (rebuilt)
            {
                save.crates.Clear();
                save.secretState = string.Empty;
                save.altarState = string.Empty;
            }
            else if (!string.IsNullOrEmpty(save.secretState)) save.secretState = save.secretState.Replace("\"laid\":true", "\"laid\":false");
            int moved = 0;
            for (int i = 0; i < save.players.Count; i++)
            {
                if (Settle(ref save.players[i].position, bodyRadius, bodyHeight, 2.5f)) moved++;
            }
            for (int i = 0; i < save.bags.Count; i++)
            {
                if (Settle(ref save.bags[i].position, 0.4f, 0.9f, 1.2f)) moved++;
            }
            for (int i = 0; i < save.vehicles.Count; i++)
            {
                VehicleSave vehicle = save.vehicles[i];
                if (vehicle.destroyed) continue;
                bool wide = vehicle.kind == "helicoptero" || vehicle.kind == "jato";
                Vector3 before = vehicle.position;
                if (!Settle(ref vehicle.position, wide ? 4.2f : 2.4f, wide ? 9f : 5f, 1.6f)) continue;
                moved++;
                Vector3 normal = Game.terrain.GetNormal(vehicle.position.x, vehicle.position.z);
                Vector3 ahead = Vector3.ProjectOnPlane(vehicle.rotation * Vector3.forward, normal);
                vehicle.rotation = Quaternion.LookRotation(ahead.sqrMagnitude > 0.01f ? ahead : Vector3.ProjectOnPlane(Vector3.forward, normal), normal);
                vehicle.position += Vector3.up * 0.15f;
                Debug.Log($"[Save] {vehicle.kind} saiu de {before} para {vehicle.position}.");
            }
            save.mapRevision = current;
            save.refitted = true;
            Debug.Log($"[Save] {(rebuilt ? "Abismo refeito: portas, caixas, cofres e altares recomeçam" : "Abismo retocado: só as portas recomeçam")}; {moved} coisas foram para chão livre.");
        }

        public static bool Settle(ref Vector3 position, float radius, float height, float fall)
        {
            if (float.IsNaN(position.x) || float.IsNaN(position.y) || float.IsNaN(position.z)) return false;
            if (Stands(position, radius, height, fall)) return false;
            TerrainGenerator terrain = Game.terrain;
            Vector3 wanted = terrain.ClampToBounds(position);
            float level = Mathf.Clamp(wanted.y, terrain.GetHeight(wanted.x, wanted.z) - 3f, terrain.GetHeight(wanted.x, wanted.z) + 60f);
            float best = float.MaxValue;
            Vector3 found = position;
            for (int i = 0; i < 600; i++)
            {
                float angle = i * 2.39996f;
                float reach = i == 0 ? 0f : Mathf.Sqrt(i) * 1.6f + radius * 0.5f;
                if (reach > best) break;
                float x = wanted.x + Mathf.Cos(angle) * reach;
                float z = wanted.z + Mathf.Sin(angle) * reach;
                if (x * x + z * z > 560f * 560f || terrain.IsCaveFootprint(x, z)) continue;
                float ground = terrain.GetHeight(x, z);
                if (ground < terrain.WaterLevelAt(x, z) + 0.3f || terrain.GetNormal(x, z).y < (radius > 1f ? 0.95f : 0.85f)) continue;
                if (!Physics.Raycast(new Vector3(x, ground + 45f, z), Vector3.down, out RaycastHit hit, 46f, Layers.groundMask, QueryTriggerInteraction.Ignore) || hit.point.y > ground + 0.4f) continue;
                var spot = new Vector3(x, hit.point.y + 0.05f, z);
                if (!Clear(spot, radius, height)) continue;
                float cost = reach + Mathf.Abs(spot.y - level) * 0.6f;
                if (cost >= best) continue;
                best = cost;
                found = spot;
            }
            if (best == float.MaxValue) return false;
            position = found;
            return true;
        }

        static bool Clear(Vector3 foot, float radius, float height)
        {
            if (radius > 1f) return !Physics.CheckBox(foot + Vector3.up * (0.9f + height * 0.5f), new Vector3(radius, height * 0.5f, radius), Quaternion.identity, Layers.groundMask, QueryTriggerInteraction.Ignore);
            return !Physics.CheckCapsule(foot + Vector3.up * (radius + 0.12f), foot + Vector3.up * Mathf.Max(radius + 0.13f, height - radius), radius, Layers.groundMask, QueryTriggerInteraction.Ignore);
        }

        static bool Stands(Vector3 position, float radius, float height, float fall)
        {
            TerrainGenerator terrain = Game.terrain;
            if (position.y < terrain.GetHeight(position.x, position.z) - 0.3f && !terrain.IsCaveFootprint(position.x, position.z)) return false;
            bool water = position.y < terrain.WaterLevelAt(position.x, position.z) + 0.2f;
            if (!Clear(position + Vector3.up * 0.05f, radius, height)) return false;
            if (!water && !Physics.Raycast(position + Vector3.up * 0.4f, Vector3.down, fall + 0.4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return false;
            return !Buried(position + Vector3.up * 0.6f);
        }

        static bool Buried(Vector3 point)
        {
            bool backs = Physics.queriesHitBackfaces;
            Physics.queriesHitBackfaces = true;
            bool hit = Physics.Raycast(point, Vector3.up, out RaycastHit over, 300f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            Physics.queriesHitBackfaces = backs;
            return hit && over.collider.name.StartsWith("Falésia") && over.normal.y > 0f;
        }
    }
}
