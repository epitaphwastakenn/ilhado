using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct MenuView
    {
        public string name;
        public Vector3 eye;
        public Vector3 target;
        public Vector3 drift;
        public float lens;
        public float seconds;
        public float sun;
        public float elevation;
        public float gain;
        public float ambient;
        public float air;
        public bool aloft;
    }

    public struct MenuBeach
    {
        public MenuView view;
        public Vector3 camp;
        public Vector3 facing;
        public float score;
    }

    [NoAutoStaticsCleanup]
    public static class MenuSpots
    {
        public const float sunSide = -88f;
        const float campAway = 8f;
        const float campSide = 11f;
        const float eyeLift = 1.75f;
        const float grown = 6f;
        const int bearings = 300;
        const int solid = Layers.defaultMask | Layers.worldMask | Layers.structureMask;

        static readonly Vector2 favourite = new Vector2(27.6f, -535.6f);

        static Vector3[] Seats() => new[] { new Vector3(0f, 0.34f, 0f), new Vector3(-1.4f, 0.26f, 1f), new Vector3(1.75f, 0.34f, 1.25f), new Vector3(-3f, 0.24f, 7f), new Vector3(-3.4f, 0.16f, 8.6f), new Vector3(4.7f, 0.4f, 5f), new Vector3(6.8f, 0.4f, 4.4f), new Vector3(0f, 0.16f, -3f) };

        public static MenuView Lit(MenuView view, float heading)
        {
            view.sun = heading + sunSide;
            view.elevation = 9.5f;
            view.gain = 1.65f;
            view.ambient = 0.62f;
            view.air = 1f;
            return view;
        }

        public static void Beaches(TerrainGenerator terrain, IReadOnlyList<PoiInfo> pois, List<MenuBeach> found)
        {
            found.Clear();
            var blocks = new List<Obstacle>();
            Vector3[] seats = Seats();
            for (int i = 0; i < bearings; i++)
            {
                if (!TryShore(terrain, Turn(i * 360f / bearings), out Vector3 shore, out Vector3 inland) || Haunted(pois, shore)) continue;
                float best = float.MinValue;
                MenuBeach pick = default;
                for (int t = 0; t < 6; t++)
                {
                    float heading = Bearing(inland) - 52f - t * 8f;
                    Vector3 look = Turn(heading);
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3 eye = shore + inland * (1.5f - k * 1.5f);
                        Vector3 spot = eye + Turn(heading + campSide) * campAway;
                        if (!Dry(terrain, seats, spot, look)) continue;
                        float score = Backdrop(terrain, eye, heading) - Unrest(terrain, eye, heading) * 1.6f;
                        if (score <= best) continue;
                        best = score;
                        eye.y = terrain.seaLevel + eyeLift;
                        spot.y = terrain.GetHeight(spot.x, spot.z);
                        var view = new MenuView { name = "praia", eye = eye, target = eye + look * 40f + Vector3.up * 3f, drift = Quaternion.Euler(0f, 90f, 0f) * look * 3.4f + look * 1.2f, lens = 43f, seconds = 34f };
                        pick = new MenuBeach { view = Lit(view, heading), camp = spot, facing = look, score = score };
                    }
                }
                if (best > float.MinValue) found.Add(pick);
            }
            found.Sort((a, b) => b.score.CompareTo(a.score));
            int kept = 0;
            for (int i = 0; i < found.Count && kept < 8; i++)
            {
                bool near = false;
                for (int k = 0; k < kept; k++) near |= (found[k].camp - found[i].camp).sqrMagnitude < 45f * 45f;
                if (near || !Clear(terrain, blocks, found[i])) continue;
                found[kept++] = found[i];
            }
            found.RemoveRange(kept, found.Count - kept);
            int chosen = found.FindIndex(beach => (new Vector2(beach.camp.x, beach.camp.z) - favourite).sqrMagnitude < 30f * 30f);
            if (chosen <= 0) return;
            MenuBeach liked = found[chosen];
            found.RemoveAt(chosen);
            found.Insert(0, liked);
        }

        public static bool TryPlace(TerrainGenerator terrain, PoiInfo poi, float away, float side, float lift, float lens, out MenuView view)
        {
            view = default;
            float top = float.MinValue;
            for (int i = 0; i < 48; i++)
            {
                Vector3 way = Turn(i * 7.5f);
                Vector3 eye = poi.position + way * away;
                if (terrain.GetHeight(eye.x, eye.z) > terrain.seaLevel - 0.3f || terrain.GetHeight(eye.x + way.x * 9f, eye.z + way.z * 9f) > terrain.seaLevel) continue;
                for (int t = 0; t < 3; t++)
                {
                    float heading = Bearing(-way) - side - t * 5f;
                    float score = Backdrop(terrain, eye, heading) - Unrest(terrain, eye, heading) * 1.6f;
                    if (score <= top) continue;
                    var from = new Vector3(eye.x, terrain.seaLevel + 2.1f, eye.z);
                    if (Physics.CheckSphere(from, 4f, solid, QueryTriggerInteraction.Ignore)) continue;
                    top = score;
                    Vector3 look = Turn(heading);
                    view = Lit(new MenuView { name = poi.name, eye = from, target = from + look * away + Vector3.up * lift, drift = Quaternion.Euler(0f, 90f, 0f) * look * 4.5f, lens = lens, seconds = 28f }, heading);
                }
            }
            return top > float.MinValue;
        }

        public static float Bearing(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

        static Vector3 Turn(float degrees) => Quaternion.Euler(0f, degrees, 0f) * Vector3.forward;

        static bool Haunted(IReadOnlyList<PoiInfo> pois, Vector3 point)
        {
            for (int i = 0; i < pois.Count; i++)
            {
                Vector3 gap = pois[i].position - point;
                gap.y = 0f;
                if (gap.magnitude < (pois[i].kind == PoiKind.DeadZone ? pois[i].radius + 90f : pois[i].kind == PoiKind.Camp || pois[i].kind == PoiKind.BossArena ? pois[i].radius + 20f : 0f)) return true;
            }
            return false;
        }

        static bool TryShore(TerrainGenerator terrain, Vector3 outward, out Vector3 shore, out Vector3 inland)
        {
            inland = default;
            float edge = terrain.seaLevel + 0.02f;
            float radius = terrain.islandRadius * 1.25f;
            while (radius > 60f && terrain.GetHeight(outward.x * radius, outward.z * radius) < edge) radius -= 5f;
            float low = radius;
            float high = radius + 5f;
            for (int i = 0; i < 6; i++)
            {
                float middle = (low + high) * 0.5f;
                if (terrain.GetHeight(outward.x * middle, outward.z * middle) < edge) high = middle;
                else low = middle;
            }
            shore = outward * low;
            shore.y = terrain.seaLevel;
            if (radius <= 60f) return false;
            Vector3 slope = Vector3.zero;
            for (int i = 0; i < 12; i++)
            {
                Vector3 way = Turn(i * 30f);
                slope += way * Mathf.Clamp(terrain.GetHeight(shore.x + way.x * 8f, shore.z + way.z * 8f) - terrain.seaLevel, -1.5f, 1.5f);
            }
            inland = slope.normalized;
            return slope.sqrMagnitude > 1f;
        }

        static bool Dry(TerrainGenerator terrain, Vector3[] seats, Vector3 spot, Vector3 look)
        {
            Vector3 side = new Vector3(look.z, 0f, -look.x);
            for (int i = 0; i < seats.Length; i++)
            {
                Vector3 point = spot + side * seats[i].x + look * seats[i].z;
                float height = terrain.GetHeight(point.x, point.z) - terrain.seaLevel;
                if (height < seats[i].y || height > 3f) return false;
            }
            return true;
        }

        static bool Clear(TerrainGenerator terrain, List<Obstacle> blocks, MenuBeach beach)
        {
            Vector3 look = beach.facing;
            terrain.QueryObstacles(beach.camp + look * 2.6f, 5.4f, blocks);
            if (blocks.Count > 0) return false;
            if (Physics.CheckBox(beach.camp + Vector3.up * 3.6f + look * 2.8f, new Vector3(5.4f, 1.2f, 4.4f), Quaternion.LookRotation(look), solid, QueryTriggerInteraction.Ignore)) return false;
            return !Physics.CheckSphere(beach.view.eye + Vector3.up * 1.4f, 2.2f, solid, QueryTriggerInteraction.Ignore) && !Physics.Linecast(beach.view.eye, beach.camp + Vector3.up, solid, QueryTriggerInteraction.Ignore);
        }

        static float Unrest(TerrainGenerator terrain, Vector3 eye, float heading)
        {
            float worst = 0f;
            float sum = 0f;
            for (int i = 0; i < 7; i++)
            {
                Vector3 way = Turn(heading - 36f + i * 3.6f);
                float top = 0f;
                for (float away = 14f; away < 900f; away *= 1.17f)
                {
                    float height = terrain.GetHeight(eye.x + way.x * away, eye.z + way.z * away) - terrain.seaLevel;
                    if (height > 0.1f) top = Mathf.Max(top, Mathf.Max(0.02f, (height + (height > 1.6f ? grown : 0f) - eyeLift) / away));
                }
                worst = Mathf.Max(worst, top);
                sum += top;
            }
            return (worst * 0.5f + sum / 7f) * 60f;
        }

        static float Backdrop(TerrainGenerator terrain, Vector3 eye, float heading)
        {
            float level = terrain.seaLevel + eyeLift;
            float best = 0f;
            float body = 0f;
            for (int i = 0; i < 9; i++)
            {
                Vector3 way = Turn(heading - 7f + i * 4.6f);
                float top = 0f;
                for (float away = 50f; away < 860f; away *= 1.09f) top = Mathf.Max(top, (terrain.GetHeight(eye.x + way.x * away, eye.z + way.z * away) - level) / away);
                best = Mathf.Max(best, top);
                body += top / 9f;
            }
            return Mathf.Min(best, 0.24f) * 60f - Mathf.Max(0f, best - 0.32f) * 60f + Mathf.Min(body, 0.14f) * 30f;
        }
    }
}
