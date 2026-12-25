using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class VultoSpots
    {
        const float scopeNear = 80f;
        const float scopeFar = 260f;
        const float ridgeNear = 38f;

        public IEnumerator Cover(Vector3 stand)
        {
            success = false;
            waiting = false;
            return SearchScope(stand);
        }

        public IEnumerator Nook(Vector3 stand, bool inside)
        {
            indoors = inside;
            success = false;
            waiting = false;
            return SearchNook(stand);
        }

        IEnumerator SearchNook(Vector3 stand)
        {
            Begin(stand, 0.55f, 0.5f, 5, indoors);
            for (int r = 0; r < 5; r++)
            {
                Ring(r);
                yield return null;
            }
            int count = Mathf.Min(line.Count, VultoEye.poseLimit);
            if (!Ask(stand + Vector3.up * 1.1f, line, 0, count, Vector3.Distance(viewer.eye, stand) + 8f)) yield break;
            while (Pending()) yield return null;
            if (!Take()) yield break;
            for (int tries = 0; tries < 6; tries++)
            {
                int cover = Nearest(count, stand);
                if (cover < 0) yield break;
                pixels[cover] = 1;
                if (!Setout(stand, line[cover], 0.3f)) continue;
                while (Advance(12)) yield return null;
                if (!Arrived()) continue;
                found.Clear(VultoKind.Any);
                found.Take(back, 0, back.Count, false);
                found.hiddenFrom = found.length;
                found.eye = askedEye;
                success = true;
                yield break;
            }
        }

        IEnumerator SearchScope(Vector3? given)
        {
            for (int attempt = 0; attempt < 24; attempt++)
            {
                bool plain = bare && !viewer.scoped;
                bool comes = plain && !given.HasValue && Chance(Flat(viewer.drift).magnitude > 1f ? 0.65f : 0.3f);
                if (!given.HasValue && !plain && (!viewer.scoped || viewer.zoom < 3.9f))
                {
                    refusal = "sem luneta";
                    yield break;
                }
                Vector3 stand = given ?? Vector3.zero;
                if (!given.HasValue && !(plain ? Field(comes, out stand) : Open(out stand)))
                {
                    yield return null;
                    continue;
                }
                yield return null;
                if (!given.HasValue && (!Roomy(stand) || !Lonely(stand, plain ? 20f : 28f, true))) continue;
                tally[0]++;
                bool sifted = plain && !given.HasValue;
                Begin(stand, sifted ? 1.7f : 2.4f, sifted ? 0.95f : 1.75f, 5, false);
                for (int r = 0; r < 5; r++)
                {
                    Ring(r);
                    yield return null;
                }
                if (sifted)
                {
                    int kept = 0;
                    for (int i = 1; i < line.Count; i++)
                    {
                        shaded[i] = Shaded(line[i], stand);
                        if (shaded[i]) kept++;
                        if (i % 6 == 0) yield return null;
                    }
                    if (kept == 0) continue;
                    tally[6]++;
                }
                float reach = Vector3.Distance(viewer.eye, stand) + 14f;
                int count = Mathf.Min(line.Count, VultoEye.poseLimit);
                while (Resting()) yield return null;
                if (!Ask(stand + Vector3.up * 1.1f, line, 0, count, reach)) yield break;
                while (Pending()) yield return null;
                if (!Take()) yield break;
                if (!given.HasValue && (shares[0] < (plain ? 0.78f : 0.88f) || pixels[0] < (plain ? 28 : 130)))
                {
                    tally[pixels[0] < (plain ? 28 : 130) ? 4 : 5]++;
                    continue;
                }
                System.Array.Copy(pixels, keptPixels, count);
                if (!given.HasValue && !plain)
                {
                    float share = shares[0];
                    int seen = pixels[0];
                    Vector3 from = askedEye;
                    bool open = true;
                    for (int k = 0; open && k < openSteps.Length + 1; k++)
                    {
                        while (Resting()) yield return null;
                        around.Clear();
                        around.Add(stand);
                        if (k == openSteps.Length) Beside(stand);
                        if (!Ask(stand + Vector3.up * 1.1f, around, 0, around.Count, reach, k < openSteps.Length ? Shifted(stand, openSteps[k]) : Vector3.zero)) yield break;
                        while (Pending()) yield return null;
                        if (!Take()) yield break;
                        for (int i = 0; open && i < around.Count; i++) open = shares[i] >= (i == 0 ? openShare : besideShare);
                    }
                    shares[0] = share;
                    pixels[0] = seen;
                    askedEye = from;
                    for (int i = 1; i < count; i++) pixels[i] = keptPixels[i];
                    if (!open)
                    {
                        tally[7]++;
                        refusal = "folhas perto";
                        continue;
                    }
                }
                tally[1]++;
                bool outer = !given.HasValue;
                refusal = "sem cobertura";
                for (int i = 1; sifted && i < count; i++)
                {
                    if (!shaded[i]) pixels[i] = Mathf.Max(1, pixels[i]);
                }
                float whole = shares[0];
                for (int tries = 0; tries < 5; tries++)
                {
                    int cover = Nearest(count, stand);
                    if (cover < 0 && !outer)
                    {
                        outer = true;
                        Begin(stand, 10.6f, 2.1f, 3, false);
                        for (int r = 0; r < 3; r++)
                        {
                            Ring(r);
                            yield return null;
                        }
                        count = Mathf.Min(line.Count, VultoEye.poseLimit);
                        while (Resting()) yield return null;
                        if (!Ask(stand + Vector3.up * 1.1f, line, 0, count, reach + 4f)) yield break;
                        while (Pending()) yield return null;
                        if (!Take()) yield break;
                        continue;
                    }
                    if (cover < 0) break;
                    tally[2]++;
                    Vector3 goal = line[cover];
                    pixels[cover] = 1;
                    yield return null;
                    if (!Setout(stand, goal, 1.1f)) continue;
                    while (Advance(12)) yield return null;
                    if (!Arrived()) continue;
                    tally[3]++;
                    yield return null;
                    int steps = Mathf.Min(back.Count, VultoEye.poseLimit);
                    System.Array.Copy(pixels, keptPixels, count);
                    while (Resting()) yield return null;
                    if (!Ask(stand + Vector3.up * 1.1f, back, 0, steps, reach)) yield break;
                    while (Pending()) yield return null;
                    if (!Take()) yield break;
                    int hidden = Tail(steps);
                    float walk = hidden * (Vector3.Distance(back[0], back[steps - 1]) / (steps - 1));
                    bool clean = hidden > 0 && (!plain || given.HasValue || walk < 5.5f && VultoDirector.Danger(walk) + (Flat(viewer.drift).magnitude > 1f ? 9f : 3f) < viewer.Near(stand));
                    for (int side = -1; clean && side <= 1; side += 2)
                    {
                        if (!Recheck(back, steps - 2, 2, comes ? 0.15f : 0.05f, reach, side * (plain ? Flat(viewer.drift).magnitude > 1f ? 1f : 0.5f : 0.2f))) yield break;
                        while (Pending()) yield return null;
                        clean = Unseen(2);
                    }
                    if (clean && plain)
                    {
                        for (int k = 0; clean && k < 3; k++)
                        {
                            Vector3 run = k == 0 ? Dash(stand, 14f) : k == 1 ? Dash(back[steps - 1], 13.5f) : Dash(stand, 14f) * 0.5f;
                            if (run == Vector3.zero) continue;
                            if (!Recheck(back, steps - 2, 2, 0.06f, reach, 0f, run)) yield break;
                            while (Pending()) yield return null;
                            clean = Unseen(2);
                        }
                    }
                    if (clean)
                    {
                        found.Clear(VultoKind.Scope);
                        found.Take(back, 0, steps, false);
                        found.hiddenFrom = found.Mark(hidden);
                        found.speed = Range(0.74f, 0.9f);
                        found.share = whole;
                        found.eye = askedEye;
                        found.bare = plain;
                        found.comes = comes;
                        success = true;
                        yield break;
                    }
                    System.Array.Copy(keptPixels, pixels, count);
                }
                if (given.HasValue) yield break;
            }
        }

        const float openShare = 0.72f;
        const float besideShare = 0.6f;
        static readonly Vector2[] openSteps = { new Vector2(-3f, 0f), new Vector2(3f, 0f), new Vector2(0f, 3.5f) };
        readonly List<Vector3> around = new List<Vector3>(4);

        void Beside(Vector3 stand)
        {
            Vector3 side = Vector3.Cross(Vector3.up, Flat(stand - viewer.eye).normalized);
            around.Add(stand + side * 1.2f);
            around.Add(stand - side * 1.2f);
        }

        Vector3 Shifted(Vector3 stand, Vector2 step)
        {
            Vector3 ahead = Flat(stand - viewer.eye).normalized;
            Vector3 move = Vector3.Cross(Vector3.up, ahead) * step.x + ahead * step.y;
            TerrainGenerator terrain = Game.terrain;
            float here = terrain.SurfaceHeight(viewer.eye.x, viewer.eye.z);
            if (viewer.eye.y - here < 2.4f) move.y = Mathf.Clamp(terrain.SurfaceHeight(viewer.eye.x + move.x, viewer.eye.z + move.z) - here, -1.5f, 1.5f);
            return move;
        }

        bool indoors;
        readonly int[] keptPixels = new int[VultoEye.poseLimit];

        int Tail(int count)
        {
            int last = count - 1;
            int hidden = Hidden(last, -1, count, count);
            if (hidden < 3 || hidden >= count) return -1;
            return count - hidden;
        }

        bool Open(out Vector3 stand)
        {
            TerrainGenerator terrain = Game.terrain;
            float lead = viewer.turn > 4f ? 1f : viewer.turn < -4f ? -1f : Chance(0.5f) ? 1f : -1f;
            float far = Mathf.Min(scopeFar, 36f * viewer.zoom);
            Vector3 way = Turn(viewer.yaw + lead * (viewer.halfWide + Range(1.2f, 15f)));
            float distance = Range(scopeNear, far);
            stand = viewer.eye + way * distance;
            stand.y = terrain.SurfaceHeight(stand.x, stand.z);
            if (stand.y < terrain.seaLevel + 0.2f || terrain.GetNormal(stand.x, stand.z).y < 0.93f || terrain.IsCaveFootprint(stand.x, stand.z) || VultoDirector.Air(distance) < 0.3f) return false;
            float rise = Mathf.Atan2(stand.y - viewer.eye.y, distance) - Mathf.Asin(Mathf.Clamp(viewer.forward.y, -1f, 1f));
            if (Mathf.Abs(rise) * Mathf.Rad2Deg > viewer.halfTall + 10f || !viewer.Clear(stand + Vector3.up * 1.3f)) return false;
            if (!Ground(stand, 3f, 2f, out RaycastHit hit) || hit.normal.y < 0.93f || !Dry(hit.point) || Homely(hit.point)) return false;
            stand = hit.point;
            return true;
        }

        bool Field(bool comes, out Vector3 stand)
        {
            if (Chance(0.7f) && Corner(comes, out stand)) return Standable(ref stand);
            float spread = Range(0f, 1f);
            float turned = comes ? viewer.halfWide * 0.72f * spread : viewer.halfWide + 4f + (174f - viewer.halfWide) * spread * spread;
            float azimuth = viewer.yaw + (Chance(0.5f) ? turned : -turned);
            stand = viewer.eye + Turn(azimuth) * Range(34f, 70f);
            return Standable(ref stand);
        }

        bool Corner(bool comes, out Vector3 stand)
        {
            stand = Vector3.zero;
            const int rays = scanRays;
            const float gap = 1.5f;
            float spread = Range(0f, 1f);
            float turned = comes ? viewer.halfWide * 0.7f * spread : viewer.halfWide + 14f + (165f - viewer.halfWide) * spread * spread;
            float azimuth = viewer.yaw + (Chance(0.5f) ? turned : -turned);
            for (int i = 0; i < rays; i++)
            {
                Vector3 goal = viewer.eye + Turn(azimuth + (i - rays / 2) * gap) * 72f;
                goal.y = Game.terrain.SurfaceHeight(goal.x, goal.z) + 1.3f;
                Vector3 way = goal - viewer.eye;
                float length = way.magnitude;
                ranges[i] = Physics.Raycast(viewer.eye, way / length, out RaycastHit hit, length, VultoViewer.sightMask, QueryTriggerInteraction.Ignore) ? hit.distance : length;
            }
            int offset = random.Next(rays - 1);
            for (int k = 0; k < rays - 1; k++)
            {
                int i = (k + offset) % (rays - 1);
                float near = Mathf.Min(ranges[i], ranges[i + 1]);
                if (near < 28f || near > 64f || Mathf.Abs(ranges[i] - ranges[i + 1]) < 3f) continue;
                float outward = ranges[i] > ranges[i + 1] ? -1f : 1f;
                float lean = outward * Range(0.8f, 2.2f) / near * Mathf.Rad2Deg;
                stand = viewer.eye + Turn(azimuth + (i + 0.5f - rays / 2) * gap + lean) * (near + Range(0.6f, 3.5f));
                return true;
            }
            return false;
        }

        bool Standable(ref Vector3 stand)
        {
            stand.y = Game.terrain.SurfaceHeight(stand.x, stand.z);
            if (!viewer.Clear(stand + Vector3.up * 1.7f) || Game.terrain.IsCaveFootprint(stand.x, stand.z)) return false;
            if (!Ground(stand, 2.4f, 2f, out RaycastHit hit) || hit.normal.y < 0.88f || !Dry(hit.point) || !Fits(hit.point) || Homely(hit.point)) return false;
            stand = hit.point;
            return true;
        }

        bool Roomy(Vector3 stand)
        {
            if (Physics.CheckSphere(stand + Vector3.up * 1.75f, 1.25f, bodyMask, QueryTriggerInteraction.Ignore)) return false;
            if (Physics.Raycast(stand + Vector3.up * 2.3f, Vector3.up, 14f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return false;
            Game.terrain.QueryObstacles(stand, 1.6f, obstacles);
            bool crowded = obstacles.Count > 0;
            obstacles.Clear();
            return !crowded;
        }

        void Begin(Vector3 stand, float near, float gap, int rings, bool inside)
        {
            line.Clear();
            line.Add(stand);
            built.Clear();
            if (!inside && Game.building != null) Game.building.QueryNearby(stand, near + gap * rings + homeQuiet, built);
            ringNear = near;
            ringGap = gap;
            ringTurn = Range(0f, 45f);
        }

        void Ring(int r)
        {
            Vector3 stand = line[0];
            Vector3 away = Flat(stand - viewer.eye).normalized;
            float radius = ringNear + r * ringGap;
            int spokes = ringNear > 5f ? 13 : r < 2 ? 7 : 8;
            for (int k = 0; k < spokes && line.Count < VultoEye.poseLimit; k++)
            {
                float angle = ringTurn + r * 21f + k * 360f / spokes;
                Vector3 way = Quaternion.Euler(0f, angle, 0f) * away;
                if (!Ground(stand + way * radius, 2.6f, 3.2f, out RaycastHit hit) || hit.normal.y < 0.7f || !Dry(hit.point) || !Fits(hit.point)) continue;
                if (built.Count > 0 && Besides(hit.point)) continue;
                line.Add(hit.point);
            }
        }

        float ringNear;
        float ringGap;
        float ringTurn;

        readonly bool[] shaded = new bool[VultoEye.poseLimit];

        bool Shaded(Vector3 point, Vector3 stand)
        {
            for (int k = 0; k < 4; k++)
            {
                Vector3 run = k == 1 ? Dash(stand, 14f) : k == 2 ? Dash(point, 13.5f) : k == 3 ? Dash(stand, 14f) * 0.5f : Vector3.zero;
                Vector3 from = viewer.eye + (k == 0 ? Vector3.zero : Onfoot(run));
                Vector3 side = Vector3.Cross(Vector3.up, Flat(point - from)).normalized;
                if (!Screened(from, point + Vector3.up * 1.5f) || !Screened(from, point + Vector3.up * 0.5f) || !Screened(from, point + Vector3.up * 2.02f + side * 0.6f) || !Screened(from, point + Vector3.up * 2.02f - side * 0.6f)) return false;
            }
            return true;
        }

        static bool Screened(Vector3 from, Vector3 point)
        {
            Vector3 way = point - from;
            float length = way.magnitude;
            return Physics.Raycast(from, way / length, length - 0.1f, VultoViewer.sightMask, QueryTriggerInteraction.Ignore);
        }

        bool Besides(Vector3 point)
        {
            for (int i = 0; i < built.Count; i++)
            {
                if (built[i] != null && Flat(built[i].transform.position - point).sqrMagnitude < homeQuiet * homeQuiet) return true;
            }
            return false;
        }

        int Nearest(int count, Vector3 stand)
        {
            int best = -1;
            float bestDistance = float.MaxValue;
            for (int i = 1; i < count; i++)
            {
                if (pixels[i] != 0) continue;
                float distance = (line[i] - stand).sqrMagnitude;
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                best = i;
            }
            return best;
        }

        Vector3 roadLast;
        Vector3 roadMove;
        int roadLeft;
        int roadLeast;

        bool Setout(Vector3 from, Vector3 to, float beyond)
        {
            back.Clear();
            back.Add(from);
            Vector3 way = Flat(to - from);
            float distance = way.magnitude;
            if (distance < 0.5f) return false;
            float step = Mathf.Max(0.28f, (distance + beyond) / 36f);
            roadLast = from;
            roadMove = way / distance * step;
            roadLeft = Mathf.FloorToInt((distance + beyond + 0.001f) / step);
            roadLeast = Mathf.CeilToInt(distance / step);
            return true;
        }

        bool Advance(int steps)
        {
            for (int i = 0; i < steps && roadLeft > 0; i++)
            {
                roadLeft--;
                if (!Step(ref roadLast, roadMove)) roadLeft = 0;
                else back.Add(roadLast);
            }
            return roadLeft > 0;
        }

        bool Arrived() => back.Count > roadLeast && back.Count <= VultoEye.poseLimit;

        IEnumerator SearchRidge()
        {
            TerrainGenerator terrain = Game.terrain;
            for (int attempt = 0; attempt < 16; attempt++)
            {
                float spread = viewer.scoped ? viewer.halfWide + 14f : 118f;
                float azimuth = viewer.yaw + Range(-spread, spread);
                Vector3 way = Turn(azimuth);
                if (!Crest(way, out Vector3 crest, out float distance))
                {
                    yield return null;
                    continue;
                }
                yield return null;
                if (!Lonely(crest, 30f, true) || !Ground(crest, 3f, 4f, out RaycastHit hit) || hit.normal.y < 0.7f || !Dry(hit.point) || !Fits(hit.point)) continue;
                Vector3 stand = hit.point;
                if (terrain.IsCaveFootprint(stand.x, stand.z) || Homely(stand)) continue;
                back.Clear();
                back.Add(stand);
                Vector3 down = Quaternion.Euler(0f, Range(-28f, 28f), 0f) * way;
                Trace(stand, down, 10.5f, 0.3f, back);
                yield return null;
                if (back.Count < 10) continue;
                int count = Mathf.Min(back.Count, VultoEye.poseLimit);
                while (Resting()) yield return null;
                if (!Ask(stand + Vector3.up * 1.1f, back, 0, count, distance + 16f)) yield break;
                while (Pending()) yield return null;
                if (!Take()) yield break;
                if (shares[0] < 0.86f || pixels[0] < 34) continue;
                int hidden = 0;
                while (hidden < count && pixels[hidden] != 0) hidden++;
                if (hidden < 5 || Hidden(hidden, 1, count, 4) < 4) continue;
                found.Clear(VultoKind.Ridge);
                found.Take(back, 0, Mathf.Min(count, hidden + 6), false);
                found.hiddenFrom = found.Mark(hidden);
                if (VultoDirector.Danger(found.hiddenFrom) + 2f > distance) continue;
                found.speed = Range(0.62f, 0.78f);
                found.share = shares[0];
                found.eye = askedEye;
                success = true;
                yield break;
            }
        }

        bool Crest(Vector3 way, out Vector3 crest, out float distance)
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 eye = viewer.eye;
            float far = viewer.scoped ? Mathf.Min(scopeFar, 38f * viewer.zoom) : 105f;
            float best = float.MinValue;
            distance = 0f;
            for (float r = 12f; r < 520f; r += r < 120f ? 2.5f : 6f)
            {
                float rise = (terrain.SurfaceHeight(eye.x + way.x * r, eye.z + way.z * r) - eye.y) / r;
                if (rise <= best) continue;
                best = rise;
                distance = r;
                if (r > far + 6f) break;
            }
            crest = eye + way * distance;
            if (distance < ridgeNear || distance > far) return false;
            crest.y = terrain.SurfaceHeight(crest.x, crest.z);
            if (crest.y < terrain.seaLevel + 5f || best < 0.03f) return false;
            for (float past = 3f; past <= 10f; past += 1f)
            {
                float height = terrain.SurfaceHeight(eye.x + way.x * (distance + past), eye.z + way.z * (distance + past));
                if (height + 2.3f < eye.y + best * (distance + past)) return true;
            }
            return false;
        }

        IEnumerator SearchLightning()
        {
            for (int attempt = 0; attempt < 14; attempt++)
            {
                float azimuth = viewer.yaw + (Chance(0.5f) ? 1f : -1f) * viewer.halfWide * Range(0.1f, 0.72f);
                if (!Plain(viewer.eye + Turn(azimuth) * Range(14f, 38f), out Vector3 stand))
                {
                    yield return null;
                    continue;
                }
                yield return null;
                if (!Roomy(stand) || !Lonely(stand, 12f, false)) continue;
                line.Clear();
                line.Add(stand);
                while (Resting()) yield return null;
                if (!Ask(stand + Vector3.up * 1.1f, line, 0, 1, Vector3.Distance(viewer.eye, stand) + 6f)) yield break;
                while (Pending()) yield return null;
                if (!Take()) yield break;
                if (shares[0] < 0.9f || pixels[0] < 110) continue;
                found.Clear(VultoKind.Lightning);
                found.Take(line, 0, 1, false);
                found.share = shares[0];
                found.eye = askedEye;
                success = true;
                yield break;
            }
        }

        bool Plain(Vector3 around, out Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            around.y = terrain.SurfaceHeight(around.x, around.z);
            spot = around;
            if (terrain.IsCaveFootprint(around.x, around.z) || !Ground(around, 2.4f, 2f, out RaycastHit hit) || hit.normal.y < 0.86f || !Dry(hit.point) || !Fits(hit.point) || Homely(hit.point)) return false;
            spot = hit.point;
            return true;
        }
    }
}
