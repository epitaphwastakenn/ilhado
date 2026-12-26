using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class PoiValidator
    {
        public struct RoadTipCheck
        {
            public int line;
            public int site;
            public bool atStart;
            public bool opened;
            public float gap;
            public float rise;
            public float at;
            public Vector3 position;
        }

        const float tipInside = 8f;
        const float tipOutside = 40f;
        const float tipSpan = 2f;
        const float tipRise = 0.7f;
        const float tipGap = 0.9f;
        const float routeRise = 1.3f;

        public static List<RoadTipCheck> RoadTips(PoiGenerator pois, TerrainGenerator terrain)
        {
            var result = new List<RoadTipCheck>();
            RoadNetwork network = terrain.roadMap;
            if (network == null) return result;
            for (int i = 0; i < network.lines.Count; i++)
            {
                RoadLine line = network.lines[i];
                if (line.site >= 0) continue;
                if (line.startSite >= 0) result.Add(CheckTip(pois, terrain, line, true));
                if (line.endSite >= 0) result.Add(CheckTip(pois, terrain, line, false));
            }
            return result;
        }

        static RoadTipCheck CheckTip(PoiGenerator pois, TerrainGenerator terrain, RoadLine line, bool atStart)
        {
            PoiSite site = pois.siteList[atStart ? line.startSite : line.endSite];
            float expected = terrain.RoadLevelAt(site);
            float pinned = atStart ? line.startLevel : line.endLevel;
            float held = atStart ? line.heights[0] : line.heights[line.heights.Length - 1];
            var check = new RoadTipCheck { line = line.index, site = site.info.index, atStart = atStart, opened = Mathf.Abs(pinned - site.level) > 0.001f, gap = held - expected };
            float reach = Mathf.Min(tipOutside, line.length);
            for (float s = -tipInside; s + tipSpan <= reach; s += 1f)
            {
                Vector2 from = Along(line, atStart, s);
                Vector2 to = Along(line, atStart, s + tipSpan);
                float low = terrain.GetHeight(from.x, from.y);
                float rise = Mathf.Abs(terrain.GetHeight(to.x, to.y) - low);
                if (rise <= check.rise) continue;
                check.rise = rise;
                check.at = s;
                check.position = new Vector3(from.x, low, from.y);
            }
            return check;
        }

        static Vector2 Along(RoadLine line, bool atStart, float s)
        {
            if (s >= 0f) return line.PointAt(atStart ? s : line.length - s, out _);
            return atStart ? line.points[0] + line.Direction(0f) * s : line.points[line.points.Length - 1] - line.Direction(line.length) * s;
        }

        public static List<PoiIssue> Roads(PoiGenerator pois, TerrainGenerator terrain)
        {
            var issues = new List<PoiIssue>();
            RoadSteps(pois, terrain, issues);
            return issues;
        }

        static void RoadSteps(PoiGenerator pois, TerrainGenerator terrain, List<PoiIssue> issues)
        {
            List<RoadTipCheck> tips = RoadTips(pois, terrain);
            for (int i = 0; i < tips.Count; i++)
            {
                RoadTipCheck tip = tips[i];
                string name = pois.siteList[tip.site].info.kind + " " + pois.siteList[tip.site].info.name;
                if (tip.rise > tipRise) issues.Add(new PoiIssue { category = "roadStep", poi = name, detail = "degrau na ponta da estrada, a " + tip.at.ToString("0") + " m da ponta", position = tip.position, amount = tip.rise });
                if (Mathf.Abs(tip.gap) > tipGap) issues.Add(new PoiIssue { category = "roadStep", poi = name, detail = "ponta da estrada fora do nível do lugar", position = tip.position, amount = Mathf.Abs(tip.gap) });
            }
            RoadNetwork network = terrain.roadMap;
            for (int i = 0; network != null && i < network.lines.Count; i++)
            {
                RoadLine line = network.lines[i];
                if (line.site >= 0) continue;
                float worst = 0f;
                float at = 0f;
                for (float s = line.startSite >= 0 ? tipOutside : 0f; s + tipSpan <= line.length - (line.endSite >= 0 ? tipOutside : 0f); s += 1f)
                {
                    Vector2 from = line.PointAt(s, out _);
                    Vector2 to = line.PointAt(s + tipSpan, out _);
                    float rise = Mathf.Abs(terrain.GetHeight(to.x, to.y) - terrain.GetHeight(from.x, from.y));
                    if (rise <= worst) continue;
                    worst = rise;
                    at = s;
                }
                if (worst <= routeRise) continue;
                Vector2 spot = line.PointAt(at, out _);
                string name = line.startSite >= 0 ? pois.siteList[line.startSite].info.kind + " " + pois.siteList[line.startSite].info.name : "Estrada " + i;
                issues.Add(new PoiIssue { category = "roadStep", poi = name, detail = "degrau no caminho, a " + at.ToString("0") + " de " + line.length.ToString("0") + " m", position = new Vector3(spot.x, terrain.GetHeight(spot.x, spot.y), spot.y), amount = worst });
            }
        }
    }
}
