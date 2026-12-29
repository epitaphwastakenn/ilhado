using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class PoiPlanner
    {
        const float quayDry = 7f;
        const float quayWet = 9f;
        const float shipRoom = 26f;
        const float landMargin = 5f;
        const float gateLane = 46f;
        const float pieceSlack = 1.7f;
        const float shutGate = 45f;
        const int harbourTries = 5000;

        static Vector2 Heading(float yaw) => new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));

        static Vector2 Into(Vector2 forward, float x, float z) => new Vector2(forward.y, -forward.x) * x + forward * z;

        bool Mirrored(PoiRule rule, int ordinal) => settings.biome == Biome.Cavern ? terrain.shape != null && terrain.shape.cavernMirrored : (WorldNoise.Combine(settings.seed, WorldNoise.StableHash(rule.layouts[0]) ^ ordinal * 977) & 8) != 0;

        AbismoSet Chosen(PoiRule rule, int ordinal) => rule.fitted ? AbismoLibrary.ChooseSet(rule.layouts[0], WorldNoise.Combine(settings.seed, 9103 + ordinal * 131 + (int)rule.kind), Mirrored(rule, ordinal)) : null;

        bool EvaluatePiece(AbismoSet set, float radius, Vector2 center, float reliefLimit, int pass, out Probe probe)
        {
            if (set.shores.Length > 0) return EvaluateHarbour(set.shores[0], set.gates, radius, center, reliefLimit, pass, out probe);
            probe = new Probe();
            TerrainShape shape = terrain.shape;
            if (shape != null)
            {
                if (shape.pondCount > 0 && shape.InPond(center.x, center.y, radius + 6f)) return false;
                if (pass < 2 && settings.biome == Biome.Desert && shape.InCanyon(center.x, center.y)) return false;
                shape.Sample(center.x, center.y, out TerrainTraits traits);
                if (traits.volcanic > 0.5f) return false;
            }
            return EvaluateGround(set.follows, radius, center, reliefLimit, pass, out probe);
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
            for (int ring = 0; ring <= rings; ring++)
            {
                float reach = (radius + 4f) * ring / rings;
                int samples = ring == 0 ? 1 : ringAngles.Length;
                for (int k = 0; k < samples; k++)
                {
                    float angle = ringAngles[k] + ring * 0.11f;
                    float height = terrain.GetHeight(center.x + Mathf.Cos(angle) * reach, center.y + Mathf.Sin(angle) * reach);
                    if (height < dry) return false;
                    minimum = Mathf.Min(minimum, height);
                    maximum = Mathf.Max(maximum, height);
                    sum += height;
                    count++;
                }
                if (maximum - minimum > limit) return false;
            }
            probe.relief = maximum - minimum;
            probe.level = follows ? terrain.GetHeight(center.x, center.y) : Mathf.Max(sum / count, dry + 0.3f);
            probe.score = probe.relief * 0.9f;
            return true;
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
                if (!Approachable(gates, center, k * 15f - shore.yaw, radius, level, slack, out float cost)) continue;
                float low = float.MaxValue;
                float high = float.MinValue;
                bool fine = true;
                for (int u = -3; u <= 3 && fine; u++)
                {
                    float across = half * u / 3f;
                    float edge = Shoreline(center, seaward, across, quay);
                    float gap = Mathf.Abs(edge - quay);
                    fine = gap < (11f + Mathf.Abs(u) * 3f) * slack && Wet(center + Into(seaward, across, quay + shipRoom));
                    cost += gap * 0.35f;
                }
                for (int ring = 1; ring <= 5 && fine; ring++)
                {
                    for (int a = 0; a < ringAngles.Length && fine; a++)
                    {
                        var offset = new Vector2(Mathf.Cos(ringAngles[a]), Mathf.Sin(ringAngles[a])) * (radius * ring / 5f);
                        if (Vector2.Dot(offset, seaward) > quay - quayDry - landMargin) continue;
                        float height = terrain.GetHeight(center.x + offset.x, center.y + offset.y);
                        if (height < sea + 0.5f && Mathf.Abs(Vector2.Dot(offset, Into(seaward, 1f, 0f))) < radius * (0.8f - pass * 0.1f)) fine = false;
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
                    fine = gap <= (1.4f + d * 0.2f) * Mathf.Min(slack, pieceSlack);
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
            for (float d = quay - 24f; d <= quay + 24f; d += 2f) if (Wet(center + Into(seaward, across, d))) return d;
            return quay + 60f;
        }

        bool Shuts(PoiSite site, Vector2 point, float radius)
        {
            if (site.piece.Length == 0 || site.set.shores.Length == 0) return false;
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
        }

        Vector2 GateOf(PoiSite site, int gate, out Vector2 foot, out Vector2 outward)
        {
            AbismoSet.Spot spot = site.set.gates.Length > 0 ? site.set.gates[gate] : new AbismoSet.Spot { position = new Vector3(0f, 0f, site.info.radius - 6f) };
            return Rim(site.center, site.info.radius, site.yaw, spot, out foot, out outward);
        }

        static int Gates(PoiSite site) => Mathf.Max(1, site.set.gates.Length);

        void FacePiece(PoiSite site)
        {
            if (site.set.shores.Length > 0) return;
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
                    score += (g == 0 ? 6f : 2f) - Mathf.Min(gap, 6f) * 0.5f;
                    if (Launch(gate, outward, LevelAt(site, gate), out float free) >= 0) score += free * 0.08f;
                }
                if (score <= best) continue;
                best = score;
                pick = site.yaw;
            }
            site.yaw = pick;
        }

        float LevelAt(PoiSite site, Vector2 gate) => site.set.follows ? terrain.GetHeight(gate.x, gate.y) : site.level;

        void OpenPiece(int index)
        {
            PoiSite site = sites[index];
            launchSlack = pieceSlack;
            for (int g = 0; g < Gates(site); g++)
            {
                Vector2 gate = GateOf(site, g, out _, out Vector2 outward);
                int before = ports.Count;
                if (GateValid(site, gate)) AddPort(index, gate, outward, g, g == 0, LevelAt(site, gate));
                if (ports.Count == before) warnings.Add($"Portão {g} de {site.info.name} sem saída: terreno {terrain.GetHeight(gate.x, gate.y) - sea:0.0}, a 9 m {terrain.GetHeight(gate.x + outward.x * 9f, gate.y + outward.y * 9f) - sea:0.0}, a 21 m {terrain.GetHeight(gate.x + outward.x * 21f, gate.y + outward.y * 21f) - sea:0.0}");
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
            line.startTip = RoadTip.Flush;
            line.startWidth = site.set.gates.Length > 0 && site.set.gates[port.gate].size.x > 1f ? site.set.gates[port.gate].size.x : 0f;
        }

        void PiecePatches(PoiSite site)
        {
            AbismoSet set = site.set;
            if (set.follows) return;
            float radius = site.info.radius;
            float flat = set.seats.Length > 0 && set.seats[0].size.x > 1f ? set.seats[0].size.x : radius * 0.97f;
            float blend = set.seats.Length > 0 && set.seats[0].size.y > 0.5f ? set.seats[0].size.y : Mathf.Clamp(radius * 0.2f, 10f, 22f);
            var patch = new TerrainPatch { center = site.center, flatRadius = flat, blend = blend, height = site.level - TerrainGenerator.pieceSettle, flatten = true, style = GroundStyle.None };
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
