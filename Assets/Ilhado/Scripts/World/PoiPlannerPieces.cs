using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class PoiPlanner
    {
        const float quayDry = 7f;
        const float quayWet = 9f;
        const float shipRoom = 26f;
        const float seaReach = 48f;
        const float landMargin = 5f;
        const float gateLane = 46f;
        const float pieceSlack = 1.7f;
        const float shutGate = 45f;
        const int harbourTries = 5000;
        const float laneLength = 15f;
        const float laneHalf = 9f;
        const float hookReach = 46f;
        const float gateTaper = 8f;
        const float narrowest = 1.6f;
        const float hookTurn = 62f;
        const float carvedBlend = 34f;
        const float wadeDepth = 1.6f;
        const float lakeBite = 16f;
        const int wadeSpots = 16;

        static Vector2 Heading(float yaw) => new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));

        static Vector2 Into(Vector2 forward, float x, float z) => new Vector2(forward.y, -forward.x) * x + forward * z;

        bool mirrored => settings.biome == Biome.Cavern && terrain.shape != null && terrain.shape.cavernMirrored;

        AbismoSet Chosen(PoiRule rule, int ordinal) => rule.fitted ? AbismoLibrary.ChooseSet(rule.layouts[0], WorldNoise.Combine(settings.seed, 9103 + ordinal * 131 + (int)rule.kind), mirrored) : null;

        bool EvaluatePiece(AbismoSet set, float radius, Vector2 center, float reliefLimit, int pass, out Probe probe)
        {
            if (set.shores.Length > 0) return EvaluateHarbour(set.shores[0], set.gates, radius, center, reliefLimit, pass, out probe);
            probe = new Probe();
            TerrainShape shape = terrain.shape;
            if (shape != null)
            {
                if (shape.pondCount > 0 && shape.InPond(center.x, center.y, settings.biome == Biome.Tundra && radius > 88f ? radius - lakeBite : radius + 6f)) return false;
                if (pass < 2 && settings.biome == Biome.Desert && shape.InCanyon(center.x, center.y)) return false;
                shape.Sample(center.x, center.y, out TerrainTraits traits);
                if (traits.volcanic > 0.5f) return false;
            }
            if (set.sloped) return EvaluateSlope(set, radius, center, pass, out probe);
            if (!EvaluateGround(set.follows, radius, center, reliefLimit, pass, out probe)) return false;
            if (settings.biome == Biome.Tundra && radius > 88f && shape != null && shape.pondCount > 0) probe.score += Mathf.Max(0f, radius + 8f - shape.PondEdgeDistance(center.x, center.y)) * 1.4f;
            return true;
        }

        bool EvaluateSlope(AbismoSet set, float radius, Vector2 center, int pass, out Probe probe)
        {
            probe = new Probe();
            const int rings = 5;
            float sum = 0f;
            float weight = 0f;
            var lean = Vector2.zero;
            float square = 0f;
            for (int ring = 0; ring <= rings; ring++)
            {
                for (int k = 0; k < (ring == 0 ? 1 : ringAngles.Length); k++)
                {
                    var offset = new Vector2(Mathf.Cos(ringAngles[k]), Mathf.Sin(ringAngles[k])) * (radius * ring / rings);
                    float height = terrain.GetHeight(center.x + offset.x, center.y + offset.y);
                    if (height < dry) return false;
                    float share = Mathf.Max(0.2f, ring);
                    sum += height * share;
                    weight += share;
                    lean += offset * (height * share);
                    square += offset.x * offset.x * share;
                }
            }
            float level = sum / weight;
            Vector2 natural = lean / Mathf.Max(1f, square);
            float wanted = set.slope.magnitude;
            if (natural.magnitude < wanted * (0.45f - pass * 0.1f)) return false;
            Vector2 rise = natural.normalized * wanted;
            float worst = 0f;
            for (int ring = 1; ring <= rings; ring++)
            {
                for (int k = 0; k < ringAngles.Length; k++)
                {
                    var offset = new Vector2(Mathf.Cos(ringAngles[k]), Mathf.Sin(ringAngles[k])) * (radius * ring / rings);
                    worst = Mathf.Max(worst, Mathf.Abs(terrain.GetHeight(center.x + offset.x, center.y + offset.y) - level - Vector2.Dot(rise, offset)));
                }
            }
            if (worst > radius * 0.1f * (1f + pass * 0.4f) || level - wanted * radius < dry + 0.4f) return false;
            probe.level = level;
            probe.relief = worst;
            probe.water = natural.normalized;
            probe.score = worst * 1.6f;
            return true;
        }

        bool EvaluateGround(bool follows, float radius, Vector2 center, float reliefLimit, int pass, out Probe probe)
        {
            probe = new Probe();
            float limit = Mathf.Max(reliefLimit, radius * (follows ? 0.34f : 0.11f) * (1f + pass * 0.3f));
            float minimum = float.MaxValue;
            float maximum = float.MinValue;
            float sum = 0f;
            int count = 0;
            int rings = Mathf.Max(3, Mathf.CeilToInt(radius / 16f));
            int wet = 0;
            int spare = settings.biome == Biome.Tundra && radius > 88f ? wadeSpots : 0;
            for (int ring = 0; ring <= rings; ring++)
            {
                float reach = (radius + 4f) * ring / rings;
                int samples = ring == 0 ? 1 : ringAngles.Length;
                for (int k = 0; k < samples; k++)
                {
                    float angle = ringAngles[k] + ring * 0.11f;
                    float height = terrain.GetHeight(center.x + Mathf.Cos(angle) * reach, center.y + Mathf.Sin(angle) * reach);
                    if (height < dry)
                    {
                        if (++wet > spare || height < sea - wadeDepth) return false;
                        height = dry;
                    }
                    minimum = Mathf.Min(minimum, height);
                    maximum = Mathf.Max(maximum, height);
                    sum += height;
                    count++;
                }
                if (maximum - minimum > limit) return false;
            }
            probe.relief = maximum - minimum;
            probe.level = follows ? terrain.GetHeight(center.x, center.y) : Mathf.Max(sum / count, dry + 0.3f);
            probe.score = probe.relief * 0.9f + wet * 4f;
            return true;
        }

        bool PastEdge(Vector2 center, Vector2 seaward, float quay, float half)
        {
            Vector2 far = center + seaward * (quay + seaReach);
            Vector2 side = Into(seaward, Mathf.Min(half, seaReach), 0f);
            float limit = terrain.boundaryRadius - 2f;
            return (far + side).magnitude > limit || (far - side).magnitude > limit;
        }

        bool EvaluateHarbour(AbismoSet.Spot shore, AbismoSet.Spot[] gates, float radius, Vector2 center, float reliefLimit, int pass, out Probe probe)
        {
            probe = new Probe();
            float quay = shore.size.x;
            float half = Mathf.Max(6f, shore.size.z * 0.5f);
            if (terrain.GetHeight(center.x, center.y) < dry) return false;
            TerrainShape shape = terrain.shape;
            if (shape != null && shape.pondCount > 0 && shape.InPond(center.x, center.y, radius + 6f)) return false;
            float best = float.MaxValue;
            float level = sea - shore.position.y;
            float slack = 1f + pass * 0.5f;
            for (int k = 0; k < 24; k++)
            {
                Vector2 seaward = Heading(k * 15f);
                if (Wet(center + seaward * (quay - quayDry * slack)) || !Wet(center + seaward * (quay + quayWet * slack)) || !Wet(center + seaward * (quay + shipRoom))) continue;
                if (PastEdge(center, seaward, quay, half)) continue;
                if (!Approachable(gates, center, k * 15f - shore.yaw, radius, level, slack, out float cost)) continue;
                float low = float.MaxValue;
                float high = float.MinValue;
                bool fine = true;
                int drowned = 0;
                for (int u = -3; u <= 3 && fine; u++)
                {
                    float across = half * u / 3f;
                    float edge = Shoreline(center, seaward, across, quay);
                    float gap = Mathf.Abs(edge - quay);
                    fine = gap < Mathf.Min(38f, 11f * slack + radius * 0.12f) && (u == 0 || pass > 1 || Wet(center + Into(seaward, across, quay + shipRoom)));
                    cost += gap * 0.35f;
                }
                for (int ring = 1; ring <= 5 && fine; ring++)
                {
                    for (int a = 0; a < ringAngles.Length && fine; a++)
                    {
                        var offset = new Vector2(Mathf.Cos(ringAngles[a]), Mathf.Sin(ringAngles[a])) * (radius * ring / 5f);
                        if (Vector2.Dot(offset, seaward) > quay - quayDry - landMargin) continue;
                        float height = terrain.GetHeight(center.x + offset.x, center.y + offset.y);
                        if (height < sea + 0.5f && Mathf.Abs(Vector2.Dot(offset, Into(seaward, 1f, 0f))) < radius * (0.8f - pass * 0.1f))
                        {
                            drowned++;
                            cost += 1.2f;
                            fine = drowned <= pass * 3;
                            continue;
                        }
                        low = Mathf.Min(low, height);
                        high = Mathf.Max(high, height);
                    }
                }
                if (!fine || low > high) continue;
                float lift = Mathf.Max(high - level, level - low);
                if (high - low > Mathf.Max(reliefLimit, radius * 0.13f) * slack) continue;
                cost += (high - low) * 0.8f + lift * 0.8f;
                if (cost >= best) continue;
                best = cost;
                probe.water = seaward;
                probe.relief = high - low;
            }
            if (best == float.MaxValue) return false;
            probe.level = level;
            probe.shore = quay;
            probe.score = best;
            return true;
        }

        bool Approachable(AbismoSet.Spot[] gates, Vector2 center, float yaw, float radius, float level, float slack, out float cost)
        {
            cost = 0f;
            for (int g = 0; g < gates.Length; g++)
            {
                Vector2 gate = Rim(center, radius, yaw, gates[g], out _, out Vector2 outward);
                bool fine = terrain.GetHeight(gate.x, gate.y) >= dry + 0.2f;
                for (float d = 0f; d <= 15f && fine; d += 3f)
                {
                    Vector2 step = gate + outward * d;
                    float gap = Mathf.Abs(terrain.GetHeight(step.x, step.y) - level);
                    fine = gap <= (1.4f + d * 0.2f) * (slack > 2.6f ? slack : Mathf.Min(slack, pieceSlack));
                    cost += gap * 0.25f;
                }
                bool free = false;
                for (float d = 9f; d <= 21f && fine && !free; d += 3f)
                {
                    int cell = CellOf(gate + outward * d);
                    free = cell >= 0 && (cellBlock[cell] & 7) == 0 && cellZone[cell] == mainZone;
                }
                fine &= free;
                if (!fine && g == 0) return false;
                if (!fine) cost += shutGate;
            }
            return true;
        }

        static Vector2 Rim(Vector2 center, float radius, float yaw, AbismoSet.Spot spot, out Vector2 foot, out Vector2 outward)
        {
            foot = center + Into(Heading(yaw), spot.position.x, spot.position.z);
            outward = Heading(yaw + spot.yaw);
            Vector2 from = foot - center;
            float along = Vector2.Dot(from, outward);
            float rim = radius + 4f;
            return foot + outward * (-along + Mathf.Sqrt(Mathf.Max(0f, along * along - from.sqrMagnitude + rim * rim)));
        }

        bool Wet(Vector2 point) => terrain.GetHeight(point.x, point.y) < sea - 0.3f;

        float Shoreline(Vector2 center, Vector2 seaward, float across, float quay)
        {
            for (float d = quay - 38f; d <= quay + 38f; d += 3f) if (Wet(center + Into(seaward, across, d))) return d;
            return quay + 60f;
        }

        static bool FixedYaw(PoiSite site) => site.set.shores.Length > 0 || site.set.sloped || site.beach;

        bool Stuck(List<PoiSite> layout, PoiSite site, bool every, bool any)
        {
            if (any && Gates(site) > 1)
            {
                int fine = 0;
                for (int g = 0; g < Gates(site); g++) if (!Shut(layout, site, g)) fine++;
                return fine == 0;
            }
            if (site.piece.Length == 0 || !FixedYaw(site) || Roadless(site)) return false;
            for (int g = 0; g < Gates(site); g++) if (g == 0 || every ? Shut(layout, site, g) : Crowds(layout, site, g)) return true;
            return false;
        }

        bool Shut(List<PoiSite> layout, PoiSite site, int g)
        {
            Vector2 gate = GateOf(site, g, out _, out Vector2 outward);
            if (gate.magnitude > islandRadius * 0.96f || terrain.GetHeight(gate.x, gate.y) < dry + 0.2f) return true;
            bool free = false;
            for (float d = 6f; d <= 24f && !free; d += 6f)
            {
                int cell = CellOf(gate + outward * d);
                free = cell >= 0 && (cellBlock[cell] & 7) == 0 && cellZone[cell] == mainZone;
            }
            return !free || Crowds(layout, site, g);
        }

        bool Crowds(List<PoiSite> layout, PoiSite site, int g)
        {
            Vector2 gate = GateOf(site, g, out _, out Vector2 outward);
            for (int i = 0; i < layout.Count; i++)
            {
                float along = Mathf.Clamp(Vector2.Dot(layout[i].center - gate, outward), 0f, gateLane);
                if (Vector2.Distance(gate + outward * along, layout[i].center) < layout[i].info.radius + 14f) return true;
            }
            return false;
        }

        bool Shuts(PoiSite site, Vector2 point, float radius)
        {
            if (site.piece.Length == 0 || site.set.shores.Length == 0 && !site.set.sloped) return false;
            for (int g = 0; g < Gates(site); g++)
            {
                Vector2 gate = GateOf(site, g, out _, out Vector2 outward);
                float along = Mathf.Clamp(Vector2.Dot(point - gate, outward), 0f, gateLane);
                if (Vector2.Distance(gate + outward * along, point) < radius + 16f) return true;
            }
            return false;
        }

        void Fit(PoiSite site, AbismoSet set)
        {
            site.set = set;
            site.piece = set.label;
            if (set.shores.Length > 0) site.yaw = Mathf.Atan2(site.water.x, site.water.y) * Mathf.Rad2Deg - set.shores[0].yaw;
            else if (set.sloped) site.yaw = Mathf.Atan2(site.water.x, site.water.y) * Mathf.Rad2Deg - set.seats[0].yaw;
            else if (site.beach) site.yaw = Mathf.Atan2(-site.water.x, -site.water.y) * Mathf.Rad2Deg;
        }

        Vector2 GateOf(PoiSite site, int gate, out Vector2 foot, out Vector2 outward)
        {
            AbismoSet.Spot spot = site.set.gates.Length > 0 ? site.set.gates[gate] : new AbismoSet.Spot { position = new Vector3(0f, 0f, site.info.radius - 6f) };
            return Rim(site.center, site.info.radius, site.yaw, spot, out foot, out outward);
        }

        static int Gates(PoiSite site) => Mathf.Max(1, site.set.gates.Length);

        bool Roadless(PoiSite site) => site.piece.Length > 0 && Spec(site.info.kind, settings.biome).road == 0;

        void MarkLanes()
        {
            for (int i = 0; i < sites.Count; i++)
            {
                PoiSite site = sites[i];
                if (site.piece.Length == 0 || Roadless(site)) continue;
                for (int g = 0; g < Gates(site); g++)
                {
                    Vector2 gate = GateOf(site, g, out _, out Vector2 outward);
                    if (!GateValid(site, gate)) continue;
                    var aside = new Vector2(outward.y, -outward.x);
                    for (float d = 0f; d <= laneLength; d += 3f)
                    {
                        for (float u = -laneHalf; u <= laneHalf; u += 3f)
                        {
                            int cell = CellOf(gate + outward * d + aside * u);
                            if (cell >= 0) cellBlock[cell] |= 8;
                        }
                    }
                }
            }
        }

        void FacePiece(PoiSite site)
        {
            if (FixedYaw(site)) return;
            float before = site.yaw;
            float best = float.MinValue;
            float pick = before;
            for (int turn = 0; turn < 24; turn++)
            {
                site.yaw = before + turn * 15f;
                float score = -Mathf.Abs(Mathf.DeltaAngle(before, site.yaw)) * 0.004f;
                for (int g = 0; g < Gates(site); g++)
                {
                    Vector2 gate = GateOf(site, g, out _, out Vector2 outward);
                    if (!GateValid(site, gate)) continue;
                    float gap = Mathf.Abs(terrain.GetHeight(gate.x, gate.y) - site.level);
                    launchSlack = pieceSlack;
                    bool leaves = Launch(gate, outward, LevelAt(site, gate), out float free) >= 0;
                    launchSlack = 1f;
                    score -= Mathf.Min(gap, 6f) * 0.5f;
                    if (leaves) score += (g == 0 ? 9f : 4f) + free * 0.12f;
                }
                if (score <= best) continue;
                best = score;
                pick = site.yaw;
            }
            site.yaw = pick;
        }

        float LevelAt(PoiSite site, Vector2 gate, int index)
        {
            if (!site.set.sloped) return LevelAt(site, gate);
            Vector2 foot = site.set.gates.Length > 0 ? new Vector2(site.set.gates[index].position.x, site.set.gates[index].position.z) : Vector2.zero;
            return site.level + Vector2.Dot(site.set.slope, foot);
        }

        float LevelAt(PoiSite site, Vector2 gate) => site.set.follows ? terrain.GetHeight(gate.x, gate.y) : site.level;

        void OpenPiece(int index)
        {
            PoiSite site = sites[index];
            launchSlack = site.set.sloped ? pieceSlack * 2.2f : pieceSlack;
            for (int g = 0; g < Gates(site); g++)
            {
                Vector2 gate = GateOf(site, g, out _, out Vector2 outward);
                if (!GateValid(site, gate)) continue;
                int before = ports.Count;
                AddPort(index, gate, outward, g, g == 0, LevelAt(site, gate, g));
                if (ports.Count > before) continue;
                float normal = launchSlack;
                launchSlack = 6f;
                AddPort(index, gate, outward, g, g == 0, LevelAt(site, gate, g));
                launchSlack = normal;
            }
            launchSlack = 1f;
        }

        void PieceHead(PoiSite site, Port port, RoadLine line, List<Vector2> points)
        {
            GateOf(site, port.gate, out Vector2 foot, out Vector2 outward);
            float depth = Vector2.Distance(foot, port.point);
            if (depth > 2f)
            {
                points.Add(foot);
                points.Add((foot + port.point) * 0.5f);
            }
            points.Add(port.point);
            points.Add(port.point + outward * Mathf.Min(6f, port.launch));
            line.startFlat = depth + 2f;
            line.startTip = Paved(site, port.gate) ? RoadTip.Flush : RoadTip.Yard;
            line.startWidth = site.set.gates.Length > 0 && site.set.gates[port.gate].size.x > 1f ? site.set.gates[port.gate].size.x : 0f;
            if (!Tidy()) return;
            float floor = Gauge(site, port.gate);
            if (floor > narrowest) line.startWidth = line.startWidth > 0f ? Mathf.Min(line.startWidth, floor) : Mathf.Min(line.width, floor);
            line.narrow = depth + gateTaper;
        }

        bool Tidy() => settings.biome == Biome.Island || PieceCatalog.Themed(settings.biome, settings.generation);

        void Unhook(Port port, RoadLine line, int main, ref RoadJoint joint)
        {
            if (!Tidy() || sites[port.site].piece.Length == 0 || line.length > hookReach) return;
            float turn = 0f;
            for (float s = 3f; s < line.length - 1f; s += 2f) turn += Vector2.Angle(line.Direction(s - 2f), line.Direction(s));
            if (turn < hookTurn) return;
            RoadLine road = network.lines[main];
            Vector2 way = port.outward;
            float reach = hookReach;
            float at = -1f;
            for (int i = 0; i + 1 < road.points.Length; i++)
            {
                Vector2 span = road.points[i + 1] - road.points[i];
                Vector2 gap = road.points[i] - port.point;
                float cross = way.x * span.y - way.y * span.x;
                if (Mathf.Abs(cross) < 0.00001f) continue;
                float t = (gap.x * span.y - gap.y * span.x) / cross;
                float u = (gap.x * way.y - gap.y * way.x) / cross;
                if (t < 4f || t > reach || u < 0f || u > 1f) continue;
                reach = t;
                at = road.along[i] + span.magnitude * u;
            }
            if (at < 16f || at > road.length - 16f) return;
            Vector2 tangent = road.Direction(at);
            if (Mathf.Abs(tangent.x * way.y - tangent.y * way.x) < 0.6f) return;
            for (int j = 0; j < road.joints.Count; j++) if (Mathf.Abs(network.joints[road.joints[j]].along - at) < 24f) return;
            var path = new List<Vector2>();
            GateOf(sites[port.site], port.gate, out Vector2 foot, out _);
            Vector2 end = road.PointAt(at, out _);
            float full = Vector2.Distance(foot, end);
            int steps = Mathf.Max(3, Mathf.CeilToInt(full / 2f));
            for (int k = 0; k <= steps; k++) path.Add(Vector2.Lerp(foot, end, k / (float)steps));
            line.points = path.ToArray();
            line.Measure();
            joint = new RoadJoint { main = main, along = at, point = end, side = Vector2.Dot(new Vector2(tangent.y, -tangent.x), way) < 0f ? 1 : -1 };
        }

        static float Gauge(PoiSite site, int gate)
        {
            AbismoSet set = site.set;
            if (set.floors.Length == 0 || set.gates.Length == 0) return 0f;
            Vector2 way = Heading(set.gates[gate].yaw);
            Vector2 inside = new Vector2(set.gates[gate].position.x, set.gates[gate].position.z) - way * 1.1f;
            if (!set.FloorAt(inside.x, inside.y)) return 0f;
            float width = 0f;
            for (int side = -1; side <= 1; side += 2)
            {
                for (float u = PieceFloors.cell; u < 7f; u += PieceFloors.cell)
                {
                    if (!set.FloorAt(inside.x + way.y * side * u, inside.y - way.x * side * u)) break;
                    width += PieceFloors.cell;
                }
            }
            return width;
        }

        static bool Paved(PoiSite site, int gate)
        {
            AbismoSet set = site.set;
            if (set.floors.Length == 0 || set.gates.Length == 0) return true;
            Vector3 foot = set.gates[gate].position;
            Vector2 way = Heading(set.gates[gate].yaw);
            for (float d = 0.6f; d <= 2f; d += 0.7f) if (set.FloorAt(foot.x - way.x * d, foot.z - way.y * d)) return true;
            return false;
        }

        void PiecePatches(PoiSite site)
        {
            AbismoSet set = site.set;
            float radius = site.info.radius;
            bool snow = settings.biome == Biome.Tundra;
            if (set.follows && !set.sloped)
            {
                if (snow) patches.Add(new TerrainPatch { center = site.center, flatRadius = radius, blend = 10f, snow = true });
                return;
            }
            float flat = set.seats.Length > 0 && set.seats[0].size.x > 1f ? set.seats[0].size.x : radius * 0.97f;
            float blend = set.seats.Length > 0 && set.seats[0].size.y > 0.5f ? set.seats[0].size.y : Mathf.Clamp(radius * 0.2f, 10f, 22f);
            var patch = new TerrainPatch { center = site.center, flatRadius = flat, blend = blend, height = site.level - TerrainGenerator.pieceSettle, flatten = true, style = GroundStyle.None, snow = snow };
            if (site.carved > flat * 0.12f) patch.blend = Mathf.Clamp(site.carved * 0.9f, blend, carvedBlend);
            if (set.sloped)
            {
                patch.rise = Into(site.forward, set.slope.x, set.slope.y);
                patch.blend = Mathf.Max(blend, 20f);
            }
            if (set.shores.Length > 0)
            {
                AbismoSet.Spot shore = set.shores[0];
                patch.seaward = site.water;
                patch.quay = shore.size.x;
                patch.quayHalf = shore.size.z * 0.5f;
                patch.seabed = sea - Mathf.Max(1.5f, shore.size.y);
            }
            patches.Add(patch);
        }
    }
}
