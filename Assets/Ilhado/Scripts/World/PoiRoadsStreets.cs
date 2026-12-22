using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class PoiPlanner
    {
        sealed class StreetEdge
        {
            public int a;
            public int b;
            public float half;
            public bool taken;
        }

        const float villageHalf = 3f;
        const float villageWalk = 0.6f;
        const float turnRadius = 5.6f;

        static StreetPlan Widen(StreetPlan plan)
        {
            for (int i = 0; i < plan.lines.Count; i++)
            {
                StreetLine line = plan.lines[i];
                line.half = villageHalf;
                line.walk = villageWalk;
                plan.lines[i] = line;
            }
            if (plan.hasFocus) plan.focusHalf -= new Vector2(0.25f, 0.25f);
            return plan;
        }

        bool GateLinked(int site, int gate)
        {
            for (int i = 0; i < ports.Count; i++)
            {
                if (ports[i].site == site && ports[i].gate == gate && ports[i].used) return true;
            }
            return false;
        }

        void FinishStreets()
        {
            for (int s = 0; s < sites.Count; s++)
            {
                PoiSite site = sites[s];
                if (site.streets == null) continue;
                bool town = site.info.kind == PoiKind.Town;
                List<StreetLine> lines = site.streets.lines;
                site.gates.Clear();
                for (int i = lines.Count - 1; i >= 0; i--)
                {
                    StreetLine line = lines[i];
                    if (line.gate < 0) continue;
                    if (GateLinked(s, line.gate))
                    {
                        site.gates.Add(Outside(site, site.streets.gates[line.gate]));
                        continue;
                    }
                    Vector2 outward = (Outside(site, line.to) - Outside(site, line.from)).normalized;
                    if (town)
                    {
                        StreetLine street = PavedAt(lines, line.from);
                        lines.RemoveAt(i);
                        AddCap(site, new StreetCap { point = line.from, direction = line.direction, half = street.half, walk = street.walk, radius = settings.biome == Biome.Desert ? street.half + 2.2f : 0f }, outward);
                        continue;
                    }
                    float keep = line.length - 15f;
                    if (keep < 9f)
                    {
                        lines.RemoveAt(i);
                        continue;
                    }
                    line.to = line.from + line.direction * keep;
                    line.gate = -1;
                    lines[i] = line;
                    AddCap(site, new StreetCap { point = line.to, direction = line.direction, half = line.half, walk = line.walk, radius = turnRadius }, outward);
                }
                for (int i = 0; i < lines.Count; i++)
                {
                    if (town && lines[i].gate >= 0) continue;
                    roads.Add(new RoadSegment { start = Outside(site, lines[i].from), end = Outside(site, lines[i].to), width = lines[i].half * 2f });
                }
                if (!town || settings.biome == Biome.Desert) StreetLines(site, s);
            }
        }

        static StreetLine PavedAt(List<StreetLine> lines, Vector2 point)
        {
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].paved && (Vector2.Distance(lines[i].from, point) < 0.6f || Vector2.Distance(lines[i].to, point) < 0.6f)) return lines[i];
            }
            return default;
        }

        void AddCap(PoiSite site, StreetCap cap, Vector2 outward)
        {
            site.streets.caps.Add(cap);
            network.caps.Add(new RoadCap { site = site.info.index, point = Outside(site, cap.point), outward = outward, half = cap.half, walk = cap.walk, radius = cap.radius, paved = settings.biome != Biome.Desert, level = site.level });
            if (cap.radius > 0f) roads.Add(new RoadSegment { start = Outside(site, cap.point), end = Outside(site, cap.point + cap.direction * 0.1f), width = cap.radius * 2f });
        }

        void StreetLines(PoiSite site, int index)
        {
            var nodes = new List<Vector2>();
            var edges = new List<StreetEdge>();
            List<StreetLine> lines = site.streets.lines;
            bool town = site.info.kind == PoiKind.Town;
            for (int i = 0; i < lines.Count; i++)
            {
                if (town && lines[i].gate >= 0) continue;
                NodeAt(nodes, lines[i].from);
                NodeAt(nodes, lines[i].to);
                for (int j = i + 1; j < lines.Count; j++)
                {
                    if (town && lines[j].gate >= 0) continue;
                    if (Crossing(lines[i], lines[j], out Vector2 point)) NodeAt(nodes, point);
                }
            }
            for (int i = 0; i < lines.Count; i++)
            {
                StreetLine line = lines[i];
                if (town && line.gate >= 0) continue;
                var on = new List<KeyValuePair<float, int>>();
                for (int n = 0; n < nodes.Count; n++)
                {
                    if (line.Distance(nodes[n]) < 0.7f) on.Add(new KeyValuePair<float, int>(Vector2.Dot(nodes[n] - line.from, line.direction), n));
                }
                on.Sort((x, y) => x.Key.CompareTo(y.Key));
                for (int k = 0; k + 1 < on.Count; k++) edges.Add(new StreetEdge { a = on[k].Value, b = on[k + 1].Value, half = line.half });
            }
            var through = new Vector2Int[nodes.Count];
            var owner = new int[nodes.Count];
            for (int n = 0; n < nodes.Count; n++)
            {
                through[n] = Pair(nodes, edges, n);
                owner[n] = -1;
            }
            var arms = new List<Vector3Int>();
            for (int pass = 0; pass < 2; pass++)
            {
                for (int e = 0; e < edges.Count; e++)
                {
                    if (edges[e].taken) continue;
                    bool openA = !Holds(through[edges[e].a], e);
                    bool openB = !Holds(through[edges[e].b], e);
                    if (pass == 0 && !openA && !openB) continue;
                    var chain = new List<int>();
                    int from = pass == 1 || openA ? edges[e].a : edges[e].b;
                    int current = e;
                    chain.Add(from);
                    int node = from;
                    while (current >= 0 && !edges[current].taken)
                    {
                        edges[current].taken = true;
                        node = edges[current].a == node ? edges[current].b : edges[current].a;
                        chain.Add(node);
                        current = Holds(through[node], current) ? through[node].x == current ? through[node].y : through[node].x : -1;
                    }
                    bool closed = pass == 1 && chain.Count > 2 && chain[0] == chain[chain.Count - 1];
                    RoadLine line = Street(site, index, nodes, chain, edges[e].half, closed);
                    for (int k = closed ? 0 : 1; k < chain.Count - 1; k++) owner[chain[k]] = line.index;
                    if (closed) continue;
                    arms.Add(new Vector3Int(line.index, chain[0], 1));
                    arms.Add(new Vector3Int(line.index, chain[chain.Count - 1], 0));
                }
            }
            for (int i = 0; i < arms.Count; i++)
            {
                int main = owner[arms[i].y];
                RoadLine arm = network.lines[arms[i].x];
                bool atStart = arms[i].z == 1;
                if (main < 0) Close(site, nodes[arms[i].y], arm, atStart);
                if (main < 0 || main == arms[i].x) continue;
                RoadLine road = network.lines[main];
                road.Nearest(Outside(site, nodes[arms[i].y]), out float along);
                Vector2 point = road.PointAt(along, out Vector2 tangent);
                Vector2 inward = atStart ? arm.PointAt(Mathf.Min(8f, arm.length), out _) : arm.PointAt(Mathf.Max(0f, arm.length - 8f), out _);
                int side = Vector2.Dot(inward - point, new Vector2(tangent.y, -tangent.x)) >= 0f ? 1 : -1;
                arm.points[atStart ? 0 : arm.points.Length - 1] = point;
                arm.Measure();
                if (atStart) arm.startTip = RoadTip.Joint;
                else arm.endTip = RoadTip.Joint;
                network.Join(new RoadJoint { main = main, along = along, side = side, arm = arm.index, atStart = atStart, point = point });
            }
        }

        void Close(PoiSite site, Vector2 node, RoadLine arm, bool atStart)
        {
            List<StreetLine> lines = site.streets.lines;
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].gate >= 0 && ((lines[i].to - node).sqrMagnitude < 0.6f || (lines[i].from - node).sqrMagnitude < 0.6f)) return;
            }
            for (int i = 0; i < site.streets.caps.Count; i++)
            {
                if ((site.streets.caps[i].point - node).sqrMagnitude < 1f) return;
            }
            Vector2 outward = atStart ? -arm.Direction(0.5f) : arm.Direction(arm.length - 0.5f);
            Vector2 forward = site.forward;
            var local = new Vector2(Vector2.Dot(outward, new Vector2(forward.y, -forward.x)), Vector2.Dot(outward, forward));
            AddCap(site, new StreetCap { point = node, direction = local, half = arm.width * 0.5f, walk = villageWalk, radius = Mathf.Max(4.8f, arm.width * 0.5f + 1.8f) }, outward);
        }

        static bool Holds(Vector2Int pair, int edge) => pair.x == edge || pair.y == edge;

        static void NodeAt(List<Vector2> nodes, Vector2 point)
        {
            for (int i = 0; i < nodes.Count; i++)
            {
                if ((nodes[i] - point).sqrMagnitude < 0.7f * 0.7f) return;
            }
            nodes.Add(point);
        }

        static bool Crossing(StreetLine a, StreetLine b, out Vector2 point)
        {
            point = Vector2.zero;
            Vector2 r = a.to - a.from;
            Vector2 s = b.to - b.from;
            float cross = r.x * s.y - r.y * s.x;
            if (Mathf.Abs(cross) < 0.001f) return false;
            Vector2 gap = b.from - a.from;
            float t = (gap.x * s.y - gap.y * s.x) / cross;
            float u = (gap.x * r.y - gap.y * r.x) / cross;
            if (t < 0f || t > 1f || u < 0f || u > 1f) return false;
            point = a.from + r * t;
            return true;
        }

        static Vector2Int Pair(List<Vector2> nodes, List<StreetEdge> edges, int node)
        {
            var best = new Vector2Int(-1, -1);
            float bestScore = float.MaxValue;
            int degree = 0;
            for (int i = 0; i < edges.Count; i++)
            {
                if (edges[i].a == node || edges[i].b == node) degree++;
            }
            for (int i = 0; i < edges.Count; i++)
            {
                if (edges[i].a != node && edges[i].b != node) continue;
                Vector2 first = (nodes[edges[i].a == node ? edges[i].b : edges[i].a] - nodes[node]).normalized;
                for (int j = i + 1; j < edges.Count; j++)
                {
                    if (edges[j].a != node && edges[j].b != node) continue;
                    Vector2 second = (nodes[edges[j].a == node ? edges[j].b : edges[j].a] - nodes[node]).normalized;
                    float straight = Vector2.Dot(first, second);
                    if (straight > (degree == 2 ? 0.5f : -0.2f)) continue;
                    float score = straight - (edges[i].half + edges[j].half) * 0.6f;
                    if (score >= bestScore) continue;
                    bestScore = score;
                    best = new Vector2Int(i, j);
                }
            }
            return best;
        }

        RoadLine Street(PoiSite site, int index, List<Vector2> nodes, List<int> chain, float half, bool closed)
        {
            var corners = new List<Vector2>();
            for (int i = 0; i < chain.Count; i++) corners.Add(Outside(site, nodes[chain[i]]));
            if (closed)
            {
                corners.RemoveAt(corners.Count - 1);
                Vector2 seam = (corners[corners.Count - 1] + corners[0]) * 0.5f;
                corners.Insert(0, seam);
                corners.Add(seam);
            }
            var path = new List<Vector2> { corners[0] };
            for (int i = 1; i < corners.Count - 1; i++)
            {
                Vector2 before = corners[i - 1] - corners[i];
                Vector2 after = corners[i + 1] - corners[i];
                float turn = 180f - Vector2.Angle(before, after);
                if (turn < 5f)
                {
                    path.Add(corners[i]);
                    continue;
                }
                float cut = Mathf.Min(Mathf.Min(before.magnitude, after.magnitude) * 0.46f, half * 0.7f + 6.4f * Mathf.Tan(turn * 0.5f * Mathf.Deg2Rad));
                Vector2 enter = corners[i] + before.normalized * cut;
                Vector2 leave = corners[i] + after.normalized * cut;
                int steps = Mathf.Clamp(Mathf.CeilToInt(turn / 9f), 3, 12);
                for (int k = 0; k <= steps; k++)
                {
                    float t = k / (float)steps;
                    path.Add(Vector2.Lerp(Vector2.Lerp(enter, corners[i], t), Vector2.Lerp(corners[i], leave, t), t));
                }
            }
            path.Add(corners[corners.Count - 1]);
            var dense = new List<Vector2> { path[0] };
            for (int i = 1; i < path.Count; i++)
            {
                float length = Vector2.Distance(path[i - 1], path[i]);
                if (length < 0.05f) continue;
                int pieces = Mathf.Max(1, Mathf.CeilToInt(length / 3f));
                for (int k = 1; k <= pieces; k++) dense.Add(Vector2.Lerp(path[i - 1], path[i], k / (float)pieces));
            }
            var line = new RoadLine { kind = RoadClass.Street, width = half * 2f, site = index, closed = closed, level = site.level, points = dense.ToArray(), startTip = RoadTip.Flush, endTip = RoadTip.Flush };
            return network.Add(line);
        }
    }
}
