using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class PoiPlanner
    {
        readonly List<VillageShape> shapePool = new List<VillageShape>();
        readonly HashSet<int> usedGates = new HashSet<int>();

        void ShuffleShapes()
        {
            PoiStreets.ResetAudit();
            PoiTower.ResetRoutes();
            shapePool.Clear();
            for (int i = 0; i < PoiStreets.shapeCount; i++) shapePool.Add((VillageShape)i);
            var random = new System.Random(WorldNoise.Combine(settings.seed, settings.mapHash ^ 90481));
            for (int i = shapePool.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (shapePool[i], shapePool[j]) = (shapePool[j], shapePool[i]);
            }
        }

        static Vector2 Outside(PoiSite site, Vector2 local)
        {
            Vector2 forward = site.forward;
            return site.center + new Vector2(forward.y, -forward.x) * local.x + forward * local.y;
        }

        void PlanStreets(PoiSite site)
        {
            float radius = site.info.radius;
            StreetPlan best = null;
            int bestMissing = int.MaxValue;
            int bestPool = -1;
            if (site.info.kind == PoiKind.Town)
            {
                for (int attempt = 0; attempt < 6 && bestMissing > 0; attempt++) Consider(site, settings.generation >= 2 ? PoiStreets.TownTwo(new System.Random(WorldNoise.Combine(site.seed, 411 + attempt)), radius) : PoiStreets.Town(new System.Random(WorldNoise.Combine(site.seed, 411 + attempt)), radius), -1, ref best, ref bestMissing, ref bestPool);
            }
            else
            {
                for (int k = 0; k < shapePool.Count && bestMissing > 0; k++)
                {
                    for (int attempt = 0; attempt < 5 && bestMissing > 0; attempt++) Consider(site, PoiStreets.Village(shapePool[k], new System.Random(WorldNoise.Combine(site.seed, 97 + (int)shapePool[k] * 31 + attempt)), radius), k, ref best, ref bestMissing, ref bestPool);
                }
                if (bestPool >= 0) shapePool.RemoveAt(bestPool);
            }
            if (settings.generation >= 2 && site.info.kind == PoiKind.Village) Widen(best);
            site.streets = best;
            site.layout = best.shape;
            for (int g = 0; g < best.gates.Count; g++)
            {
                Vector2 gate = Outside(site, best.gates[g]);
                if (GateValid(site, gate)) site.gates.Add(gate);
            }
        }

        void Consider(PoiSite site, StreetPlan plan, int pool, ref StreetPlan best, ref int bestMissing, ref int bestPool)
        {
            int missing = 0;
            for (int g = 0; g < plan.gates.Count; g++)
            {
                if (!GateValid(site, Outside(site, plan.gates[g]))) missing++;
            }
            if (missing >= bestMissing) return;
            best = plan;
            bestMissing = missing;
            bestPool = pool;
        }

        void AddStreets()
        {
            for (int s = 0; s < sites.Count; s++)
            {
                PoiSite site = sites[s];
                if (site.streets == null) continue;
                List<StreetLine> lines = site.streets.lines;
                for (int i = lines.Count - 1; i >= 0; i--)
                {
                    StreetLine line = lines[i];
                    if (line.gate < 0 || GateUsed(s, Outside(site, site.streets.gates[line.gate]))) continue;
                    if (site.info.kind == PoiKind.Town || line.length < 20f)
                    {
                        lines.RemoveAt(i);
                        continue;
                    }
                    line.to = line.from + line.direction * (line.length - 16f);
                    line.gate = -1;
                    lines[i] = line;
                }
                for (int i = 0; i < lines.Count; i++) roads.Add(new RoadSegment { start = Outside(site, lines[i].from), end = Outside(site, lines[i].to), width = lines[i].half * 2f });
            }
        }

        bool GateUsed(int site, Vector2 point)
        {
            foreach (int index in usedGates)
            {
                if (gateList[index].site == site && (gateList[index].point - point).sqrMagnitude < 1f) return true;
            }
            return false;
        }
    }
}
