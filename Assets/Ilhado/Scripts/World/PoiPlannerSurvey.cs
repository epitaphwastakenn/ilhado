using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class PoiPlanner
    {
        public static List<string> surveys;

        static readonly float[] surveyRadii = { 48f, 64f, 80f, 96f, 112f, 128f, 150f };

        void Survey(string label, bool crowded)
        {
            if (surveys == null) return;
            foreach (float radius in surveyRadii)
            {
                var ground = new List<Vector4>();
                var coast = new List<Vector4>();
                var entrance = new[] { new AbismoSet.Spot { position = new Vector3(0f, 0f, radius - 6f), size = new Vector3(6f, 0f, 0f) } };
                var shore = new AbismoSet.Spot { position = new Vector3(0f, -2.2f, 0f), yaw = 180f, size = new Vector3(radius * 0.55f, 6f, radius * 1.3f) };
                float limit = islandRadius * 0.97f;
                for (float z = -limit; z <= limit; z += 10f)
                {
                    for (float x = -limit; x <= limit; x += 10f)
                    {
                        var point = new Vector2(x, z);
                        if (point.magnitude > limit || crowded && !Free(point, radius)) continue;
                        TerrainShape shape = terrain.shape;
                        bool dryLand = shape == null || shape.pondCount == 0 || !shape.InPond(x, z, radius + 6f);
                        if (dryLand && EvaluateGround(false, radius, point, 0f, 1, out Probe flat)) ground.Add(new Vector4(x, z, flat.score, flat.relief));
                        if (EvaluateHarbour(shore, entrance, radius, point, 0f, 1, out Probe wharf)) coast.Add(new Vector4(x, z, wharf.score, Mathf.Atan2(wharf.water.x, wharf.water.y) * Mathf.Rad2Deg));
                    }
                }
                surveys.Add($"{label} semente={settings.seed} raio={radius:0} terra={Pack(ground, radius, "relevo")} costa={Pack(coast, radius, "rumo")}");
            }
        }

        bool Free(Vector2 point, float radius)
        {
            for (int i = 0; i < sites.Count; i++) if (Vector2.Distance(sites[i].center, point) < sites[i].info.radius + radius + 12f) return false;
            return true;
        }

        static string Pack(List<Vector4> spots, float radius, string word)
        {
            spots.Sort((a, b) => a.z.CompareTo(b.z));
            var kept = new List<Vector4>();
            for (int i = 0; i < spots.Count; i++) if (!kept.Exists(one => new Vector2(one.x - spots[i].x, one.y - spots[i].y).magnitude < radius * 2f + 12f)) kept.Add(spots[i]);
            var text = new StringBuilder($"{kept.Count}");
            for (int i = 0; i < Mathf.Min(3, kept.Count); i++) text.Append($"({kept[i].x:0},{kept[i].y:0} {word} {kept[i].w:0.0})");
            return text.ToString();
        }
    }
}
