using UnityEngine;

namespace Ilhado
{
    public sealed partial class PoiPlanner
    {
        const int smallTries = 2600;
        const float smallRing = 9f;
        const float steepEdge = 0.42f;
        const float softBlend = 14f;

        float edgeSlope;
        bool reseating;

        void SeatSmall()
        {
            for (int i = 0; i < sites.Count; i++)
            {
                PoiSite site = sites[i];
                if (site.info.radius > 32f || site.cavern.Length > 0 && site.cavern != "geodo" && site.cavern != "bosque") continue;
                if (Seated(site.info.radius, site.center, 0, out _, out _))
                {
                    if (edgeSlope > steepEdge) site.blend = softBlend;
                    continue;
                }
                sites.RemoveAt(i);
                reseating = true;
                bool settled = Reseat(site);
                reseating = false;
                if (!settled)
                {
                    warnings.Add("Sem chão bom para " + (site.layout.Length > 0 ? site.layout : site.info.name));
                    i--;
                    continue;
                }
                sites.Insert(i, site);
            }
            for (int i = 0; i < sites.Count; i++) sites[i].info.index = i;
        }

        bool Reseat(PoiSite site)
        {
            var random = new System.Random(WorldNoise.Combine(site.seed, 40961));
            Vector2 before = site.center;
            float radius = site.info.radius;
            Vector2 center = before;
            float level = 0f;
            float best = float.MaxValue;
            for (int pass = 0; pass < 4 && best == float.MaxValue; pass++)
            {
                float reach = pass == 0 ? 60f : pass == 1 ? 140f : 1200f;
                for (int attempt = 0; attempt < smallTries; attempt++)
                {
                    float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                    float distance = Mathf.Sqrt((float)random.NextDouble()) * Mathf.Min(reach, islandRadius * 1.8f);
                    var point = before + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
                    if (point.magnitude > islandRadius || !Seated(radius, point, Mathf.Max(0, pass - 1), out float cost, out float height) || !Spaced(site.info.kind, radius, point, 0.8f, 2)) continue;
                    cost += distance * 0.05f;
                    if (cost >= best) continue;
                    best = cost;
                    center = point;
                    level = height;
                }
            }
            if (best == float.MaxValue) return false;
            site.yaw += Mathf.DeltaAngle(Mathf.Atan2(-before.x, -before.y) * Mathf.Rad2Deg, Mathf.Atan2(-center.x, -center.y) * Mathf.Rad2Deg);
            site.level = level;
            site.blend = softBlend;
            site.info.position = new Vector3(center.x, level, center.y);
            return true;
        }

        bool Seated(float radius, Vector2 center, int pass, out float cost, out float level)
        {
            cost = 0f;
            level = 0f;
            float spare = 1f + pass * 0.25f;
            TerrainShape shape = terrain.shape;
            if (center.magnitude + radius > islandRadius - 26f || shape.NearStream(center.x, center.y, radius + 9f) || shape.InPond(center.x, center.y, radius + 8f) || shape.InChasm(center.x, center.y, radius + 12f) || shape.NadirAt(center.x, center.y) > 0.4f) return false;
            if (settings.lots != null && (settings.lots.Meets(center, radius + 2f) || settings.lots.Undermined(center, radius + (reseating ? 24f : 12f)))) return false;
            float low = float.MaxValue;
            float high = float.MinValue;
            float sum = 0f;
            int count = 0;
            for (int ring = 0; ring < 5; ring++)
            {
                int samples = ring == 0 ? 1 : 8 + ring * 4;
                for (int k = 0; k < samples; k++)
                {
                    float angle = (k + ring * 0.4f) * Mathf.PI * 2f / samples;
                    float height = terrain.GetHeight(center.x + Mathf.Cos(angle) * radius * ring * 0.25f, center.y + Mathf.Sin(angle) * radius * ring * 0.25f);
                    low = Mathf.Min(low, height);
                    high = Mathf.Max(high, height);
                    sum += height;
                    count++;
                }
                if (high - low > 4.2f * spare) return false;
            }
            level = sum / count;
            if (low < sea + 1.4f) return false;
            float worst = 0f;
            for (int k = 0; k < 24; k++)
            {
                float angle = k * Mathf.PI / 12f;
                float x = Mathf.Cos(angle);
                float z = Mathf.Sin(angle);
                float before = level;
                for (float reach = radius + 3f; reach <= radius + smallRing + 0.1f; reach += 3f)
                {
                    float height = terrain.GetHeight(center.x + x * reach, center.y + z * reach);
                    if (height < sea + 0.7f) return false;
                    float slope = Mathf.Abs(height - before) / (reach > radius + 3.1f ? 3f : 6f);
                    worst = Mathf.Max(worst, slope);
                    if (slope > 0.95f * spare) return false;
                    before = height;
                }
            }
            edgeSlope = worst;
            cost = (high - low) * 1.6f + worst * 6f;
            return true;
        }
    }
}
