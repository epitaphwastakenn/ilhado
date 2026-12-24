using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class VultoSpots
    {
        struct Pane
        {
            public Vector3 center;
            public Vector3 outward;
            public float width;
            public float height;
            public bool own;
        }

        const int scanRays = 17;
        const float scanStep = 1.7f;
        const float ambushRun = 1.35f;
        const float glimpseNear = 16f;
        const float faceHigh = 1.6f;
        const float faceSize = 0.15f;
        const float eyesHigh = 1.665f;
        const float eyesSize = 0.05f;

        readonly float[] ranges = new float[scanRays];
        readonly Collider[] panes = new Collider[256];
        readonly List<Pane> windows = new List<Pane>(64);
        readonly List<Vector3> faces = new List<Vector3>(VultoEye.poseLimit);

        IEnumerator SearchGlimpse()
        {
            bool ambush = Chance(0.7f);
            for (int attempt = 0; attempt < 10; attempt++)
            {
                tally[0]++;
                if (!Edge(ambush, out Vector3 middle))
                {
                    yield return null;
                    continue;
                }
                yield return null;
                Vector3 across = Vector3.Cross(Vector3.up, Flat(middle - viewer.eye)).normalized;
                Vector3 way = Quaternion.Euler(0f, Range(-38f, 38f), 0f) * across;
                Leading(middle, way, 3.6f, stride);
                yield return null;
                Trace(middle, way, 3.6f, stride, line);
                yield return null;
                tally[1]++;
                if (line.Count < 9 || !Lonely(middle, 14f, false)) continue;
                tally[2]++;
                int count = Mathf.Min(line.Count, VultoEye.poseLimit);
                while (Resting()) yield return null;
                if (!Ask(middle + Vector3.up * 1.1f, line, 0, count, Vector3.Distance(viewer.eye, middle) + 6f)) yield break;
                while (Pending()) yield return null;
                if (!Take()) yield break;
                found.Clear(VultoKind.Glimpse);
                if (!(ambush ? Ambush(count) : Crossing(count, 60f, 0.4f, 3.4f, 2, 0.5f))) continue;
                if (!ambush)
                {
                    if (!Recheck(found.path, 0, 1, 0.16f, 40f)) yield break;
                    while (Pending()) yield return null;
                    if (!Unseen(1)) continue;
                }
                bool held = true;
                for (int side = -1; held && side <= 1; side += 2)
                {
                    if (!Recheck(found.path, found.path.Count - 2, 2, 0.08f, 40f, side * 0.22f)) yield break;
                    while (Pending()) yield return null;
                    held = Unseen(2);
                }
                for (float ahead = 2.5f; held && ahead < 6f; ahead += 2.7f)
                {
                    if (!Recheck(found.path, found.path.Count - 2, 2, 0.06f, 40f, 0f, Flat(found.end - viewer.eye).normalized * ahead)) yield break;
                    while (Pending()) yield return null;
                    held = Unseen(2);
                }
                if (!held) continue;
                success = true;
                yield break;
            }
        }

        bool Ambush(int count)
        {
            int need = Mathf.CeilToInt(ambushRun / stride);
            int first = random.Next(2);
            for (int side = 0; side < 2; side++)
            {
                int way = (side + first) % 2 == 0 ? 1 : -1;
                for (int k = 0; k < count; k++)
                {
                    int i = way > 0 ? k : count - 1 - k;
                    if (pixels[i] != 0 || Hidden(i, way, count, 4) < 3) continue;
                    tally[6]++;
                    int seen = 0;
                    float peak = 0f;
                    for (int j = i - way; j >= 0 && j < count && seen < need && pixels[j] > 0; j -= way)
                    {
                        seen++;
                        peak = Mathf.Max(peak, shares[j]);
                    }
                    if (seen < need || peak < 0.6f || shares[i - way * need] < 0.5f || pixels[i - way * need] < 70) continue;
                    int low = way > 0 ? i - need : i - 3 + 1;
                    int total = need + 3;
                    if (way < 0) low = i - 2;
                    tally[7]++;
                    if (low < 0 || low + total > count) continue;
                    VultoSpot.Shape(line[way > 0 ? low : low + total - 1], shape);
                    if (!viewer.Outside(shape, 1.5f)) continue;
                    found.Take(line, low, total, way < 0);
                    found.seenFrom = 0f;
                    found.hiddenFrom = found.Mark(need);
                    found.speed = Mathf.Clamp((found.hiddenFrom - 0.15f) / 0.6f, 1.5f, 2.8f);
                    found.share = peak;
                    found.eye = askedEye;
                    found.ambush = true;
                    found.born = Time.time;
                    return true;
                }
            }
            return false;
        }

        bool Edge(bool ambush, out Vector3 middle)
        {
            middle = Vector3.zero;
            if (focus.HasValue && Chance(0.6f))
            {
                float away = Flat(focus.Value - viewer.eye).magnitude;
                if (away > glimpseNear + 0.5f && away < 27f) return Settle(focus.Value + Turn(Range(0f, 360f)) * Range(0f, 1.2f), focus.Value.y, out middle);
            }
            float side = Chance(0.5f) ? 1f : -1f;
            float turned = ambush ? viewer.halfWide + (Chance(0.5f) ? Range(-5f, 9f) : Range(9f, Mathf.Max(16f, 120f - viewer.halfWide))) : viewer.halfWide * Mathf.Sqrt(Range(0.02f, 0.85f));
            float azimuth = viewer.yaw + side * turned;
            float distance;
            FireSystem fires = FireSystem.instance;
            if (Chance(0.45f) && fires != null && fires.isReady)
            {
                fires.plants.Near(viewer.eye + Turn(azimuth) * 21f, 8f, plants);
                if (plants.Count > 0)
                {
                    BurnPlant plant = plants[random.Next(plants.Count)];
                    Vector3 toward = Flat(plant.position - viewer.eye);
                    distance = toward.magnitude;
                    if (plant.height > 2.2f && distance > glimpseNear - 1f && distance < 27f) return Settle(viewer.eye + toward / distance * (distance + Range(0.7f, 2.4f)), plant.position.y, out middle);
                }
            }
            for (int i = 0; i < scanRays; i++)
            {
                Vector3 way = Turn(azimuth + (i - scanRays / 2) * scanStep);
                ranges[i] = Physics.Raycast(viewer.eye - Vector3.up * 0.3f, way, out RaycastHit hit, 30f, VultoViewer.sightMask, QueryTriggerInteraction.Ignore) ? hit.distance : 30f;
            }
            int offset = random.Next(scanRays - 1);
            for (int k = 0; k < scanRays - 1; k++)
            {
                int i = (k + offset) % (scanRays - 1);
                float near = Mathf.Min(ranges[i], ranges[i + 1]);
                float far = Mathf.Max(ranges[i], ranges[i + 1]);
                if (far - near < 1.8f || near < 3.5f || near > 26f) continue;
                distance = Mathf.Max(glimpseNear + 0.3f, near + Range(0.7f, 2.8f));
                if (distance > far - 0.5f) continue;
                Vector3 way = Turn(azimuth + (i + 0.5f - scanRays / 2) * scanStep);
                return Settle(viewer.eye + way * distance, viewer.eye.y - 1.6f, out middle);
            }
            distance = Range(glimpseNear + 0.3f, 27f);
            return Settle(viewer.eye + Turn(azimuth) * distance, viewer.eye.y - 1.6f, out middle);
        }

        bool Settle(Vector3 around, float level, out Vector3 spot)
        {
            around.y = level;
            spot = around;
            TerrainGenerator terrain = Game.terrain;
            float surface = terrain.SurfaceHeight(around.x, around.z);
            if (Mathf.Abs(surface - level) > 7f) return false;
            if (!Ground(new Vector3(around.x, Mathf.Max(level, surface), around.z), 1.7f, 4f, out RaycastHit hit)) return false;
            if (hit.normal.y < 0.7f || !Dry(hit.point) || !Fits(hit.point) || Homely(hit.point)) return false;
            spot = hit.point;
            float distance = viewer.Near(spot);
            return distance > glimpseNear && distance < 30f;
        }

        IEnumerator SearchWindow()
        {
            CollectWindows();
            yield return null;
            refusal = windows.Count > 0 ? "sem passagem" : "sem janela";
            for (int attempt = 0; attempt < 24 && windows.Count > 0; attempt++)
            {
                int pick = random.Next(windows.Count);
                for (int i = 0; i < windows.Count && attempt < 5 && !windows[pick].own; i++) pick = (pick + 1) % windows.Count;
                Pane pane = windows[pick];
                float depth = Chance(0.6f) ? Range(0.55f, 1.1f) : Range(0.6f, 2.4f);
                tally[0]++;
                if (!Room(pane, depth, out Vector3 middle) || Crossed(pane, middle))
                {
                    yield return null;
                    continue;
                }
                yield return null;
                float slant = depth < 1.1f ? 10f : 45f;
                Vector3 course = Quaternion.Euler(0f, Range(-slant, slant), 0f) * Vector3.Cross(Vector3.up, pane.outward);
                Leading(middle, course, 4f, stride);
                yield return null;
                Trace(middle, course, 4f, stride, line);
                yield return null;
                tally[1]++;
                if (line.Count < 8) continue;
                tally[2]++;
                int count = Mathf.Min(line.Count, VultoEye.poseLimit);
                while (Resting()) yield return null;
                if (!Ask(middle + Vector3.up * 1.3f, line, 0, count, Vector3.Distance(viewer.eye, middle) + 6f)) yield break;
                while (Pending()) yield return null;
                if (!Take()) yield break;
                found.Clear(VultoKind.Window);
                if (!Crossing(count, 34f, 0.17f, 3.7f, 1, 0.64f)) continue;
                found.ownBase = pane.own;
                if (!Recheck(found.path, 0, 1, 0.07f, 44f)) yield break;
                while (Pending()) yield return null;
                if (!Unseen(1)) continue;
                if (!Recheck(found.path, found.path.Count - 1, 1, 0.07f, 44f)) yield break;
                while (Pending()) yield return null;
                if (!Unseen(1)) continue;
                tally[6]++;
                if (!Faces(faceHigh, faceSize, 1f, out Vector3 gaze)) yield break;
                while (Pending()) yield return null;
                if (!Facing(gaze, 0.6f, 5, 12)) continue;
                if (!Faces(eyesHigh, eyesSize, 3f, out gaze)) yield break;
                while (Pending()) yield return null;
                if (!Facing(gaze, 0.7f, 5, 6)) continue;
                tally[7]++;
                success = true;
                yield break;
            }
        }

        bool Crossed(Pane pane, Vector3 middle)
        {
            Vector3 eyes = middle + Vector3.up * 1.72f;
            Vector3 way = viewer.eye - eyes;
            float along = Vector3.Dot(way, pane.outward);
            if (along < 0.5f) return true;
            float height = eyes.y + way.y * (Vector3.Dot(pane.center - eyes, pane.outward) / along) - pane.center.y;
            return Mathf.Abs(height) > pane.height * 0.5f - 0.08f || pane.own && Mathf.Abs(height) < 0.085f;
        }

        bool Faces(float high, float size, float sharp, out Vector3 gaze)
        {
            faces.Clear();
            for (float at = found.seenFrom; at < found.hiddenFrom && faces.Count < VultoEye.poseLimit; at += 0.1f) faces.Add(found.At(at) + Vector3.up * high);
            gaze = found.At((found.seenFrom + found.hiddenFrom) * 0.5f);
            if (faces.Count == 0) return false;
            Vector3 aim = faces[faces.Count / 2] + Vector3.up * size;
            ticket = lens.Ask(viewer.view, aim, faces, 0, faces.Count, 0f, null, Vector3.Distance(viewer.eye, aim) + 6f, size, default, sharp);
            waiting = ticket > 0;
            return waiting;
        }

        bool Facing(Vector3 gaze, float share, int least, int dots)
        {
            Vector3 kept = askedEye;
            if (!Take()) return false;
            askedEye = kept;
            Vector3 course = found.Course((found.seenFrom + found.hiddenFrom) * 0.5f);
            if (Vector3.Cross(course, viewer.eye - gaze).y > 0f) return false;
            int open = 0;
            int run = 0;
            int whole = 0;
            float middle = 0f;
            for (int i = 0; i < faces.Count; i++)
            {
                bool bare = shares[i] >= share && pixels[i] >= dots;
                if (bare) whole++;
                if (i > faces.Count / 4 && i < faces.Count * 3 / 4) middle = Mathf.Max(middle, shares[i]);
                run = bare ? run + 1 : 0;
                open = Mathf.Max(open, run);
            }
            if (telling) story += $"\n{(dots < 10 ? "olhos" : "rosto")} a {Vector3.Distance(viewer.eye, gaze):0} m: " + string.Join(" ", System.Array.ConvertAll(shares, share => share.ToString("0.0")), 0, faces.Count);
            return open >= 2 && whole >= least && middle >= share;
        }

        void CollectWindows()
        {
            windows.Clear();
            BuildingSystem building = Game.building;
            if (building != null && homes)
            {
                IReadOnlyList<StructurePiece> pieces = building.structures;
                for (int i = 0; i < pieces.Count; i++)
                {
                    StructurePiece piece = pieces[i];
                    if (piece == null || piece.kind != PieceKind.Window || (piece.transform.position - viewer.eye).sqrMagnitude > 34f * 34f) continue;
                    Transform frame = piece.transform;
                    AddWindow(frame.position + Vector3.up * 1.6f, frame.forward, BuildingSystem.windowWidth, BuildingSystem.windowTop - BuildingSystem.windowBottom, viewer.agent != null && BuildingSystem.IsAlly(piece, viewer.agent));
                }
            }
            int count = Physics.OverlapSphereNonAlloc(viewer.eye, 34f, panes, 1 << Layers.pane, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (!(panes[i] is BoxCollider box)) continue;
                Transform frame = box.transform;
                AddWindow(frame.TransformPoint(box.center), frame.forward, box.size.x, box.size.y, false);
            }
        }

        void AddWindow(Vector3 center, Vector3 normal, float width, float height, bool own)
        {
            if (width < 0.6f || height < 0.5f) return;
            Vector3 toward = Flat(viewer.eye - center);
            float distance = toward.magnitude;
            if (viewer.Near(center) < 9.5f || distance > 32f) return;
            if (Vector3.Dot(toward, normal) < 0f) normal = -normal;
            if (Vector3.Dot(toward / distance, normal) < 0.45f || !viewer.Clear(center + normal * 0.25f)) return;
            windows.Add(new Pane { center = center, outward = normal, width = width, height = height, own = own });
        }

        bool Room(Pane pane, float depth, out Vector3 middle)
        {
            middle = pane.center - pane.outward * depth;
            if (!Ground(middle, 0f, 3f, out RaycastHit floor)) return false;
            float sill = pane.center.y - pane.height * 0.5f - floor.point.y;
            if (sill < 0.1f || sill > 1.65f || floor.normal.y < 0.98f) return false;
            if (!Physics.Raycast(middle, Vector3.up, 6f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return false;
            middle = floor.point;
            return Fits(middle) && Lonely(middle, 6f, true);
        }
    }
}
