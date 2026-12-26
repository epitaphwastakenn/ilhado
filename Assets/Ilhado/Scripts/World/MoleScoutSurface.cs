using UnityEngine;

namespace Ilhado
{
    public static partial class MoleScout
    {
        const float surfaceRock = 9f;
        const float surfaceStep = 1f;
        const float surfaceSlope = 0.75f;

        static readonly float[] surfaceRuns = { 11.5f, 9f };
        static readonly RaycastHit[] ahead = new RaycastHit[16];

        public static bool Surface(Vector3 floor, Vector3 caller, out MoleRoute best)
        {
            best = default;
            best.score = float.MinValue;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || floor.y < terrain.seaLevel + 0.2f) return false;
            var target = new Vector2(floor.x, floor.z);
            Vector2 away = target - new Vector2(caller.x, caller.z);
            away = away.sqrMagnitude > 1f ? away.normalized : Vector2.zero;
            for (int r = 0; r < surfaceRuns.Length; r++)
            {
                float run = surfaceRuns[r];
                for (int h = 0; h < headings; h++)
                {
                    Vector2 enter = Heading(h * 360f / headings);
                    float rough = Rough(terrain, target - enter * (run + 2f), enter, run + 3f);
                    if (rough > surfaceSlope) continue;
                    float score = Vector2.Dot(enter, -away) * 1.2f - rough * 3f - r;
                    if (score <= best.score || !Free(terrain, target - enter * run, enter, run)) continue;
                    best = new MoleRoute { breach = target - enter * run, bend = target - enter * (run * 0.5f), target = target, run = run, solid = -surfaceRock, incidence = 1f, room = 4f, wide = 4.8f, score = score };
                }
                if (best.score > float.MinValue) return true;
            }
            return false;
        }

        static float Rough(TerrainGenerator terrain, Vector2 from, Vector2 way, float length)
        {
            float worst = 0f;
            float last = terrain.GetHeight(from.x, from.y);
            for (float along = surfaceStep; along <= length; along += surfaceStep)
            {
                Vector2 spot = from + way * along;
                float now = terrain.GetHeight(spot.x, spot.y);
                if (now < terrain.seaLevel + 0.2f || terrain.IsCaveFootprint(spot.x, spot.y)) return float.MaxValue;
                worst = Mathf.Max(worst, Mathf.Abs(now - last) / surfaceStep);
                last = now;
            }
            return worst;
        }

        static bool Free(TerrainGenerator terrain, Vector2 from, Vector2 way, float length)
        {
            var start = new Vector3(from.x, terrain.GetHeight(from.x, from.y) + 2.3f, from.y);
            Vector2 last = from + way * length;
            var end = new Vector3(last.x, terrain.GetHeight(last.x, last.y) + 2.3f, last.y);
            Vector3 path = end - start;
            int count = Physics.SphereCastNonAlloc(start, 1.1f, path.normalized, ahead, path.magnitude, Layers.worldMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++) if (ahead[i].collider.GetComponentInParent<ResourceNode>() == null) return false;
            return true;
        }
    }
}
